using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScriipt : MonoBehaviour
{

    public float BulletSpeed = 5f;
    void Start()
    {

    }
    void Update()
    {
        transform.position += new Vector3(0, BulletSpeed, 0) * Time.deltaTime;

        if (transform.position.y > 10f) 
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Enemy"))
        {
            int points = 10;

            Enemy2Script enemy2= collision.GetComponent<Enemy2Script>();
            if (enemy2 != null)
            {
                points = enemy2.scoreValues;
            }
           GameManager.instance.IncreaseScore(points);

           Destroy(collision.gameObject);
           Destroy(gameObject);
       
        }

    }
}