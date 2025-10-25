using UnityEngine;
using UnityEngine.SceneManagement;

public class Predictor : MonoBehaviour
{
    [SerializeField] private Rigidbody _ball;
    [SerializeField] private GameObject _table;

    [Header("Simulation settings")]
    [SerializeField] private Transform _endPoint;
    [SerializeField] private float _step = 0.02f;
    [SerializeField] private int _count = 50;
    
    private Rigidbody _simulatigBody;
    private PhysicsScene simulationScene;

    public void Prepare()
    {
        Scene scene = SceneManager.CreateScene("Physics simulation", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        simulationScene = scene.GetPhysicsScene();

        _simulatigBody = Instantiate(_ball);
        var table = Instantiate(_table);

        Destroy(_simulatigBody.GetComponent<MeshRenderer>());
        Destroy(table.GetComponent<MeshRenderer>());

        SceneManager.MoveGameObjectToScene(table, scene);
        SceneManager.MoveGameObjectToScene(_simulatigBody.gameObject, scene);
    }

    public Vector3 Predict(out float time)
    {
        Vector3 finalPosition = Vector3.zero;
        time = 0;

        _simulatigBody.transform.position = _ball.transform.position;
        _simulatigBody.linearVelocity = _ball.linearVelocity;

        for (int i = 0; i < _count; i++)
        {
            simulationScene.Simulate(_step);
            time += _step;

            if (_simulatigBody.position.z < _endPoint.position.z)
            {
                finalPosition = _simulatigBody.position;
                break;
            }
        }

        return finalPosition;
    }
}
