
using UnityEngine;
using System;
using System.Collections.Generic;
using DG.Tweening;

public class AssemblyAnimator : MonoBehaviour
{
    private Sequence currentSequence;

    private AssemblyPart GetPartByName(string partName)
    {
        AssemblyPart[] parts = FindObjectsByType<AssemblyPart>(
            FindObjectsSortMode.None
        );

        foreach (AssemblyPart part in parts)
        {
            if (part != null && part.gameObject.name == partName)
            {
                return part;
            }
        }

        Debug.LogWarning("Assembly Part not found: " + partName);
        return null;
    }

    public void PlayStep(
        AssemblyStepData step,
        Action onComplete
    )
    {
        StopAllAnimations();

        if (step == null)
        {
            Debug.LogWarning("Assembly Step is missing.");
            onComplete?.Invoke();
            return;
        }

        currentSequence = DOTween.Sequence();

        foreach (AssemblyMotion motion in step.motions)
        {
            if (motion == null || string.IsNullOrEmpty(motion.partName))
                continue;

            AssemblyPart part = GetPartByName(motion.partName);

            if (part == null)
                continue;

            Transform partTransform = part.transform;

            Ease ease = GetEase(motion.easing);

            if (motion.animatePosition)
            {
                currentSequence.Join(
                    partTransform
                    .DOLocalMove(
                        motion.targetLocalPosition,
                        motion.duration
                    )
                    .SetEase(ease)
                );
            }

            if (motion.animateRotation)
            {
                currentSequence.Join(
                    partTransform
                    .DOLocalRotate(
                        motion.targetLocalRotation,
                        motion.duration
                    )
                    .SetEase(ease)
                );
            }

            if (motion.animateScale)
            {
                currentSequence.Join(
                    partTransform
                    .DOScale(
                        motion.targetLocalScale,
                        motion.duration
                    )
                    .SetEase(ease)
                );
            }

            if (motion.changeActiveState)
            {
                currentSequence.AppendCallback(
                    () =>
                    {
                        part.gameObject.SetActive(
                            motion.activeAtEnd
                        );
                    }
                );
            }
        }

        if (currentSequence == null)
        {
            onComplete?.Invoke();
            return;
        }

        currentSequence.OnComplete(() =>
        {
            onComplete?.Invoke();
        });

        currentSequence.Play();
    }

    public void ApplyStepImmediately(AssemblyStepData step)
    {
        if (step == null)
            return;

        foreach (AssemblyMotion motion in step.motions)
        {
            if (motion == null || string.IsNullOrEmpty(motion.partName))
                continue;

            AssemblyPart part = GetPartByName(motion.partName);

            if (part == null)
                continue;

            Transform partTransform = part.transform;

            if (motion.animatePosition)
            {
                partTransform.localPosition =
                    motion.targetLocalPosition;
            }

            if (motion.animateRotation)
            {
                partTransform.localEulerAngles =
                    motion.targetLocalRotation;
            }

            if (motion.animateScale)
            {
                partTransform.localScale =
                    motion.targetLocalScale;
            }

            if (motion.changeActiveState)
            {
                part.gameObject.SetActive(motion.activeAtEnd);
            }
        }
    }

    public void StopAllAnimations()
    {
        if (currentSequence != null && currentSequence.IsActive())
        {
            currentSequence.Kill();
            currentSequence = null;
        }

        DOTween.Kill(this);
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
                return Ease.InOutQuad;

            case AssemblyEase.Bounce:
                return Ease.OutBounce;

            case AssemblyEase.Elastic:
                return Ease.OutElastic;

            case AssemblyEase.Back:
                return Ease.OutBack;

            default:
                return Ease.InOutQuad;
        }
    }
}
