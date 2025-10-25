using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private string MouseX = nameof(MouseX);
    private string MouseY = nameof(MouseY);

    public Vector2 MovePosition { get; private set; }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void UpdateInput()
    {
        float mouseX = Input.GetAxis(MouseX);
        float mouseY = Input.GetAxis(MouseY);

        MovePosition = new Vector2(mouseX, mouseY);
    }
}
