using UnityEngine;
using UnityEngine.InputSystem;

public class FadeManager : MonoBehaviour
{
    [SerializeField] Animator fadeAnimator;
    public void StartFadeOut()
    {
        if (fadeAnimator != null)
        {
            fadeAnimator.SetTrigger("StartFade");
        }
    }
}