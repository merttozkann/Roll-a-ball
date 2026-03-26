using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{


    public TextMeshProUGUI timerText;
    public float timeRemaining = 60f;
    private bool gameActive = true;

    public EnemyMovement enemyMovement;
    public float speedIncreasePerPickup = 0.2f;

    // Rigidbody of the player.
    private Rigidbody rb; 
    private int count;
    public GameObject winTextObject;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Speed at which the player moves.
    public float speed = 0; 
    public TextMeshProUGUI countText;

    // Start is called before the first frame update.
    void Start()
    {
    // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();
        count = 0; 
        SetCountText();
        winTextObject.SetActive(false);

        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString();
        }
    }
    
    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
    // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();
    // Store the X and Y components of the movement.
        movementX = movementVector.x; 
        movementY = movementVector.y; 
        
    }

    void SetCountText() 
    {
        countText.text =  "Count: " + count.ToString();
        if (count >= 12)
        {
            gameActive = false;
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }


    void Update()
    {

        if (!gameActive) return;

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;

            if (timerText != null)
                timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString();
        }
        else
        {
            timeRemaining = 0f;

            if (timerText != null)
                timerText.text = "Time: 0";

            GameOver();
        }
    }

    // FixedUpdate is called once per fixed frame-rate frame.
    private void FixedUpdate() 
    {
      // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);

      // Apply force to the Rigidbody to move the player.
        rb.AddForce(movement * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Destroy the current object
            Destroy(gameObject); 
            // Update the winText to display "You Lose!"
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
    }
    }

    void OnTriggerEnter(Collider other) 
    {
      if (other.gameObject.CompareTag("PickUp")) 
       {
           other.gameObject.SetActive(false);
           count = count + 1;

           if (enemyMovement != null)
            {
                enemyMovement.IncreaseSpeed(speedIncreasePerPickup);
            }

           SetCountText();
       }
    }

    void GameOver()
    {
        gameActive = false;

        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        Destroy(gameObject);
    }

}