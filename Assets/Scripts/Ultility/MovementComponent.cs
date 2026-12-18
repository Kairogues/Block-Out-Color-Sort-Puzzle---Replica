using UnityEngine;

public class MovementComponent : MonoBehaviour
{
    [SerializeField] private Rigidbody body;
    
    private Vector3 currentDirection;
    private float currentSpeed = 0.0f;



    public void SetDirection(Vector2 newDirection)
    {
        currentDirection = new Vector3(newDirection.x , 0, newDirection.y);
    }
    
    
    public void SetSpeed(float newSpeed)
    {
        currentSpeed = newSpeed;
    }


    private void FixedUpdate()
    {
        body.linearVelocity = currentDirection * currentSpeed;
    }
}