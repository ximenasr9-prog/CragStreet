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

    private void FixedUpdate()
    {
        FixedUpdate_Movimiento();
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
    public float velocidad = 5;
    public Vector2 axis;

    private void FixedUpdate_Movimiento()
    {
        rb.linearVelocity = axis * velocidad;
    }
    #endregion MOVIMIENTO
    
    #region INTERACTUABLES
    private Interactuable interactuable;

    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.gameObject.layer)
        {
            //Interatuables
            case 8:
                //Va a guardar la referencia del interactuable
                interactuable = other.GetComponent<Interactuable>();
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
    #endregion INTERACTUABLES

    #region ESTADOS
    public bool SuperFuerza;
    #endregion ESTADOS
}
