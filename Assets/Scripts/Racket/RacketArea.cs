using UnityEngine;

public class RacketArea : MonoBehaviour
{
    [SerializeField] private Vector3 _size;

    private Transform _transfrom;

    public Vector3 Size => _size;
    public Vector3 StartPosition => _transfrom.position;

    private void Awake()
    {
        _transfrom = transform;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(transform.position, _size);
    }
}
