using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonePool : MonoBehaviour
{
    Stack<GameObject> pool = new Stack<GameObject>();
    [SerializeField] GameObject bonePrefab;

    public static BonePool Instance;
    void Awake()
    {
        Instance = this;
        SpawnStartBones();
    }

    void SpawnStartBones()
    {
        for (int i = 0; i < 10; i++)
        {
            SpawnNew();
        }
    }

    public void Return(GameObject old)
    {
        old.SetActive(false);
        pool.Push(old);
    }

    public GameObject Get()
    {
        if(pool.Count == 0)
        {
            SpawnNew();
        }
        GameObject newBone = pool.Pop();
        newBone.SetActive(true);
        return newBone;
    }

    void SpawnNew()
    {
        GameObject clone = Instantiate(bonePrefab, transform);
        clone.SetActive(false);
        pool.Push(clone);
    }

}
