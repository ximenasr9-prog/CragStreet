using System;
using System.Collections;
using UnityEngine;

public class Zombie : Vivo
{
    public float distancia = 5;

    private float posicionInicialY;
    private float posicionFinalY;
    
    private void Start()
    {
        posicionInicialY = rb.position.y;
        posicionFinalY = posicionInicialY + distancia;
        axis.y = 1;
    }

    protected new void FixedUpdate()
    {
        //Vamos a usar tambien el de la clase madre
        base.FixedUpdate();

        if (rb.position.y > posicionFinalY)
        {
            //Va a cambiar de direccion hacia abajo
            axis.y = -1;
        }
        else if (rb.position.y < posicionInicialY)
        {
            //Va a cambiar de direccion hacia arriba
            axis.y = 1;
        }
    }
}
