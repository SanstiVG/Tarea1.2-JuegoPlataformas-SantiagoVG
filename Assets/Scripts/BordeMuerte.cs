using UnityEngine;

public class BordeMuerte : MonoBehaviour
{
    private Animator animator;
    public bool cambiarEscenaMuerte = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.speed = 0;
    }

    // Update is called once per frame
    [System.Obsolete]
    void Update()
    {
        if (cambiarEscenaMuerte)
        {
            FindObjectOfType<GameManager>().Muerte();
        }
    }


    public void Muerte()
    {
        animator.speed = 1;
        animator.Play("BordeMuerte");
    }


}
