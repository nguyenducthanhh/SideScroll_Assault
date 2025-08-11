using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Following : MonoBehaviour
{
    [SerializeField]   GameObject thing;
    
    void LateUpdate()
    {
        transform.position = thing.transform.position + new Vector3(0,0,-10);
    }
}
