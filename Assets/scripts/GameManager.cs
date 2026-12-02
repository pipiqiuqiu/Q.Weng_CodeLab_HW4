using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject largeAsteroidPrefab;
    public int asteroidCount = 5;
    
    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    private GameObject[] largeAsteroids;

    public Transform player;
    
    void Start()
    {
        GetScreenBounds();
        GenerateAsteroids();
    }

    void GenerateAsteroids()
    {
        largeAsteroids = new GameObject[asteroidCount];

        for (int i = 0; i < asteroidCount; i++)
        {
            Vector3 randomPosition = new Vector3(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY),
                0f
            );

            largeAsteroids[i] = Instantiate(
                largeAsteroidPrefab,
                randomPosition,
                Quaternion.identity
            );

            largeAsteroids[i].GetComponent<LargeAsteroid>().SetPlayer(player);
        }
    }
    
    void GetScreenBounds()
    {
        Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 10));

        Vector3 topRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 10));

        minX = bottomLeft.x;
        minY = bottomLeft.y;

        maxX = topRight.x;
        maxY = topRight.y;
    }
}