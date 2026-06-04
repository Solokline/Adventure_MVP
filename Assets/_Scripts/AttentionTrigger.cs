using UnityEngine;
public class AttentionTrigger : MonoBehaviour
{
    public Transform cameraLookPoint;
    public float duration = 2.5f;
    public string hintText = "";
    public AudioClip attentionSound;
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        CameraController cam = FindObjectOfType<CameraController>();
        if (cam != null && cameraLookPoint != null)
            cam.SetFixedCamera(cameraLookPoint, duration);
        if (!string.IsNullOrEmpty(hintText))
            HintManager.Instance?.ShowHint(hintText, duration);
        if (attentionSound != null)
            AudioSource.PlayClipAtPoint(attentionSound, transform.position);
        Destroy(gameObject);
    }
}