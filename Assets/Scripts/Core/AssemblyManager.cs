
using UnityEngine;
using System.Collections.Generic;
using System;

public class AssemblyManager : MonoBehaviour
{
    [Header("Assembly Instructions")]
    public List<AssemblyStepData> steps =
        new List<AssemblyStepData>();

    [Header("Components")]
    public List<AssemblyPart> allParts =
        new List<AssemblyPart>();

    [Header("References")]
    public AssemblyAnimator animator;

    public CameraController cameraController;

    public HighlightController highlightController;

    public AssemblyUI assemblyUI;

    public AssemblySaveSystem saveSystem;

    [Header("Settings")]
    public bool loadSavedProgress = true;

    public int CurrentStep { get; private set; }

    public int CompletedSteps { get; private set; }

    public bool IsAnimating { get; private set; }

    public bool IsEmergencyStopped { get; private set; }

    private void Start()
    {
        CurrentStep = 0;
        CompletedSteps = 0;

        if (loadSavedProgress)
        {
            LoadProgress();
        }

        RestoreMachineState();

        if (CurrentStep >= steps.Count)
        {
            assemblyUI.ShowCompletion();
        }
        else
        {
            ShowCurrentStep();
        }

        UpdateProgress();
    }

    public void NextStep()
    {
        if (IsAnimating || IsEmergencyStopped)
            return;

        if (CurrentStep >= steps.Count)
            return;

        AssemblyStepData step = steps[CurrentStep];

        if (step == null)
            return;

        IsAnimating = true;

        highlightController.HighlightParts(
            step.highlightedParts
        );

        cameraController.FocusOnStep(step);

        animator.PlayStep(step, () =>
        {
            IsAnimating = false;

            highlightController.ClearHighlights();

            CompletedSteps = CurrentStep + 1;

            CurrentStep++;

            SaveProgress();

            UpdateProgress();

            if (CurrentStep >= steps.Count)
            {
                assemblyUI.ShowCompletion();
            }
            else
            {
                ShowCurrentStep();
            }
        });
    }

    public void PreviousStep()
    {
        if (IsAnimating || IsEmergencyStopped)
            return;

        if (CurrentStep <= 0)
            return;

        CurrentStep--;

        CompletedSteps = CurrentStep;

        RestoreMachineState();

        ShowCurrentStep();

        SaveProgress();

        UpdateProgress();
    }

    public void JumpToStep(int index)
    {
        if (IsAnimating || IsEmergencyStopped)
            return;

        if (index < 0 || index >= steps.Count)
            return;

        CurrentStep = index;

        CompletedSteps = index;

        RestoreMachineState();

        ShowCurrentStep();

        SaveProgress();

        UpdateProgress();
    }

    private void RestoreMachineState()
    {
        animator.StopAllAnimations();

        cameraController.StopCamera();

        highlightController.ClearHighlights();

        IsAnimating = false;

        foreach (AssemblyPart part in allParts)
        {
            if (part != null)
                part.ResetPart();
        }

        for (int i = 0; i < CurrentStep; i++)
        {
            AssemblyStepData step = steps[i];

            if (step != null)
                animator.ApplyStepImmediately(step);
        }
    }

    private void ShowCurrentStep()
    {
        if (CurrentStep >= steps.Count)
        {
            assemblyUI.ShowCompletion();
            return;
        }

        AssemblyStepData step = steps[CurrentStep];

        if (step == null)
            return;

        assemblyUI.UpdateStep(
            step,
            CurrentStep + 1,
            steps.Count
        );

        cameraController.FocusOnStep(step);

        highlightController.HighlightParts(
            step.highlightedParts
        );
    }

    public void EmergencyStop()
    {
        if (IsEmergencyStopped)
            return;

        IsEmergencyStopped = true;

        animator.StopAllAnimations();

        cameraController.StopCamera();

        IsAnimating = false;

        CurrentStep = CompletedSteps;

        RestoreMachineState();

        assemblyUI.ShowEmergencyStatus();

        SaveProgress();
    }

    public void ResumeAssembly()
    {
        if (!IsEmergencyStopped)
            return;

        IsEmergencyStopped = false;

        assemblyUI.HideEmergencyStatus();

        ShowCurrentStep();
    }

    public void ResetAssembly()
    {
        animator.StopAllAnimations();

        cameraController.StopCamera();

        highlightController.ClearHighlights();

        IsAnimating = false;

        IsEmergencyStopped = false;

        CurrentStep = 0;

        CompletedSteps = 0;

        foreach (AssemblyPart part in allParts)
        {
            if (part != null)
                part.ResetPart();
        }

        cameraController.ResetCamera();

        saveSystem.DeleteProgress();

        assemblyUI.HideCompletion();

        ShowCurrentStep();

        UpdateProgress();
    }

    private void UpdateProgress()
    {
        assemblyUI.UpdateProgress(
            CompletedSteps,
            steps.Count
        );
    }

    public void SaveProgress()
    {
        saveSystem.SaveProgress(
            CurrentStep,
            CompletedSteps
        );
    }

    public void LoadProgress()
    {
        AssemblySaveData data =
            saveSystem.LoadProgress();

        if (data == null)
            return;

        CurrentStep = Mathf.Clamp(
            data.currentStep,
            0,
            steps.Count
        );

        CompletedSteps = Mathf.Clamp(
            data.completedSteps,
            0,
            steps.Count
        );

        // Keep progress and step index consistent.
        CurrentStep = CompletedSteps;
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            SaveProgress();
    }

    private void OnApplicationQuit()
    {
        SaveProgress();
    }
}