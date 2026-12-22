using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GunScript : MonoBehaviour
{
    [SerializeField] private Rigidbody2D myrb;
    [SerializeField] private float Speed;
    [SerializeField] private AudioSource myaudio;
    
    [SerializeField] private AudioSource bulletaudio;
    [SerializeField] private GameObject bullet;
    private SpriteRenderer myrenderer;
    private float horx = 0;
    [SerializeField] private int HP = 3;

    private void Awake()
    {
        myrenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        horx = Input.GetAxisRaw("Horizontal");
        if (horx > 0)
        {
            myrenderer.flipX = false;
        }
        else if (horx < 0)
        {
            myrenderer.flipX = true;
        }
        myrb.linearVelocityX = horx * Speed;
        if (Input.GetMouseButtonDown(0))
        {
            myaudio.Play();
            GameObject bulletClone = Instantiate(bullet, transform.position, transform.rotation);
            Bullet bulletScript = bulletClone.GetComponent<Bullet>();
            bulletScript.myaudio = bulletaudio;
            if (myrenderer.flipX)
            {
                bulletScript.flip = -1;
            }
            else
            {
                bulletScript.flip = 1;
            }
        }
    }

    public void GetDamage(int damage)
    {
        HP -= damage;
        if (HP <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(1);
        }
    }
}
