
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AssemblyStepButton : MonoBehaviour
{
    public Button button;

    public TMP_Text stepText;

    public void Setup(
        int number,
        string title,
        AssemblyManager manager
    )
    {
        stepText.text =
            number + ". " + title;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            manager.JumpToStep(number - 1);
        });
    }
}