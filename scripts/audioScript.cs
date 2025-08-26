using UnityEngine;

public class audioScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource audioSource;
    public AudioClip slimeShattering;
    public AudioClip magic;
    public AudioClip hurt;
    public static audioScript instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
            DontDestroyOnLoad(this.gameObject);
    }
    void Start()
    {
        // Skip ahead 2 seconds into the clip
        audioSource = GetComponent<AudioSource>();
        audioSource.time = 1f;
        audioSource.Play();
    }
    public void slimeShatter()
    {
        audioSource.PlayOneShot(slimeShattering,0.5f);
    }
    public void magicCircle()
    {
        audioSource.PlayOneShot(magic, 0.5f);
    }
    public void hurtSound()
    {
        audioSource.PlayOneShot(hurt, 1f);
    }
}
