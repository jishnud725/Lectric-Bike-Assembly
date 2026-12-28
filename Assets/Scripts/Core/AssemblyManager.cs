
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;

public class AssemblyManager : MonoBehaviour
{
    [Header("Assembly Steps")]
    public List<AssemblyStepData> steps = new List<AssemblyStepData>();

    [Header("Bike Parts")]
    public List<AssemblyPart> allParts = new List<AssemblyPart>();

    [Header("Required Controllers")]
    public AssemblyAnimator assemblyAnimator;
    public CameraController cameraController;
    public HighlightController highlightController;

    [Header("Instruction UI")]
    public TMP_Text processNameText;
    //public TMP_Text stepNumberText;
    public TMP_Text stepTitleText;
    public TMP_Text instructionText;
    public Image referenceImage;

    [Header("Progress UI")]
    public Slider progressSlider;
    public TMP_Text progressText;

    [Header("Navigation Buttons")]
    public Button previousButton;
    public Button nextButton;

    [Header("Panels")]
    public GameObject completionPanel;
    public GameObject emergencyPanel;

    [Header("Save Settings")]
    public bool loadSavedProgress = true;

    private int currentStep = 0;
    private int completedSteps = 0;

    private bool isAnimating = false;
    private bool isEmergencyStopped = false;

    private string savePath;

    public int CurrentStep { get { return currentStep; } }
    public int CompletedSteps { get { return completedSteps; } }
    public bool IsAnimating { get { return isAnimating; } }
    public bool IsEmergencyStopped { get { return isEmergencyStopped; } }

    [System.Serializable]
    private class AssemblyProgressData
    {
        public int currentStep;
        public int completedSteps;
    }

