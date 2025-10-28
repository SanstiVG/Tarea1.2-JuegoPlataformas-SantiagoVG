using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movimiento")]
    private float movimientoX;
    public float velocidad = 2;
    private Rigidbody2D rb2d;

    [Header("Salto")]
    public float fuerzaSalto = 2;

    [Header("Comprueba Suelo")]
    private bool estaEnSuelo;
    public LayerMask layerSuelo;
    public float radioEsferaTocaSuelo = 0.1f;
    public Transform compruebaSuelo;
    private bool enAire;

    private Animator animator;
    public AudioSource audiosource;
    public AudioClip clipPunto;
    public AudioClip clipMuerte;

    [Header("Muerto")]
    private bool haMuerto = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!haMuerto)
        {
            rb2d.linearVelocity = new Vector2(movimientoX * velocidad, rb2d.linearVelocity.y);
            if (estaEnSuelo && enAire)
            {
                enAire = false;
                if (movimientoX == 0)
                {
                    animator.Play("Idle");
                }
            }
            if (movimientoX == 0 && estaEnSuelo && !enAire)
            {
                animator.Play("Idle");
            }
        }  
        
        
    }
    void FixedUpdate()
    {
        estaEnSuelo = Physics2D.OverlapCircle(compruebaSuelo.position, radioEsferaTocaSuelo, layerSuelo);
    }


    private void OnMove(InputValue inputMovimiento)
    {
        if (!haMuerto)
        {
            movimientoX = inputMovimiento.Get<Vector2>().x;
            if (movimientoX != 0 && estaEnSuelo)
            {
                animator.Play("RanaCorrer");
                transform.localScale = new Vector3(Mathf.Sign(movimientoX), 1, 1);
            } 
        }
        
    }
    private void OnJump(InputValue inputSalto)
    {
        if (estaEnSuelo && !haMuerto)
        {
            enAire = true;
            animator.Play("RanaSalto");
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, fuerzaSalto);
            
        }

    }
    [Obsolete]
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Muerte"))
        {
            animator.Play("RanaMuerte");
            audiosource.PlayOneShot(clipMuerte);
            FindObjectOfType<BordeMuerte>().Muerte();
            haMuerto = true;
            rb2d.simulated = false;

        }
        if (collision.gameObject.CompareTag("Punto"))
        {
            audiosource.PlayOneShot(clipPunto);
            FindObjectOfType<GameManager>().SumarPuntos();
            Destroy(collision.gameObject);
        }

    }
}
