using UnityEngine;

public class VehicleMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private Transform turnPoint;
    [SerializeField] private Transform endPoint;

    private bool reachedTurn;

[SerializeField] private float startDelay;
[SerializeField] private float turnPause;
private float moveAt;

public void ApplyScenario(float delay, float travelSpeed, float pause)
{
    startDelay = delay;
    speed = travelSpeed;
    turnPause = pause;
}

private void Start()
{
    moveAt = Time.time + startDelay;
}

    private void Update()
    {
        if (Time.time < moveAt)
    return;
        if (turnPoint == null || endPoint == null)
            return;

        Vector3 target = reachedTurn ? endPoint.position : turnPoint.position;
        Vector3 direction = target - transform.position;

        if (direction.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
        }

        transform.position = Vector3.MoveTowards(
            transform.position, target, speed * Time.deltaTime);

        if (transform.position != target)
           return;

        if (!reachedTurn)
        {
            reachedTurn = true;
            moveAt = Time.time + turnPause;
            return;
       }

        Debug.Log($"{gameObject.name} arrived at {Time.timeSinceLevelLoad:F1} seconds.");
        enabled = false;
    }
}