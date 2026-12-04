
using UnityEngine;
using UnityEngine.UI;

public class DrinkBuilder : MonoBehaviour
{
    [Header("Drink Display")]
    public Image glassImage;
    public Image liquidImage;
    public Image garnishImage;

    [Header("Glass Sprites (4)")]
    public Sprite[] glasses = new Sprite[4];

    [Header("Liquid Sprites (16)")]
    public Sprite[] liquids = new Sprite[16];

    [Header("Garnish Sprites (64)")]
    public Sprite[] garnishes = new Sprite[64];

    [Header("Artwork Settings")]
    public bool liquidSpritesIncludeGlass = true;

    // Current selections
    private int selectedGlass = 0;
    private int selectedLiquid = 0;
    private int selectedGarnish = 0;

    // Called when a glass button is clicked
    public void SelectGlass(int glass)
    {
        selectedGlass = glass;
        UpdateDrink();
    }

    // Called when a liquid button is clicked
    public void SelectLiquid(int liquid)
    {
        selectedLiquid = liquid;
        UpdateDrink();
    }

    // Called when a garnish button is clicked
    public void SelectGarnish(int garnish)
    {
        selectedGarnish = garnish;
        UpdateDrink();
    }

    // Updates all the drink artwork
    private void UpdateDrink()
    {
        int liquidIndex = (selectedGlass * 4) + selectedLiquid;

        int garnishIndex =
            (selectedGlass * 16) +
            (selectedLiquid * 4) +
            selectedGarnish;

        // Display glass if it is a separate artwork layer
        if (glassImage != null)
        {
            glassImage.enabled = !liquidSpritesIncludeGlass;
            glassImage.sprite = glasses[selectedGlass];
        }

        // Display selected liquid
        liquidImage.sprite = liquids[liquidIndex];

        // Display selected garnish
        garnishImage.sprite = garnishes[garnishIndex];
    }
}
