import { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import { StreamableHTTPServerTransport } from "@modelcontextprotocol/sdk/server/streamableHttp.js";
import { z } from "zod";
import http from "node:http";

const OWNER = "vigneshsb1990-beep";
const REPO = "SHADOW-FRONTIER";
const BRANCH = "feature/realistic-hero-roster";
const API = `https://api.github.com/repos/${OWNER}/${REPO}`;

async function github(path) {
  const response = await fetch(`${API}/${path}`, {
    headers: { Accept: "application/vnd.github+json" }
  });
  if (!response.ok) throw new Error(`GitHub API error: ${response.status}`);
  return response.json();
}

function createMcpServer() {
  const server = new McpServer({ name: "shadow-frontier-tools", version: "1.0.0" });

  server.registerTool("project_status",
    { description: "Read the latest SHADOW-FRONTIER branch commit." },
    async () => {
      const data = await github(`commits/${BRANCH}`);
      return { content: [{ type: "text", text: JSON.stringify({
        repository: `${OWNER}/${REPO}`,
        branch: BRANCH,
        commit: data.sha,
        message: data.commit.message
      }, null, 2) }] };
    }
  );

  server.registerTool("list_project_files", {
    description: "List files in a SHADOW-FRONTIER directory.",
    inputSchema: { path: z.string().default("") }
  }, async ({ path }) => {
    if (path.split("/").includes("..")) throw new Error("Invalid path");
    const safePath = path.split("/").filter(Boolean).map(encodeURIComponent).join("/");
    const endpoint = safePath ? `contents/${safePath}` : "contents";
    const data = await github(`${endpoint}?ref=${encodeURIComponent(BRANCH)}`);
    if (!Array.isArray(data)) throw new Error("Path is not a directory");
    return { content: [{ type: "text", text: JSON.stringify(data.map(item => ({
      name: item.name, type: item.type, path: item.path
    })), null, 2) }] };
  });

  server.registerTool("read_project_file", {
    description: "Read a text file from SHADOW-FRONTIER.",
    inputSchema: { path: z.string().min(1) }
  }, async ({ path }) => {
    if (path.split("/").includes("..")) throw new Error("Invalid path");
    const safePath = path.split("/").filter(Boolean).map(encodeURIComponent).join("/");
    const data = await github(`contents/${safePath}?ref=${encodeURIComponent(BRANCH)}`);
    if (Array.isArray(data) || data.type !== "file") throw new Error("Path is not a file");
    if (data.size > 150000 || !data.content) throw new Error("File too large or content unavailable");
    const content = Buffer.from(data.content, "base64").toString("utf8");
    return { content: [{ type: "text", text: content }] };
  });

  return server;
}

const app = http.createServer(async (req, res) => {
  const pathname = new URL(req.url, "http://127.0.0.1").pathname;

  if (pathname === "/health" && req.method === "GET") {
    res.writeHead(200, { "content-type": "application/json" });
    res.end(JSON.stringify({ status: "ok", server: "shadow-frontier-tools" }));
    return;
  }

  if (pathname !== "/mcp") {
    res.writeHead(404);
    res.end("Not found");
    return;
  }

  if (req.method !== "POST") {
    res.writeHead(405, { Allow: "POST" });
    res.end("Method Not Allowed");
    return;
  }

  try {
    const server = createMcpServer();
    const transport = new StreamableHTTPServerTransport({ sessionIdGenerator: undefined });
    await server.connect(transport);
    await transport.handleRequest(req, res);
  } catch (error) {
    console.error("MCP ERROR:", error);
    if (!res.headersSent) {
      res.writeHead(500, { "content-type": "text/plain" });
      res.end("MCP internal error");
    }
  }
});

app.listen(3333, "127.0.0.1", () => {
  console.log("SHADOW-FRONTIER MCP server listening on port 3333");
  console.log("Health: http://127.0.0.1:3333/health");
});
