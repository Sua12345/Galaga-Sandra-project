using TMPro;
using UnityEngine;

public class playermovement : MonoBehaviour
{
    public TextMeshProUGUI scoreBox;
    public float speed = 4;
    public int score = 0;

    // Update is called once per frame
    void Update()
    {
        //traveling up
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(transform.up * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(-transform.up * speed * Time.deltaTime);
        }

        transform.position = new Vector3(transform.position.x,
            Mathf.Clamp(transform.position.y, -4f, 4.2f),
            transform.position.z); 
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            if(collision.gameObject.GetComponent<Rat>() != null)
            {
                score += collision.gameObject.GetComponent<Rat>().points;
                //print(score);
                scoreBox.text = "Score" + score;
            }
        }
        Destroy(collision.gameObject);
    }
}
