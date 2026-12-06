using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSelectionEnabler : MonoBehaviour
{
    public GameObject[] Vehicle;

    void Start()
    {
        Vehicle[VehicleSelection._index].SetActive(true);
    }

  
}
