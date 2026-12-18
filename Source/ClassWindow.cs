using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

// Only the next level can commit. Later cells are a disposable, editable forecast.
public sealed partial class ClassWindow : Window
{
    readonly OriginComp comp;
    readonly Pawn pawn;
    Progression Build => comp.Build;
    readonly int entered;
    readonly PathClass?[] choices=new PathClass?[21];
    readonly PathClass[] order=new PathClass[7];
    readonly int[] rank=new int[7];
    PathClass path;

    int Next=>Build.Level+1;
    bool Fighter=>path==PathClass.Fighter;
    bool StyleNeeded=>Fighter && Build.Fighter==0;
    int Rank=>1+(Fighter ? Build.Fighter : Build.Wizard);
    static readonly Color Gold=new(1f,.82f,.51f), Light=new(.94f,.94f,.89f),
        Dark=new(.025f,.042f,.055f,.91f), Green=new(.55f,.9f,.72f), Dim=new(.55f,.60f,.64f);
    const TextAnchor Mid=TextAnchor.MiddleCenter, Right=TextAnchor.MiddleRight;
    SheetStyle Theme=>SheetStyle.For(RimDndMod.Settings.theme==SheetTheme.Classic ? SheetTheme.Classic :
        Fighter ? SheetTheme.Ember : SheetTheme.Moonrise);
    public override Vector2 InitialSize=>new(Math.Min(1060,UI.screenWidth-24),Math.Min(768,UI.screenHeight-24));
    protected override float Margin=>0;
    Vector2 scroll, classScroll;
    static readonly PathClass[] playable=Enum.GetValues(typeof(PathClass)).Cast<PathClass>().ToArray();
    int firstTab;
    internal string[] RowNames=playable.Select(c=>c.ToString()).ToArray();
    internal float ClassOffset { get=>classScroll.y; set=>classScroll.y=value; }
    public ClassWindow(OriginComp owner)
    {
        comp=owner; pawn=(Pawn)owner.parent; entered=Build.Level;
        forcePause=true; doCloseX=true; closeOnAccept=false; absorbInputAroundWindow=true;
        var last=entered==0 ? PathClass.Fighter : Build.ClassAt(entered);
        Select(Build.CanTake(last) || comp.Capped ? last : last==PathClass.Fighter ? PathClass.Wizard : PathClass.Fighter);
    }
    internal void Select(PathClass proposed)
    {
        path=proposed;
        firstTab=Math.Clamp(firstTab,Math.Max(0,(int)path-1),(int)path);
        classScroll.y=56*firstTab;
        inspection=0;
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
    // Each level owns a list of independent rewards. Choice keys are scoped to the class.
    internal enum Gift { Style, Surge, Champion, Bolt, Armor, Recovery, Evocation, Ray, Training }
    static readonly (int icon,string name,string text)[] cards={
        (FeatureArt.Style,"Fighting Style","Choose a permanent weapon or defense bonus. Archery also applies to firearms."),
        (FeatureArt.Surge,"Action Surge","For 10 seconds, gain 50% work speed and reduce aiming time and attack cooldowns by 35%. Recharges in 6 hours."),
        (FeatureArt.Champion,"Champion","Gain 10% melee damage. This multiplies with Strength and Dueling."),
        (FeatureArt.Bolt,"Fire Bolt","Free cantrip. Deal 10 flame damage plus your Intelligence modifier. Shares a 5 second cooldown with Scorching Ray. Allies can burn."),
        (FeatureArt.Armor,"Mage Armor","Spend 1 slot to block 30 ranged damage for 6 hours. Ordinary armor is allowed. A shield belt suspends the barrier."),
        (FeatureArt.Recovery,"Arcane Recovery","Restore one spent spell slot once per rest. Four hours of sleep refill spent slots."),
        (FeatureArt.Evocation,"Evocation","Add 2 damage to each spell hit, including each of the three bolts from Scorching Ray."),
        (FeatureArt.Ray,"Scorching Ray","Spend 2 slots to launch three bolts for 11 flame damage each. Shares Fire Bolt’s cooldown. Allies can burn."),
        (FeatureArt.Training,"Training","Choose one permanent set of stat bonuses. Your first class grants training at rank 1 and your second at rank 3.")
    };
    static readonly Gift[][] grants={
        new[]{Gift.Style},new[]{Gift.Surge},new[]{Gift.Champion},
        new[]{Gift.Bolt,Gift.Armor},new[]{Gift.Recovery},new[]{Gift.Evocation,Gift.Ray}
    };
    Gift[] Features(int i)=>grants[(int)order[i]*3+rank[i]-1];
    bool TrainingAt(int i)=>i==1 || (order[i]!=order[1] && rank[i]==3);
    readonly string[] selections={"","",""};
    string style=>StyleNeeded ? selections[0] : "";
    string training=>Build.NeedsTraining(path) ? selections[1+(int)path] : "";
    int Missing=>(StyleNeeded && style=="" ? 1:0)+(Build.NeedsTraining(path) && training=="" ? 1:0);
    int inspection;
    Gift focus;
    internal PathClass Selected=>path;
    internal void Inspect(int level,Gift gift){ inspection=level;focus=gift; }
    internal void Choose(Gift gift,string value)
    {
        if(gift==Gift.Style && StyleNeeded && Progression.Styles.Contains(value)) selections[0]=value;
        if(gift==Gift.Training && Build.NeedsTraining(path) && Progression.Trainings(path).Contains(value)) selections[1+(int)path]=value;
    }
    internal bool Ready=>!Comparing && !comp.Capped && comp.Earned && Missing==0;
    internal bool Confirm()=>Ready && comp.Advance(path,training,style);
    string Selection(int i,Gift g)
    {
        if(i==Next) return g==Gift.Style ? style : g==Gift.Training ? training : "";
        if(i>Next) return "";
        if(g==Gift.Style) return Build.Style;
        if(g==Gift.Training) return order[i]==PathClass.Fighter ? Build.FighterTraining : Build.WizardTraining;
        return "";
    }
    string Description(int i,Gift g)
    {
        string s=Selection(i,g);
        return s=="" ? cards[(int)g].text : s+"\n"+Describe(s);
    }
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
            Fill(rect.width-383,28,338,68,Dark);
            FeatureArt.Draw(FeatureArt.Level,rect.width-384,24,78);
            TextAt(rect.width-384,44,78,38,Build.Level.ToString(),Light,Mid,true);
            TextAt(rect.width-299,30,244,32,"Character level",Gold,TextAnchor.MiddleLeft,true);
            TextAt(rect.width-299,62,244,26,status,Light);
            float visible=rect.height-190;
            var box=new Rect(34,110,w,visible);
            float y=rect.height-70;
            if(Comparing)
            {
                Widgets.BeginGroup(box);
                try { DrawPaths(w,visible); } finally { Widgets.EndGroup(); }
                Fill(34,y-3,w,43,Dark);
                TextAt(48,y,w-245,36,"Preview only. Your level choices are preserved.",Light);
                if(Pick(new Rect(rect.width-236,y,198,36),"Back to build",true)) ReturnToBuild();
                return;
            }
            Widgets.BeginScrollView(box,ref scroll,new Rect(0,0,w-18,BodyHeight));
            try { DrawBody(w-18); } finally { Widgets.EndScrollView(); }
            Fill(34,y-3,w,43,Dark);
            if(Pick(new Rect(40,y,100,36),comp.Capped?"Close":"Cancel",false)) Close();
            if(Prefs.DevMode && !comp.Earned && !comp.Capped &&
                Pick(new Rect(286,y,132,36),"DEV  +level XP",false,"Grant only the XP needed for one level."))
                Build.XP=Build.Cost;
            if(Pick(new Rect(150,y,132,36),"Class paths",false,"Compare future unlocks for every class.")) ViewPaths();
            TextAt(Prefs.DevMode && !comp.Earned ? 422 : 286,y,Math.Max(0,w-(Prefs.DevMode && !comp.Earned ? 638:502)),36,comp.Capped ? "All six available levels earned" :
                Missing>0 ? $"{Missing} choice{(Missing==1?"":"s")} remaining" : comp.Earned ? "Confirm one level. This choice is permanent." : "Gain XP from work and combat.",Light,Right);
            if(!comp.Capped && Pick(new Rect(rect.width-236,y,198,36),comp.Earned ? $"Take {path} {Rank}" :
                (Build.Cost-Build.XP)+" XP needed",Ready,"",Ready) && Confirm()) Close();
        }
        finally { Text.Font=font;Text.Anchor=anchor;GUI.color=color;Text.WordWrap=wrap; }
    }
    int BranchCount=>(StyleNeeded ? 1:0)+(Build.NeedsTraining(path) ? 1:0);
    bool HasGains=>!comp.Capped && Features(Next).Any(g=>g!=Gift.Style);
    float BodyHeight=>570+79*Math.Max(0,BranchCount+(HasGains?1:0)-2);
    void DrawBody(float w)
    {
        Fill(0,0,w,BodyHeight,Dark);
        float inset=playable.Length>2 ? 42 : 0;
        if(inset>0)
        {
            if(Pick(new Rect(8,6,38,38),"<",false,"Previous classes",firstTab>0)) firstTab--;
            if(Pick(new Rect(w-46,6,38,38),">",false,"More classes",firstTab+2<playable.Length)) firstTab++;
        }
        float half=(w-28-2*inset)/2;
        for(int j=firstTab;j<Math.Min(firstTab+2,playable.Length);j++)
        {
            var c=(PathClass)j;
            int n=(j==0 ? Build.Fighter : Build.Wizard)+1;
            var r=new Rect(10+inset+(j-firstTab)*(half+8),6,half,38);
            string label=n>3 ? $"{c} 3   ·   Complete" : $"{c} {n}     /     "+string.Join("   +   ",grants[j*3+n-1].Select(g=>cards[(int)g].name));
            if(Pick(r,label,c==path,"",Build.CanTake(c))) Select(c);
        }
        float split=w;
        DrawGrid(split);
        Inspector(w);
        Fill(12,353,w-24,1,Theme.Muted);
        if(comp.Capped)
        {
            TextAt(16,368,w-32,35,"Class history complete",Gold,TextAnchor.MiddleLeft,true);
            TextAt(16,414,w-32,30,Build.Style+"    /    "+Build.FighterTraining+"    /    "+Build.WizardTraining,Light);
            TextAt(16,452,w-32,30,comp.PowerSummary,Light);
        }
        else
        {
            float y=363;
            if(StyleNeeded){ Branch(Gift.Style,Progression.Styles,style,w,y); y+=79; }
            if(Build.NeedsTraining(path)){ Branch(Gift.Training,Progression.Trainings(path),training,w,y); y+=79; }
            if(HasGains)
            {
                string gain=(path,Rank) switch {
                    (PathClass.Wizard,1)=>"2 spell slots    ·    Fire Bolt and Mage Armor unlocked",
                    (PathClass.Wizard,2)=>"3 spell slots    ·    Recover one slot per rest",
                    (PathClass.Wizard,3)=>"4 spell slots    ·    +2 damage per hit    ·    Scorching Ray unlocked",
                    (PathClass.Fighter,2)=>"Action Surge    ·    +50% work speed    ·    −35% aiming time and attack cooldowns",
                    (PathClass.Fighter,3)=>"Champion    ·    +10% melee damage",
                    _=>"Fighting Style    ·    Permanent combat bonus"
                };
                Fill(12,y+3,w-24,65,Theme.Row);
                FeatureArt.Draw(cards[(int)Features(Next)[0]].icon,23,y+13,44);
                TextAt(80,y+6,w-96,24,BranchCount==0 ? "Automatic gains    /    No choices required" : "Automatic gains",Gold);
                TextAt(80,y+30,w-96,30,gain,Light);
                y+=79;
            }
            if(y<=442)
            {
                string balance=comp.Earned ? $"{Build.XP-Build.Cost} XP remaining" : $"{Build.Cost-Build.XP} XP still needed";
                TextAt(18,y,w-36,30,$"Level {Next}    /    {Build.Cost} XP    ·    {balance}",Gold);
                string future=Next==6 ? "This completes both available classes." :
                    $"Forecast for level {Next+1}    /    {order[Next+1]} {rank[Next+1]}    ·    "+
                    string.Join("   +   ",Features(Next+1).Select(g=>cards[(int)g].name))+
                    (TrainingAt(Next+1) ? "   +   Training":"");
                TextAt(18,y+30,w-36,32,future,Theme.Muted);
            }
        }
        Fill(12,BodyHeight-44,w-24,1,Theme.Row);
        TextAt(16,BodyHeight-39,w*.55f,32,comp.PowerSummary=="" ? "Training changes stats directly. Skills and passions stay intact." : comp.PowerSummary,Theme.Muted);
        TextAt(w*.57f,BodyHeight-39,w*.43f-16,32,$"Today   {comp.Today} / 240 XP    ·    Work +2    Combat +5",Theme.Muted,Right);
    }
    void DrawGrid(float w)
    {
        float start=96,cell=(w-start-(RowNames.Length>2 ? 18:0))/6;
        TextAt(14,54,81,32,"Level",Theme.Muted);
        TextAt(14,198,81,28,"Training",Theme.Muted);
        TextAt(14,224,81,24,"Slots",Theme.Muted);
        Color Tint(int i)=>i<=Build.Level ? Green : i==Next ? Gold : new Color(.73f,.76f,.80f);
        int wizard=0;
        for(int i=1;i<=6;i++)
        {
            float x=start+(i-1)*cell;
            Color tint=Tint(i);
            Fill(x,54,cell-3,194,i==Next ? Theme.Selected : Theme.Row);
            bool now=i==Build.Level;
            if(now){
                Fill(x,54,cell-3,29,Gold);
                Fill(x,83,2,165,Gold);
                Fill(x+cell-5,83,2,165,Gold);
                Fill(x,246,cell-3,2,Gold);
            }
            TextAt(x,54,cell-3,28,now ? $"CURRENT   {i}" : i==Next ? $"NEXT   {i}" : i.ToString(),now?Dark:tint,Mid);

            if(order[i]==PathClass.Wizard) wizard++;
            if(TrainingAt(i)) Badge(i,Gift.Training,x+3,198,cell-9,tint);
            TextAt(x,224,cell-3,23,wizard==0?"—":(wizard+1).ToString(),tint,Mid);
        }
        // Scroll only class rows. Character levels, training and slots stay aligned.
        Widgets.BeginScrollView(new Rect(0,85,w,112),ref classScroll,new Rect(0,0,w-18,RowNames.Length*56));
        try
        {
            for(int j=0;j<RowNames.Length;j++)
            {
                float y=j*56;
                var c=(PathClass)j;
                TextAt(14,y,81,56,RowNames[j],Theme.Muted);
                if(j>=playable.Length) continue;
                for(int i=1;i<=6;i++)
                {
                    bool earned=i<=Build.Level;
                    float x=start+(i-1)*cell;
                    Color tint=Tint(i);
                    if(c==order[i])
                    {
                        var list=Features(i);
                        float height=56f/list.Length;
                        for(int k=0;k<list.Length;k++)
                            Badge(i,list[k],x+3,y+k*height,cell-9,tint,height);
                    }
                    else if(!earned && (i==Next ? Build.CanTake(c) : order.Take(i).Skip(1).Count(v=>v==c)<3))
                    {
                        var r=new Rect(x+4,y+6,cell-11,44);
                        Widgets.DrawHighlightIfMouseover(r);
                        TextAt(x,y,cell-3,56,"+",Dim,Mid);
                        TooltipHandler.TipRegion(r,i==Next ? $"Select {c}" : $"Forecast {c} at level {i}");
                        if(Widgets.ButtonInvisible(r))
                        {
                            if(i==Next) Select(c);
                            else { choices[i]=c; Forecast(); inspection=0; }
                        }
                    }
                }
            }
        }
        finally { Widgets.EndScrollView(); }
        TextAt(14,248,80,30,"Progress",Theme.Muted);
        float unit=(w-start)/20;
        for(int i=1;i<=20;i++)
        {
            float x=start+(i-1)*unit;
            Color tint=i>6 ? Dim : i<Next ? Green : i==Next ? Gold : Theme.Muted;
            var r=new Rect(x,250,unit-2,26);
            if(i==Build.Level) Widgets.DrawBoxSolid(r,Gold);
            TextAt(x,250,unit-2,26,i.ToString(),i==Build.Level?Dark:tint,Mid);
            Fill(x,275,unit-2,2,i>6 ? Theme.Row : tint);
            if(i<=6)
            {
                Widgets.DrawHighlightIfMouseover(r);
                TooltipHandler.TipRegion(r,$"Inspect {order[i]} {rank[i]}");
                if(Widgets.ButtonInvisible(r)) Inspect(i,Features(i)[0]);
            }
            else
            {
                Widgets.DrawHighlightIfMouseover(r);
                TooltipHandler.TipRegion(r,"Open class paths to see proposed milestones. These levels are not playable yet.");
                if(Widgets.ButtonInvisible(r)) ViewPaths(requestedRank:i);
            }
        }
    }
    void Badge(int level,Gift g,float x,float y,float width,Color tint,float height=28)
    {
        var r=new Rect(x,y,width,height-1);
        var data=cards[(int)g];
        bool active=inspection==level && focus==g;
        if(active) Fill(x,r.yMax-1,width,1,Gold);
        Widgets.DrawHighlightIfMouseover(r);
        float size=height>36?33:25;
        FeatureArt.Draw(data.icon,x+2,y+(height-size)/2,size,level>Next && !active ? .76f : 1f);
        string name=g==Gift.Training && Selection(level,g)!="" ? Selection(level,g) : data.name;
        Text.Font=GameFont.Small;
        if(g==Gift.Training && Text.CalcSize(name).x>width-size-6) name=data.name;
        Text.WordWrap=true; Text.Anchor=TextAnchor.MiddleLeft; GUI.color=active?Gold:tint;
        Widgets.Label(new Rect(x+size+6,y,width-size-6,height),name);
        GUI.color=Color.white;Text.WordWrap=false;
        TooltipHandler.TipRegion(r,$"{order[level]} {rank[level]}    /    {data.name}\n"+Description(level,g));
        if(Widgets.ButtonInvisible(r)) Inspect(level,g);
    }
    void Inspector(float w)
    {
        Fill(10,282,w-20,65,Theme.Row);
        int i=inspection==0 ? Math.Min(Next,6) : inspection;
        var g=inspection==0 ? Features(i)[0] : focus;
        var data=cards[(int)g];
        FeatureArt.Draw(data.icon,18,289,50);
        TextAt(78,285,201,23,$"{order[i]} {rank[i]}   /   "+(i<Next?"Earned":i==Next?"Next level":"Forecast"),Theme.Muted);
        TextAt(78,307,201,34,data.name,Gold,TextAnchor.MiddleLeft,true);
        Fill(280,292,1,45,Theme.Muted);
        Text.Font=GameFont.Small;Text.WordWrap=true;Text.Anchor=TextAnchor.MiddleLeft;
        GUI.color=Light;
        Widgets.Label(new Rect(295,283,w-317,63),Description(i,g));
        GUI.color=Color.white;Text.WordWrap=false;
    }
    void Branch(Gift g,string[] items,string current,float w,float y)
    {
        float start=143,step=(w-start-10)/items.Length;
        TextAt(16,y+7,start-20,35,cards[(int)g].name,Gold);
        Fill(start-10,y+22,10+step*(items.Length-.5f),1,Theme.Muted);
        string hovered="";
        for(int j=0;j<items.Length;j++)
        {
            float x=start+j*step;
            bool selected=current==items[j];
            var r=new Rect(x+4,y+5,step-10,35);
            Widgets.DrawBoxSolid(r,selected ? Theme.Selected : Dark);
            Widgets.DrawHighlightIfMouseover(r);
            Fill(r.x,r.yMax-2,r.width,2,selected ? Gold : Theme.Row);
            TextAt(r.x+2,r.y,r.width-4,r.height,items[j],selected ? Gold : current=="" ? Light : Dim,Mid);
            if(Mouse.IsOver(r)) hovered=items[j];
            TooltipHandler.TipRegion(r,Describe(items[j]));
            if(Widgets.ButtonInvisible(r)){ Choose(g,items[j]); Inspect(Next,g); }
        }
        string show=hovered=="" ? current : hovered;
        TextAt(16,y+42,start-20,27,current==""?"Choose one":"Selected",current=="" ? Theme.Muted : Green);
        TextAt(start+6,y+42,w-start-16,27,show==""?"Hover to compare bonuses.":Describe(show),show=="" ? Theme.Muted : Light);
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
