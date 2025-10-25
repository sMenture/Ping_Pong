using UnityEngine;

[RequireComponent (typeof(RacketMove))]
[RequireComponent (typeof(RacketRotator))]
public abstract class Racket : MonoBehaviour
{
    [SerializeField] protected RacketArea Area;

    protected RacketMove Mover;
    protected RacketRotator Rotator;

    private void Awake()
    {
        Mover = GetComponent<RacketMove>();
        Rotator = GetComponent<RacketRotator>();

        Mover.Initialized(Area);
        Rotator.Initialized(Area);
    }
}
 