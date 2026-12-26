
using UnityEngine;
using System.Collections.Generic;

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
    [Header("Part Reference")]
    public string partName;

    [Header("Animation Settings")]
    public bool animatePosition = true;
    public bool animateRotation = false;
    public bool animateScale = false;

    [Header("Target Transform")]
    public Vector3 targetLocalPosition;
    public Vector3 targetLocalRotation;
    public Vector3 targetLocalScale = Vector3.one;

    [Header("Tween Settings")]
    public float duration = 1.5f;
    public AssemblyEase easing = AssemblyEase.EaseInOut;

    [Header("Active State")]
    public bool changeActiveState;
    public bool activeAtEnd = true;
}

[CreateAssetMenu(
    fileName = "NewAssemblyStep",
    menuName = "Lectric XP4/Assembly Step"
)]
public class AssemblyStepData : ScriptableObject
{
    [Header("Step Information")]
    public int processNumber;
    public int stepNumber;
    public string processName;
    public string stepTitle;

    [TextArea(3, 6)]
    public string instruction;

    public Sprite referenceImage;

    [Header("Camera Settings")]
    public string cameraFocusName;

    public Vector3 cameraOffset = new Vector3(0f, 1f, -3f);

    public float cameraDuration = 1.5f;

    public AssemblyEase cameraEasing = AssemblyEase.EaseInOut;

    [Header("Highlighted Parts")]
    public List<string> highlightedPartNames = new List<string>();

    [Header("Part Animations")]
    public List<AssemblyMotion> motions = new List<AssemblyMotion>();
}
