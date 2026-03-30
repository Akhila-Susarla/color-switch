using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{

    public float jumpForce = 10f;

    public Rigidbody2D rb;
    public SpriteRenderer sr;

    public string currentColor;

    public Color colorCyan;
    public Color colorYellow;
    public Color colorMagenta;
    public Color colorPink;

    public static int score = 0;

    public Text scoreText;

    public GameObject[] obstacle;
    public GameObject colorChanger;

    void Start()
    {
        SetRandomColor();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0))
        {
            rb.velocity = Vector2.up * jumpForce;
        }

        scoreText.text = score.ToString();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Score")
        {
            score++;
            Destroy(col.gameObject);
            int randomNumber = Random.Range(0, 2);

            if(randomNumber == 0)
            {
                Instantiate(obstacle[0], new Vector2(transform.position.x, transform.position.y + 10f), transform.rotation);
            }
            else
            {
                Instantiate(obstacle[1], new Vector2(transform.position.x, transform.position.y + 10f), transform.rotation);
            }
           
            return;
        }
    
        if (col.tag == "ColorChanger")
        {
            SetRandomColor();
            Destroy(col.gameObject);
            Instantiate(colorChanger, new Vector2(transform.position.x, transform.position.y + 10f), transform.rotation);
            return;
        }

        if (col.tag != currentColor)
        {
            Debug.Log("GAME OVER!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            score = 0;
        }
    }

    void SetRandomColor()
    {
        int index = Random.Range(0, 3);

        switch (index)
        {
            case 0:
                currentColor = "Cyan";
                sr.color = colorCyan;
                break;
            case 1:
                currentColor = "Yellow";
                sr.color = colorYellow;
                break;
            case 2:
                currentColor = "Magenta";
                sr.color = colorMagenta;
                break;
            case 3:
                currentColor = "Pink";
                sr.color = colorPink;
                break;
        }
    }
}