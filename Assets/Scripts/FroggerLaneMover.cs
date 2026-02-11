using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FroggerLaneMover : MonoBehaviour
{
    public enum Axis { X, Z }

    [Header("Lane")]
    public Axis moveAxis = Axis.X;
    public float tilesOneWay = 20f;
    public float speedTilesPerSecond = 3.5f;
    public bool startNegative = true;

    [Header("Graphics Pivot (EMPTY child)")]
    public Transform visualModel; // Assign GraphicsPivot here

    [Header("Model Facing Offset (if it faces sideways/backwards)")]
    public float modelYawOffset = 0f; // try 0, 90, -90, 180

    [Header("Rotate back and forth while moving")]
    public float swingDegrees = 10f;
    public float swingSpeed = 4f;

    Rigidbody rb;
    Vector3 startPos;
    Vector3 dir;
    float traveled;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Start()
    {
        startPos = rb.position;

        Vector3 axis = (moveAxis == Axis.X) ? Vector3.right : Vector3.forward;
        dir = startNegative ? -axis : axis;

        traveled = 0f;

        // Safety: if user forgot to assign, try find a child named GraphicsPivot
        if (!visualModel)
        {
            Transform t = transform.Find("GraphicsPivot");
            if (t) visualModel = t;
        }

        UpdateVisualRotation();
    }

    void FixedUpdate()
    {
        float step = speedTilesPerSecond * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + dir * step);
        traveled += step;

        UpdateVisualRotation();

        if (traveled >= tilesOneWay)
        {
            rb.MovePosition(startPos + dir * tilesOneWay);

            startPos = rb.position;
            dir = -dir;
            traveled = 0f;

            UpdateVisualRotation(); // flip immediately
        }
    }

    void UpdateVisualRotation()
    {
        if (!visualModel) return;

        // Yaw from direction (never touches X/Z)
        float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

        // Wobble
        float swing = Mathf.Sin(Time.time * swingSpeed) * swingDegrees;

        visualModel.localRotation = Quaternion.Euler(0f, yaw + modelYawOffset + swing, 0f);
    }
}
