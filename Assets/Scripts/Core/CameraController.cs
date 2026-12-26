
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

[System.Serializable]
public class CameraFocusPoint
{
    public string pointName;
    public Transform pointTransform;
}

public class CameraController : MonoBehaviour
{
    [Header("Camera Reference")]
    public Transform cameraTransform;

    [Header("Camera Focus Points")]
    public List<CameraFocusPoint> focusPoints = new List<CameraFocusPoint>();

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private Tween moveTween;
    private Tween rotateTween;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform != null)
        {
            initialPosition = cameraTransform.position;
            initialRotation = cameraTransform.rotation;
        }
    }

    public Transform GetFocusPoint(string pointName)
    {
        foreach (CameraFocusPoint point in focusPoints)
        {
            if (point.pointName == pointName)
            {
                return point.pointTransform;
            }
        }

        Debug.LogWarning("Camera focus point not found: " + pointName);

        return null;
    }

    public void FocusOnStep(AssemblyStepData step)
    {
        if (step == null)
        {
            return;
        }

        Transform target = GetFocusPoint(step.cameraFocusName);

        if (target == null)
        {
            return;
        }

        FocusOn(
            target,
            step.cameraOffset,
            step.cameraDuration,
            step.cameraEasing
        );
    }

    public void FocusOn(
        Transform target,
        Vector3 offset,
        float duration,
        AssemblyEase easing)
    {
        if (cameraTransform == null || target == null)
        {
            Debug.LogWarning("Camera or target is missing.");
            return;
        }

        StopCameraAnimation();

        Vector3 targetPosition =
            target.position + target.TransformDirection(offset);

        Vector3 direction = target.position - targetPosition;

        if (direction.sqrMagnitude < 0.0001f)
        {
            Debug.LogWarning("Camera target position is too close to focus point.");
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Ease easeType = GetEase(easing);

        moveTween = cameraTransform
            .DOMove(targetPosition, duration)
            .SetEase(easeType);

        rotateTween = cameraTransform
            .DORotateQuaternion(targetRotation, duration)
            .SetEase(easeType);
    }

    public void ResetCamera()
    {
        if (cameraTransform == null)
        {
            return;
        }

        StopCameraAnimation();

        cameraTransform.DOMove(initialPosition, 1.5f)
            .SetEase(Ease.InOutSine);

        cameraTransform.DORotateQuaternion(initialRotation, 1.5f)
            .SetEase(Ease.InOutSine);
    }

    public void StopCameraAnimation()
    {
        if (moveTween != null)
        {
            moveTween.Kill();
            moveTween = null;
        }

        if (rotateTween != null)
        {
            rotateTween.Kill();
            rotateTween = null;
        }
    }

    private Ease GetEase(AssemblyEase easing)
    {
        switch (easing)
        {
            case AssemblyEase.Linear:
                return Ease.Linear;

            case AssemblyEase.EaseIn:
                return Ease.InQuad;

            case AssemblyEase.EaseOut:
                return Ease.OutQuad;

            case AssemblyEase.EaseInOut:
                return Ease.InOutSine;

            case AssemblyEase.Bounce:
                return Ease.OutBounce;

            case AssemblyEase.Elastic:
                return Ease.OutElastic;

            case AssemblyEase.Back:
                return Ease.OutBack;

            default:
                return Ease.InOutSine;
        }
    }
}
