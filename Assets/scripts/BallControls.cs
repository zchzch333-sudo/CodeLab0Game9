
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class BallControl : MonoBehaviour
{
    public Vector3 velocity;
    public Rigidbody myBody; 
    public GameManager gameManager;
    Vector3 startPosition;
    Vector3 startVelocity;

    InputAction leftClick;
    bool startGame = false;
    bool gameOver = false;

    public int score = 0;
    public TMP_Text scoreText;

    void Awake()
    {
        leftClick = InputSystem.actions.FindAction("LeftClick");
        gameOver = false;
        startPosition = transform.position;
        startVelocity = velocity;
    }

    void Update()
    {
        if (gameManager.isPlaying == true)
        {
            MoveBall();
            isGameOver();
        }
    }

    void MoveBall()
    {
        myBody.linearVelocity = velocity;
    }

    void BounceBall()
    {
        velocity.z = -velocity.z;
        myBody.linearVelocity = velocity;
    }

    void isGameOver()
    {
        if (gameOver == true)
        {
            gameManager.EndGame();
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name == "paddle")
            GetComponent<AudioSource>().Play();
        if (other.gameObject.CompareTag("bottom"))
        {
            gameOver = true;
            myBody.linearVelocity = Vector3.zero;
            return;
        }

        if (other.gameObject.name == "LeftWall" ||
            other.gameObject.name == "RightWall")
        {
            velocity.x = -Mathf.Sign(velocity.x) * Random.Range(3f, 5f);
            myBody.linearVelocity = velocity;
            GetComponent<AudioSource>().Play();
        }
        else
        {
            BounceBall();
        }

        if (other.gameObject.CompareTag("Brick"))
        {
            score++;
            scoreText.text = score.ToString();
            other.gameObject.SetActive(false);
            GetComponent<AudioSource>().Play();

        }
    }

    public void ResetBallPosition()
    {
        transform.position = startPosition;
        myBody.position = startPosition;

        velocity = startVelocity;
        myBody.linearVelocity = Vector3.zero;

        score = 0;
        scoreText.text = "0";
        gameOver = false;
    }
}

