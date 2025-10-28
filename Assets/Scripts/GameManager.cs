using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public TMP_Text textoPuntos;
    private int puntos;
    private int totalPuntos;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puntos = 0;
        textoPuntos.text = puntos.ToString();
        totalPuntos = transform.childCount;
    }

    // Update is called once per frame
    void Update()
    {
        if (puntos >= totalPuntos)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            //SceneManager.LoadScene("Nivel2");
        }
    }
    public void SumarPuntos()
    {
        puntos++;
        textoPuntos.text = puntos.ToString();

    }
    public void Muerte()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        

    }



}
