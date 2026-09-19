using UnityEngine;
using System.Collections.Generic;
using System;


public class Enemy2Script : MonoBehaviour
{
    GameObject player;
    public float speed = 3f;
    public float amplitude = 2f;
    public float frecuency =2f;
    public int scoreValues = 15;
    float xInicial;
    [SerializeField] GameObject LifePowerUp;
    [SerializeField][Range(0, 1)] float probaDrop = 0.2f; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xInicial= transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(0, speed * Time.deltaTime, 0);

        float xOffset = Mathf.Sin(Time.time * frecuency) * amplitude;
        transform.position = new Vector3(xInicial + xOffset, transform.position.y, 0);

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

            CancelInvoke("Disparar");
            Destroy(gameObject);

        }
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
