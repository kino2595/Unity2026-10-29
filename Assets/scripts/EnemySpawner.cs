using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    
    public float spawnInterval = 2f;
    
    public float spawnX = 10f;
    public float minY = -4f;
    public float maxY = 4f;

    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    //“G‚ÌÅ‘å”
    public int maxEnemies = 5;

    //oŒ»‚·‚é“G‚ğ‹L˜^‚·‚é
    private List<GameObject> activeEnemies = new List<GameObject>();
    //
    private float timer;
    //
    void Update()
    {
        //‚·‚Å‚Éíœ‚³‚ê‚½“G‚ğƒŠƒXƒg‚©‚çæ‚èœ‚­
        activeEnemies.RemoveAll(enemyPrefab => enemyPrefab == null);

        timer += Time.deltaTime;

        if (timer >=spawnInterval)
        {
            if (activeEnemies.Count < maxEnemies)
            {
                SpawnEnemy();
            }
            timer = 0f;
        }
    }

    
    void SpawnEnemy()
    {
        //“G‚ªoŒ»‚·‚éyÀ•W‚ğŒˆ‚ß‚é
        float randomY =Random.Range(minY,maxY);

        Vector3 spawnPosition = new Vector3(
            spawnX,
            randomY,
            0f
            );

        //“G‚ğw’è‚µ‚½ˆÊ’u‚ÉoŒ»‚³‚¹‚é
        GameObject enemy =Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
            );

        //“G‚ğƒŠƒXƒg‚É“o˜^
        activeEnemies.Add(enemy);

        EnemyController controller =
            enemy.GetComponent<EnemyController>();

        //“G‚ÌˆÚ“®‘¬“x‚ğƒ‰ƒ“ƒ_ƒ€‚ÅŒˆ‚ß‚é
        controller.moveSpeed = Random.Range(minSpeed,maxSpeed);
    }
}
