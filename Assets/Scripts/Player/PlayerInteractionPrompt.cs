
using UnityEngine;

public class PlayerInteractionPrompt : MonoBehaviour
{
    [SerializeField] private GameObject ePrompt;

    private void Awake()
    {
        if (ePrompt != null)
            ePrompt.SetActive(false);
    }

    public void ShowPrompt(bool show)
    {
        if (ePrompt != null)
            ePrompt.SetActive(show);
    }
}
