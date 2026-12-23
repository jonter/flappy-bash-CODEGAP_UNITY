using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdDeathVFX : MonoBehaviour
{
    public static BirdDeathVFX Instance;
    ParticleSystem ps;
    private void Awake()
    {
        Instance = this;
        ps = GetComponent<ParticleSystem>();
    }

    public void Play(Vector3 pos, Color c)
    {
        ps.transform.position = pos;
        ps.startColor = c;
        ps.Emit(Random.Range(7, 14));
    }

}
