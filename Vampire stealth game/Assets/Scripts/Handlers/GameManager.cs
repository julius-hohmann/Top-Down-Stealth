using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static DayTimeManager DayTimeManager { get; private set; }
    void Awake()
    {
        Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Initialize()
    {
        Instance = this;
        DayTimeManager = GetComponent<DayTimeManager>();
    }
}
