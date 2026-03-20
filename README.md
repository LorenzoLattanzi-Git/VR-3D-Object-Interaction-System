# Progetto Tirocinio - Unity VR

**Autore:** Lorenzo Lattanzi  
**Progetto:** VR 3D Object Interaction System  
**Svolto presso:** Scuola Normale Superiore - Laboratorio SMART

---

## Contesto e strumenti

Il progetto consiste nella creazione di un **ambiente VR** in cui l’utente può spawnare e interagire con un oggetto 3D locale alla volta, afferrarlo e ruotarlo con le mani virtuali. 

- **Headset VR:** Oculus Quest 2  
- **Game engine:** Unity 3D  
- **Linguaggio:** C# (Visual Studio 2019)  
- **Plugin principali:**  
  - **Oculus Integration** → mani virtuali, OVRGrabbable  
  - **Runtime OBJ Importer (Dummiesman)** → caricamento modelli `.obj` in runtime  
  - **Simple File Browser** → selezione file locali 

---

## Funzionalità principali

- Caricamento modelli `.obj` tramite File Browser in runtime  
- Spawn di **un solo oggetto alla volta** sulla pedana  
- Interazione VR con le mani: afferrare e ruotare liberamente senza spostare l’oggetto  
- Pulsanti UI disponibili:  
  - **Spawn** → apre il File Browser e carica modello selezionato  
  - **Delete** → elimina l’oggetto corrente  
  - **Reset** → ricarica la scena  
- (Opzionale) **Toggle Panel** → se si aggiunge un pannello UI personalizzato, può essere aperto/chiuso con `PanelManager.cs`

---

## Struttura principale del progetto

```
Assets/
├─ Scripts/
│  ├─ Locale/
│  │  ├─ ButtonSpawnLocale.cs    # Gestione spawn, delete e reset
│  │  └─ PanelManager.cs         # Gestione pannelli UI (opzionale, non utilizzato nella scena di default)
├─ Prefabs/                      # Contiene eventuali prefab
3dmodel/                         # File .obj di esempio
ProjectSettings/                 # Configurazioni progetto Unity
Packages/                        # Pacchetti Unity

```
---

## Configurazione e setup

1. Aprire Unity con la versione originale del progetto.  
2. Importare i plugin: Oculus Integration, Runtime OBJ Importer, Runtime File Browser.  
3. Configurare Oculus Quest 2 come dispositivo di test (se disponibile).  

**Nota:** Non aggiornare i plugin per mantenere la compatibilità con gli script.

---

## Collegamento pulsanti UI

- **Spawn:** OnClick() → GameObject con `ButtonSpawnLocale.cs` → `Click()`  
- **Delete:** OnClick() → GameObject con `ButtonSpawnLocale.cs` → `DeleteObj()`  
- **Reset:** OnClick() → GameObject con `ButtonSpawnLocale.cs` → `ResetScene()`  
- (Opzionale) **Toggle Panel:** OnClick() → pannello con `PanelManager.cs` → `TogglePanel()`  

---

## Interazioni VR e componenti degli oggetti

- Tutti gli oggetti spawnati hanno:  
  - SphereCollider → rilevazione mani  
  - Rigidbody (`isKinematic = true`, posizioni bloccate, rotazione libera, no gravità)  
  - OVRGrabbable → afferrabile e ruotabile  
- Solo un oggetto può essere presente in scena alla volta.  

---

## Cartella `3dmodel`

- Contiene modelli `.obj` di esempio da caricare in runtime. 
- È possibile aggiungere nuovi modelli per test.



