using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class DrinkStation : MonoBehaviour
{
    [SerializeField] GameManagerScript gameManager;
    [SerializeField] DrinkSpriteLibrary library;
    [SerializeField] Image drinkImage;          
    [SerializeField] GameObject serveButton;    
    [SerializeField] TMP_Text promptText;       


    [Header("DrinkImage Pos X/Y for each glass type")]
    [SerializeField] Vector2 beerOffset;
    [SerializeField] Vector2 margaritaOffset;
    [SerializeField] Vector2 rocksOffset;
    [SerializeField] Vector2 wineOffset;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip glassSound;

    enum Step { Idle, ChoosingGlass, ChoosingLiquid, ChoosingGarnish, ReadyToServe }
    Step step = Step.Idle;

    DrinkOrder order;
    GlassType chosenGlass;
    LiquidType chosenLiquid;
    GarnishType chosenGarnish;

    //for minigames
    bool fillSucceeded = true;
    bool dropSucceeded = true;

    public void Begin(DrinkOrder newOrder)
    {
        order = newOrder;
        chosenGlass = GlassType.None;
        chosenLiquid = LiquidType.None;
        chosenGarnish = GarnishType.None;
        fillSucceeded = true;
        dropSucceeded = true;

        drinkImage.enabled = false;    
        serveButton.SetActive(false);
        step = Step.ChoosingGlass;
        SetPrompt("Choose a glass.");
    }

    public void SelectGlass(int type)
    {
        if (step != Step.ChoosingGlass) return;
        audioSource.PlayOneShot(glassSound);
        chosenGlass = (GlassType)type;
        UpdateDrinkSprite();
        step = Step.ChoosingLiquid;
        SetPrompt("Choose a liquid.");
    }

    public void SelectLiquid(int type)
    {
        if (step != Step.ChoosingLiquid) return;
        audioSource.PlayOneShot(glassSound);
        chosenLiquid = (LiquidType)type;
        // LATER: fill minigame would start here, it sets fillSucceeded and then runs the next three lines when the player confirms
        UpdateDrinkSprite();
        step = Step.ChoosingGarnish;
        SetPrompt("Choose a garnish.");
    }

    public void SelectGarnish(int type)
    {
        if (step != Step.ChoosingGarnish) return;
        audioSource.PlayOneShot(glassSound);
        chosenGarnish = (GarnishType)type;
        // LATER: garnish drop minigame would start here, it sets dropSucceeded and then runs the lines below when the player confirms
        UpdateDrinkSprite();
        step = Step.ReadyToServe;
        serveButton.SetActive(true);
        SetPrompt("Serve the drink!");
    }

    public void Serve()
    {
        if (step != Step.ReadyToServe) return;

        audioSource.PlayOneShot(clickSound);

        bool correct = chosenGlass == order.glass
                    && chosenLiquid == order.liquid
                    && chosenGarnish == order.garnish
                    && fillSucceeded
                    && dropSucceeded;

        step = Step.Idle;
        serveButton.SetActive(false);
        gameManager.ServeDrink(correct);
    }

    void UpdateDrinkSprite()
    {
        Sprite sprite = library.GetSprite(chosenGlass, chosenLiquid, chosenGarnish);
        drinkImage.sprite = sprite;

        drinkImage.rectTransform.anchoredPosition = GetGlassOffset(chosenGlass);

        drinkImage.enabled = sprite != null;
    }

    void SetPrompt(string message)
    {
        if (promptText != null) promptText.SetText(message);
    }

    Vector2 GetGlassOffset(GlassType glass)
    {
        switch (glass)
        {
            case GlassType.Beer: return beerOffset;
            case GlassType.Margarita: return margaritaOffset;
            case GlassType.Rocks: return rocksOffset;
            case GlassType.Wine: return wineOffset;
            default: return Vector2.zero;
        }
    }

}
