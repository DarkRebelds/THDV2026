
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraSwitch : MonoBehaviour
{
    public Camera camara;

    public Vector3 posicionPrimera = new Vector3(0, 0.6f, 0);
    public Vector3 posicionTercera = new Vector3(0, 1.5f, -4f);

    private bool terceraPersona = false;

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (terceraPersona == false)
            {
                terceraPersona = true;
                camara.transform.localPosition = posicionTercera;
            }
            else
            {
                terceraPersona = false;
                camara.transform.localPosition = posicionPrimera;
            }
        }
    }
}
