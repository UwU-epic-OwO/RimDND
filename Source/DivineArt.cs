using UnityEngine;

namespace RimDND;

// Coordinates are in a 64-unit square with the origin at the top left.
internal sealed class DivineArt
{
    static readonly Texture2D[] cache=new Texture2D[13];
    const int N=128;
    const int Ink=0x191632,Gold=0xffbd46,Light=0xfff8cc,Bronze=0xbd5925,Mint=0x68ffcd,
        Teal=0x068580,Rose=0xff6682,Ruby=0xaf204f,Sky=0x79dfff,Violet=0x8751df;
    readonly Color32[] pixels=new Color32[N*N];

    internal static void Draw(int i,float x,float y,float size,float brightness)
    {
        if(!cache[i]) cache[i]=new DivineArt().Paint(i);
        var old=GUI.color;
        GUI.color=new Color(brightness,brightness,brightness);
        GUI.DrawTexture(new Rect(x,y,size,size),cache[i]);
        GUI.color=old;
    }

    static Color32 Dye(int rgb,byte alpha=255)=>new((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,alpha);

    // Fill spans between successive edge crossings. Only runs once per spell.
    void Shape(int color,params int[] p)
    {
        var cuts=new int[p.Length/2];
        var dye=Dye(color);
        for(int row=0;row<N;row++)
        {
            float y=(row+.5f)/2;
            int count=0;
            for(int a=p.Length-2,b=0;b<p.Length;a=b,b+=2)
            {
                if((p[a+1]>y)==(p[b+1]>y)) continue;
                float x=p[a]+(y-p[a+1])*(p[b]-p[a])/(p[b+1]-p[a+1]);
                cuts[count++]=Mathf.Clamp(Mathf.RoundToInt(2*x),0,N);
            }
            System.Array.Sort(cuts,0,count);
            for(int k=0;k<count;k+=2)
                for(int x=cuts[k];x<cuts[k+1];x++) pixels[(N-row-1)*N+x]=dye;
        }
    }

    void Ring(int x,int y,int radius,int width,int color)
    {
        var dye=Dye(color);
        int inner=radius-width;
        for(int j=0;j<N;j++)
        for(int i=0;i<N;i++)
        {
            float dx=(i+.5f)/2-x,dy=(j+.5f)/2-y,d=dx*dx+dy*dy;
            if(d<=radius*radius && d>=inner*inner) pixels[(N-j-1)*N+i]=dye;
        }
    }

    void Star(int x,int y,int r,int color=Light)
    {
        int w=r/3;
        Shape(color,x,y-r,x+w,y-w,x+r,y,x+w,y+w,x,y+r,x-w,y+w,x-r,y,x-w,y-w);
    }

    void Cross(int x,int y,int r,int color)
    {
        int w=(r+1)/3;
        Shape(color,x-w,y-r,x+w,y-r,x+w,y-w,x+r,y-w,x+r,y+w,x+w,y+w,
            x+w,y+r,x-w,y+r,x-w,y+w,x-r,y+w,x-r,y-w,x-w,y-w);
    }

    void Heart(int x,int y,int r)
    {
        int h=r/2;
        Shape(Ruby,x,y+r,x-r,y,x-r,y-h,x-h,y-r,x,y-h,x+h,y-r,x+r,y-h,x+r,y);
        Shape(Rose,x,y+r-5,x-r,y-2,x-r,y-h,x-h,y-r,x,y-h,x+h,y-r,x+r,y-h,x+r,y-3);
        Shape(Light,x-r+3,y-2,x-r+3,y-h,x-h,y-r+3,x-h+3,y-h);
    }

    void Wings()
    {
        for(int s=-1;s<=1;s+=2)
        {
            int X(int d)=>32+s*d;
            Shape(Gold,32,45,X(12),23,X(30),12,X(27),26,X(21),30,X(26),29,
                X(22),38,X(15),41,X(21),41,X(13),49,32,52);
            Shape(Light,X(6),36,X(12),23,X(30),12,X(25),22);
            Shape(Light,X(7),42,X(26),29,X(21),35);
        }
    }

    Texture2D Paint(int i)
    {
        int hue=i==1?Bronze:i==7?Violet:i==3||i==8?Ruby:i==4||i==11?Gold:Teal;
        for(int y=0;y<N;y++)
        for(int x=0;x<N;x++)
        {
            float u=(x+.5f-64)/64,v=(y+.5f-64)/64;
            float t=Mathf.Clamp01(1-u*u-v*v);
            Color c=Color.Lerp(Dye(Ink),Dye(hue),t*t*.85f);
            c.a=Mathf.Clamp01(t*3);
            pixels[y*N+x]=c;
        }
        switch(i)
        {
            case 0: // A single heartbeat beneath a halo
                Ring(32,16,12,4,Gold);
                Heart(32,37,19);
                Shape(Light,3,37,21,37,27,25,34,43,39,32,43,37,61,37,60,41,41,41,
                    40,40,33,54,27,36,24,41,4,41);
                break;
            case 1:
                Shape(0xff5822,31,61,15,53,9,39,17,18,20,31,31,17,36,2,44,16,42,32,52,22,55,41,47,54);
                Shape(Gold,32,60,17,46,19,35,24,40,36,17,41,43,49,34,46,50);
                Star(32,43,16);
                break;
            case 2:
            case 6: // Speech and echo
                if(i==6) {Ring(32,30,29,3,Sky); Ring(32,30,23,2,Mint);}
                Shape(Teal,10,12,54,12,54,45,33,45,14,59,18,45,10,45);
                Shape(Mint,10,12,54,12,54,40,31,40,17,51,19,40,10,40);
                Cross(32,26,12,Teal);
                Cross(32,26,10,Light);
                if(i==6){Star(10,12,9,Gold);Star(53,46,10,Gold);}
                break;
            case 3:
            case 8:
                if(i==8) {Heart(15,22,12); Heart(49,22,12);}
                int cy=i==8?38:32;
                Heart(32,cy,i==8?19:25);
                Cross(32,cy,12,Light);
                if(i==3) Star(52,12,10,Gold);
                break;
            case 4:
                Wings();
                Star(32,27,25,Gold);
                Star(32,27,16);
                Shape(Sky,32,20,37,27,32,34,27,27);
                break;
            case 5: // Drop and cleansing spark
                Shape(Teal,32,3,52,34,52,46,43,56,32,60,20,56,12,46,12,34);
                Shape(Sky,32,3,50,35,46,46,32,54,18,47,14,36);
                Shape(Light,32,13,23,38,18,40,19,33);
                Star(42,35,18);
                Star(53,13,7,Gold);
                break;
            case 7:
                Shape(Gold,32,3,57,13,53,40,45,52,32,62,19,52,11,40,7,13);
                Shape(Ink,32,9,51,17,48,38,41,49,32,56,23,49,16,38,13,17);
                Ring(32,28,14,14,Violet);
                Ring(32,28,11,11,Light);
                Shape(Light,26,32,38,32,38,44,26,44);
                Ring(27,29,4,4,Ink); Ring(37,29,4,4,Ink);
                break;
            case 9:
                Wings();
                Cross(32,32,23,Teal);
                Cross(32,32,19,Mint);
                Cross(32,32,14,Light);
                break;
            case 10:
                Shape(Mint,29,60,29,38,13,34,5,15,23,19,32,31,38,15,59,5,54,27,36,38,35,60);
                Shape(Teal,32,36,54,11,42,31);
                Shape(Teal,30,37,10,20,25,29);
                Star(20,48,10);
                Star(47,43,8,Gold);
                break;
            case 11:
                Ring(32,32,25,4,Gold);
                Ring(32,32,18,2,Light);
                for(int x=12;x<=52;x+=40)
                    for(int y=12;y<=52;y+=40) Star(x,y,9);
                Star(32,32,23,Gold);
                Star(32,32,15);
                break;
            case 12:
                Ring(32,32,25,3,Gold);
                Cross(32,23,18,Teal);
                Cross(32,23,15,Mint);
                Cross(32,23,11,Light);
                foreach(int x in new[]{14,32,50})
                {
                    int y=x==32?46:40;
                    Ring(x,y,6,6,Light);
                    Shape(Gold,x-9,y+13,x-5,y+7,x+5,y+7,x+9,y+13);
                }
                break;
        }
        var texture=new Texture2D(N,N,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        texture.SetPixels32(pixels);
        texture.Apply(true,true);
        return texture;
    }
}
