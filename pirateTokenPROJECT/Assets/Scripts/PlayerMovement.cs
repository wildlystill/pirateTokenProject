using UnityEngine;


public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    // private float movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update() //MOVEMENT
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);
    }

       private void OnTriggerEnter(Collider other) //SPEED INCREASE WHEN "PIRATE TOKEN" TOUCHED
    {
        if (other.CompareTag("Sphere"))
        {
            moveSpeed += 2;

            other.gameObject.SetActive(false);

            Debug.Log("Speed increased by 2");
        }
    

// I DON'T THINK WERE JUMPING OR ADDING SPRINT BUTTON??
// if (Input.GetKeyDown(KeyCode.Space))

{
         //   Debug.Log("Jump?");

           // if (Input.GetKey(KeyCode.LeftShift))

             //   Debug.Log("Sprint?");
        }
    }
}
