using UnityEngine;

public class EnemyBulletScrip : MonoBehaviour
{
    public float BulletSpeed = 5f;
    void Start()
    {

    }
    void Update()
    {
        transform.position -= new Vector3(0, BulletSpeed, 0) * Time.deltaTime;

        if (transform.position.y < -10f) 
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            PlayerScript player = collision.GetComponent<PlayerScript>();
            if (player != null)
            {
                player.TakeDamage();
            }

            Destroy(gameObject);

        }
    }
}
