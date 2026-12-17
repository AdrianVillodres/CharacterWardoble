using UnityEngine;
using TMPro;

public class SkinSelector : MonoBehaviour
{
    [SerializeField] private SkinData[] skins;
    [SerializeField] private Transform player;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private TMP_Text skinNameText;
    [SerializeField] private GameObject skinsPanel;
    [SerializeField] private GameObject confirmButton;

    private GameObject currentOutfit;
    private bool isConfirmed = false;

    public void SelectSkin(int index)
    {
        // Already confirmed or wrong number: do nothing
        if (isConfirmed)
        {
            return;
        }
        if (index < 0 || index >= skins.Length)
        {
            return;
        }

        // 1. Take off the current outfit
        if (currentOutfit != null)
        {
            currentOutfit.SetActive(false);
            currentOutfit = null;
        }
        // 2. Put on the new outfit (Base has none)
        SkinData skin = skins[index];
        if (skin.outfitName != "")
        {
            currentOutfit = player.Find(skin.outfitName).gameObject;
            currentOutfit.SetActive(true);
        }

        // 3. Update the UI
        skinNameText.text = skin.skinName;
    }

    private void Start()
    {
        SelectSkin(0); // first skin: Base
    }

    public void Confirm()
    {
        isConfirmed = true;
        playerAnimator.SetTrigger("Confirm");

        skinsPanel.SetActive(false);
        confirmButton.SetActive(false);
    }
}



