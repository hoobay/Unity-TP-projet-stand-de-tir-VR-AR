using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class StandManager : MonoBehaviour
{
    public GameObject ciblePrefab;
    public GameObject ballePrefab;

    public Transform[] cibleSpawns;
    public Transform[] balleSpawns;

    public TextMeshProUGUI scoreText;

    private List<GameObject> cibles = new List<GameObject>();
    private List<GameObject> balles = new List<GameObject>();
    private List<Quaternion> rotationsInitiales = new List<Quaternion>();

    void Start()
    {
        SpawnAll();
    }

    void SpawnAll()
    {
        // Spawn cibles
        foreach (Transform spawn in cibleSpawns)
        {
            GameObject c = Instantiate(ciblePrefab, spawn.position, spawn.rotation);
            cibles.Add(c);
            rotationsInitiales.Add(c.transform.rotation);
        }

        // Spawn balles
        foreach (Transform spawn in balleSpawns)
        {
            GameObject b = Instantiate(ballePrefab, spawn.position, spawn.rotation);
            balles.Add(b);
        }
    }

    void Update()
    {
        int tombees = 0;

        for (int i = 0; i < cibles.Count; i++)
        {
            GameObject cible = cibles[i];

            if (cible != null)
            {
                float angle = Quaternion.Angle(cible.transform.rotation, rotationsInitiales[i]);

                if (angle > 40f)
                {
                    tombees++;
                }
            }
        }

        scoreText.text = "Cibles tombées : " + tombees + " / " + cibles.Count;
    }

    public void ResetGame()
    {
        foreach (GameObject c in cibles)
        {
            if (c != null) Destroy(c);
        }

        foreach (GameObject b in balles)
        {
            if (b != null) Destroy(b);
        }

        cibles.Clear();
        balles.Clear();
        rotationsInitiales.Clear();

        SpawnAll();
    }
}
