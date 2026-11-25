using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MainCameraController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera _camera;

    [Header("Zoom")]
    [SerializeField] private float _zoomStep = 0.5f;
    [SerializeField] private float _minOrthoSize = 1f;
    [SerializeField] private float _maxOrthoSize = 5f;
    [SerializeField] private float _zoomLerpSpeed = 8f;

    [Header("Edge Pan")]
    [SerializeField] private float _moveSpeed = 8f;
    [SerializeField] private float _edgeThresholdPx = 25f;
    [SerializeField] private bool _scaleSpeedWithZoom = true;

    [Header("Bounds")]
    [SerializeField] private Vector2 _minBounds = new(-10f, -10f);
    [SerializeField] private Vector2 _maxBounds = new(10f, 10f);

    private OrthographicZoomer _zoomer;
    private MouseEdgePanInput _edgeInput;
    private CameraBounds2D _bounds;

    private void Awake()
    {
        if (_camera == null)
            _camera = GetComponent<Camera>();

        float initialSize = _camera != null ? _camera.orthographicSize : _maxOrthoSize;
        _zoomer = new OrthographicZoomer(initialSize, _minOrthoSize, _maxOrthoSize, _zoomStep, _zoomLerpSpeed);
        _edgeInput = new MouseEdgePanInput(_edgeThresholdPx);
        _bounds = new CameraBounds2D(_minBounds, _maxBounds);
    }

    private void Update()
    {
        if (_camera == null || !_camera.orthographic) return;

        float scrollDelta = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
        float orthoSize = _zoomer.Tick(scrollDelta, Time.deltaTime);
        _camera.orthographicSize = orthoSize;

        Vector2 dir = _edgeInput.ReadDirection(Application.isFocused, Screen.width, Screen.height);
        float zoomScale = _scaleSpeedWithZoom ? (orthoSize / Mathf.Max(0.01f, _maxOrthoSize)) : 1f;
        Vector3 nextPos = _camera.transform.position + (Vector3)(dir * (_moveSpeed * zoomScale * Time.deltaTime));

        _camera.transform.position = _bounds.Clamp(nextPos, orthoSize, _camera.aspect);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new((_minBounds.x + _maxBounds.x) * 0.5f, (_minBounds.y + _maxBounds.y) * 0.5f, 0f);
        Vector3 size = new(Mathf.Max(0f, _maxBounds.x - _minBounds.x), Mathf.Max(0f, _maxBounds.y - _minBounds.y), 0.1f);
        Gizmos.DrawWireCube(center, size);
    }
}

public sealed class OrthographicZoomer
{
    private readonly float _minSize;
    private readonly float _maxSize;
    private readonly float _step;
    private readonly float _lerpSpeed;

    private float _currentSize;
    private float _targetSize;

    public OrthographicZoomer(float initialSize, float minSize, float maxSize, float step, float lerpSpeed)
    {
        _minSize = Mathf.Min(minSize, maxSize);
        _maxSize = Mathf.Max(minSize, maxSize);
        _step = Mathf.Max(0.01f, step);
        _lerpSpeed = Mathf.Max(0.1f, lerpSpeed);

        _currentSize = Mathf.Clamp(initialSize, _minSize, _maxSize);
        _targetSize = _currentSize;
    }

    public float Tick(float scrollDelta, float deltaTime)
    {
        if (Mathf.Abs(scrollDelta) > 0.01f)
        {
            _targetSize = Mathf.Clamp(_targetSize - Math.Sign(scrollDelta) * _step, _minSize, _maxSize);
        }

        _currentSize = Mathf.Lerp(_currentSize, _targetSize, deltaTime * _lerpSpeed);
        return _currentSize;
    }
}

public sealed class MouseEdgePanInput
{
    private readonly float _thresholdPx;

    public MouseEdgePanInput(float thresholdPx)
    {
        _thresholdPx = Mathf.Max(1f, thresholdPx);
    }

    public Vector2 ReadDirection(bool hasFocus, int screenWidth, int screenHeight)
    {
        if (!hasFocus || Mouse.current == null || screenWidth <= 0 || screenHeight <= 0)
            return Vector2.zero;

        Vector2 pos = Mouse.current.position.ReadValue();
        if (pos.x < 0f || pos.x > screenWidth || pos.y < 0f || pos.y > screenHeight)
            return Vector2.zero;

        float x = pos.x <= _thresholdPx ? -1f : (pos.x >= screenWidth - _thresholdPx ? 1f : 0f);
        float y = pos.y <= _thresholdPx ? -1f : (pos.y >= screenHeight - _thresholdPx ? 1f : 0f);

        Vector2 dir = new(x, y);
        return dir.sqrMagnitude > 1f ? dir.normalized : dir;
    }
}

public readonly struct CameraBounds2D
{
    private readonly Vector2 _min;
    private readonly Vector2 _max;

    public CameraBounds2D(Vector2 min, Vector2 max)
    {
        _min = new Vector2(Mathf.Min(min.x, max.x), Mathf.Min(min.y, max.y));
        _max = new Vector2(Mathf.Max(min.x, max.x), Mathf.Max(min.y, max.y));
    }

    public Vector3 Clamp(Vector3 worldPosition, float orthoSize, float aspect)
    {
        float halfH = Mathf.Max(0.01f, orthoSize);
        float halfW = halfH * Mathf.Max(0.01f, aspect);

        float minX = _min.x + halfW;
        float maxX = _max.x - halfW;
        float minY = _min.y + halfH;
        float maxY = _max.y - halfH;

        float x = minX > maxX ? (_min.x + _max.x) * 0.5f : Mathf.Clamp(worldPosition.x, minX, maxX);
        float y = minY > maxY ? (_min.y + _max.y) * 0.5f : Mathf.Clamp(worldPosition.y, minY, maxY);

        return new Vector3(x, y, worldPosition.z);
    }
}