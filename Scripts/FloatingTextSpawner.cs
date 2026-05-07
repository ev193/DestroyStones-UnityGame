using UnityEngine;

public class FloatingTextSpawner : MonoBehaviour
{
    public static FloatingTextSpawner instance;  // Στατική μεταβλητή για το Singleton Pattern
    public GameObject floatingTextPrefab;  // Το prefab του floating text
    public Canvas uiCanvas;                // Ο Canvas που περιέχει το floating text UI

    private void Awake()
    {
        // Αν η instance δεν είναι ήδη ορισμένη, τη θέτουμε να είναι αυτή η κλάση
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            // Αν υπάρχει ήδη instance, καταστρέφουμε το αντικείμενο για να μην υπάρχει περισσότερο από ένα
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Καλείται όταν σπάει η πέτρα
    /// </summary>
    /// <param name="text">Το κείμενο που θα εμφανιστεί</param>
    /// <param name="worldPosition">Η θέση στον κόσμο (ανάλογα με τη θέση της πέτρας)</param>
    /// <param name="color">Το χρώμα του κειμένου</param>
    public void ShowFloatingText(string text, Vector3 worldPosition, Color color)
    {
        // Μετατροπή world -> screen position
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);

        // Δημιουργία του FloatingText πάνω στον Canvas
        GameObject instance = Instantiate(floatingTextPrefab, uiCanvas.transform);
        instance.transform.position = screenPosition;

        // Ρύθμιση του κειμένου και του χρώματος
        FloatingText ft = instance.GetComponent<FloatingText>();
        ft.SetText(text, color);
    }

    /// <summary>
    /// Καλείται όταν χάσει πέτρα → δείχνει "Miss!" κάτω
    /// </summary>
    public void ShowMissText()
    {
        Vector3 bottomCenter = new Vector3(Screen.width / 2f, 100f, 0f);

        GameObject instance = Instantiate(floatingTextPrefab, uiCanvas.transform);
        instance.transform.position = bottomCenter;

        FloatingText ft = instance.GetComponent<FloatingText>();
        ft.SetText("Miss!", Color.red);
    }
}
