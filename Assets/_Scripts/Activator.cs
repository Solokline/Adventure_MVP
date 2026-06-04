using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Activator : MonoBehaviour
{
    public GameObject obj;

    public void ShowObject()
    {
        obj.SetActive(true);
    }
}
