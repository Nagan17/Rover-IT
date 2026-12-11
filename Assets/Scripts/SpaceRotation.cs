using UnityEngine;

public class SpaceRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Material currentSkybox;
    public float rotationSpeed = 0.1f;

    void Start()
    {
        currentSkybox = RenderSettings.skybox;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(currentSkybox != null)
        {
            // Rotate the skybox around the Y-axis
            currentSkybox.SetFloat("_Rotation", Time.time * rotationSpeed);
        }
        else
        {
            Debug.LogWarning("Current skybox is not set.");
        }
    }
}
