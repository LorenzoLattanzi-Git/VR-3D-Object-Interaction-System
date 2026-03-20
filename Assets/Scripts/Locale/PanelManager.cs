using UnityEngine;

// Gestione pannelli UI
public class PanelManager : MonoBehaviour
{
    [SerializeField] private GameObject panel;  // Il pannello da controllare

    // Toggle manuale: apre se chiuso, chiude se aperto
    public void TogglePanel()
    {
        if (panel == null)
        {
            Debug.LogWarning("Panel not assigned.");
            return;
        }

        panel.SetActive(!panel.activeSelf);
    }

    // Apri panel direttamente
    public void OpenPanel()
    {
        if (panel != null) panel.SetActive(true);
    }

    // Chiudi panel direttamente
    public void ClosePanel()
    {
        if (panel != null) panel.SetActive(false);
    }

    // Chiamata dopo lo spawn di un oggetto per chiudere automaticamente il pannello
    public void ClosePanelAfterSpawn()
    {
        ClosePanel();
    }

    // Funzione da collegare al pulsante "X" del pannello
    public void ClosePanelWithX()
    {
        ClosePanel();
    }
}