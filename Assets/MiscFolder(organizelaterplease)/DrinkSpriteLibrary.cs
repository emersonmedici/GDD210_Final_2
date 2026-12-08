using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bar/Drink Sprite Library")]
public class DrinkSpriteLibrary : ScriptableObject
{
    public List<DrinkSpriteEntry> entries;

    public Sprite GetSprite(GlassType glass, LiquidType liquid, GarnishType garnish)
    {
        
        foreach( DrinkSpriteEntry e in entries){
            if(e.glass == glass && e.liquid == liquid && e.garnish == garnish)
            {
                return e.sprite;
            }
        }
        return null;
    }
}

[System.Serializable]
public class DrinkSpriteEntry
{
    public GlassType glass;
    public LiquidType liquid;
    public GarnishType garnish;
    public Sprite sprite;
}