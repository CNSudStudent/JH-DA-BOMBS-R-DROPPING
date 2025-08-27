using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    
    public GameObject bombPrefab;
    public float delay = 2.0f;
    public bool active = true;
    public Vector2 delayRange = new Vector2(1, 2);
    private Vector2 screenBounds;

    
    
    // Start is called before the first frame update
    void Start()
    {
        ResetDelay();
        StartCoroutine(EnemyGenerator());

        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        Debug.Log("Screen Bounds: " + screenBounds);

    }

    IEnumerator EnemyGenerator()
    {
        yield return new WaitForSeconds(delay);
        if(active)
        {
            float randomX = Random.Range(-screenBounds.x, screenBounds.x);
            float spawnY = screenBounds.y + 1;
            Instantiate(bombPrefab, new Vector3(randomX, spawnY, 0), bombPrefab.transform.rotation);
            Debug.Log("Spawning Bomb at: " + randomX + ", " + spawnY);
            Debug.Log("from EnemyGenerator()");
            ResetDelay();
        }

        StartCoroutine(EnemyGenerator());
    }

    void ResetDelay()
    {
        Debug.Log("from ResetDelay()");
        delay = Random.Range(delayRange.x, delayRange.y);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
