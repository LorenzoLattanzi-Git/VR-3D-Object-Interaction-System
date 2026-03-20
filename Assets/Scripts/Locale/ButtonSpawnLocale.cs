using System.Collections;
using UnityEngine;
using SimpleFileBrowser;   // File Browser plugin
using Dummiesman;          // Runtime OBJ Importer
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Script principale per spawnare modelli 3D locali in VR
public class ButtonSpawnLocale : MonoBehaviour
{
    public GameObject loadedObject;         // Oggetto 3D caricato
    public Button Delete;                   // Pulsante Delete collegato
    public PanelManager panelManager;       // Riferimento al PanelManager

    private bool isFileBrowserOpen = false; // tiene traccia se il File Browser è aperto


    void Start()
    {
        if (Delete != null)
        {
            // Collega il pulsante Delete
            Delete.onClick.AddListener(DeleteObj);
        }
        else
        Debug.LogWarning("Delete button non assegnato nell'Inspector");
    }

    // --- Funzione che apre il File Browser ---
    public void Click()
    {
        if (isFileBrowserOpen)
        {
            // Se il File Browser è già aperto, lo chiudi
            FileBrowser.HideDialog(); // funzione del plugin
            isFileBrowserOpen = false;
            Debug.Log("File Browser chiuso tramite Spawn button");
        }
        else
        {
            // Opzionale: chiama panelManager solo se vuoi usare il tuo panel UI
            if (panelManager != null)
            {
                panelManager.TogglePanel();
            }

            // Imposta i filtri e quick link
            FileBrowser.SetFilters(true,
                new FileBrowser.Filter("3dModel", ".obj"),
                new FileBrowser.Filter("Images", ".jpg", ".png")
            );
            FileBrowser.SetExcludedExtensions(".lnk", ".tmp", ".zip", ".rar", ".exe");
            FileBrowser.AddQuickLink("3dModel", Application.persistentDataPath, null);

            // Avvia la Coroutine per caricare l'oggetto
            StartCoroutine(ShowLoadDialogCoroutine());
        }
    }

    // --- Coroutine per caricamento file ---
    private IEnumerator ShowLoadDialogCoroutine()
    {
        isFileBrowserOpen = true; // File Browser aperto

        Debug.Log("File Browser aperto");

        // Se esiste già un oggetto, NON spawnare un nuovo oggetto
        if (loadedObject != null)
        {
            Debug.Log("Oggetto già presente in scena");
            yield break;
        }

        // Attende selezione file
        yield return FileBrowser.WaitForLoadDialog(
            FileBrowser.PickMode.Files,
            false,
            null, null,
            "Seleziona un modello .obj",
            "Carica"
        );

        // File Browser chiuso, anche se premi Cancel/X
        isFileBrowserOpen = false; 
        Debug.Log("File Browser chiuso dopo Coroutine (Cancel o file selezionato)");

        //Il plugin SimpleFileBrowser richiede la versione corretta del namespace e della coroutine. Controllare versione
        if (FileBrowser.Success && FileBrowser.Result.Length > 0)
        {
            string filePath = FileBrowser.Result[0];

        
            // capire se il problema è il percorso o il caricamento.
            // Stampa in console il percorso del file selezionato
            Debug.Log("File selezionato: " + filePath);


            // Intercettare eventuali errori
            try
            {
                // Carica direttamente dal percorso selezionato
                loadedObject = new OBJLoader().Load(filePath);
                Debug.Log("Modello caricato correttamente.");
            }
            catch (System.Exception e)
            {
            Debug.LogError("Errore nel caricamento del modello OBJ: " + e.Message);
            yield break; // esce senza spawnare l'oggetto
            }

            
            //spawn point
            loadedObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            loadedObject.transform.position = new Vector3(-10, 1, 20);

            // Collider per interazione VR
            //SphereCollider collider = loadedObject.AddComponent<SphereCollider>();
            //collider.isTrigger = true;
            // valori di prova
            //collider.radius = 5f;
            //collider.center = new Vector3(0, 3, 0);

            // Ottiene tutti i Renderer presenti nell'oggetto e nei suoi figli
            Renderer[] renderers = loadedObject.GetComponentsInChildren<Renderer>();

            // Controllo di sicurezza: se non ci sono renderer, esce ed evita errori
            if (renderers.Length > 0)
            {   
                // Inizializza i bounds usando il primo renderer trovato
                Bounds bounds = renderers[0].bounds;

                // Espande i bounds per includere tutti i renderer dell'oggetto
                foreach (Renderer r in renderers)
                {
                    // ingloba ogni mesh nel bounding box totale
                    bounds.Encapsulate(r.bounds);
                }

                // Aggiunge un SphereCollider all'oggetto caricato
                SphereCollider collider = loadedObject.AddComponent<SphereCollider>();
                // Converte il centro dei bounds da coordinate globali a locali
                collider.center = loadedObject.transform.InverseTransformPoint(bounds.center);
                // Imposta il raggio del collider in base alla dimensione dell'oggetto
                collider.radius = bounds.extents.magnitude;
                // Imposta il collider come trigger
                collider.isTrigger = true;
            }
            else
            {
                Debug.LogWarning("Nessun renderer trovato sull'oggetto caricato");
            }



            // Rigidbody necessario per OVRGrabbable
            Rigidbody rb = loadedObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;  // necessario per afferrare in VR
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionX 
                           | RigidbodyConstraints.FreezePositionY 
                           | RigidbodyConstraints.FreezePositionZ;
            // rotazione libera per poter ruotare l’oggetto

            // Permette afferramento VR
            loadedObject.AddComponent<OVRGrabbable>();

            // Chiudi automaticamente il panel dopo lo spawn
            if (panelManager != null)
            {
                panelManager.ClosePanelAfterSpawn();
            }
        }
    }

    // --- Delete ---
    public void DeleteObj()
    {
        if (loadedObject != null)
        {
            Destroy(loadedObject);
            loadedObject = null;
            Debug.Log("Oggetto eliminato");
        }
    }

    // --- Reset scena ---
    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}