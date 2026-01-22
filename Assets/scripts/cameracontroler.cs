using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameracontroler : MonoBehaviour
{
    public GameObject Player;
    public float smoothTime = 0.3f;
    private Vector3 velocity = Vector3.zero;

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position,new Vector3(Player.transform.position.x,Player.transform.position.y - 1, transform.position.z) , ref velocity, smoothTime);
    }
}
