
using UnityEngine;

public class PassengerLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 3f;
    public float smoothTime = 0.08f;

    [Header("Look Limits")]
    public float maxLookLeft = 100f;
    public float maxLookRight = 100f;
    public float maxLookUp = 45f;
    public float maxLookDown = 65f;

    [Header("Input")]
    public bool inputLocked = false;

    private float targetPitch;
    private float targetYaw;

    private float currentPitch;
    private float currentYaw;

    private float pitchVelocity;
    private float yawVelocity;

    private Quaternion startingRotation;

    private void Awake()
    {
        startingRotation = transform.localRotation;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (inputLocked)
            return;

        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;

        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        targetYaw += mouseX;
        targetPitch -= mouseY;

        targetYaw = Mathf.Clamp(targetYaw, -maxLookLeft, maxLookRight);

        targetPitch = Mathf.Clamp(targetPitch, -maxLookUp, maxLookDown);

        currentYaw = Mathf.SmoothDamp(currentYaw, targetYaw,ref yawVelocity, smoothTime);

        currentPitch = Mathf.SmoothDamp(currentPitch, targetPitch,ref pitchVelocity, smoothTime);

        transform.localRotation = startingRotation * Quaternion.AngleAxis(currentYaw, Vector3.up)* Quaternion.AngleAxis(currentPitch, Vector3.right);
    }

    public void LockInput(bool locked)
    {
        inputLocked = locked;
    }
}
