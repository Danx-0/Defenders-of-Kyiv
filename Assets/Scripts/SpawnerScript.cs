using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;


public class SpawnerScript : MonoBehaviour
{

    //[SerializeField] float spawn = 5f;
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] float tiempoInicial = 5f;
    [SerializeField] float tiempoMinimo = 1.5f;
    [SerializeField] float reduccionPorSpawn = 0.1f;
    [SerializeField] int maxEnemigosPorOleada = 10;
    [SerializeField] float tiempoParaSubirDificultad = 20f;
    int enemigosActualesPorOleada = 1;
    float tiempoActual;

    float xMin;
    float xMax;
    float ySpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Camera camera = Camera.main;
        xMin = Camera.main.ViewportToWorldPoint(new Vector3(.1f,0,0)).x;
        xMax = Camera.main.ViewportToWorldPoint(new Vector3(.9f,0,0)).x;
        ySpawn= Camera.main.ViewportToWorldPoint(new Vector2(0, 1.25f)).y;

        tiempoActual = tiempoInicial;
        StartCoroutine(SpawnLoop());
        StartCoroutine(SubirDificultad());
        //InvokeRepeating("SpawEnemy", 4f, spawn);
    }
    void Update()
    {
     
    }

    void SpawEnemy()
    {
        float xRandom = Random.Range(xMin + 1, xMax + 2);
        // Vector2 posicionSpawn = new Vector2(xRandom, ySpawn);   
        int enemyIndex=Random.Range(0, enemyPrefabs.Length);

        Instantiate(enemyPrefabs[enemyIndex], new Vector3(xRandom, ySpawn, 0), Quaternion.identity);
    }
    void OnDisable()
    {
        StopAllCoroutines();
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(4f);

        while (true)
        {
            int cuantosSalen = Random.Range(1, enemigosActualesPorOleada + 1);

            for (int i = 0; i < cuantosSalen; i++)
            {
                SpawEnemy();
            }

            yield return new WaitForSeconds(tiempoActual);

            tiempoActual = Mathf.Max(tiempoMinimo, tiempoActual - reduccionPorSpawn);
        }
    }
    IEnumerator SubirDificultad()
    {
        while (enemigosActualesPorOleada < maxEnemigosPorOleada)
        {
            yield return new WaitForSeconds(tiempoParaSubirDificultad);
            enemigosActualesPorOleada++;
        }
    }
}
