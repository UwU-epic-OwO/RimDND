using UnityEngine;
using Verse;

namespace RimDND;

[StaticConstructorOnStartup]
internal static class IconFinish
{
    // Keep command icons and sheet art on the same palette without modifying
    // ContentFinder's shared textures. Some texture loaders discard CPU data.
    internal static Texture2D Atlas(string name)
    {
        var source=ContentFinder<Texture2D>.Get("RimDND/"+name);
        if(!source || !source.isReadable) return source;
        var pixels=source.GetPixels32();
        if(pixels==null || pixels.Length!=source.width*source.height) return source;
        for(int i=0;i<pixels.Length;i++)
        {
            var c=pixels[i];
            if(c.a==0) continue;
            // Ink, burnished bronze, gold and ivory. Retain more of the original
            // hue on saturated enamel details so spell schools remain distinct.
            int value=(c.r*54+c.g*183+c.b*19)>>8;
            int chroma=Mathf.Max(c.r,Mathf.Max(c.g,c.b))-Mathf.Min(c.r,Mathf.Min(c.g,c.b));
            int hue=40+chroma/2;
            int t=value<80?value:value<176?value-80:value-176;
            int span=value<80?80:value<176?96:79;
            byte Channel(int original,int ink,int bronze,int gold,int ivory)
            {
                int a=value<80?ink:value<176?bronze:gold;
                int b=value<80?bronze:value<176?gold:ivory;
                int metal=a+(b-a)*t/span;
                return (byte)((original*hue+metal*(256-hue))>>8);
            }
            pixels[i]=new Color32(Channel(c.r,19,111,227,255),Channel(c.g,18,75,181,249),
                Channel(c.b,26,48,101,222),c.a);
        }
        var result=new Texture2D(source.width,source.height,TextureFormat.RGBA32,true)
            {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        result.SetPixels32(pixels);
        result.Apply(true,true);
        return result;
    }

    // A common struck-metal setting ties painted and line-art symbols together.
    static Texture2D seal;
    static Texture2D Seal(){
        const int n=128;
        var pixels=new Color32[n*n];
        for(int i=0;i<pixels.Length;i++){
            float x=(i%n-63.5f)/63.5f,y=(i/n-63.5f)/63.5f;
            float r=Mathf.Sqrt(x*x+y*y);
            float light=Mathf.Clamp01(.52f+.38f*(y-x));
            Color metal=Color.Lerp(new Color(.46f,.23f,.09f),new Color(1f,.87f,.57f),light);
            float crest=Mathf.Abs(x)+Mathf.Abs(y);
            Color c;
            if(crest<1 && Mathf.Max(Mathf.Abs(x),Mathf.Abs(y))>.81f)c=metal;
            else if(r>.93f)continue;
            else if(r>.88f || r>.8f && r<.82f)c=metal;
            else c=Color.Lerp(new Color(.07f,.05f,.09f),new Color(.25f,.15f,.16f),1-r);
            pixels[i]=c;
        }
        var t=new Texture2D(n,n,TextureFormat.RGBA32,true){filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
        t.SetPixels32(pixels);t.Apply(true,true);
        return t;
    }
    internal static void Inset(ref float x,ref float y,ref float size){
        if(size<28)return;
        GUI.DrawTexture(new Rect(x,y,size,size),seal??=Seal());
        x+=size*.105f;y+=size*.105f;size*=.79f;
    }
    internal static void Draw(Texture2D atlas,Rect uv,float x,float y,float size,float brightness)
    {
        var old=GUI.color;
        GUI.color=new Color(brightness,brightness,brightness,old.a);
        if(atlas!=FeatureArt.Atlas || uv!=FeatureArt.UV(FeatureArt.Level))Inset(ref x,ref y,ref size);
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),atlas,uv);
        GUI.color=old;
    }
}
