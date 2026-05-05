using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public List<GameObject> cameras; 
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

       
        if (timer < 3f) { Switch(0); }
        else if (timer < 6f) { Switch(1); }
        else if (timer < 9f) { Switch(2); }
        else if (timer < 12f) { Switch(3); }
        else { timer = 0f; }
    }

    void Switch(int index)
    {
        for (int i = 0; i < cameras.Count; i++)
        {
            cameras[i].SetActive(i == index);
        }
    }
}