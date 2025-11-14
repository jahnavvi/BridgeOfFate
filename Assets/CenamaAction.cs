using Unity.Cinemachine;
using UnityEngine;

public class CenamaAction : MonoBehaviour
{
    [Header("Cinemachine Settings")]
    [SerializeField] CinemachineCamera cineCamera;
    [SerializeField] CinemachineSplineCart splineCart;
    [SerializeField, Tooltip("Time in seconds to reach the end of the spline.")]
    float travelTime = 5f;

    [Header("Auto Start")]
    [SerializeField] bool autoStart = true;

    float elapsedTime;
    bool isMoving;

    void Start()
    {
        if (autoStart)
            StartMovement();
    }

    void Update()
    {
        if (!isMoving || splineCart == null || travelTime <= 0) return;

        // Move progress based on elapsed time
        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / travelTime);
        splineCart.SplinePosition = t; // Position ranges from 0 (start) to 1 (end)

        // Stop when reached the end
        if (t >= 1f)
        {
            isMoving = false;

            StopMovement();
        }
    }

    /// <summary>
    /// Starts the movement along the spline.
    /// </summary>
    public void StartMovement()
    {
        elapsedTime = 0f;
        isMoving = true;
    }

    /// <summary>
    /// Instantly sets a new travel time and restarts movement.
    /// </summary>
    public void SetTravelTime(float newTime)
    {
        travelTime = Mathf.Max(0.1f, newTime);
        StartMovement();
    }

    /// <summary>
    /// Stops the spline movement at its current position.
    /// </summary>
    public void StopMovement()
    {
        isMoving = false;
        cineCamera.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
}
