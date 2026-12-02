
using UnityEngine;

public class FrogVisualAnimator : MonoBehaviour
{
    [Header("Idle")]
    public float idleBreath = 0.012f;
    public float idleSpeed = 2.2f;

    [Header("Jump Animation")]
    public float chargeCompression = 0.28f;
    public float jumpStretch = 0.20f;
    public float smoothing = 10f;

    [Header("Runtime State")]
    [Range(0f, 1f)]
    public float chargeAmount;

    public bool airborne;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    private float currentCompression;
    private float currentStretch;

    private void Awake()
    {
        initialScale = transform.localScale;
        initialPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        float t = 1f - Mathf.Exp(
            -smoothing * Time.deltaTime
        );

        float targetCompression =
            airborne ? 0f : chargeAmount;

        float targetStretch =
            airborne ? 1f : 0f;

        currentCompression = Mathf.Lerp(
            currentCompression,
            targetCompression,
            t
        );

        currentStretch = Mathf.Lerp(
            currentStretch,
            targetStretch,
            t
        );

        float breathe = 0f;

        if (!airborne && chargeAmount < 0.01f)
        {
            breathe = Mathf.Sin(
                Time.time * idleSpeed
            ) * idleBreath;
        }

        float vertical =
            1f
            - currentCompression * chargeCompression
            + currentStretch * jumpStretch
            + breathe;

        float horizontal =
            1f
            + currentCompression * chargeCompression * 0.35f
            - currentStretch * jumpStretch * 0.25f;

        transform.localScale = Vector3.Scale(
            initialScale,
            new Vector3(horizontal, vertical, horizontal)
        );

        transform.localPosition =
            initialPosition +
            Vector3.up * ((vertical - 1f) * 0.45f);
    }

    public void SetCharge(float normalizedCharge)
    {
        chargeAmount = Mathf.Clamp01(normalizedCharge);
    }

    public void SetAirborne(bool value)
    {
        airborne = value;

        if (value)
            chargeAmount = 0f;
    }
}
