using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class EnemyScript : MonoBehaviour
{
    GameObject player;
    public static System.Action OnDeadEnemy;
    [SerializeField] float speed = 5f;

    [SerializeField] GameObject LifePowerUp;
    [SerializeField][Range(0, 1)] float probaDrop = 0.2f;


    void Update()
    {
        transform.localPosition -= new Vector3(0, speed, 0) * Time.deltaTime;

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
        //Destroy(collision.gameObject);
        //un return?
    }
    
    void OnDestroy()
    {
        if (!Application.isPlaying) return;

        if (LifePowerUp != null && UnityEngine.Random.value <= probaDrop)
        {
            Instantiate(LifePowerUp, transform.position, Quaternion.identity);
        }
    }
    
}
