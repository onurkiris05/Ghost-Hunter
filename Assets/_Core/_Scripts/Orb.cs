using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orb : MonoBehaviour, ICollectable
{
    public Vector3 GetPosition() => transform.position;

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
