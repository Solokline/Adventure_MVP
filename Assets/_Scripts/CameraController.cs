using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
public class CameraController : MonoBehaviour
{
    public Transform playerCamera;
    public Transform followTarget;
    public Vector3 followOffset = new Vector3(0, 1.5f, -3f);
    private bool isFixedMode = false;
    private Transform fixedPoint;
    private float transitionSpeed = 4f;
    public bool IsInFixedMode => isFixedMode;

    public PostProcessVolume volume;
    private DepthOfField dof;

    void Start()
    {
        volume.profile.TryGetSettings(out dof);

        if (dof != null)
            dof.active = false;
    }
    void LateUpdate()
    {
        if (isFixedMode && fixedPoint != null)
        {
            playerCamera.position = Vector3.Lerp(playerCamera.position, fixedPoint.position, transitionSpeed *
            Time.deltaTime);
            playerCamera.rotation = Quaternion.Slerp(playerCamera.rotation, fixedPoint.rotation, transitionSpeed *
            Time.deltaTime);
        }
        else
        {
            Vector3 targetPos = followTarget.position + followOffset;
            playerCamera.position = Vector3.Lerp(playerCamera.position, targetPos, transitionSpeed *
            Time.deltaTime);
            playerCamera.LookAt(followTarget);
        }
    }
    public void SetFixedCamera(Transform point, float duration)
    {
        isFixedMode = true;
        fixedPoint = point;

        if (dof != null)
            dof.active = true;

        Invoke(nameof(DisableFixedMode), duration);
    }
    private void DisableFixedMode()
    {
        isFixedMode = false;
        fixedPoint = null;

        if (dof != null)
            dof.active = false;
    }
}