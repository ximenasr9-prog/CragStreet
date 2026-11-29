using System;
using UnityEngine;

public class Vivo : MonoBehaviour
{
    public float velocidad = 5;
    protected Vector2 axis;
    
    protected Animator animator;
    protected Rigidbody2D rb;

    protected void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        //Obtenemos al componente del hijo de Jugador
        animator = transform.GetChild(0).GetComponent<Animator>();
    }

    protected void FixedUpdate()
    {
        rb.linearVelocity = axis * velocidad;

        //Si se esta moviendo
        if (axis != Vector2.zero)
        {
            animator.SetFloat("y", axis.y);
        }
        
        animator.SetBool("moviendose", axis != Vector2.zero);
    }
}
