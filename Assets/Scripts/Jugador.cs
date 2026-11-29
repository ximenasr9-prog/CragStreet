using System;
using System.Collections.Generic;
using UnityEngine;

public class Jugador : Vivo
{
    private List<Item> ListaInventario = new List<Item>();
    private Transform transformInventario;

    #region CORE
    protected new void Awake()
    {
        base.Awake();
        transformInventario = transform.GetChild(1);
    }

    private void Update()
    {
        Update_Input();
    }
    
    private void Update_Input()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            //Si existe un interactuable
            if(interactuable) interactuable.Usar();
        }
        
        axis = new Vector2(
            Input.GetAxisRaw("Horizontal"), 
            Input.GetAxisRaw("Vertical")
        ).normalized;
    }
    #endregion CORE
    
    #region INVENTARIO
    public void AgregarAlInventario(Item item)
    {
        ListaInventario.Add(item);
        item.transform.SetParent(transformInventario);
    }

    public bool TieneEnElInventario(Item item)
    {
        return ListaInventario.Contains(item);
    }
    #endregion INVENTARIO
    
    #region MOVIMIENTO
    

    private void FixedUpdate_Movimiento()
    {
        
    }
    #endregion MOVIMIENTO
    
    #region TRIGGERS
    private Interactuable interactuable;

    private void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.gameObject.layer)
        {
            //Enemigos
            case 10:
                Morir();
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.gameObject.layer)
        {
            //Interatuables
            case 8:
                //Va a guardar la referencia del interactuable
                interactuable = other.GetComponent<Interactuable>();
                break;
            
            default:
                if(other.CompareTag("Victoria")) Victoria();
                break;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        switch (other.gameObject.layer)
        {
            //Interatuables
            case 8:
                //Vacia la referencia del interactuable
                interactuable = null;
                break;
                
        }
    }
    #endregion TRIGGERS

    #region ESTADOS
    internal bool SuperFuerza;

    public void Morir()
    {
        animator.SetBool("Muerto", true);
        GameManager.MostrarPantallaMuerte();
    }
    
    public void Revivir()
    {
        animator.SetBool("Muerto", false);
        rb.position = Vector2.zero;
    }

    public void Victoria()
    {
        GameManager.MostrarPantallaVictoria();
    }
    #endregion ESTADOS
}
