using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Duration of a full day in seconds (e.g., 120 = 2 minutes per day)")]
    [SerializeField] private float dayDurationInSeconds = 120f;

    private float rotationSpeed;

    void Start()
    {
        // 360 degrees per full day
        rotationSpeed = 360f / dayDurationInSeconds;
    }

    void Update()
    {
        // Rotate around the X-axis to simulate sun movement
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }

    // Optional: Expose method to change duration at runtime
    public void SetDayDuration(float newDuration)
    {
        dayDurationInSeconds = newDuration;
        rotationSpeed = 360f / dayDurationInSeconds;
    }
}
