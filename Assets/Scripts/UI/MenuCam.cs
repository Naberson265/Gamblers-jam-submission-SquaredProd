using UnityEngine;

public class MenuCam : MonoBehaviour
{
    public float maxDist = 80;
    public Vector2 speed = new Vector2(1f, 1f);
    private Vector2 targetDirection = new Vector2(1f, 1f);
    private Vector2 currentDirection = new Vector2(1f, 1f);
    private Vector3 origin;
    public float flipSmoothness = 2f;

    void Start()
    {
        origin = transform.position;
    }
    // lotsa reused stuff for camera
    void Update()
    {
        CheckBoundaries();
        MoveCamera();
    }
    private void CheckBoundaries()
    {
        Vector3 offset = transform.position - origin;
        if (Mathf.Abs(offset.x) >= maxDist)
        {
            targetDirection.x = offset.x > 0 ? -1f : 1f;
        }
        if (Mathf.Abs(offset.y) >= maxDist)
        {
            targetDirection.y = offset.y > 0 ? -1f : 1f;
        }
    }

    private void MoveCamera()
    {
        currentDirection.x = Mathf.MoveTowards(currentDirection.x, targetDirection.x, Time.deltaTime * flipSmoothness);
        currentDirection.y = Mathf.MoveTowards(currentDirection.y, targetDirection.y, Time.deltaTime * flipSmoothness);
        Vector3 movement = new Vector3(
            speed.x * currentDirection.x,
            speed.y * currentDirection.y,
            0f
        ) * Time.deltaTime;
        transform.position += movement;
    }
}
