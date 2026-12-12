using UnityEngine;

public class LockLocalRotation : MonoBehaviour
{
    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    void LateUpdate()
    {
        rectTransform.localEulerAngles = new Vector3(0f, 0f, -transform.parent.localEulerAngles.z);
    }
}
