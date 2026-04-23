using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

public class ARStandPlacer : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public Camera arCamera;

    public GameObject ciblePrefab;
    public GameObject ballePrefab;

    private bool ciblesPlaced = false;
    private List<GameObject> spawnedObjects = new List<GameObject>();
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!ciblesPlaced)
            {
                TryPlaceCibles();
            }
            else
            {
                LaunchBall();
            }
        }
    }

    void TryPlaceCibles()
    {
        if (raycastManager.Raycast(Mouse.current.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            Vector3 basePos = hitPose.position;

            Vector3[] offsets = new Vector3[]
            {
                new Vector3(-0.4f, 0.12f, 0),
                new Vector3(-0.2f, 0.12f, 0),
                new Vector3(0f,    0.12f, 0),
                new Vector3(0.2f,  0.12f, 0),
                new Vector3(0.4f,  0.12f, 0)
            };

            Quaternion rotation = hitPose.rotation * Quaternion.Euler(90f, 0f, 0f);

            foreach (Vector3 offset in offsets)
            {
                GameObject cible = Instantiate(ciblePrefab, basePos + offset, rotation);
                spawnedObjects.Add(cible);
            }

            ciblesPlaced = true;
        }
    }

    void LaunchBall()
    {
        Vector3 spawnPos = arCamera.transform.position + arCamera.transform.forward * 0.3f;

        GameObject balle = Instantiate(ballePrefab, spawnPos, Quaternion.identity);

        Rigidbody rb = balle.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = arCamera.transform.forward * 5f;
        }

        Destroy(balle, 5f);
        spawnedObjects.Add(balle);
    }

    public void ResetAR()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            Destroy(obj);
        }

        spawnedObjects.Clear();
        ciblesPlaced = false;
    }
}
