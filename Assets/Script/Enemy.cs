using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    [SerializeField] public GameObject player;
    [SerializeField] private float speed;
    public AudioMixer mixer;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<GunScript>().GetDamage(1);
            Destroy(gameObject);
        }
    }

    public void GetKilled()
    {
        StartCoroutine(despawn());
    }

    IEnumerator despawn()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = false;
        mixer.SetFloat("Distortion", 0.5f);
        yield return new WaitForSeconds(2f);
        mixer.SetFloat("Distortion", 0);
        Destroy(gameObject);
    }
}
