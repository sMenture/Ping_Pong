using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Predictor _predictor;
    [SerializeField] private Ball _ball;

    [SerializeField] private Transform _enemyRacket;
    [SerializeField] private RacketAttack _attack;

    private void Awake()
    {
        _predictor.Prepare();
        _attack.Hit += Hit;
    }

    private void Hit()
    {
        Vector3 endPoint = _predictor.Predict(out float time);

        _enemyRacket.position = endPoint;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            _ball.transform.position = _attack.transform.position;

        }
    }
}
