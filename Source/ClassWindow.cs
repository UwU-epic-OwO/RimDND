using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

// Only the next level can commit. Later cells are a disposable, editable forecast.
public sealed class ClassWindow : Window
{
    readonly OriginComp comp;
    readonly Pawn pawn;
    Progression Build => comp.Build;
    readonly int entered;
    readonly PathClass?[] choices=new PathClass?[21];
    readonly PathClass[] order=new PathClass[7];
    readonly int[] rank=new int[7];
    PathClass path;
    string training="", style="";
    int Next=>Build.Level+1;
    bool Fighter=>path==PathClass.Fighter;
    bool StyleNeeded=>Fighter && Build.Fighter==0;
    int Rank=>1+(Fighter ? Build.Fighter : Build.Wizard);
    static readonly Color Gold=new(1f,.82f,.51f), Light=new(.94f,.94f,.89f),
        Dark=new(.025f,.042f,.055f,.91f), Green=new(.55f,.9f,.72f), Dim=new(.55f,.60f,.64f);
    const TextAnchor Mid=TextAnchor.MiddleCenter, Right=TextAnchor.MiddleRight;
    SheetStyle Theme=>SheetStyle.For(RimDndMod.Settings.theme==SheetTheme.Classic ? SheetTheme.Classic :
        Fighter ? SheetTheme.Ember : SheetTheme.Moonrise);
    public override Vector2 InitialSize=>new(Math.Min(1060,UI.screenWidth-24),Math.Min(676,UI.screenHeight-24));
    protected override float Margin=>0;
    Vector2 scroll;
    public ClassWindow(OriginComp owner)
    {
        comp=owner; pawn=(Pawn)owner.parent; entered=Build.Level;
        forcePause=true; doCloseX=true; closeOnAccept=false; absorbInputAroundWindow=true;
        Select(Build.CanTake(PathClass.Fighter) ? PathClass.Fighter : PathClass.Wizard);
    }
    internal void Select(PathClass proposed)
    {
        path=proposed;
        style=StyleNeeded ? Progression.Styles[0] : "";
        training=Build.NeedsTraining(path) ? Progression.Trainings(path)[0] : "";
        Forecast();
    }
    void Forecast()
    {
        int f=0,w=0;
        for(int i=1;i<=6;i++)
        {
            var type=i<=Build.Level ? Build.ClassAt(i) : i==Next ? path : choices[i]??path;
            if(f>=3) type=PathClass.Wizard;
            if(w>=3) type=PathClass.Fighter;
            order[i]=type;
            rank[i]=type==PathClass.Fighter ? ++f : ++w;
        }
    }
    static string Feature(PathClass c,int n) => (c,n) switch {
        (PathClass.Fighter,1)=>"Fighting Style",
        (PathClass.Fighter,2)=>"Action Surge",
        (PathClass.Fighter,3)=>"Champion",
        (PathClass.Wizard,1)=>"Fire Bolt & Mage Armor",
        (PathClass.Wizard,2)=>"Arcane Recovery",
        (PathClass.Wizard,3)=>"Evocation & Scorching Ray",
        _=>""
    };
    static string Detail(PathClass c,int n) => (c,n) switch {
        (PathClass.Fighter,1)=>"Pick a permanent combat specialty. Archery works with firearms too.",
        (PathClass.Fighter,2)=>"For 10 seconds, work 50% faster and cut aiming time and attack cooldowns by 35%. Recharges in 6 hours.",
        (PathClass.Fighter,3)=>"Deal 10% more melee damage. This multiplies with Dueling and Strength.",
        (PathClass.Wizard,1)=>"Fire Bolt costs no slots. Mage Armor spends 1 of 2 slots to block 30 ranged damage for 6 hours.",
        (PathClass.Wizard,2)=>"Gain a third spell slot. Recover 1 spent slot once per rest using Arcane Recovery.",
        (PathClass.Wizard,3)=>"Gain a fourth slot and +2 damage per spell hit. Scorching Ray fires three bolts for 2 slots.",
        _=>""
    };
    static void TextAt(float x,float y,float w,float h,string s,Color color,TextAnchor anchor=TextAnchor.MiddleLeft,bool big=false)
    {
        Text.Font=big ? GameFont.Medium : GameFont.Small;
        Text.Anchor=anchor; GUI.color=color;
        Widgets.Label(new Rect(x,y,w,h),s.Truncate(w));
        GUI.color=Color.white;
    }
    static void Fill(float x,float y,float w,float h,Color color)=>Widgets.DrawBoxSolid(new Rect(x,y,w,h),color);
    bool Pick(Rect r,string label,bool selected,string tip="",bool enabled=true)
    {
        Widgets.DrawBoxSolid(r,selected ? Theme.Selected : Dark);
        if(selected) Fill(r.x,r.yMax-2,r.width,2,Gold);
        if(enabled) Widgets.DrawHighlightIfMouseover(r);
        TextAt(r.x+4,r.y,r.width-8,r.height,label,!enabled ? Dim : selected ? Gold : Light,Mid);
        if(tip!="") TooltipHandler.TipRegion(r,tip);
        return enabled && Widgets.ButtonInvisible(r);
    }
    public override void DoWindowContents(Rect rect)
    {
        if(!comp.CanAdvance || entered!=Build.Level){ Close();return; }
        var font=Text.Font; var anchor=Text.Anchor; var color=GUI.color; bool wrap=Text.WordWrap;
        try
        {
            GUI.color=Color.white; Text.WordWrap=false;
            Theme.Paint(rect.size);
            float w=rect.width-68;
            Fill(34,28,Math.Min(330,w*.38f),68,Dark);
            TextAt(49,30,Math.Min(300,w*.35f),34,pawn.LabelShortCap.ToString(),Gold,TextAnchor.MiddleLeft,true);
            TextAt(49,64,Math.Min(300,w*.35f),26,comp.ClassLabel,Light);
            string status=comp.Capped ? "Both classes at rank 3" : Build.Level==0 ? "First level is free" : $"{Build.XP} XP banked   ·   {Build.Cost} to advance";
            Fill(rect.width-368,28,323,68,Dark);
            TextAt(rect.width-358,30,303,32,"Character level "+Build.Level,Gold,Right,true);
            TextAt(rect.width-358,62,303,26,status,Light,Right);
            float visible=rect.height-190;
            var box=new Rect(34,110,w,visible);
            Widgets.BeginScrollView(box,ref scroll,new Rect(0,0,w-18,470));
            try { DrawBody(w-18); } finally { Widgets.EndScrollView(); }
            float y=rect.height-70;
            Fill(34,y-3,w,43,Dark);
            if(Pick(new Rect(40,y,100,36),comp.Capped?"Close":"Cancel",false)) Close();
            if(Prefs.DevMode && !comp.Earned && !comp.Capped &&
                Pick(new Rect(150,y,132,36),"DEV  +level XP",false,"Grant only the XP needed for one level."))
                Build.XP=Build.Cost;
            TextAt(286,y,w-502,36,comp.Capped ? "All six available levels earned" :
                comp.Earned ? "Confirm one level. This choice is permanent." : "Gain XP from work and combat.",Light,Right);
            if(!comp.Capped && Pick(new Rect(rect.width-236,y,198,36),comp.Earned ? $"Take {path} {Rank}" :
                (Build.Cost-Build.XP)+" XP needed",true,"",comp.Earned) && comp.Advance(path,training,style)) Close();
        }
        finally { Text.Font=font;Text.Anchor=anchor;GUI.color=color;Text.WordWrap=wrap; }
    }
    void DrawBody(float w)
    {
        Fill(0,0,w,470,Dark);
        TextAt(12,0,w-22,32,comp.Capped ? "Class history" :
            $"Plan level {Next}   /   Select a class below. Click a future cell to change the forecast.",Gold);
        float start=122, cell=(w-start-8)/20;
        string[] rows={"Level","Fighter","Wizard","Spell slots"};
        for(int j=0;j<4;j++) TextAt(12,34+j*30,106,28,rows[j],Theme.Muted);
        int wizard=0;
        for(int i=1;i<=20;i++)
        {
            float x=start+(i-1)*cell;
            bool open=i<=6, planned=i>Next, committed=i<=Build.Level;
            Color tint=!open ? Dim : committed ? Green : planned ? Theme.Muted : Gold;
            Fill(x,34,cell-2,118,i==Next && open ? Theme.Selected : open ? Theme.Row : new Color(.18f,.18f,.18f,.45f));
            TextAt(x,34,cell-2,28,i.ToString(),tint,Mid);
            if(!open) continue;
            if(order[i]==PathClass.Wizard) wizard++;
            for(int j=0;j<2;j++)
            {
                var c=(PathClass)j;
                var r=new Rect(x,64+j*30,cell-2,28);
                bool active=order[i]==c;
                if(active)
                {
                    if(cell>=36)
                    {
                        int mark=c==PathClass.Fighter ? rank[i]==1 ? 0 : rank[i]==2 ? 1 : 5 :
                            rank[i]==1 ? 3 : rank[i]==2 ? 2 : 4;
                        AbilityMarks.Draw(mark,x+3,r.y+5,18,tint);
                        TextAt(x+20,r.y,cell-22,r.height,rank[i].ToString(),tint,Mid);
                    }
                    else TextAt(x,r.y,r.width,r.height,rank[i].ToString(),tint,Mid);
                    string note=i==1 || (c!=order[1] && rank[i]==3) ? "\nAlso grants a training choice." : "";
                    TooltipHandler.TipRegion(r,$"{c} {rank[i]}   /   {Feature(c,rank[i])}\n{Detail(c,rank[i])}"+note);
                }
                if(!committed)
                {
                    Widgets.DrawHighlightIfMouseover(r);
                    if(Widgets.ButtonInvisible(r))
                    {
                        if(i==Next && Build.CanTake(c)) Select(c);
                        else if(planned){ choices[i]=c; Forecast(); }
                    }
                }
            }
            TextAt(x,124,cell-2,28,wizard==0?"—":(wizard+1).ToString(),tint,Mid);
        }
        float roadmap=start+6*cell;
        Fill(roadmap,64,cell*14-2,88,Dark);
        TextAt(roadmap,66,cell*14,26,"Class milestones",Gold,Mid);
        TextAt(roadmap,92,cell*14,24,"Fighter    /    Style   ·   Action Surge   ·   Champion",Light,Mid);
        TextAt(roadmap,116,cell*14,24,"Wizard    /    Spells   ·   Arcane Recovery   ·   Evocation",Light,Mid);
        TextAt(12,155,w-24,26,"Green = earned     Gold = next     Forecast fills each class to rank 3. Levels 7–20 are not playable yet.",Theme.Muted);
        float half=(w-30)/2;
        for(int j=0;j<2;j++)
        {
            var c=(PathClass)j;
            int n=(j==0 ? Build.Fighter : Build.Wizard)+1;
            string name=n<=3 ? $"{c} {n}    /    {Feature(c,n)}" : $"{c} 3    /    Complete";
            if(Pick(new Rect(10+j*(half+10),187,half,42),name,c==path,Detail(c,n),Build.CanTake(c))) Select(c);
        }
        if(!comp.Capped)
        {
            TextAt(12,232,w-24,28,Detail(path,Rank),Light);
            float y=263;
            if(StyleNeeded){ Options("Style",Progression.Styles,ref style,w,y); y+=62; }
            if(Build.NeedsTraining(path)){ Options("Training",Progression.Trainings(path),ref training,w,y); y+=62; }
            if(y<=325)
            {
                TextAt(12,y,w-24,30,Fighter ? "Action Surge and Champion use your existing weapon and armor." :
                    "Manual casting   /   Friendly fire and ignition are possible. Rest 4 hours to refill spent slots.",Theme.Muted);
                int next=Array.FindIndex(order,Next+1,c=>c==path);
                if(next>0) TextAt(12,y+30,w-24,28,$"At character level {next}   /   {Feature(path,rank[next])}",Gold);
                else if(Next<6) TextAt(12,y+30,w-24,28,$"At character level {Next+1}   /   {Feature(order[Next+1],rank[Next+1])}",Gold);
            }
        }
        Fill(10,392,w-20,1,Gold);
        TextAt(12,396,w-24,24,Build.Level==0 ? "Your starting class grants one training choice. A second class grants training at rank 3." :
            $"Learned   /   {string.Join("   ·   ",new[]{Build.Style,Build.FighterTraining,Build.WizardTraining,Build.Fighter==3?"Champion":"",Build.Wizard==3?"Evocation":""}.Where(v=>v!=""))}",Gold);
        TextAt(12,419,w-24,24,comp.PowerSummary==""?"Attributes, backgrounds and passions stay unchanged.":comp.PowerSummary,Light);
        TextAt(12,442,w-24,24,$"Today   {comp.Today} / 240 XP     ·     Every 250 ticks earn 2 XP for work or 5 XP for combat.",Theme.Muted);
    }
    void Options(string label,string[] items,ref string current,float w,float y)
    {
        TextAt(12,y,85,31,label,Gold);
        float step=(w-105)/items.Length;
        for(int j=0;j<items.Length;j++)
            if(Pick(new Rect(95+j*step,y,step-4,31),items[j],current==items[j],Describe(items[j]))) current=items[j];
        TextAt(96,y+32,w-103,26,Describe(current),Light);
    }
    string Describe(string name)
    {
        string text=Progression.Describe(name);
        foreach(var stat in Registry.Affected)
            if(text.Contains(stat.defName)) text=text.Replace(stat.defName,stat.LabelCap.ToString()+
                (stat.Worker.IsDisabledFor(pawn) ? " (disabled)" : ""));
        return text;
    }
}
