using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WineBottle : MonoBehaviour
{
    [SerializeField] private GameObject wineParticles;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioManager audioManager; 
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private Timer timer;
    [SerializeField] private float secondsToAdd = 5;
    private float startY;

    private void Start()
    {
        startY = transform.position.y;
    }

    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        float newY = startY + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.transform.CompareTag("Player"))
        {
            gameManager.AddWineBottle();
            audioManager.PlayHiccupSound();
            timer.AddSeconds(secondsToAdd);
            gameObject.SetActive(false);
            Instantiate(wineParticles, transform.position, transform.rotation);
        }
    }
}
