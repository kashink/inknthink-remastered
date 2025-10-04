using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[System.Serializable]
public class GameStoredData
{
    public string currentLevel = "";
    public string currentLevelHalloween = "";
    public bool haveGoldenKey = false;
    public bool haveLilacKey = false;
    public bool haveRedKey = false;
}

public static class Game
{
    public static GameStoredData Save()
    {
        GameStoredData gameStoredData = new GameStoredData();
        gameStoredData.currentLevel = SavedData.currentLevel;
        gameStoredData.currentLevelHalloween = SavedData.currentLevelHalloween;
        gameStoredData.haveGoldenKey = SavedData.collectedKeys.Contains(CollectableKeys.GoldenKey);
        gameStoredData.haveLilacKey = SavedData.collectedKeys.Contains(CollectableKeys.LilacKey);
        gameStoredData.haveRedKey = SavedData.collectedKeys.Contains(CollectableKeys.RedKey);

        return gameStoredData;
    }

    public static void SaveGame()
    {
        GameStoredData save = Save();

        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/gamesave.save");
        bf.Serialize(file, save);
        file.Close();
    }

    public static void LoadGame()
    {
        if (File.Exists(Application.persistentDataPath + "/gamesave.save"))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/gamesave.save", FileMode.Open);
            GameStoredData save = (GameStoredData)bf.Deserialize(file);
            file.Close();

            SavedData.currentLevel = save.currentLevel;
            if (save.currentLevelHalloween != null) SavedData.currentLevelHalloween = save.currentLevelHalloween;

            if (save.haveGoldenKey) SavedData.collectedKeys.Add(CollectableKeys.GoldenKey);
            if (save.haveLilacKey) SavedData.collectedKeys.Add(CollectableKeys.LilacKey);
            if (save.haveRedKey) SavedData.collectedKeys.Add(CollectableKeys.RedKey);
        }
    }
}