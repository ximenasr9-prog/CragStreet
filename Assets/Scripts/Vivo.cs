using System;
using UnityEngine;

public class Vivo : MonoBehaviour
{
    protected Animator animator;
    protected Rigidbody2D rb;

    protected void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        //Obtenemos al componente del hijo de Jugador
        animator = transform.GetChild(0).GetComponent<Animator>();
    }
}
