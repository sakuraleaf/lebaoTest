using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonPressAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (anim != null)
            anim.SetBool("Pressed", true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (anim != null)
            anim.SetBool("Pressed", false);
    }
}