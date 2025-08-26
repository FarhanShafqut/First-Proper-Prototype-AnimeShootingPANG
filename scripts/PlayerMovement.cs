using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizonatalInput;
    [SerializeField] private float speed;
    [SerializeField] float lastPosX;
    [SerializeField] Animator animator;
    [SerializeField] ParticleSystem particle;
    [SerializeField] ParticleSystem magicCircle;
    [SerializeField] private Rigidbody rg;
    [SerializeField] private GameObject cylinder;
    [SerializeField] private GameObject attackpoint;
    [SerializeField] private LayerMask extraLayer;
    private Collider col;
    private LayerMask orignalLayer; 
    private bool cylinderAttackBool = true;

    private Vector3 lastPosition;
    private bool fire = false;
    private bool move = false;
    private new audioScript audio;

    void Start()
    {
        StaticStats.gameOver = false;
        StaticStats.heart = 3;
        StaticStats.score = 0;
         
        // Save initial local position of the particle ONCE
        lastPosition = particle.transform.localPosition;
        col = GetComponent<Collider>();
        orignalLayer = col.includeLayers;
        audio = GameObject.FindWithTag("soundManager").GetComponent<audioScript>();

    }

    void Update()
    {
        if(StaticStats.gameOver == false)
        {
        HandleMovement();
        stopParticle();
        lastPosX = transform.position.x;
        }
    }

    private void HandleMovement()
    {
        if (!move)
        {
            horizonatalInput = Input.GetAxis("Horizontal");
            transform.Translate(Vector2.right * horizonatalInput * speed * Time.deltaTime);
        }

        animator.SetBool("isRunning", horizonatalInput != 0);

        if (Input.GetMouseButton(0))
        {
            //audio.iceColumn();
            fire = true;
            animator.SetBool("isFiring", true);
            if (cylinderAttackBool)
            {
            StartCoroutine(cylinderAttack());
            }
            move = true;
        }
        else if (!Input.GetMouseButton(0) && move)
        {
            animator.SetBool("isFiring", false);
            fire = false;
            move = false;
            Debug.Log("JEREE");
        }

        // Flip check
        if (horizonatalInput > 0 && (transform.position.x > lastPosX))
        {
            transform.localScale = new Vector2(0.7f, 0.7f);
            particle.transform.localPosition = lastPosition;
            particle.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (horizonatalInput < 0 && (transform.position.x < lastPosX))
        {
            transform.localScale = new Vector2(-0.7f, 0.7f);
            Vector2 flippedPos = lastPosition;
            flippedPos.x *= -1f; // mirror X offset
            particle.transform.localPosition = flippedPos;
            particle.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

    }
    private void  stopParticle()
    {
        if (lastPosX == transform.localPosition.x)
        {
            particle.Stop();
        }
        else if
            (!particle.isPlaying)
        {
            particle.Play();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("EnemySlime"))
        {
            if (StaticStats.gameOver == false)
            {
            audio.hurtSound();
            }
            StartCoroutine(TempLayer());

        }

    }

    IEnumerator cylinderAttack()
    {
        audio.magicCircle();
        magicCircle.Play();
        cylinderAttackBool = false;
        //Vector3 offset = new Vector3(0f, -6.41f, 0f);
        Instantiate(cylinder, attackpoint.transform.position , transform.rotation);
        yield return new WaitForSeconds(1.3f);
        magicCircle.Stop();
        
        cylinderAttackBool = true;
    }
    IEnumerator TempLayer()
    {
        rg.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        col.excludeLayers |= extraLayer;
        StaticStats.HeartDecrease();
        if(StaticStats.gameOver == true)
        {
            animator.SetBool("isDead", true);
        }
        yield return new WaitForSeconds(2f);
        //if (StaticStats.gameOver == true)
        //{
        //    this.enabled = false;
        //}
        col.excludeLayers &= ~extraLayer;
    }
}
