using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starPrefab;
    public Transform[] starsPositions;

    public void Awake()
    {
        if (starPrefab == null || starsPositions.Length == 0) 
        { 
            starsPositions = transform.GetComponentsInChildren<Transform>()
                .Where(t => t.CompareTag("StarSpawner"))
                .Where(t => t != transform)
                .ToArray();
        }

    }

    private void SpawnStars()
    {
        
        foreach (Transform pos in starsPositions)
        {
            Instantiate(starPrefab, pos.position, pos.rotation, transform);
        }
    }
    private void DestoryRemainingStars()
    {
        foreach (Transform child in transform)
        {
            if (child.gameObject.CompareTag("Reward"))
            {
                Destroy(child.gameObject);
            }
        }
    }
    public void ResetStars()
    {
        DestoryRemainingStars();
        SpawnStars();
    }
}
