using UnityEngine;
using Verse;

namespace RimDND;

[StaticConstructorOnStartup]
internal static class ClassArt
{
    internal static readonly Texture2D Atlas=ContentFinder<Texture2D>.Get("RimDND/Classes");
    internal static Rect UV(int i)=>new((i%4)*.25f+.002f,(3-i/4)*.25f+.003f,.246f,.244f);
    internal static void Draw(int i,float x,float y,float size,float brightness)
    {
        GUI.color=new Color(brightness,brightness,brightness);
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),Atlas,UV(i));
        GUI.color=Color.white;
    }
}
