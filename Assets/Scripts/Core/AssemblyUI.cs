
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class AssemblyUI : MonoBehaviour
{
    [Header("Instruction Information")]

    public TMP_Text processTitle;

    public TMP_Text stepNumber;

    public TMP_Text stepTitle;

    public TMP_Text description;

    public Image referenceImage;

    [Header("Progress")]

    public Slider progressSlider;

    public TMP_Text progressPercentage;

    [Header("Status")]

    public TMP_Text statusText;

    [Header("Panels")]

    public GameObject completionPanel;

    public GameObject emergencyPanel;

    public void UpdateStep(
        AssemblyStepData step,
        int current,
        int total
    )
    {
        processTitle.text = step.processName;

        stepNumber.text =
            "STEP " + current + " / " + total;

        stepTitle.text = step.stepTitle;

        description.text = step.instruction;

        referenceImage.sprite = step.referenceImage;

        referenceImage.enabled =
            step.referenceImage != null;

        statusText.text = "IN PROGRESS";
    }

    public void UpdateProgress(
        int completed,
        int total
    )
    {
        float value = 0f;

        if (total > 0)
        {
            value = (float)completed / total;
        }

        progressSlider.DOKill();

        progressSlider.DOValue(value, 0.3f);

        progressPercentage.text =
            Mathf.RoundToInt(value * 100) + "%";
    }

    public void ShowCompletion()
    {
        completionPanel.SetActive(true);

        completionPanel.transform.localScale =
            Vector3.zero;

        completionPanel.transform
            .DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBack);

        statusText.text = "ASSEMBLY COMPLETED";
    }

    public void HideCompletion()
    {
        completionPanel.SetActive(false);
    }

    public void ShowEmergencyStatus()
    {
        emergencyPanel.SetActive(true);

        statusText.text = "EMERGENCY STOPPED";
    }

    public void HideEmergencyStatus()
    {
        emergencyPanel.SetActive(false);

        statusText.text = "IN PROGRESS";
    }
}