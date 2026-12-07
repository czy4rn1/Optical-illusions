using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState state {get; private set;}

    public int points = 0;
    public int maxPoints = 44;
    public float bestTime = 0f;
    public float PB = 0;

    public List<int> finishedQuestions = new List<int>();

    static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    void Awake()
    {
        if (state == null)
        {
            state = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }
        else Destroy(gameObject);
    }

    public void AddPoint(int type, bool hadBadAnswer)
    {
        if (!finishedQuestions.Contains(type)) {
            finishedQuestions.Add(type);
            points = hadBadAnswer ? points += 1 : points += 2;
        }
    }

    public void Save()
    {
        try
        {
            var data = new SaveData {bestTime = bestTime, PB = PB};
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        } catch(Exception e) {
            Debug.LogError(e);
        }
    }

    public void Load()
    {
        try
        {
            if (!File.Exists(SavePath)) return;
            var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            if (data == null) return;

            bestTime = data.bestTime;
            PB = data.PB;
        } catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    void OnApplicationQuit()
    {
        Save();
    }
}
