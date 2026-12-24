
using UnityEngine;

public class AssemblyPart : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;

    private bool initialActiveState;

    private void Awake()
    {
        SaveInitialState();
    }

    public void SaveInitialState()
    {
        initialPosition = transform.localPosition;

        initialRotation = transform.localRotation;

        initialScale = transform.localScale;

        initialActiveState = gameObject.activeSelf;
    }

    public void ResetPart()
    {
        transform.localPosition = initialPosition;

        transform.localRotation = initialRotation;

        transform.localScale = initialScale;

        gameObject.SetActive(initialActiveState);
    }

    public void ApplyState(
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        bool active
    )
    {
        transform.localPosition = position;

        transform.localRotation =
            Quaternion.Euler(rotation);

        transform.localScale = scale;

        gameObject.SetActive(active);
    }

    public Vector3 GetInitialPosition()
    {
        return initialPosition;
    }

    public Quaternion GetInitialRotation()
    {
        return initialRotation;
    }

    public Vector3 GetInitialScale()
    {
        return initialScale;
    }

    public bool GetInitialActiveState()
    {
        return initialActiveState;
    }
}
