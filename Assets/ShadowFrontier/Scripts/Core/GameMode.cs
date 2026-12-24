public enum GameMode
{
    Offline,
    Online
}

public static class GameSession
{
    // Phase 1 stores the selected mode only.
    // Online networking will be implemented in a later phase.
    public static GameMode SelectedMode { get; private set; } = GameMode.Offline;

    public static void SelectOffline() => SelectedMode = GameMode.Offline;
    public static void SelectOnline() => SelectedMode = GameMode.Online;
}
