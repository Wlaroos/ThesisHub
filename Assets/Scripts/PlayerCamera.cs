using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PlayerCamera : MonoBehaviour
{
    [Header("Target & Tracking")]
    [SerializeField] private Transform playerEyePoint;
    [SerializeField] private float fovTransitionSpeed = 10f;

    [Header("First Person Settings")]
    [SerializeField] private float fpFov = 75f;
    [SerializeField] private float fpPitchMin = -80f;
    [SerializeField] private float fpPitchMax = 80f;

    private Camera cam;
    private float fpPitch = 0f;
    private float currentFov;
    private Transform dynamicPlayerEyePoint;

    private void Start()
    {
        cam = GetComponent<Camera>();
        currentFov = fpFov;
        cam.fieldOfView = currentFov;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetPlayerEyePoint(Transform newPlayerEye, bool resetLook = true)
    {
        dynamicPlayerEyePoint = newPlayerEye;

        if (resetLook)
        {
            fpPitch = 0f;
        }
    }

    private void Update()
    {
        Vector2 lookVal = PlayerInputs.LookValue;
        fpPitch = Mathf.Clamp(fpPitch - lookVal.y, fpPitchMin, fpPitchMax);
    }

    private void LateUpdate()
    {
        Transform activePlayerEye = dynamicPlayerEyePoint != null ? dynamicPlayerEyePoint : playerEyePoint;
        if (activePlayerEye == null) return;

        transform.position = activePlayerEye.position;

        Vector3 flatForward = activePlayerEye.forward;
        flatForward.y = 0f;

        if (flatForward.sqrMagnitude > 0.001f)
        {
            flatForward.Normalize();
            float yaw = Quaternion.LookRotation(flatForward, Vector3.up).eulerAngles.y;
            transform.rotation = Quaternion.Euler(fpPitch, yaw, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(fpPitch, activePlayerEye.eulerAngles.y, 0f);
        }

        currentFov = Mathf.Lerp(currentFov, fpFov, Time.deltaTime * fovTransitionSpeed);
        cam.fieldOfView = currentFov;
    }
}