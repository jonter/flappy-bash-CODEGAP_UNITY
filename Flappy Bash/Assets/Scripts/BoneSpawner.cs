using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoneSpawner : MonoBehaviour
{
    [SerializeField] GameObject bonePrefab;
    Pipe mainPipe;
    CrushZone cz;
    private void OnEnable()
    {
        mainPipe = FindAnyObjectByType<Pipe>();
        cz = FindAnyObjectByType<CrushZone>();
        cz.OnSlam += Spawn;
    }

    private void OnDisable()
    {
        cz.OnSlam -= Spawn;
    }

    void Spawn(int count)
    {
        for(int i = 0; i < count; i++)
        {
            int rand = Random.Range(0, 2);
            if(rand == 0)
            {
                Instantiate(bonePrefab, mainPipe.transform.position, Quaternion.identity);
            }

        }


    }


}
