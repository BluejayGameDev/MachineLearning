
using UnityEngine;

public class RaceFinish : MonoBehaviour
{
    private RaceManager raceManager;

    private bool raceFinished = false;

    public void SetRaceManager(RaceManager manager)
    {
        raceManager = manager;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (raceManager == null || raceFinished)
            return;

        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            Debug.Log("PLAYER REACHED THE FINISH!");

            raceFinished = true;
            raceManager.PlayerFinished();

            return;
        }

        if (collision.CompareTag("AI"))
        {
            Debug.Log("AI REACHED THE FINISH!");

            raceFinished = true;
            raceManager.AIFinished();
        }
    }
}
