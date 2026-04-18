using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class Move : MonoBehaviour
{
    public Rigidbody star; 
    bool x= false; 

    // Start is called before the first frame update
    void Start()
    {
        x=true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (x==true)
        star.AddForce(0,500f,0);
        x= false;
        Debug.Log(x); 

    }
}
