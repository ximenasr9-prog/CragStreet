using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static Jugador _jugador;
    public static Jugador Jugador => _jugador;

    private void Awake()
    {
        _jugador = FindObjectOfType<Jugador>();
    }
}

