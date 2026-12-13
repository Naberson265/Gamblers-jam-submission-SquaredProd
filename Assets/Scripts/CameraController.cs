using UnityEngine;

enum CameraMode
{
    None,
    Normal,
    Player,
}

public class CameraController : MonoBehaviour
{
    [SerializeField] float cameraSpeed = 0.1f;
    private CameraMode cameraMode = CameraMode.Player;
    private Camera cam;
    private Vector2 destination;
    public bool bossMode;

    void Start()
    {
        destination = PlayerController.playerController.transform.position + Vector3.up * 0.6f;
        transform.position = new Vector3(destination.x, destination.y, transform.position.z);
        cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0, 1, 0);
        }
    }

    void Update()
    {
        switch (cameraMode) {

            case CameraMode.Player:
                //Once we track face direction, move the camera in the direction the player is facing.
                destination = PlayerController.playerController.gameObject.transform.position + Vector3.up * 0.6f;
                break;
            default:
                break;
        }
        if (bossMode)
            destination = new Vector3(-131,170,-2);
    }
    private void FixedUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, new Vector3(destination.x, destination.y, transform.position.z), cameraSpeed);
    }
}
