using UnityEngine;
using UnityEngine.UI;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float riseSpeed = 1.2f;

    private float elapsed;
    private Text popupText;
    private Camera targetCamera;

    public void Setup(float damage)
    {
        GameObject textObject = new GameObject(
            "Damage Text",
            typeof(RectTransform),
            typeof(Text));

        textObject.transform.SetParent(transform, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(180, 60);

        popupText = textObject.GetComponent<Text>();
        popupText.text = "-" + Mathf.RoundToInt(damage);
        popupText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        popupText.fontSize = 38;
        popupText.fontStyle = FontStyle.Bold;
        popupText.alignment = TextAnchor.MiddleCenter;
        popupText.color = Color.yellow;
        popupText.raycastTarget = false;

        targetCamera = Camera.main;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        if (targetCamera != null)
        {
            transform.rotation = Quaternion.LookRotation(
                transform.position - targetCamera.transform.position);
        }

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}
