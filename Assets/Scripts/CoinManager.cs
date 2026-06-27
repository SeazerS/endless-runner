using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;
    public int coinCount = 0;

    void Awake()
    {
        Instance = this;
    }
}
