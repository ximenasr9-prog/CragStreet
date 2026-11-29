using UnityEngine;

public class Posion : Interactuable
{
    [SerializeField] private TipoPosion tipo;
    
    public override void Usar()
    {
        switch (tipo)
        {
            case TipoPosion.Superfuerza:
                GameManager.Jugador.SuperFuerza = true;
                break;
        }
        
        Destroy(gameObject);
    }
}

public enum TipoPosion
{
    Ninguno,
    Superfuerza
}