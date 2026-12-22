using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    public float flip = 1;
    public AudioSource myaudio;
    [SerializeField] private Rigidbody2D myrigidbody;
    

    private void Start()
    {
        myrigidbody.AddForce(transform.right * 300 * flip);
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().GetKilled();
        }
        if (myaudio != null)
        {
            myaudio.Play();
            Debug.Log("Hit");
        }
        Debug.Log(collision.gameObject.name);
        Destroy(gameObject);
    }
}
