using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdPool : MonoBehaviour
{
    [SerializeField] GameObject[] birdPrefabs;
    List<GameObject> pool = new List<GameObject>();

    public static BirdPool Instance;
    private void Awake()
    {
        Instance = this;
        SpawnAllBirds();
    }

    void SpawnAllBirds()
    {
        foreach(GameObject b in birdPrefabs)
        {
            GameObject clone = Instantiate(b, transform);
            clone.SetActive(false);
            pool.Add(clone);
        }
    }

    public void Return(GameObject old)
    {
        old.SetActive(false);
        pool.Add(old);
    }

    public GameObject Get()
    {
        if(pool.Count == 0)
        {
            SpawnRandomBird();
        }
        int r = Random.Range(0, pool.Count);
        GameObject b = pool[r];
        pool.Remove(b);

        return b;
    }



    void SpawnRandomBird()
    {
        int r = Random.Range(0, birdPrefabs.Length);
        GameObject clone = Instantiate(birdPrefabs[r], transform);
        clone.SetActive(false);
        pool.Add(clone);
    }


}
