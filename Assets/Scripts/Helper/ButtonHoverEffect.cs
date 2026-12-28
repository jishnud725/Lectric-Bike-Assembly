
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI buttonText;

    public float scaleMultiplier = 1.1f;
    public float animationSpeed = 10f;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private bool isHovered = false;

    private void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;

        if(buttonText != null)
        {
            buttonText.gameObject.SetActive(false);
        }       
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * animationSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;

        targetScale = originalScale * scaleMultiplier;

        if (buttonText != null)
        {
            buttonText.gameObject.SetActive(true);
        }   
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        targetScale = originalScale;

        if (buttonText != null)
        {
            buttonText.gameObject.SetActive(false);
        }    
    }
}
