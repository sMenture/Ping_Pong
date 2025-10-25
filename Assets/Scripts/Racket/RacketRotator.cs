using UnityEngine;

public class RacketRotator : MonoBehaviour
{
    [SerializeField] private Transform _transform;
    [SerializeField] private float _sensitivity = 1f;

    private RacketArea _area;
    private Quaternion _localStartRotation;

    private void Awake()
    {
        _localStartRotation = _transform.rotation;
    }

    public void Initialized(RacketArea area)
    {
        _area = area;
    }

    public void UpdateRotation()
    {
        if(_area == null)
            return;

        Vector3 currentOffset = _transform.position - _area.StartPosition;

        _transform.rotation = _localStartRotation * Quaternion.Euler(-currentOffset.z * _sensitivity, -currentOffset.x * _sensitivity, 0);
    }
}
