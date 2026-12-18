using System;
using UnityEngine;
using Verse;

namespace RimDND;

// Original linework in a 32-unit square. Rasterize once so UI scaling doesn't separate the strokes.
[StaticConstructorOnStartup]
internal static class AbilityMarks
{
    internal static readonly Texture2D[] Icons = {
        // Sword
        Make(new[]{11,18, 23,5, 29,3, 27,10, 15,22}, new[]{7,15, 18,26}, new[]{4,28, 12,20}, new[]{3,25, 7,29}),
        // Wing
        Make(new[]{4,25, 7,12, 11,8, 29,4, 24,11, 14,14, 23,12, 19,18, 11,20, 17,20, 13,25, 4,28, 4,25}),
        // Shield
        Make(new[]{16,3, 28,7, 27,17, 24,23, 16,29, 8,23, 5,17, 4,7, 16,3},new[]{16,9, 16,22},new[]{10,15, 22,15}),
        // Open book
        Make(new[]{16,9, 10,6, 3,5, 3,23, 10,24, 16,27, 22,24, 29,23, 29,5, 22,6, 16,9, 16,27},
            new[]{7,11, 12,13},new[]{7,16, 12,18},new[]{20,13, 25,11},new[]{20,18, 25,16}),
        // Eye
        Make(new[]{2,16, 9,10, 16,8, 23,10, 30,16, 23,22, 16,24, 9,22, 2,16},
            new[]{16,12, 20,16, 16,20, 12,16, 16,12},new[]{16,2, 16,4},new[]{16,28, 16,30}),
        // Crown
        Make(new[]{7,22, 3,8, 11,15, 16,4, 21,15, 29,8, 25,22, 7,22},new[]{8,27, 24,27},new[]{16,14, 16,17}),
        // Surge, flame, recovery, evocation, rays and training
        Make(new[]{17,3, 26,3, 18,13, 26,13, 9,29, 14,18, 6,18, 17,3}),
        Make(new[]{16,29, 9,27, 5,21, 6,13, 10,17, 15,9, 14,3, 21,8, 23,15, 26,12, 28,21, 24,27, 16,29},
            new[]{13,28, 12,23, 17,16, 21,23, 19,28}),
        Make(new[]{27,13, 24,7, 18,4, 11,5, 6,10, 4,17, 7,24, 14,28, 21,27, 26,22},new[]{19,12, 28,14, 29,5},new[]{16,10, 16,22},new[]{10,16, 22,16}),
        Make(new[]{16,2, 20,12, 30,16, 20,20, 16,30, 12,20, 2,16, 12,12, 16,2},new[]{5,5, 8,8},new[]{24,24, 27,27},new[]{5,27, 8,24},new[]{24,8, 27,5}),
        Make(new[]{5,27, 27,5},new[]{17,6, 27,5, 26,15},new[]{4,18, 11,4, 13,10},new[]{14,28, 28,21, 22,19}),
        Make(new[]{16,29, 16,8},new[]{12,7, 16,3, 20,7, 16,11, 12,7},new[]{5,10, 5,16, 16,23, 27,16, 27,10},new[]{2,12, 5,8, 8,12},new[]{24,12, 27,8, 30,12})
    };
    static Texture2D Make(params int[][] paths)
    {
        const int n=64;
        var t=new Texture2D(n,n,TextureFormat.RGBA32,false);
        var colors=new Color[n*n];
        for(int y=0;y<n;y++)
        for(int x=0;x<n;x++)
        {
            float alpha=0;
            foreach(var path in paths)
            for(int j=2;j<path.Length;j+=2)
            {
                float dx=path[j]-path[j-2], dy=path[j+1]-path[j-1];
                float px=(x+0.5f)/2-path[j-2], py=(y+0.5f)/2-path[j-1];
                float f=Math.Clamp((px*dx+py*dy)/(dx*dx+dy*dy),0,1);
                px-=dx*f;
                py-=dy*f;
                alpha=Math.Max(alpha,Math.Clamp(2.9f-2*MathF.Sqrt(px*px+py*py),0,1));
            }
            colors[(n-1-y)*n+x]=new Color(1,1,1,alpha);
        }
        t.SetPixels(colors);
        t.Apply(false,true);
        return t;
    }
    internal static void Draw(int index,float x,float y,float size,Color tint)
    {
        GUI.color=tint;
        GUI.DrawTexture(new Rect(x,y,size,size),Icons[index]);
        GUI.color=Color.white;
    }
}
