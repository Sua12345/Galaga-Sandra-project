using UnityEngine;

public class SideShip : MonoBehaviour

{
    public GameObject Bullet;
    public GameObject Explosion;
    public float bulletTimer = 0, bulletWait = 2;

    public float speed = 4f;

    // Update is called once per frame
    void Update()
    {

        bulletTimer += Time.deltaTime;
        if (bulletTimer > bulletWait)
        {
            bulletTimer = 0;
            Instantiate(Bullet, transform.position - new Vector3(0, .5f, 0), Quaternion.identity);
        }

        if (transform.position.y < -6)
        {
            Destroy(gameObject);
        }
    }

        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerBullet") || collision.gameObject.CompareTag("GalagaPlayer"))
        {
            if (collision.gameObject.CompareTag("PlayerBullet"))
                Destroy(collision.gameObject);

            //Destroy(collision.gameObject);player
            GameObject temp = Instantiate(Explosion, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);//explosion
            Destroy(gameObject);//bulletship
        }
    }


}



