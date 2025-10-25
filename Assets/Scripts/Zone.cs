using UnityEngine;

public class Zone : MonoBehaviour
{
    [SerializeField] private Transform _point;

    private Transform _transfrom;

    private void Awake()
    {
        _transfrom = transform;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        if(_point != null)
            Gizmos.DrawWireCube(transform.position, Vector3.ProjectOnPlane(_point.localPosition * 2, Vector3.up));
    }

    public Vector3 GetRandomPointInZone()
    {
        Vector3 point = _transfrom.position;

        float localXPosition = _point.localPosition.x;
        float localZPosition = _point.localPosition.z;

        point += Vector3.right * Random.Range(-localXPosition, localXPosition);
        point += Vector3.forward * Random.Range(-localZPosition, localZPosition);

        return point;
    }
}
