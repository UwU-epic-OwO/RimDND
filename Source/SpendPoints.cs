using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

internal sealed class SpendPoints
{
    readonly OriginComp comp;
    readonly int[] pending=new int[6];
    int selected;
    Vector2 scroll;
    static readonly Color Gold=new(.99f,.82f,.51f), Green=new(.51f,.88f,.65f);
    const TextAnchor Mid=TextAnchor.MiddleCenter, Right=TextAnchor.MiddleRight;
    internal int Remaining=>comp.Build.Points-pending.Sum();
    internal SpendPoints(OriginComp c)
    {
        comp=c;
    }
    bool Available=>comp.CanAdvance && RimDndMod.Settings.mode!=WorldMode.Neutral;

    internal void Adjust(int i,int delta)
    {
        if(i<0 || i>=6 || !Available) return;
        if(selected!=i) scroll=Vector2.zero;
        selected=i;
        if(delta==-1 && pending[i]>0) pending[i]--;
        if(delta==1 && Remaining>0 && comp.Read() is Block b && b.Scores[i]+pending[i]<20) pending[i]++;
    }

    internal bool Apply()
    {
        if(!Available || pending.Sum()==0 || !comp.TrySpend((int[])pending.Clone())) return false;
        Array.Clear(pending,0,6);
        return true;
    }

    static void Label(Rect rect,string value,Color color,TextAnchor anchor=TextAnchor.MiddleLeft,bool big=false)
    {
        Text.Font=big?GameFont.Medium:GameFont.Small;
        Text.Anchor=anchor;
        GUI.color=color;
        Widgets.Label(rect,value.Truncate(rect.width));
        GUI.color=Color.white;
        Text.Font=GameFont.Small;
        Text.Anchor=TextAnchor.UpperLeft;
    }

    static bool Button(Rect r,string title,bool enabled)
    {
        if(enabled){
            if(Mouse.IsOver(r))ClassWindow.OverviewWash(r,new Color(.35f,.3f,.12f,.8f));
            Label(r,title,Gold,Mid,title.Length==1);
            return Widgets.ButtonInvisible(r);
        }
        Label(r,title,Color.gray,Mid);
        return false;
    }

    internal bool Draw(Rect area){
        if(!Available || comp.Read() is not Block b)return true;
        var pawn=(Pawn)comp.parent;
        var theme=comp.PawnStyle;
        Widgets.BeginGroup(area);
        try{
            const float x=0;
            float w=area.width,left=Math.Min(430,w*.49f),foot=area.height-40,stride=(foot-65)/6;
            float score=x+left-235;
            Label(new(x+6,0,100,30),"Ability",theme.Muted);
            Label(new(score,0,80,30),"Score",theme.Muted,Mid);
            Label(new(score+80,0,60,30),"Mod",theme.Muted,Mid);
            int[] after=b.Scores.Select((s,i)=>s+pending[i]).ToArray();
            for(int i=0;i<6;i++)
            {
                Rect row=new(x,32+i*stride,left,stride-4);
                if(i==selected || Mouse.IsOver(row))ClassWindow.OverviewWash(row,theme.Selected);
                float y=row.center.y;
                AbilityMarks.Draw(i,x+6,y-13,26,Gold);
                Label(new(x+38,row.y,score-x-38,row.height),left<380?((Ability)i).ToString():AttributeTab.Names[i],Color.white);
                string change=pending[i]>0?b.Scores[i]+" → "+after[i]:after[i].ToString();
                Label(new(score,row.y,80,row.height),change,pending[i]>0?Green:Color.white,Mid);
                Label(new(score+80,row.y,60,row.height),Effects.Mod(after[i]).ToString("+0;-0;0"),Gold,Mid);
                if(Widgets.ButtonInvisible(new Rect(x,row.y,left-95,row.height))) Adjust(i,0);
                if(Button(new(row.xMax-92,y-17,40,34),"−",pending[i]>0)) Adjust(i,-1);
                if(Button(new(row.xMax-46,y-17,40,34),"+",Remaining>0 && after[i]<20)) Adjust(i,1);
            }
            Label(new(x,foot-30,left,26),"Maximum 20   ·   Save unused points for later.",theme.Muted);
            float panel=x+left+24;
            float width=w-left-24;
            Label(new(panel,0,width,32),AttributeTab.Names[selected]+"   /   Ability effects",Gold);
            Preview(new Rect(panel,32,width,foot-63),theme,pawn,b,after);
            Label(new(panel,foot-30,width,26),"Before equipment, other bonuses and stat limits.",theme.Muted);
            int used=pending.Sum();
            if(Button(new(x,foot,130,38),"Reset draft",used>0)) Array.Clear(pending,0,6);
            Label(new(140,foot,w-480,36),Remaining+" points left",theme.Muted,Mid);
            if(Button(new Rect(x+w-332,foot,120,38),"Cancel",true)) return true;
            return Button(new(x+w-200,foot,200,38),used==1?"Apply 1 point":$"Apply {used} points",used>0) && Apply();
        }finally{Widgets.EndGroup();}
    }

    void Preview(Rect view,SheetStyle theme,Pawn pawn,Block b,int[] after)
    {
        var rows=Registry.Stats.Where(k=>Effects.All[k.Key].Uses((Ability)selected)).ToList();
        float w=view.width-18;
        Widgets.BeginScrollView(view,ref scroll,new Rect(0,0,w,rows.Count*34+60));
        try
        {
            float y=0;
            for(int group=0;group<2;group++)
            {
                bool major=group==0;
                Label(new(4,y,w-188,30),major?"Every two points":"Every point",Gold);
                Label(new(w-184,y,88,30),"Current",theme.Muted,Right);
                Label(new(w-92,y,88,30),"Preview",theme.Muted,Right);
                y+=30;
                foreach(var pair in rows)
                {
                    var effect=Effects.All[pair.Key];
                    if(effect.Major!=major) continue;
                    Rect line=new(0,y,w,32);
                    bool disabled=pair.Value.Worker.IsDisabledFor(pawn);
                    string before=disabled?"Disabled":effect.Format(b.Value(effect));
                    string next=disabled?"—":effect.Format(b.Value(effect,after));
                    if(Mouse.IsOver(line))ClassWindow.OverviewWash(line,theme.Row);
                    Label(new(4,y,w-188,32),pair.Value.LabelCap.ToString(),disabled?theme.Muted:Color.white);
                    Label(new(w-184,y,88,32),before,theme.Muted,Right);
                    Label(new(w-92,y,88,32),next,disabled || before==next?theme.Muted:Green,Right);
                    TooltipHandler.TipRegion(line,pair.Value.LabelCap+"\n"+pair.Value.description+"\n"+effect.Sources());
                    y+=34;
                }
            }
        }
        finally { Widgets.EndScrollView(); }
    }
}
