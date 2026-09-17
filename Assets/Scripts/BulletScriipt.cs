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

        if (transform.position.y > 10f) // ajusta el número según tu cámara
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Enemy"))
        {
           GameManager.instance.IncreaseScore(10);

           Destroy(collision.gameObject);
           Destroy(gameObject);
       
        }

    }
}