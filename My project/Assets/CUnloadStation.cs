using System.Collections.Generic;
using UnityEngine;

public class CUnloadStation : MonoBehaviour
{
    public CTimer mTimer;
    private HashSet<GameObject> countedTanks = new HashSet<GameObject>();

    void Start()
    {
        mTimer = GameObject.Find("Timer").GetComponent<CTimer>();
    }

    void OnTriggerEnter(Collider other)
    {
        GameObject rootObj = other.transform.root.gameObject;

        if (rootObj.CompareTag("tagTank") && !countedTanks.Contains(rootObj))
        {
            countedTanks.Add(rootObj);
            mTimer.AddDeliveredTank();
            Destroy(rootObj, 0.1f);
        }
    }
}