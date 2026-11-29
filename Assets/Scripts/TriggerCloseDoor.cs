using System;
using UnityEngine;

public class TriggerCloseDoor : MonoBehaviour
{
    [SerializeField] private Door door;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            print("Player entered trigger");
            door.Close();
        }
    }
}
