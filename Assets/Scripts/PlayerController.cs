using System.Collections;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    float  motionVelocity = 1f,fuerzaSalto = 10f, lengthLine = 0.02f, offsetRaycast = 0.01f;
    [SerializeField] ParticleSystem jumpParticles;
    
    private int stars,students, points;
    [SerializeField] Vector3 puntoReaparicion; //Si no tiene datos aparece en el 0,0,0 lo hacemos un objeto serializado para configurarlo en unity según el nivel
    TMP_Text txtHUD; //Head up display
        bool saltar = true;
        bool takestudent, takestar;
        public Animator animator;
    
    void Setup()
    {
        animator.SetBool("jumping", false);
        animator.SetBool("running", false);

        animator.SetBool("Speed", false);
        animator.SetBool("Vertical", false);

    }
    
    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < -3f)
        {
            // Debug.Log("Que datos tiene puntoReapración " + puntoReaparicion.ToString());
            transform.position = puntoReaparicion; //Con esto reaparece en la posición que hayamos puesto en puntoReparacion en el nivel
            ///NOTA PARA LANZAR ESTO DEBE HACERSE DESDE EL COLLIDER CON ALGÚN OBJETO COLISIONABLE StartCoroutine(EsperarYActuar(0.5f, false));
            AudioManager.instance.PlaySFX("Teletransporte");
        }
        
        float xMotion = Input.GetAxisRaw("Horizontal");

        if (xMotion == 0 ) animator.SetBool("running", false);
        else animator.SetBool("running", true);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (xMotion < 0) sr.flipX = true;
        else if (xMotion > 0) sr.flipX = false;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            Vector2 speedVector = new(xMotion * motionVelocity, rb.linearVelocityY);
            GetComponent<Rigidbody2D>().linearVelocity = speedVector;
        
        if (Input.GetKeyDown(KeyCode.M))
            SceneManager.LoadScene("WorldMap",LoadSceneMode.Additive);  
        if (Input.GetKeyDown(KeyCode.Escape))
            SceneManager.UnloadSceneAsync("WorldMap"); 

        if (Input.GetKeyDown(KeyCode.LeftControl) && saltar)
        {
            AudioManager.instance.PlaySFX("Jump");
            jumpParticles.Play();
            animator.SetBool("jumping", true);
            animator.SetFloat("Speed",1.2f); //REVISAR
            animator.SetFloat("Vertical",1.2f); //REVISAR
            //Debug.Log("Pulsado barra espacio");
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
        }
        float colliderSizeY = gameObject.GetComponent<Collider2D>().bounds.size.y + offsetRaycast;
        Vector2 raycastOrigin = new Vector2(gameObject.transform.position.x, transform.position.y-(colliderSizeY/2));

        RaycastHit2D raycastHit2D = Physics2D.Raycast(raycastOrigin, Vector2.down, lengthLine);

        if (raycastHit2D.collider != null)
        {
            if (raycastHit2D.collider.gameObject.CompareTag("Ground"))
            {
                saltar = true;
                 
            }
            saltar = true;
            if (GetComponent<Rigidbody2D>().linearVelocityX != 0) SetAnimation("running");
            else { SetAnimation("idle"); jumpParticles.Clear(); }
        } else {
            SetAnimation("jumping");
            saltar = false;
        }
               
    }
    void SetAnimation (string name)
    {
        AnimatorControllerParameter[] parametros = GetComponent<Animator>().parameters;
        foreach (var item in parametros)
        {
        GetComponent<Animator>().SetBool(item.name,false);
            
        }
        GetComponent<Animator>().SetBool(name, true);
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision != null)
        {
            if (collision.CompareTag("virus"))
            {
            //Debug.Log("Tocaste a virus");
            jumpParticles.Play();
            AudioManager.instance.PlaySFX("Shoot");
            StartCoroutine(EsperarYActuar(0.5f, false));
            }

            if (collision.CompareTag("student"))
            {
            //Debug.Log("Tocaste a alumno");
            jumpParticles.Play();
            Destroy(collision.gameObject); // Quitamos el alumno
            students++;
            takestudent = true;
            points = points+20;
            ActualizarTexto();
            AudioManager.instance.PlaySFX("Alumno ayudado");
            //  ESTO ES SI FALLA POR CONTACTO 
            // StartCoroutine(EsperarYActuar(0.5f, false));
            }

            if (collision.CompareTag("plug"))
            {
            Debug.Log("Tocaste a enchufe");
            AudioManager.instance.PlaySFX("Shoot");
            StartCoroutine(EsperarYActuar(0.5f, false));
            //Debug.Log ("Detectada colisión");
            }

             if (collision.CompareTag("Star"))
            {
            takestar = true;
            AudioManager.instance.PlaySFX("Hit");
            Destroy(collision.gameObject); // Quitamos la estrella
            stars++;
            points = points+10;
            ActualizarTexto();
            //Debug.Log ("Detectada colisión");
            }

              if (collision.CompareTag("Exit"))
            {
                
            if (takestudent && takestar)
                {
                //Nivel completado
                AudioManager.instance.PlaySFX("winlevel");
                StartCoroutine(EsperarYActuar(3f, true));
                }            
            }

        }
        
        IEnumerator EsperarYActuar(float segundos,bool partida)
        {
        //Debug.Log("Iniciando espera...");
        yield return new WaitForSeconds(segundos);
        //Debug.Log("Ya pasaron los segundos.");
        
        if (partida)
            ManejadorDeEscenas.Instance.LoadScene("WinGame");
        else
            {
            ManejadorDeEscenas.Instance.LoadScene("LostGame");  
            }
        }
    }
    private void ActualizarTexto()
    {
        GameObject objetoTexto = GameObject.FindWithTag("txtHUD");
         if (objetoTexto != null)
        {
            txtHUD = objetoTexto.GetComponent<TextMeshProUGUI>();
            if (txtHUD != null)
                txtHUD.text = "Students "+ students + " - Stars " + stars + " - Points " + points;
        }
    }
}
