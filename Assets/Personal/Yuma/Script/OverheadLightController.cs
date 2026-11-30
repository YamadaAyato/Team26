using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
///     上方から照らすFreeformライトと照射範囲を制御する。
/// </summary>
[ExecuteAlways]
public class OverheadLightController : MonoBehaviour
{
    private const int ELLIPSE_SEGMENT_COUNT = 32;

    private enum MovementAxis
    {
        Horizontal,
        Vertical
    }

    [Header("実際のライト")]
    [SerializeField, Tooltip("制御する上方ライト。")]
    private Light2D _overheadLight;

    [Header("移動設定")]
    [SerializeField, Tooltip("初期位置から左右それぞれに移動する最大距離。")]
    private float _moveDistance = 3f;

    [SerializeField, Tooltip("ライトが往復する速さ。")]
    private float _oscillationSpeed = 1f;

    [SerializeField, Tooltip("ライトが移動する方向。")]
    private MovementAxis _movementAxis = MovementAxis.Horizontal;

    [Header("照射範囲のサイズ")]
    [SerializeField, Min(0.1f), Tooltip("照射範囲の横幅。")]
    private float _lightWidth = 3f;

    [SerializeField, Min(0.1f), Tooltip("照射範囲の高さ。")]
    private float _lightHeight = 3f;

    private Vector3 _startPosition;
    private float _elapsedTime;

    public float LightWidth => _lightWidth;
    public float LightHeight => _lightHeight;
    public Light2D OverheadLight => _overheadLight;

    /// <summary>
    ///     指定した位置が上方ライトの照射範囲内か判定する。
    /// </summary>
    public bool IsPositionInsideLightArea(Vector2 targetPosition)
    {
        if (_overheadLight == null)
        {
            return false;
        }

        Vector3 localPosition = transform.InverseTransformPoint(targetPosition);

        float falloff = _overheadLight.shapeLightFalloffSize;
        float radiusX = _lightWidth * 0.5f + falloff;
        float radiusY = _lightHeight * 0.5f + falloff;

        float normalizedX = localPosition.x / radiusX;
        float normalizedY = localPosition.y / radiusY;

        return normalizedX * normalizedX + normalizedY * normalizedY <= 1f;
    }

    private void Awake()
    {
        _startPosition = transform.position;
    }

    private void Start()
    {
        if (_overheadLight == null)
        {
            Debug.LogError(
                $"[{nameof(OverheadLightController)}] ライトが設定されていません。",
                this
            );

            enabled = false;
            return;
        }

        ApplyLightSize();
    }

    private void OnValidate()
    {
        if (_overheadLight == null)
        {
            return;
        }

        ApplyLightSize();
    }

    private void Update()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        _elapsedTime += Time.deltaTime;

        float movement =
            Mathf.Sin(_elapsedTime * _oscillationSpeed) * _moveDistance;

        Vector3 offset = _movementAxis switch
        {
            MovementAxis.Horizontal => new Vector3(movement, 0f, 0f),
            MovementAxis.Vertical => new Vector3(0f, movement, 0f),
            _ => Vector3.zero
        };

        transform.position = _startPosition + offset;
    }

    /// <summary>
    ///     Inspectorの設定に合わせてライトの形状を更新する。
    /// </summary>
    private void ApplyLightSize()
    {
        if (_overheadLight == null)
        {
            return;
        }

        Vector3[] shapePath = new Vector3[ELLIPSE_SEGMENT_COUNT];

        float radiusX = _lightWidth * 0.5f;
        float radiusY = _lightHeight * 0.5f;

        for (int i = 0; i < ELLIPSE_SEGMENT_COUNT; i++)
        {
            float angle = 2f * Mathf.PI * i / ELLIPSE_SEGMENT_COUNT;

            shapePath[i] = new Vector3(
                Mathf.Cos(angle) * radiusX,
                Mathf.Sin(angle) * radiusY,
                0f
            );
        }

        _overheadLight.SetShapePath(shapePath);
    }
}