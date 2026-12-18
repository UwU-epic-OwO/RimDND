using UnityEngine;
using Verse;

namespace RimDND;

// Atlas positions, in reading order. These are illustrations, independent of the ability score marks.
[StaticConstructorOnStartup]
internal static class FeatureArt
{
    internal const int Style=0, Surge=1, Champion=2, Bolt=3, Armor=4, Recovery=5, Evocation=6,
        Ray=7, Training=8, ASI=9, Attack=10, Slot=11, Fireball=12, Haste=13, Book=14, Level=15;
    internal static readonly Texture2D Atlas=IconFinish.Atlas("Features");
    static Texture2D spells;
    // Hand-set UV bounds exclude neighbouring silhouettes and stray glow.
    static readonly Rect[] uv={
        Cell(30,10,310,315), Cell(370,19,600,318), Cell(620,37,932,299), Cell(944,15,1245,304),
        Cell(11,333,318,614), Cell(335,338,606,606), Cell(623,318,932,618), Cell(938,325,1243,607),
        Cell(6,642,312,910), Cell(337,625,601,914), Cell(623,627,920,904), Cell(943,625,1233,917),
        Cell(3,927,308,1213), Cell(314,923,612,1213), Cell(620,924,921,1213), Cell(925,924,1247,1218)
    };
    static Rect Cell(float x,float y,float right,float bottom)=>new(x/1254,1-bottom/1254,(right-x)/1254,(bottom-y)/1254);
    internal static Rect UV(int id)=>uv[id];
    internal static void Draw(int id,float x,float y,float size,float brightness=1)
    {
        if(id>=100 && id<100+DivineArt.Count){DivineArt.Draw(id-100,x,y,size,brightness);return;}
        if(id>=16){ClassArt.Draw(id-16,x,y,size,brightness);return;}
        if(id<0)
        {
            int i=-1-id;
            var cell=new Rect((i%4)*.25f+.003f,(3-i/4)*.25f+.004f,.244f,.243f);
            IconFinish.Draw(spells??=IconFinish.Atlas("Spells"),cell,x,y,size,brightness);
            return;
        }
        IconFinish.Draw(Atlas,uv[id],x,y,size,brightness);
    }
}
