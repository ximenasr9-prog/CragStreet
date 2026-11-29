using UnityEngine;

public class Item : Interactuable
{
    public override void Usar()
    {
        GameManager.Jugador.AgregarAlInventario(this);
    }
}
