//Interfaz que implementan los objetos que quieran guardar o cargar cosas

public interface IDataPersistence
{
    void SaveData(ref GameData data);
    void LoadData(GameData data);
}