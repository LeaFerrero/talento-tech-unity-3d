using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Killzone : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private GameObject waterParticles;

    public void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            gameCamera.StopFollow();
            gameManager.GameOver();
            Vector3 contactPoint = other.ClosestPoint(transform.position);
            Instantiate(waterParticles, contactPoint, Quaternion.Euler(-90, 0, 0));
        }
    }
}
