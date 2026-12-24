
using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;

public class AssemblyAnimator : MonoBehaviour
{
    private Sequence currentSequence;


    public void PlayStep(
        AssemblyStepData step,
        Action onComplete
    )
    {
        StopAllAnimations();

        currentSequence = DOTween.Sequence();

        if (step.motions != null)
        {
            foreach (AssemblyMotion motion in step.motions)
            {
                if (motion.part == null)
                    continue;

                Transform target = motion.part.transform;

                if (motion.animatePosition)
                {
                    currentSequence.Join(
                        target.DOLocalMove(
                            motion.targetLocalPosition,
                            motion.duration
                        ).SetEase(GetEase(motion.easing))
                    );
                }

                if (motion.animateRotation)
                {
                    currentSequence.Join(
                        target.DOLocalRotate(
                            motion.targetLocalRotation,
                            motion.duration
                        ).SetEase(GetEase(motion.easing))
                    );
                }

                if (motion.animateScale)
                {
                    currentSequence.Join(
                        target.DOScale(
                            motion.targetLocalScale,
                            motion.duration
                        ).SetEase(GetEase(motion.easing))
                    );
                }
            }
        }

        // Ensure visual-only steps can complete.
        if (currentSequence.Duration() <= 0f)
        {
            currentSequence.AppendInterval(0.05f);
        }

        currentSequence.OnComplete(() =>
        {
            ApplyActiveStates(step);

            currentSequence = null;

            onComplete?.Invoke();
        });
    }

    public void ApplyStepImmediately(
        AssemblyStepData step
    )
    {
        if (step == null || step.motions == null)
            return;

        foreach (AssemblyMotion motion in step.motions)
        {
            if (motion.part == null)
                continue;

            Transform target = motion.part.transform;

            if (motion.animatePosition)
            {
                target.localPosition =
                    motion.targetLocalPosition;
            }

            if (motion.animateRotation)
            {
                target.localRotation =
                    Quaternion.Euler(
                        motion.targetLocalRotation
                    );
            }

            if (motion.animateScale)
            {
                target.localScale =
                    motion.targetLocalScale;
            }

            if (motion.changeActiveState)
            {
                motion.part.gameObject.SetActive(
                    motion.activeAtEnd
                );
            }
        }
    }


    private void ApplyActiveStates(AssemblyStepData step)
    {
        if (step.motions == null)
            return;

        foreach (AssemblyMotion motion in step.motions)
        {
            if (motion.part == null)
                continue;

            if (motion.changeActiveState)
            {
                motion.part.gameObject.SetActive(
                    motion.activeAtEnd
                );
            }
        }
    }

   

    public void StopAllAnimations()
    {
        if (currentSequence != null)
        {
            currentSequence.Kill();

            currentSequence = null;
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
