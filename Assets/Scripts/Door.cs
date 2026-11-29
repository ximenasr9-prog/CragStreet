using System;
using System.Collections.Generic;
using UnityEngine;

public class Door : Interactuable
{
     
     [SerializeField] private Sprite spriteOpen;
     [SerializeField] private Sprite spriteClose;
     [SerializeField] private Item key;
     [SerializeField] private Switch[] switches;
     [SerializeField] private bool switchesOpenDoor;
     [SerializeField] private bool requireSuperForce;
     
     private SpriteRenderer spriteRenderer;
     private Collider2D collider;
     
     //Switches
     private int switchesOn = 0;
     private int switchesOnTarget;
     
     private void Awake()
     {
          spriteRenderer = GetComponent<SpriteRenderer>();
          collider = GetComponent<Collider2D>();

          //Segun el tamaño del array, sera nuetro targer
          switchesOnTarget = switches.Length*2;
          
          //Ciclamos todos los Switches
          foreach (Switch sw in switches)
          {
               //Le agregamos el Listener al Accion
               sw.OnChanged += OnSwitchChanged;
          }
     }

     public override void Usar()
     {
        Debug.Log("Intentando abrir.");
          //En caso de que requiera llave ...
          if (key)
          {
               //RETURN: Si no tiene la llave
               if(!GameManager.Jugador.TieneEnElInventario(key)) return;
          }
          
          //RETURN: Si requiere superfueza y no tiene el jugador
          if(requireSuperForce && !GameManager.Jugador.SuperFuerza) return;

          Open();
     }

     private void OnSwitchChanged(bool on)
     {
          //Aumenta o disminuye el contador
          if(on) switchesOn++;
          else switchesOn--;

          print($"Switches On: {switchesOn}");
          
          //Cuando el numero de switches activos sea igual al target
          if (switchesOn == switchesOnTarget)
          {
               if (switchesOpenDoor) Open();
               else Close();
          }
     }

     public void Open()
     {
          spriteRenderer.sprite = spriteOpen;
          collider.enabled = false;
     }
     
     public void Close()
     {
          spriteRenderer.sprite = spriteClose;
          collider.enabled = true;
          gameObject.layer = 0;
     }
}
