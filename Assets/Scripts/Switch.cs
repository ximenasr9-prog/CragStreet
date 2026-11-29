using System;
using UnityEngine;
using UnityEngine.Events;

public class Switch : MonoBehaviour
{
    [SerializeField] private Sprite spriteOn;
    [SerializeField] private Sprite spriteOff;

    //Accion
    public event UnityAction<bool> OnChanged;
    
    private SpriteRenderer spriteRenderer;
    private int boxes = 0;

    private bool _on;
    public bool On => _on;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Si el collider que entro es una caja
        if (other.CompareTag("Caja"))
        {
            //Aumentamos el contador de cajas
            boxes++;
            
            //Cambiamos el estado
            _on = true;
            
            //Cambiamos el sprite
            spriteRenderer.sprite = spriteOn;
            
            //Accion
            OnChanged?.Invoke(_on);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        //Si el collider que salio es una caja
        if (other.CompareTag("Caja"))
        {
            boxes--;
        }
        
        if(boxes <= 0)
        {
            _on = false;
            spriteRenderer.sprite = spriteOff;
            OnChanged?.Invoke(_on);
        }
    }
}
