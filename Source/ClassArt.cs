using UnityEngine;
using Verse;

namespace RimDND;

[StaticConstructorOnStartup]
internal static class ClassArt
{
    internal static readonly Texture2D Atlas=IconFinish.Atlas("Classes");
    internal static Rect UV(int i)=>new((i%4)*.25f+.002f,(3-i/4)*.25f+.003f,.246f,.244f);
    internal static void Draw(int i,float x,float y,float size,float brightness)
    {
        IconFinish.Draw(Atlas,UV(i),x,y,size,brightness);
    }
}
