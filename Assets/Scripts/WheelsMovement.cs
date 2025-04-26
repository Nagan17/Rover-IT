using UnityEngine;

public class WheelsMovement : MonoBehaviour
{
    float horizontal;
    float vertical;

    [SerializeField] float rotationSpeed = 5f;

    [SerializeField] int minYRotation;
    [SerializeField] int maxYRotation;

    RoverController roverController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        roverController = GetComponentInParent<RoverController>();
    }

    // Update is called once per frame
    void Update()
    {
        ClampYRotation();

        horizontal = roverController.horizontalInput;
        vertical = roverController.verticalInput;

        if(horizontal != 0) 
        {
            //TODO: Rotate wheels to right
            transform.Rotate(new Vector3(0, horizontal * rotationSpeed * Time.deltaTime, 0), Space.World);
        }
        else
        {
            //TODO: Reset wheels rotation
            if (transform.rotation.y != 0) 
            {
                LerpToZero();
            }
        }

        //Forward
        if (vertical != 0) 
        {
            transform.Rotate(new Vector3(0, 0, vertical * (rotationSpeed * 2) * Time.deltaTime), Space.Self);
        }
    }

    void LerpToZero()
    {
        float y;
        if(transform.rotation.y != 0)
        {
            y = Mathf.Lerp(transform.rotation.y, 0, rotationSpeed);
            transform.Rotate(new Vector3(0, y, 0), Space.World);
        }
    }

    void ClampYRotation() 
    {
        // 1. Get current Euler angles
        Vector3 euler = transform.eulerAngles;

        // 2. Convert from [0..360] to signed [-180..+180]
        float rawY = euler.y;

        if (rawY > 180f) 
        {
            rawY -= 360f;
        }

        // 3. Clamp the signed angle
        float clampedY = Mathf.Clamp(rawY, minYRotation, maxYRotation);

        // 4. Write it back (convert back to 0..360 if you like, or leave signed—Unity handles both)
        euler.y = clampedY;
        transform.eulerAngles = euler;
    }
}
