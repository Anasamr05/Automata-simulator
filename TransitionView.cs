// TransitionView.cs
using UnityEngine;
using TMPro;

public class TransitionView : MonoBehaviour
{
    [SerializeField] private LineRenderer   _line;
    [SerializeField] private SpriteRenderer _arrowHead;
    [SerializeField] private TextMeshPro    _label;

    [SerializeField] private Color _activeColor  = Color.blue;
    [SerializeField] private Color _defaultColor = Color.gray;

    // Adjust this to match the visual radius of your circle prefabs
    private const float StateRadius    = 0.5f;
    private const float CurveOffset    = 0.8f;
    private const float SelfLoopRadius = 0.5f;
    private const int   Resolution     = 24;

    private void Awake()
{
   
    _line.positionCount = 0;
    _line.material = new Material(Shader.Find("Sprites/Default"));
    _line.startColor = _defaultColor;
    _line.endColor   = _defaultColor;
}

    public void Setup(Vector3 from, Vector3 to, string labelText, EdgeType type)
    {
        _label.text         = labelText;
        _line.useWorldSpace = true;
        _line.startWidth = 0.05f;
        _line.endWidth   = 0.05f;
        LightOff();

        switch (type)
        {
            case EdgeType.Forward:   DrawStraight(from, to);         break;
            case EdgeType.Back:      DrawCurved(from, to, -1f);      break;
            case EdgeType.SameLevel: DrawCurved(from, to,  1f);      break;
            case EdgeType.SelfLoop:  DrawSelfLoop(from);             break;
        }
        Debug.Log($"Drawing {type} from {from} to {to}, position count: {_line.positionCount}");
for (int i = 0; i < _line.positionCount; i++)
    Debug.Log($"  Point {i}: {_line.GetPosition(i)}");
    }

    // ── Drawing ───────────────────────────────────────────────────────────────

    private void DrawStraight(Vector3 from, Vector3 to)
    {
        Vector3 dir   = (to - from).normalized;
        Vector3 start = from + dir * StateRadius;
        Vector3 end   = to   - dir * StateRadius;

        _line.positionCount = 2;
        _line.SetPosition(0, start);
        _line.SetPosition(1, end);

        PlaceArrowHead(end, dir);
        PlaceLabel((start + end) * 0.5f + Perpendicular(dir) * 0.2f);
    }

    private void DrawCurved(Vector3 from, Vector3 to, float side)
    {
        // side =  1 → curves above the line (same level edges)
        // side = -1 → curves below the line (back edges)
        Vector3 dir   = (to - from).normalized;
        Vector3 perp  = Perpendicular(dir) * side;
        Vector3 start = from + dir  * StateRadius;
        Vector3 end   = to   - dir  * StateRadius;
        Vector3 ctrl  = (start + end) * 0.5f + perp * CurveOffset;

        _line.positionCount = Resolution;
        for (int i = 0; i < Resolution; i++)
        {
            float t = i / (float)(Resolution - 1);
            _line.SetPosition(i, Bezier(start, ctrl, end, t));
        }

        Vector3 nearEnd = Bezier(start, ctrl, end, 0.95f);
        PlaceArrowHead(end, (end - nearEnd).normalized);
        PlaceLabel(ctrl + perp * 0.2f);
    }

    private void DrawSelfLoop(Vector3 center)
    {
        Vector3 loopCenter = center + Vector3.up * (StateRadius + SelfLoopRadius);

        _line.positionCount = Resolution + 1;
        for (int i = 0; i <= Resolution; i++)
        {
            float   angle = (i / (float)Resolution) * 2f * Mathf.PI;
            Vector3 point = loopCenter + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * SelfLoopRadius;
            _line.SetPosition(i, point);
        }

        PlaceArrowHead(center + Vector3.up * StateRadius, Vector3.down);
        PlaceLabel(loopCenter + Vector3.up * (SelfLoopRadius + 0.2f));
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void PlaceArrowHead(Vector3 position, Vector3 direction)
    {
        _arrowHead.transform.position = position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        _arrowHead.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void PlaceLabel(Vector3 position)
{
    RectTransform rt = _label.GetComponent<RectTransform>();
    rt.anchorMin     = new Vector2(0.5f, 0.5f);
    rt.anchorMax     = new Vector2(0.5f, 0.5f);
    rt.pivot         = new Vector2(0.5f, 0.5f);
    rt.sizeDelta     = new Vector2(1f, 0.5f);

    _label.transform.position = position;
    _label.fontSize            = 3f;
    _label.alignment           = TMPro.TextAlignmentOptions.Center;
    _label.GetComponent<MeshRenderer>().sortingOrder = 5;
}

    private static Vector3 Perpendicular(Vector3 dir) =>
        new Vector3(-dir.y, dir.x, 0f);

    private static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        float u = 1f - t;
        return u * u * a + 2f * u * t * b + t * t * c;
    }

    // ── Light Signals ─────────────────────────────────────────────────────────

    public void LightOn()
    {
        _line.startColor = _activeColor;
        _line.endColor   = _activeColor;
        if (_arrowHead != null) _arrowHead.color = _activeColor;
    }

    public void LightOff()
    {
        _line.startColor = _defaultColor;
        _line.endColor   = _defaultColor;
        if (_arrowHead != null) _arrowHead.color = _defaultColor;
    }
}