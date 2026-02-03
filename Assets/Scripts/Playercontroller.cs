using UnityEngine;

public class Playercontroller : MonoBehaviour
{

    private Rigidbody thisRigidBody;
    public float jumpPower = 10;
    public float jumpInterval = 0.5f;
    public float jumpCooldown = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thisRigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // Update cooldown
        jumpCooldown -= Time.deltaTime;
        bool isGameActive = GameManager.Instance.IsGameActive();
        bool canJump = jumpCooldown <= 0 && isGameActive;

        //Jump!
        if(canJump){
            bool JumpInput = Input.GetKey(KeyCode.Space);
            if (JumpInput) {
                Jump();
            }
        }

        // Toggle gravity
        thisRigidBody.useGravity = isGameActive;
    }

    void OnCollisionEnter(Collision other)
    {
        OnCustomCollisionEnter(other.gameObject);
    }
    void OnTriggerEnter(Collider other)
    {
        OnCustomCollisionEnter(other.gameObject);
    }

    private void OnCustomCollisionEnter(GameObject other)
    {
        bool isSensor = other.CompareTag("Sensor");
        if (isSensor) {
            GameManager.Instance.score++;
            //pontuação aumento
            Debug.Log("Score: " + GameManager.Instance.score);
        } else {
            //game over
            GameManager.Instance.EndGame();
        }
    }

    private void Jump()
    {
        // Reset Cooldown
        jumpCooldown = jumpInterval;

        // Apply Force
        thisRigidBody.linearVelocity = Vector3.zero;
        thisRigidBody.AddForce(new Vector3(0,jumpPower,0), ForceMode.Impulse);
    }


}