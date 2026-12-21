using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//Esto lleva los datos de todos los objetos que tienen algo que guardar y que cargar,
//ademas de guardar, cargar y conectarse con el FileDataHandler para guardar y cargar en disco
public class DataPersistanceManager : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string fileName = "";
    
    public static DataPersistanceManager Instance { get; private set; }
    [HideInInspector] public GameData gameData = new GameData();
    private List<IDataPersistence> dataPersistenceObjects;
    private FileDataHandler dataHandler;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        dataPersistenceObjects = FindAllDataPersistenceObjects();
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        LoadGame();
    }
    
    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistanceObjects = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistence>();
        return dataPersistanceObjects.ToList();
    }

    public void NewGame()
    {
        gameData = new GameData();
        Debug.Log("New game started.");
    }

    public void SaveGame()
    {
        foreach (var dataPersistenceObject in dataPersistenceObjects)
        {
            dataPersistenceObject.SaveData(ref gameData);
        }
        dataHandler.SaveData(ref gameData);
    }

    public void LoadGame()
    {
        gameData = dataHandler.LoadData();
        
        if (gameData == null)
        {
            Debug.LogError("No game data to load.");
            NewGame();
        }
        foreach (var dataPersistenceObject in dataPersistenceObjects)
        {
            dataPersistenceObject.LoadData(gameData);
        }
    }
}