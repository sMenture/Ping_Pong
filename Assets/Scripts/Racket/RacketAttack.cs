using System;
using System.Net;
using UnityEngine;

public class RacketAttack : MonoBehaviour
{
    [SerializeField] private Transform _point;
    [SerializeField] private Zone _enemyZone;
    [SerializeField] private float _height = 0.5f;

    private float _lastAttackTime;

    public event Action Hit;

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < _lastAttackTime + 1)
            return;


        if (other.gameObject.TryGetComponent(out Ball ball))
        {
            _lastAttackTime = Time.time;

            Vector3 endPoint = _enemyZone.GetRandomPointInZone();

            ball.SetPosition(_point.position);
            ball.SetVelocity(Thrower.CalculateVelocityByHeight(_point.position, endPoint, _height));

            Hit?.Invoke();
        }
    }
}
