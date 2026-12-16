using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 5;
    private bool goingUp = true;

    //Rat/Fireball timers
    private float RatWait = 1, FireballWait = 2, PurpleWait = 3;
    private float RatTimer = 0, FireballTimer = 0, PurpleTimer = 0;

    public GameObject Rat;
    public GameObject Fireball;
    public GameObject Purple;


    // Update is called once per frame
    void Update()
    {
        //spawning
        RatTimer += Time.deltaTime;
        FireballTimer += Time.deltaTime;
        PurpleTimer += Time.deltaTime;


        if(RatTimer > RatWait)
        {
            Instantiate(Rat, transform.position, Quaternion.identity);
            RatTimer = 0;
            RatWait = Random.Range(1f, 2f);
        }

        if (FireballTimer > FireballWait)
        {
            Instantiate(Fireball, transform.position, Quaternion.identity);
            FireballTimer = 0;
            FireballWait = Random.Range(2f, 3f);
        }
        if (PurpleTimer > PurpleWait)
        {
            Instantiate(Purple, transform.position, Quaternion.identity);
            PurpleTimer = 0;
            PurpleWait = Random.Range(4f, 6f);
        }

        //traveling up
        transform.Translate(transform.up * speed * Time.deltaTime);
        if (transform.position.y > 4 && goingUp == true)
        {
            goingUp = false;
            speed *= -1;
        }
        if (transform.position.y < -4 && goingUp == false)
        {
            goingUp = true;
            speed *= -1;
        }
    }
}
