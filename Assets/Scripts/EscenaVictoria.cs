using UnityEngine;
using UnityEngine.SceneManagement;

public class EscenaVictoria : MonoBehaviour
{
    void Start()
    {
        Invoke("CargarMenu", 5);
    }

    public void CargarMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
