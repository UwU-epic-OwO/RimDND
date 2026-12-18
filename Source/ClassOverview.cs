using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed partial class ClassWindow
{
    internal static void OverviewRule(float x,float y,float w)=>Rule(x,y,w);
    internal static void OverviewWash(Rect r,Color color)=>Wash(r,color);
}

internal sealed class ClassOverview : Window
{
    readonly OriginComp comp;
    readonly PathClass[] classes;
    readonly ClassWindow.PathRow[] rows;
    readonly ClassWindow.PathRow proficiencies;
    bool showProficiencies;
    internal void ShowProficiencies(){showProficiencies=true;featureScroll=Vector2.zero;}
    int selected;
    Vector2 classScroll, featureScroll;
    static readonly Color Gold=new(1f,.82f,.51f), Light=new(.94f,.94f,.89f);
    Progression Build=>comp.Build;
    SheetStyle Theme=>SheetStyle.For(RimDndMod.Settings.theme);
    public override Vector2 InitialSize=>new(Math.Min(1070,UI.screenWidth-24),Math.Min(720,UI.screenHeight-24));
    protected override float Margin=>0;

    internal ClassOverview(OriginComp comp)
    {
        this.comp=comp;
        forcePause=true;
        doCloseX=true;
        closeOnAccept=false;
        absorbInputAroundWindow=true;
        classes=Build.Classes.ToArray();
        var planner=new ClassWindow(comp);
        rows=classes.Select(planner.CreateRow).ToArray();
        proficiencies=new ClassWindow.PathRow("Proficiencies",1);
        var known=classes.Where(c=>Build.Training(c)!="").ToArray();
        int tier=Progression.Tier(Build.Level);
        foreach(var c in known)
        {
            string name=Build.Training(c);
            string state=$"Tier {tier}"+(Build.IsExpert(name)?"   ·   Expertise ×2":"   ·   Trained");
            string detail=planner.Describe(name,Build.Multiplier(c));
            if(tier<5)detail+=$"\nAt character level {tier*4+1}   ·   "+planner.Describe(name,(tier+1)*(Build.IsExpert(name)?2:1));
            proficiencies.Add(1,FeatureArt.Training,name,detail,state,Gold);
        }
        var all=Enum.GetValues(typeof(PathClass)).Cast<PathClass>().ToArray();
        foreach(string name in all.SelectMany(Progression.Trainings).Distinct().Except(known.Select(Build.Training)))
        {
            string teachers=string.Join(", ",all.Where(c=>Progression.Trainings(c).Contains(name)));
            proficiencies.Add(1,FeatureArt.Training,name,planner.Describe(name,tier)+"\nOffered by "+teachers,$"Untrained   ·   Tier {tier} preview",Theme.Muted);
        }
    }

    static void Line(Rect rect,string value,Color color,bool big=false,TextAnchor anchor=TextAnchor.MiddleLeft)
    {
        GUI.color=color;
        Text.Font=big?GameFont.Medium:GameFont.Small;
        Text.Anchor=anchor;
        Text.WordWrap=false;
        string shown=value.Truncate(rect.width);
        Widgets.Label(rect,shown);
        if(shown!=value) TooltipHandler.TipRegion(rect,value);
        Text.WordWrap=true;
        Text.Anchor=TextAnchor.UpperLeft;
        Text.Font=GameFont.Small;
        GUI.color=Color.white;
    }

    bool Link(Rect rect,string label,bool active=false)
    {
        bool hover=Mouse.IsOver(rect);
        if(hover || active)ClassWindow.OverviewWash(rect,Theme.Selected);
        ClassWindow.OverviewRule(rect.x,rect.yMax-2,rect.width);
        Line(rect,label,active || hover?Gold:Light,false,TextAnchor.MiddleCenter);
        return Widgets.ButtonInvisible(rect);
    }

