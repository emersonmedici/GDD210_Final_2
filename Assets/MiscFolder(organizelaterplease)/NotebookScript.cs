using System.Collections.Generic;   // for List
using TMPro;                         // for TMP_Text
using UnityEngine;
using UnityEngine.UI;                // for Image and Button

public class NotebookScript : MonoBehaviour
{
    [SerializeField] GameManagerScript gameManager;

    [Header("Panels")]
    [SerializeField] GameObject notebookPanel;   // the Notebook object
    [SerializeField] GameObject indexPage;
    [SerializeField] GameObject spreadPage;

    [Header("Index page")]
    [SerializeField] List<Button> patronButtons; // same order as the patrons list
    [SerializeField] List<Image> patronImages;   // drag the same three buttons in again

    [Header("Spread page")]
    [SerializeField] Image spreadPortrait;

    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text causeOfDeathText;

    // methods go below: Open(), Close(), ShowIndex(), OpenSpread(int i)

    public void Open()
    {
        Debug.Log("Notebook Open() called");
        notebookPanel.SetActive(true);
        ShowIndex();   // always open on the index page, freshly updated
    }

    public void Close()
    {
        notebookPanel.SetActive(false);
    }

    public void ShowIndex()
    {
        indexPage.SetActive(true);
        spreadPage.SetActive(false);

        for (int i = 0; i < patronButtons.Count; i++)
        {
            Patron p = gameManager.Patrons[i];
            bool unlocked = p.nightsCompleted >= 1;

            patronButtons[i].interactable = unlocked;   // locked squares can't be clicked

            if (unlocked)
            {
                patronImages[i].sprite = p.data.portrait;
                // placeholder until the art exists; white = show the real art untinted
                patronImages[i].color = p.data.portrait != null ? Color.white : p.data.placeholderColor;
            }
            else
            {
                patronImages[i].sprite = null;          // empty square
                patronImages[i].color = Color.clear;
            }
        }
    }

    public void OpenSpread(int i)
    {
        Patron p = gameManager.Patrons[i];
        if (p.nightsCompleted < 1) return;              // locked: ignore

        indexPage.SetActive(false);
        spreadPage.SetActive(true);

        spreadPortrait.sprite = p.data.portrait;
        spreadPortrait.color = p.data.portrait != null ? Color.white : p.data.placeholderColor;

        nameText.SetText(p.data.patronName);

        descriptionText.SetText("Description: " + (p.nightsCompleted >= 2 ? p.data.description : "???"));
        causeOfDeathText.SetText("Cause of Death: " + (p.nightsCompleted >= 3 ? p.data.causeOfDeath : "???"));
    }
}