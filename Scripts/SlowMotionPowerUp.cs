using UnityEngine;
using System.Collections;

public class SlowMotionPowerUp : MonoBehaviour
{
    public float slowMotionFactor = 0.3f;
    public float duration = 3f;

    public GameObject powerUpText; // Αναφορά στο UI Text του Prefab

    void Start()
    {
        GetComponent<Renderer>().material.color = Color.cyan;

        // Αρχικά, κρύβουμε το μήνυμα
        if (powerUpText != null)
        {
            powerUpText.SetActive(false);
        }
    }

    private void OnMouseDown()
    {
        Debug.Log("PowerUp clicked!");  // Βεβαιώσου ότι το κλικ καταγράφεται

        if (powerUpText != null)
        {
            Debug.Log("Showing text!");
            powerUpText.SetActive(true);
        }

        StartCoroutine(ActivateSlowMotion());
        Destroy(gameObject, duration); // Βάζουμε καθυστέρηση στο destroy
    }


    private IEnumerator ActivateSlowMotion()
    {
        Time.timeScale = slowMotionFactor;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        // Εμφάνιση μηνύματος
        if (powerUpText != null)
        {
            powerUpText.SetActive(true);
        }

        Debug.Log("Slow motion activated!");

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        Debug.Log("Time restored to normal.");

        // Απόκρυψη του μηνύματος
        if (powerUpText != null)
        {
            powerUpText.SetActive(false);
        }
    }
}
