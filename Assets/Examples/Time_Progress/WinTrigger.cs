using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    public Time_Progress_Manager timeProgressManager;

    void OnTriggerEnter2D()
    {
        timeProgressManager.WinScreen();
    }

}