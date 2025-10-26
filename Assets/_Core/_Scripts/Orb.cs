using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orb : MonoBehaviour, ICollectable
{
    public void OnCollect()
    {
        // Add logic for when the orb is collected, e.g., increase score, play sound, etc.
        Debug.Log("Orb collected!");
        Destroy(gameObject);
    }
}
