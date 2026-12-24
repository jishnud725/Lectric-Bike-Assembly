
using UnityEngine;
using System.IO;

public class AssemblySaveSystem : MonoBehaviour
{
    private string savePath;

    private void Awake()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            "LectricAssemblyProgress.json"
        );
    }

    public void SaveProgress(
        int currentStep,
        int completedSteps
    )
    {
        AssemblySaveData data =
            new AssemblySaveData();

        data.currentStep = currentStep;

        data.completedSteps = completedSteps;

        string json =
            JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Assembly progress saved.");
    }

    public AssemblySaveData LoadProgress()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No saved progress found.");

            return null;
        }

        string json = File.ReadAllText(savePath);

        AssemblySaveData data =
            JsonUtility.FromJson<AssemblySaveData>(json);

        Debug.Log("Assembly progress restored.");

        return data;
    }

    public void DeleteProgress()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }

        Debug.Log("Assembly progress cleared.");
    }
}