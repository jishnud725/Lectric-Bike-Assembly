
using UnityEngine;

public enum AssemblyEase
{
    Linear,
    EaseIn,
    EaseOut,
    EaseInOut,
    Bounce,
    Elastic,
    Back
}

[System.Serializable]
public class AssemblyMotion
{
    public AssemblyPart part;

    public bool animatePosition = true;

    public bool animateRotation = false;

    public bool animateScale = false;

    public Vector3 targetLocalPosition;

    public Vector3 targetLocalRotation;

    public Vector3 targetLocalScale = Vector3.one;

    public float duration = 1.5f;

    public AssemblyEase easing = AssemblyEase.EaseInOut;

    public bool changeActiveState;

    public bool activeAtEnd = true;
}


[CreateAssetMenu(
    fileName = "NewAssemblyStep",
    menuName = "Lectric Assembly/Instruction Step"
)]
public class AssemblyStepData : ScriptableObject
{
    [Header("Step Information")]

    public int processNumber;

    public int stepNumber;

    public string processName;

    public string stepTitle;

    [TextArea(3, 8)]
    public string instruction;

    [Header("Reference")]

    public Sprite referenceImage;

    [Header("Camera")]

    public Transform cameraFocus;

    public Vector3 cameraOffset = new Vector3(0, 1, -3);

    public float cameraDuration = 1.5f;

    public AssemblyEase cameraEasing =
        AssemblyEase.EaseInOut;

    [Header("Component Animation")]

    public AssemblyMotion[] motions;

    [Header("Visual Feedback")]

    public AssemblyPart[] highlightedParts;
}
