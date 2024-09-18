using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool SharedInstance; // Singleton para acceder al pool

    public List<GameObject> pooledEnemies; // Lista de enemigos
    public GameObject enemyToPool; // Prefab del enemigo
    public int amountToPool; // Cantidad de enemigos en el pool

    void Awake()
    {
        SharedInstance = this;
    }

    void Start()
    {
        pooledEnemies = new List<GameObject>(); // Inicializa la lista
        GameObject tmp;
        for (int i = 0; i < amountToPool; i++)
        {
            tmp = Instantiate(enemyToPool); // Instancia los enemigos
            tmp.SetActive(false); // Desactiva los enemigos
            pooledEnemies.Add(tmp); // Añade a la lista de pool
        }
    }

    // Método para obtener un enemigo del pool
    public GameObject GetPooledEnemy()
    {
        for (int i = 0; i < amountToPool; i++)
        {
            if (!pooledEnemies[i].activeInHierarchy)
            {
                return pooledEnemies[i]; // Retorna el enemigo disponible
            }
        }
        return null; // Si no hay enemigos disponibles
    }
}
