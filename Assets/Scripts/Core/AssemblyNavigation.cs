
using UnityEngine;

public class AssemblyNavigation : MonoBehaviour
{
    public AssemblyManager manager;

    public GameObject stepButtonPrefab;

    public Transform buttonContainer;

    private void Start()
    {
        GenerateButtons();
    }

    private void GenerateButtons()
    {
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < manager.steps.Count; i++)
        {
            AssemblyStepData step = manager.steps[i];

            GameObject buttonObject =
                Instantiate(
                    stepButtonPrefab,
                    buttonContainer
                );

            AssemblyStepButton button =
                buttonObject.GetComponent<AssemblyStepButton>();

            button.Setup(
                i + 1,
                step.stepTitle,
                manager
            );
        }
    }
}