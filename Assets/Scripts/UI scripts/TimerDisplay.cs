using UnityEngine;
using TMPro;
using System;

public class TimerDisplay : MonoBehaviour
{
     [Header("UI Component")]
    private float elapsedTime = 0f;
    [SerializeField] private TextMeshProUGUI timeText;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        TimeSpan time = TimeSpan.FromSeconds(elapsedTime);
        timeText.text = time.ToString(@"mm\:ss");
    }
}
