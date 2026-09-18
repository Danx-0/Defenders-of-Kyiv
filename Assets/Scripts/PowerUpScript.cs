using UnityEngine;

public class PowerUpScript : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        transform.position -= new Vector3(0, speed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerScript player = collision.GetComponent<PlayerScript>();
            if (player != null)
            {
                player.AddLife();

            }

            Destroy(gameObject);
        }
    }
}
