using System.Collections;
using UnityEngine;

public class enemyAi : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int EnemeyDirection;
    private Vector3 velocity;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GameObject Slime;
    [SerializeField]private Animator animator;
    private new audioScript audio;
    void Start()
    {
        //this.enabled = false;
        EnemeyDirection = Random.Range(1, 3);
        audio = GameObject.FindWithTag("soundManager").GetComponent<audioScript>();
    }

    // Update is called once per frame
    void Update()
    {
        velocity = rb.linearVelocity;
        if (velocity == new Vector3(0f,0f,transform.position.z)) {
            rb.AddForce(Vector3.up * 300f * Time.deltaTime, ForceMode.VelocityChange);
        }
        if (StaticStats.gameOver)
        {
            this.enabled = false;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("floor"))
        {
            if (EnemeyDirection == 1)
            {
                rb.AddForce(Vector3.left * 300f * Time.deltaTime, ForceMode.VelocityChange);
                rb.AddForce(Vector3.up * 200f * Time.deltaTime, ForceMode.VelocityChange);
            }
            else if (EnemeyDirection == 2)
            {
                rb.AddForce(Vector3.right * 300f * Time.deltaTime, ForceMode.VelocityChange);
                rb.AddForce(Vector3.up * 200f * Time.deltaTime, ForceMode.VelocityChange);
            }
        }

        if (collision.collider.CompareTag("wallLeft"))
        {
            EnemeyDirection = 2;
            rb.AddForce(Vector3.right * 300f * Time.deltaTime, ForceMode.VelocityChange);
            rb.AddForce(Vector3.up * 75f * Time.deltaTime, ForceMode.VelocityChange);
        }
        if (collision.collider.CompareTag("wallRight"))
        {
            EnemeyDirection = 1;
            rb.AddForce(Vector3.left * 300f * Time.deltaTime, ForceMode.VelocityChange);
            rb.AddForce(Vector3.up * 75f * Time.deltaTime, ForceMode.VelocityChange);
        }
        if (collision.collider.CompareTag("playerBeam"))
        {
            //animator.SetBool("isDead", true);
            StartCoroutine(ToDead());
            if(transform.localScale != new Vector3(1f, 1f, 1f))
            {
                Vector3 offset = new Vector3(-3f, 0f, 0f);
            Instantiate(Slime, transform.position, transform.rotation);
            Instantiate(Slime, transform.position + offset, transform.rotation);
            }
            //Destroy(gameObject);
        }
    }
    IEnumerator ToDead()
    {
        animator.SetBool("isDead", true);
        audio.slimeShatter();
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
