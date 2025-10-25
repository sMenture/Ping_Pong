using System;
using UnityEngine;

public class RacketMove : MonoBehaviour
{
    [SerializeField] private Transform _racket;

    [Header("Settings")]
    [SerializeField] private float _sensitivity = 1f;

    private RacketArea _area;
    private Vector3 _offset;

    private void Awake()
    {
        _offset = Vector3.zero;
    }

    public void Initialized(RacketArea area)
    {
        _area = area;
    }

    public void Move(Vector2 inputDelta)
    {
        if (_area == null)
            return;

        var delta = new Vector3(inputDelta.x, 0f, inputDelta.y) * _sensitivity;

        _offset -= delta;

        var half = _area.Size * 0.5f;
        Clamp(ref _offset.x, -half.x, half.x);
        Clamp(ref _offset.z, -half.z, half.z);

        _racket.localPosition = _area.StartPosition + _offset;
    }

    private void Clamp(ref float v, float min, float max)
    {
        v = Math.Clamp(v, min, max);
    }
}
