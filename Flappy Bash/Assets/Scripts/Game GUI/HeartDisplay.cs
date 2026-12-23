using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartDisplay : MonoBehaviour
{
    List<Image> heartImages = new List<Image>();
    // Start is called before the first frame update
    void Start()
    {
        Pipe p = FindAnyObjectByType<Pipe>();
        int num = p.hp;
        num -= 1;
        GameObject origin = transform.GetChild(0).gameObject;
        heartImages.Add(origin.GetComponent<Image>());
        
        for(int i = 0; i < num; i++)
        {
            GameObject clone = Instantiate(origin, transform);
            heartImages.Add(clone.GetComponent<Image>());
        }
    }

    public void Display(int hp)
    {
        for(int i = 0; i < heartImages.Count; i++)
        {
            if (i < hp) heartImages[i].color = Color.white;
            else heartImages[i].color = Color.gray;
        }
    }

}
