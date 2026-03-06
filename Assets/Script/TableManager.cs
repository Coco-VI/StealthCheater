using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TableManager : MonoBehaviour
{
    public List<GameObject> allTables = new List<GameObject>(); 
    public int copyTableCount = 3;
    public float spawnDistanceBehindChair = 1f;

    void Start()
    {
        SetupTables();
    }

    void SetupTables()
    {
        if (allTables.Count < copyTableCount + 1)
        {
            Debug.LogError("Pas assez de tables assignées !");
            return;
        }

        List<GameObject> shuffled = allTables.OrderBy(x => Random.value).ToList();

        GameObject seatTable = shuffled[0];
        seatTable.GetComponent<PlayerChair>().enabled = true;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 spawnPos = seatTable.transform.position - seatTable.transform.forward * spawnDistanceBehindChair;
            spawnPos.y = player.transform.position.y;
            player.transform.position = spawnPos;
        }

        for (int i = 1; i <= copyTableCount; i++)
        {
            HoldInteractObject hold = shuffled[i].GetComponent<HoldInteractObject>();

            if (hold != null)
            {
                hold.ActivateAsCheatTable();
            }
        }
    }
}