using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    private Transform _transfrom;
    private Rigidbody _rigidbody;

    public Vector3 GetPosition => _transfrom.position;

    private void Awake()
    {
        _transfrom = transform;
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetPosition(Vector3 position)
    {
        _transfrom.position = position;
    }

    public void SetVelocity(Vector3 velocity)
    {
        if (IsValidVector(velocity) == false)
            return;

            _rigidbody.linearVelocity = velocity;
    }

    private bool IsValidVector(Vector3 vector)
    {
        return !float.IsNaN(vector.x) && !float.IsNaN(vector.y) && !float.IsNaN(vector.z) &&
               !float.IsInfinity(vector.x) && !float.IsInfinity(vector.y) && !float.IsInfinity(vector.z);
    }
}
