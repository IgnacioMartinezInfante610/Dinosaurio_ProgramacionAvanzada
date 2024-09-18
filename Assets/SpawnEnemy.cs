using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    public Vector2[] spawnPositions; // Array de posiciones de aparición definidas en X y Y
    public float spawnInterval = 3f; // Intervalo de tiempo entre la aparición de enemigos

    private float timer; // Temporizador para controlar el intervalo

    void Start()
    {
        timer = spawnInterval; // Inicializa el temporizador
    }

    void Update()
    {
        timer -= Time.deltaTime; // Reduce el tiempo cada frame

        if (timer <= 0)
        {
            SpawnEnemyFromPool(); // Llama al método para activar enemigos
            timer = spawnInterval; // Reinicia el temporizador
        }
    }

    // Método para activar enemigos desde el pool
    void SpawnEnemyFromPool()
    {
        // Selecciona una posición de aparición al azar
        int randomIndex = Random.Range(0, spawnPositions.Length);
        Vector2 spawnPosition = spawnPositions[randomIndex];

        // Obtiene un enemigo del pool
        GameObject enemy = EnemyPool.SharedInstance.GetPooledEnemy();
        if (enemy != null)
        {
            // Ajusta la posición del enemigo usando los valores X e Y del array
            enemy.transform.position = new Vector3(spawnPosition.x, 0, spawnPosition.y); // Puedes ajustar el eje Y si es necesario
            enemy.SetActive(true); // Activa el enemigo
        }
        else
        {
            Debug.LogWarning("No hay enemigos disponibles en el pool.");
        }
    }
}