    private void Awake()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            "LectricXP4Progress.json"
        );
    }

    private void Start()
    {
        if (loadSavedProgress)
        {
            LoadProgress();
        }

        currentStep = completedSteps;
        RestoreMachineState();
        ShowCurrentStep();
    }

    // FIND A BIKE PART USING ITS NAME

    private AssemblyPart GetPartByName(string partName)
    {
        foreach (AssemblyPart part in allParts)
        {
            if (part != null && part.gameObject.name == partName)
            {
                return part;
            }
        }

        Debug.LogWarning("Assembly part not found: " + partName);
        return null;
    }

    // GET ALL HIGHLIGHTED PARTS FOR CURRENT STEP

    private AssemblyPart[] GetHighlightedParts(AssemblyStepData step)
    {
        List<AssemblyPart> parts = new List<AssemblyPart>();

        foreach (string partName in step.highlightedPartNames)
        {
            AssemblyPart part = GetPartByName(partName);

            if (part != null)
            {
                parts.Add(part);
            }
        }

        return parts.ToArray();
    }

    public void NextStep()
    {
        if (isAnimating || isEmergencyStopped)
            return;

        if (currentStep >= steps.Count)
        {
            ShowCompletion();
            return;
        }

        AssemblyStepData step = steps[currentStep];

        if (step == null)
            return;

        isAnimating = true;

        if (highlightController != null)
        {
            highlightController.HighlightParts(GetHighlightedParts(step));
        }

        if (cameraController != null)
        {
            cameraController.FocusOnStep(step);
        }

        if (assemblyAnimator != null)
        {
            assemblyAnimator.PlayStep(step, OnStepAnimationComplete);
        }
        else
        {
            OnStepAnimationComplete();
        }
    }

    private void OnStepAnimationComplete()
    {
        if (isEmergencyStopped)
            return;

        completedSteps = currentStep + 1;
        currentStep = completedSteps;

        isAnimating = false;

        SaveProgress();
        ShowCurrentStep();
    }

    public void PreviousStep()
    {
        if (isAnimating || isEmergencyStopped || completedSteps <= 0)
            return;

        completedSteps--;
        currentStep = completedSteps;

        RestoreMachineState();
        ShowCurrentStep();
        SaveProgress();
    }

    public void JumpToStep(int index)
    {
        if (isAnimating || isEmergencyStopped)
            return;

        if (index < 0 || index >= steps.Count)
            return;

        currentStep = index;
        completedSteps = index;

        RestoreMachineState();
        ShowCurrentStep();
        SaveProgress();
    }

    private void RestoreMachineState()
    {
        if (assemblyAnimator != null)
            assemblyAnimator.StopAllAnimations();

        if (cameraController != null)
            cameraController.StopCameraAnimation();

        if (highlightController != null)
            highlightController.ClearHighlights();

        isAnimating = false;

        foreach (AssemblyPart part in allParts)
        {
            if (part != null)
                part.ResetPart();
        }

        for (int i = 0; i < completedSteps; i++)
        {
            if (steps[i] != null && assemblyAnimator != null)
                assemblyAnimator.ApplyStepImmediately(steps[i]);
        }
    }

    public void EmergencyStop()
    {
        if (isEmergencyStopped)
            return;

        isEmergencyStopped = true;

        if (assemblyAnimator != null)
            assemblyAnimator.StopAllAnimations();

        if (cameraController != null)
            cameraController.StopCameraAnimation();

        isAnimating = false;

        RestoreMachineState();

        isEmergencyStopped = true;

        if (emergencyPanel != null)
            emergencyPanel.SetActive(true);

        SaveProgress();
    }

    public void ResumeAssembly()
    {
        isEmergencyStopped = false;

        if (emergencyPanel != null)
            emergencyPanel.SetActive(false);

        ShowCurrentStep();
    }

    public void ResetAssembly()
    {
        if (assemblyAnimator != null)
            assemblyAnimator.StopAllAnimations();

        if (cameraController != null)
        {
            cameraController.StopCameraAnimation();
            cameraController.ResetCamera();
        }

        if (highlightController != null)
            highlightController.ClearHighlights();

        currentStep = 0;
        completedSteps = 0;

        isAnimating = false;
        isEmergencyStopped = false;

        RestoreMachineState();

        if (emergencyPanel != null)
            emergencyPanel.SetActive(false);

        if (completionPanel != null)
            completionPanel.SetActive(false);

        DeleteSavedProgress();
        ShowCurrentStep();
    }

    private void ShowCurrentStep()
    {
        if (steps.Count == 0)
            return;

        if (currentStep >= steps.Count)
        {
            ShowCompletion();
            return;
        }

        AssemblyStepData step = steps[currentStep];

        if (step == null)
            return;

        if (processNameText != null)
            processNameText.text = step.processName;

        //if (stepNumberText != null)
            //stepNumberText.text = "Step " + step.stepNumber;

        if (stepTitleText != null)
            stepTitleText.text = step.stepTitle;

        if (instructionText != null)
            instructionText.text = step.instruction;

        if (referenceImage != null)
        {
            referenceImage.sprite = step.referenceImage;
            referenceImage.enabled = step.referenceImage != null;
        }

        UpdateProgressUI();

        if (previousButton != null)
            previousButton.interactable = completedSteps > 0;

        if (nextButton != null)
            nextButton.interactable = !isEmergencyStopped;

        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (emergencyPanel != null && !isEmergencyStopped)
            emergencyPanel.SetActive(false);
    }

    private void UpdateProgressUI()
    {
        if (progressSlider != null)
        {
            progressSlider.maxValue = steps.Count;
            progressSlider.value = completedSteps;
        }

        if (progressText != null)
            progressText.text = completedSteps + " / " + steps.Count + " Completed";
    }

    private void ShowCompletion()
    {
        currentStep = steps.Count;
        completedSteps = steps.Count;
        isAnimating = false;

        UpdateProgressUI();

        if (completionPanel != null)
            completionPanel.SetActive(true);

        if (nextButton != null)
            nextButton.interactable = false;

        SaveProgress();
    }

    public void SaveProgress()
    {
        AssemblyProgressData data = new AssemblyProgressData();

        data.currentStep = currentStep;
        data.completedSteps = completedSteps;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public void LoadProgress()
    {
        if (!File.Exists(savePath))
        {
            currentStep = 0;
            completedSteps = 0;
            return;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            AssemblyProgressData data =
                JsonUtility.FromJson<AssemblyProgressData>(json);

            if (data != null)
            {
                completedSteps = Mathf.Clamp(
                    data.completedSteps, 0, steps.Count
                );

                currentStep = completedSteps;
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Failed to load assembly progress: " + exception.Message);
            currentStep = 0;
            completedSteps = 0;
        }
    }

    private void DeleteSavedProgress()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
            SaveProgress();
    }

    private void OnApplicationQuit()
    {
        SaveProgress();
    }

    public void Quit()
    {
        Application.Quit();
    }

    // For testing
    public void DeleteJSONSavedProgress()
{
    string path = Application.persistentDataPath
                  + "/AssemblyProgress.json";

    if (System.IO.File.Exists(path))
    {
        System.IO.File.Delete(path);
        Debug.Log("Assembly progress deleted: " + path);
    }
    else
    {
        Debug.Log("No saved progress found.");
    }
}
}
