using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private static GameManager self;
    
    private static Jugador _jugador;
    public static Jugador Jugador => _jugador;

    private void Awake()
    {
        self = this;
        _jugador = FindObjectOfType<Jugador>();
        Awake_Canvas();
    }

    #region CANVAS
    [SerializeField] private GameObject pantallaNegra;
    [SerializeField] private TMP_Text textoPantallaNegra;
    [SerializeField] private Button botonReiniciar;
    [SerializeField] private Button botonMenu;

    private void Awake_Canvas()
    {
        pantallaNegra.SetActive(false);
        botonReiniciar.onClick.AddListener(BotonReiniciar);
        botonMenu.onClick.AddListener(BotonMenu);
    }

    private void BotonReiniciar()
    {
        Time.timeScale = 1;
        pantallaNegra.SetActive(false);
        Jugador.Revivir();
    }
    
    private void BotonMenu()
    {
        //Cargar la escena de menu principal
    }

    public static void MostrarPantallaMuerte()
    {
        Time.timeScale = 0;
        self.pantallaNegra.SetActive(true);
        self.textoPantallaNegra.text = "GAME OVER";
    }
    
    public static void MostrarPantallaVictoria()
    {
        Time.timeScale = 0;
        self.pantallaNegra.SetActive(true);
        self.textoPantallaNegra.text = "WIN";
        self.botonReiniciar.gameObject.SetActive(false);
    }
    #endregion CANVAS


}

