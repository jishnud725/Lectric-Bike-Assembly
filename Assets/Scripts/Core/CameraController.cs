

using UnityEngine;
using DG.Tweening;

public class CameraController : MonoBehaviour
{
    public Camera mainCamera;

    private Vector3 initialPosition;

    private Quaternion initialRotation;

    private Tween positionTween;

    private Tween rotationTween;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        initialPosition =
            mainCamera.transform.position;

        initialRotation =
            mainCamera.transform.rotation;
    }

    public void FocusOnStep(AssemblyStepData step)
    {
        if (step == null || step.cameraFocus == null)
            return;

        positionTween?.Kill();
        rotationTween?.Kill();

        Vector3 targetPosition =
            step.cameraFocus.position +
            step.cameraFocus.TransformDirection(
                step.cameraOffset
            );

        Quaternion targetRotation =
            Quaternion.LookRotation(
                step.cameraFocus.position -
                targetPosition
            );

        positionTween = mainCamera.transform
            .DOMove(targetPosition, step.cameraDuration)
            .SetEase(GetEase(step.cameraEasing));

        rotationTween = mainCamera.transform
            .DORotateQuaternion(
                targetRotation,
                step.cameraDuration
            )
            .SetEase(GetEase(step.cameraEasing));
    }

    public void ResetCamera()
    {
        positionTween?.Kill();
        rotationTween?.Kill();

        positionTween = mainCamera.transform
            .DOMove(initialPosition, 1f)
            .SetEase(Ease.InOutSine);

        rotationTween = mainCamera.transform
            .DORotateQuaternion(initialRotation, 1f)
            .SetEase(Ease.InOutSine);
    }

    public void StopCamera()
    {
        positionTween?.Kill();
        rotationTween?.Kill();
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
