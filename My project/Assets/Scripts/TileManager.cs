using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefabs;   // zam, zam2, zam3, zam4

    public float tileLength = 30;
    public int numberOfTiles = 3;
    public float zSpawn = 0;

    private List<GameObject> activeTiles;
    private Transform playerTransform;
    private int previousIndex = -1;

    void Start()
    {
        activeTiles = new List<GameObject>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("TileManager: 'Player' tag-тай object олдсонгүй!");
            enabled = false;
            return;
        }
        playerTransform = player.transform;

        for (int i = 0; i < numberOfTiles; i++)
        {
            SpawnTile();
        }
    }

    void Update()
    {
        if (playerTransform.position.z - 30 >= zSpawn - (numberOfTiles * tileLength))
        {
            SpawnTile();
            DeleteTile();
        }
    }

    public void SpawnTile()
    {
        int index = Random.Range(0, tilePrefabs.Length);
        while (tilePrefabs.Length > 1 && index == previousIndex)
            index = Random.Range(0, tilePrefabs.Length);

        GameObject tile = Instantiate(
            tilePrefabs[index],
            transform.position + Vector3.forward * zSpawn,
            Quaternion.identity
        );

        activeTiles.Add(tile);
        zSpawn += tileLength;
        previousIndex = index;
    }

    private void DeleteTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}