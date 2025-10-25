public class Player : Racket
{
    private PlayerInput _input;

    private void Start()
    {
        _input = gameObject.AddComponent<PlayerInput>();
    }

    private void Update()
    {
        if (_input == null)
            return;

        _input.UpdateInput();

        Mover.Move(_input.MovePosition);
        Rotator.UpdateRotation();
    }
}
