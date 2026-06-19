using UnityEngine;
using TMPro;

public class StateView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _circle;
    [SerializeField] private TextMeshPro    _label;
    [SerializeField] private Color          _activeColor;
    [SerializeField] private Color          _defaultColor;

   public void Initialize(string id)
{
    _label.text     = id;
    _label.fontSize = 3f;

    // force the RectTransform to sit exactly on the circle center
    RectTransform rt = _label.GetComponent<RectTransform>();
    rt.localPosition = Vector3.zero;
    rt.sizeDelta     = new Vector2(1f, 1f);
    rt.anchorMin     = new Vector2(0.5f, 0.5f);
    rt.anchorMax     = new Vector2(0.5f, 0.5f);
    rt.pivot         = new Vector2(0.5f, 0.5f);

    _label.alignment = TMPro.TextAlignmentOptions.Center;
    _label.GetComponent<MeshRenderer>().sortingOrder = 5;
    _circle.sortingOrder = 2;
    LightOff();
}

    public void LightOn()  => _circle.color = _activeColor;
    public void LightOff() => _circle.color = _defaultColor;
}