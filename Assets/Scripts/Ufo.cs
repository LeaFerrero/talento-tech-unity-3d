using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Ufo : MonoBehaviour
{
    [SerializeField] private float speed = 500f;
    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private Timer timer;
    private GameObject ufoBeam;
    private float startY;
    private bool lifting = false;

    // Start is called before the first frame update
    void Start()
    {
        startY = transform.position.y;
        ufoBeam = GameObject.Find("UfoBeam");
    }

    // Update is called once per frame
    void Update()
    {
        if (lifting)
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
        }
        else
        {
            float newY = startY + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && gameManager.GetTotalWineBottles() <= 0)
        {
            timer.StopTimer();
            other.GetComponent<PlayerController>().SetPlayerInactive();
            ufoBeam.SetActive(false);
            lifting = true;
            audioManager.PlayUfoLiftSound(); 
            gameManager.LoadMainMenuWithDelay(2f);
        }
    }
}
