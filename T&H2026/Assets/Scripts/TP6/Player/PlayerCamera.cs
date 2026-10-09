
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    public Camera camara;
    public float sensibilidad = 0.1f;

    private float rotacionVertical;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        transform.Rotate(Vector3.up * mouse.x * sensibilidad);

        rotacionVertical -= mouse.y * sensibilidad;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -90f, 90f);

        camara.transform.localRotation =
            Quaternion.Euler(rotacionVertical, 0f, 0f);

        if (Keyboard.current.tKey.isPressed)
            camara.fieldOfView -= 20f * Time.deltaTime;

        if (Keyboard.current.yKey.isPressed)
            camara.fieldOfView += 20f * Time.deltaTime;

        camara.fieldOfView = Mathf.Clamp(camara.fieldOfView, 50f, 120f);
    }
}
