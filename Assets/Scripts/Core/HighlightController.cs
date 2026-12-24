
using UnityEngine;
using System.Collections.Generic;

public class HighlightController : MonoBehaviour
{
    public Color highlightColor = Color.yellow;

    private List<Renderer> highlightedRenderers =
        new List<Renderer>();

    private MaterialPropertyBlock block;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    public void HighlightParts(AssemblyPart[] parts)
    {
        ClearHighlights();

        if (parts == null)
            return;

        foreach (AssemblyPart part in parts)
        {
            if (part == null)
                continue;

            Renderer[] renderers =
                part.GetComponentsInChildren<Renderer>();

            foreach (Renderer renderer in renderers)
            {
                block.Clear();

                renderer.GetPropertyBlock(block);

                block.SetColor(
                    "_BaseColor",
                    highlightColor
                );

                block.SetColor(
                    "_Color",
                    highlightColor
                );

                renderer.SetPropertyBlock(block);

                highlightedRenderers.Add(renderer);
            }
        }
    }

    public void ClearHighlights()
    {
        foreach (Renderer renderer in highlightedRenderers)
        {
            if (renderer != null)
                renderer.SetPropertyBlock(null);
        }

        highlightedRenderers.Clear();
    }
}