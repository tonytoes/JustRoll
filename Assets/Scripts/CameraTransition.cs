using UnityEngine;

public class CameraTransition : MonoBehaviour
{
    [SerializeField] Animator zoomAnimator;   
    [SerializeField] GameObject pressStartUI;
    [SerializeField] Camera cameraA;
    [SerializeField] Camera cameraB;

    private bool canPressStart = false;

    void Start()
    {
        pressStartUI.SetActive(false);
        cameraA.enabled = true;
        cameraB.enabled = false;
    }

    void Update()
    {
        if (!canPressStart && zoomAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
        {
            canPressStart = true;
            pressStartUI.SetActive(true);
        }

        if (canPressStart && Input.anyKeyDown)
        {
            SwitchToMenuCamera();
        }
    }

    void SwitchToMenuCamera()
    {
        cameraA.enabled = false;
        cameraB.enabled = true;
        pressStartUI.SetActive(false);
    }
}
