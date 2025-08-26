using UnityEngine;

public class CylinderLength : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 scale;
    private Vector3 position;
    public bool stop = true;
    public bool Hold = false;

    private new audioScript audio;
    void Start()
    {
 
    }

    // Update is called once per frame
    void FixedUpdate()
    {
       
        if (stop)
        {
            scale = transform.localScale;
        scale.y += 1.5f * Time.deltaTime;
        transform.localScale = scale;

        position = transform.localPosition;
        position.y += 1.5f * Time.deltaTime;
        transform.localPosition = position;
            Hold = true;

        }
        if (transform.position.y > 0)
        {
            Hold = false;
            stop = false;
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("EnemySlime"))
        {
            StaticStats.score++;
            Destroy(gameObject);
        }
    }
}