    public override void DoWindowContents(Rect rect)
    {
        if(classes.Length==0 || !comp.Active || comp.parent is not Pawn pawn){Close();return;}
        var font=Text.Font;
        var anchor=Text.Anchor;
        var color=GUI.color;
        bool wrap=Text.WordWrap;
        try
        {
            GUI.color=Color.white;
            Theme.Paint(rect.size);
            const float x=44;
            float width=rect.width-2*x, left=Math.Min(338,width*.36f), foot=rect.height-88;
            GUI.DrawTexture(new Rect(x,33,74,74),PortraitsCache.Get(pawn,new Vector2(110,110),Rot4.South,cameraZoom:1.5f));
            Line(new(x+86,34,width-285,38),pawn.LabelShortCap.ToString(),Gold,true);
            Line(new(x+86,73,width-285,27),Build.Level==20?"Level 20   ·   Maximum level":
                $"Level {Build.Level}   ·   {Build.XP} / {Build.Cost} XP",Theme.Muted);
            bool spend=comp.CanAdvance && Build.Points>0 && RimDndMod.Settings.mode!=WorldMode.Neutral;
            string points=Build.Points==1?"1 ability point":Build.Points+" ability points";
            if(spend)
            {
                if(Link(new Rect(x+width-193,48,193,39),"Spend "+points))
                    Find.WindowStack.Add(new SpendPoints(comp));
            }
            else Line(new(x+width-191,47,191,39),points+" banked",Theme.Muted,false,TextAnchor.MiddleRight);

            ClassWindow.OverviewRule(x,113,width);
            Line(new(x,121,left-143,36),"Classes",Gold,true);
            if(Link(new Rect(x+left-141,121,141,36),"Proficiencies",showProficiencies))
            {
                ShowProficiencies();
            }
            Line(new(x+left+24,121,width-left-24,36),showProficiencies?"Proficiencies":classes[selected]+"   /   Class features",Gold,true);
            var resistance=new Rect(x,164,left,57);
            Line(new(x+5,164,left-10,27),$"Hit dice   ·   {Build.HitPoints} HP",Light);
            Line(new(x+5,190,left-10,27),$"Damage resistance   {Build.HitResistance:0.##%}",Gold);
            TooltipHandler.TipRegion(resistance,"Character level 1 grants the full hit die. Each later level adds half its class die plus one. The total reduces incoming damage.");
            ClassWindow.OverviewRule(x,221,left);
            ClassList(new Rect(x,227,left,foot-239));
            Features(new Rect(x+left+24,164,width-left-24,foot-176));
            ClassWindow.OverviewRule(x,foot-5,width);
            if(comp.CanAdvance && Link(new Rect(x,foot+9,176,37),"Class planner  ›"))
            {
                Close();
                comp.OpenPlanner();
            }
            if(Link(new Rect(x+width-120,foot+9,120,37),"Close")) Close();
        }
        finally {Text.Font=font; Text.Anchor=anchor; Text.WordWrap=wrap; GUI.color=color;}
    }

    void ClassList(Rect view)
    {
        float w=view.width-18;
        const float stride=102;
        string summary=comp.PowerSummary;
        float y=classes.Length*stride;
        float h=string.IsNullOrEmpty(summary)?0:Text.CalcHeight(summary,w-10)+8;
        Widgets.BeginScrollView(view,ref classScroll,new Rect(0,0,w,y+(h>0?h+40:0)));
        try
        {
            for(int i=0;i<classes.Length;i++)
            {
                var c=classes[i];
                var row=new Rect(0,i*stride,w,stride-4);
                bool active=!showProficiencies && selected==i;
                if(active || Mouse.IsOver(row))ClassWindow.OverviewWash(row,active?Theme.Selected:Theme.Row);
                float icon=Math.Min(65,w*.22f), start=icon+15;
                ClassArt.Draw((int)c,7,row.center.y-icon/2,icon,1f);
                Line(new(start,row.y+4,w-start,32),c+"   "+Build.Rank(c),active?Gold:Light,true);
                string subclass=Build.Subclass(c);
                Line(new(start,row.y+38,w-start,24),string.IsNullOrEmpty(subclass)?"No subclass":subclass,Light);
                int die=Progression.Die(c);
                bool first=c==Build.ClassAt(1);
                int later=Build.Rank(c)-(first?1:0);
                int hp=(first?die:0)+later*(die/2+1);
                string calculation=later==0?"Full die":(first?die+" + ":"")+$"{later} × {die/2+1}";
                Line(new(start,row.y+63,w-start,24),$"d{die}   ·   {hp} HP   ·   {calculation}",Theme.Muted);
                if(Widgets.ButtonInvisible(row)){selected=i;featureScroll=Vector2.zero;showProficiencies=false;}
            }
            if(h>0)
            {
                Line(new(5,y,w-10,32),"Powers",Gold);
                GUI.color=Light;
                Widgets.Label(new Rect(5,y+36,w-10,h),summary);
                GUI.color=Color.white;
            }
        }
        finally {Widgets.EndScrollView();}
    }

    void Features(Rect view)
    {
        var row=showProficiencies?proficiencies:rows[selected];
        int ranks=showProficiencies?1:Build.Rank(classes[selected]);
        float w=view.width-18, textWidth=w-70;
        float Layout(bool draw)
        {
            float y=0;
            for(int rank=1;rank<=ranks;rank++)
            {
                if(row.cells[rank].Count==0) continue;
                if(draw)
                {
                    if(showProficiencies)Line(new(4,y,w-8,28),"Bonuses increase at character levels 5, 9, 13 and 17.",Theme.Muted);
                    else
                    {
                        Line(new(4,y,90,28),"Level "+rank,Gold);
                        ClassWindow.OverviewRule(85,y+14,w-88);
                    }
                }
                y+=31;
                foreach(var item in row.cells[rank])
                {
                    string description=item.description??"";
                    float h=Text.CalcHeight(description,textWidth)+6;
                    if(draw && y+h+62>=featureScroll.y && y<=featureScroll.y+view.height)
                    {
                        FeatureArt.Draw(item.icon,2,y+4,54);
                        Line(new(65,y,textWidth,27),item.title,Light);
                        Line(new(65,y+26,textWidth,24),item.state,item.color);
                        GUI.color=Theme.Muted;
                        Widgets.Label(new Rect(65,y+52,textWidth,h),description);
                        GUI.color=Color.white;
                    }
                    y+=h+65;
                }
            }
            return y;
        }
        Widgets.BeginScrollView(view,ref featureScroll,new Rect(0,0,w,Layout(false)));
        try {Layout(true);}
        finally {Widgets.EndScrollView();}
    }
}
