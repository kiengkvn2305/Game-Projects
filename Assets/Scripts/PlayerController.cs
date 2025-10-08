using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement; 

public class PlayerController : MonoBehaviour
{
    // Rigidbody of the player.
    private Rigidbody rb;

    // Variable to keep track of collected "PickUp" objects.
    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Speed at which the player moves.
    public float speed = 0;

    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;

    // UI object to display winning text.
    public GameObject winTextObject;
    public GameObject playAgainButton;

    // Start is called before the first frame update.
    void Start()
    {
        // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

        // Initialize count to zero.
        count = 0;

        // Update the count display.
        SetCountText();

        // Initially set the win text and play again button to be inactive.
        winTextObject.SetActive(false);
        playAgainButton.SetActive(false); 
    }

    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

  
        if (count >= 9)
        {
            winTextObject.SetActive(true);
            TextMeshProUGUI textComponent = winTextObject.GetComponent<TextMeshProUGUI>();
            if (textComponent != null)
            {
                textComponent.text = "You Win!";
            }

            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
            playAgainButton.SetActive(true); 
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
      
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (winTextObject != null)
            {
                winTextObject.SetActive(true);
                TextMeshProUGUI textComponent = winTextObject.GetComponent<TextMeshProUGUI>();
                if (textComponent != null)
                {
                    textComponent.text = "You Lose!";
                }
            }

            Destroy(gameObject);
            playAgainButton.SetActive(true); 
        }
    }

    public void PlayAgain()
    {
        Debug.Log("PlayAgain button clicked!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
