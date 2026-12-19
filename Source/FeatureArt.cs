using UnityEngine;
using Verse;

namespace RimDND;

[StaticConstructorOnStartup]
internal static class FeatureArt
{
    internal const int Style=0, Surge=1, Champion=2, Bolt=3, Armor=4, Recovery=5, Evocation=6,
        Ray=7, Training=8, ASI=9, Attack=10, Slot=11, Fireball=12, Haste=13, Book=14, Level=15,
        Feat=32, Boon=33;
    internal static int FeatIcon(string name)=>name switch {
        ClassCatalog.Improvement=>ASI, "Alert"=>40,"Athlete"=>41,"Crafter"=>42,"Dungeon Delver"=>43,
        "Durable"=>44,"Great Weapon Master"=>45,"Healer"=>46,"Keen Mind"=>47,"Lucky"=>48,
        "Observant"=>49,"Resilient"=>50,"Sharpshooter"=>51,"Skilled"=>52,"Speedy"=>53,
        "Tough"=>54,"War Caster"=>55,
        "Boon of Fortitude"=>57,"Boon of Speed"=>58,"Boon of Recovery"=>59,
        "Boon of Fate"=>60,"Boon of Combat Prowess"=>61,"Boon of the Night Spirit"=>62,_=>name.StartsWith("Boon of ")?Boon:Feat
    };
    internal static readonly Texture2D Atlas=DivineArt.FeatureAtlas();
    internal static Rect UV(int i)=>new((i%4)*.25f,(3-i/4)*.25f,.25f,.25f);
    internal static void Draw(int id,float x,float y,float size,float brightness=1)
    {
        if(id>=100 && id<100+DivineArt.Count) DivineArt.Draw(id-100,x,y,size,brightness);
        else if(id>=0 && id<16) IconFinish.Draw(Atlas,UV(id),x,y,size,brightness);
        else IconFinish.Draw(DivineArt.Emblem(id),new Rect(0,0,1,1),x,y,size,brightness);
    }
}
