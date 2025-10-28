using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public Animator menuanimator;
    public bool terminaComienzo = false;
    void Start()
    {
        menuanimator.Play("MenuComienzo");
    }
    void Update()
    {
        if (terminaComienzo)
        {
            menuanimator.Play("MenuInicial");
        }
    }
    public void Jugar()
    {
        SceneManager.LoadScene("Nivel1");
    }

    [System.Obsolete]
    public void Creditos()
    {
        //SceneManager.LoadScene("Menu");
        menuanimator.Play("MenuCreditos");
    }
    public void Salir()
    {
        Application.Quit();
    }
    public void Menu()
    {
        //SceneManager.LoadScene("Menu");
        menuanimator.Play("MenuInicial");
    }
}
