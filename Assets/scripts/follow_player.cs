
using UnityEngine;

public class follow_player : MonoBehaviour
{
    public Transform player ;
    // vector3 data type store 3 floats number  
    public Vector3 offset; 
    // Update is called once per frame

        void Start()
    {
        offset = new Vector3(0f, 2.0f, -10.0f);
    }
    void Update()
    {
        // Debug.Log(player.position);
        // this is the postion of object of this script 
        transform.position = player.position + offset;

    }
}
