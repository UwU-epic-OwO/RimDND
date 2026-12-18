using System;
using System.Linq;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed class AttributeTab : ITab
{
    internal static readonly string[] Names = {"Strength","Dexterity","Constitution","Intelligence","Wisdom","Charisma"};
    static readonly string[] Pages = {"Abilities","Origins","All effects"};
    static readonly string[] Signature = {"MeleeDamageFactor","ShootingAccuracyPawn","IncomingDamageFactor",
        "GlobalLearningFactor","MentalBreakThreshold","SocialImpact"};
    static readonly Color Gold = new(0.99f,0.82f,0.51f), Bronze = new(0.55f,0.43f,0.27f),
        Ink = new(0.04f,0.06f,0.08f,.88f), Light = new(0.94f,0.93f,0.88f),
        Good = new(0.51f,0.88f,0.65f), Bad = new(1f,0.58f,0.50f);
    static readonly HashSet<string> LowerBetter = new() {
        "AimingDelayFactor","IncomingDamageFactor","StaggerDurationFactor","PawnTrapSpringChance",
        "FilthRate","RestFallRateFactor","MentalBreakThreshold","FoodPoisonChance",
        "MeleeCooldownFactor","RangedCooldownFactor"
    };
    const TextAnchor Center=TextAnchor.MiddleCenter, Right=TextAnchor.MiddleRight;
    const GameFont Large=GameFont.Medium;
    SheetStyle Style => ((Pawn)SelThing).GetComp<OriginComp>().PawnStyle;
    Color Panel => Style.Row;
    Color Selected => Style.Selected;
    Color Muted => Style.Muted;
    int index, pawnId, page;
    Vector2 scroll;
    public AttributeTab()
    {
        labelKey="RimDND_Attributes";
        size=new Vector2(876,574);
    }
    public override bool IsVisible => SelThing is Pawn p && RimDndMod.Enabled(p) && p.GetComp<OriginComp>() != null;
    protected override void UpdateSize()
    {
        size=new Vector2(Math.Min(876,UI.screenWidth-28),Math.Min(574,Math.Max(326,PaneTopY-48)));
    }
    static void Label(float x,float y,float w,float h,string text,Color color,
        TextAnchor anchor=TextAnchor.MiddleLeft,GameFont font=GameFont.Small)
    {
        Text.Anchor=anchor;
        Text.Font=font;
        GUI.color=color;
        Widgets.Label(new Rect(x,y,w,h),text.Truncate(w));
        GUI.color=Color.white;
    }
    static string Signed(int n) => n.ToString("+0;-0;0");
    static void Bar(float x,float y,float w,float h,Color c) => Widgets.DrawBoxSolid(new Rect(x,y,w,h),c);
    static void Rule(float x,float y,float w)
    {
        Bar(x,y,w,1,Bronze);
        Bar(x+w/2-5,y-1,10,3,Bronze);
        Bar(x+w/2-2,y-2,4,5,Gold);
    }
    void Header(Pawn p, float w)
    {
        Style.Paint(size);
        float tabs=Math.Min(294,w*.34f),span=w-tabs-32;
        var comp=p.GetComp<OriginComp>();
        bool spend=comp.CanAdvance && RimDndMod.Settings.mode!=WorldMode.Neutral && comp.Build.Points>0;
        float plaque=tabs-44;
        Bar(32,26,plaque,66,Ink);
        Bar(32,26,66,66,Bronze);
        Bar(33,27,64,64,Ink);
        Bar(34,28,62,62,Selected);
        float zoom=p.RaceProps.Humanlike ? 1.48f :
            Math.Clamp(1.25f/MathF.Sqrt(Math.Max(0.1f,p.BodySize)),0.85f,2.45f);
        GUI.DrawTexture(new Rect(35,29,60,60),PortraitsCache.Get(p,new Vector2(96,96),Rot4.South,cameraZoom:zoom));
        string role=p.story?.Adulthood?.TitleCapFor(p.gender) ?? p.story?.Childhood?.TitleCapFor(p.gender) ?? p.def.LabelCap.ToString();
        Label(109,30,plaque-82,32,p.LabelShortCap.ToString(),Gold,TextAnchor.MiddleLeft,Large);
        int age=p.ageTracker.AgeBiologicalYears;
        string years=age==0 ? "Under a year" : age==1 ? "1 year" : age+" years";
        Label(110,61,plaque-82,24,comp.Active ? $"Lv {comp.Build.Level}  ·  "+(comp.Capped?"Maximum":comp.Earned?"Level ready":$"{comp.Build.Cost-comp.Build.XP} XP to go") : years,Muted);
        bool Nav(Rect r,string text,bool active=false){
            Bar(r.x,r.y,r.width,r.height,active?Selected:Ink);
            if(active)Bar(r.x,r.yMax-2,r.width,2,Gold);
            Widgets.DrawHighlightIfMouseover(r);
            Label(r.x+3,r.y,r.width-6,r.height,text,active?Gold:Light,Center);
            return Widgets.ButtonInvisible(r);
        }
        TooltipHandler.TipRegion(new Rect(32,26,plaque,66),comp.ClassLabel+"\n"+(comp.Active?comp.XpSummary+"\n":"")+role+"   ·   "+years);
        if(comp.CanAdvance){
            int count=comp.Active?(comp.HasBook?4:3):1;
            float cell=span/count;
            string title=!comp.Active?"Choose first class   ·   Free":comp.Earned?"Level up  ›":"Class planner";
            Rect planner=new(tabs,21,cell-3,33);
            if(Nav(planner,title,comp.Earned))comp.OpenPlanner();
            TooltipHandler.TipRegion(planner,role+"   ·   "+years+"\n"+comp.PowerSummary);
            if(comp.Active){
                if(Nav(new(tabs+cell,21,cell-3,33),"Overview"))comp.OpenOverview();
                if(Nav(new(tabs+2*cell,21,cell-3,33),"Proficiencies"))comp.OpenProficiencies();
                if(comp.HasBook && Nav(new(tabs+3*cell,21,cell-3,33),comp.BookLabel,comp.NewPages>0))comp.OpenBook();
            }
        }else Label(tabs,21,span,33,role,Muted,Center);
        float width=span/(spend?5:4);
        for(int i=0;i<Pages.Length;i++){
            if(Nav(new(tabs+i*width,58,width-3,34),Pages[i],page==i)){page=i;scroll=Vector2.zero;}
        }
        if(spend && Nav(new(tabs+3*width,58,width-3,34),$"Spend {comp.Build.Points} pts",true))
            Find.WindowStack.Add(new SpendPoints(comp));
        comp.ThemeButton(new Rect(tabs+span-width,58,width-3,34));
        Rule(26,102,w-52);
    }
    protected override void FillTab()
    {
        if(SelThing is not Pawn pawn || pawn.GetComp<OriginComp>()?.Read() is not Block b) return;
        if(pawnId!=pawn.thingIDNumber){scroll=Vector2.zero; pawnId=pawn.thingIDNumber;}
        var font=Text.Font;
        var anchor=Text.Anchor;
        bool wrap=Text.WordWrap;
        var color=GUI.color;
        Text.WordWrap=false;
        GUI.color=Color.white;
        try
        {
            Header(pawn,size.x);
            Rect body=new(26,109,size.x-52,size.y-143);
            Bar(body.x,body.y,body.width,32,Ink);
            if(page==1) OriginsPanel(body,pawn,b);
            else if(page==2) EffectsPanel(body,pawn,b,true);
            else
            {
                Abilities(body,b);
                EffectsPanel(new Rect(286,body.y,body.width-260,body.height),pawn,b,false);
            }
        }
        finally { GUI.color=color; Text.Font=font; Text.Anchor=anchor; Text.WordWrap=wrap; }
    }
    void Abilities(Rect r,Block b)
    {
        Label(36,r.y,110,26,"Ability",Muted);
        Label(166,r.y,55,26,"Score",Muted,Center);
        Label(218,r.y,50,26,"Mod",Muted,Center);
        float stride=(r.height-32)/6;
        for(int i=0;i<6;i++)
        {
            var row=new Rect(r.x,r.y+32+i*stride,244,stride-4);
            bool selected=index==i;
            Widgets.DrawBoxSolid(row,selected ? Selected : Panel);
            if(selected) Bar(row.x,row.y,3,row.height,Gold);
            Widgets.DrawHighlightIfMouseover(row);
            float icon=Math.Min(30,row.height-6);
            AbilityMarks.Draw(i,49-icon/2,row.center.y-icon/2,icon,selected ? Gold : new Color(.83f,.7f,.49f));
            Label(72,row.y,94,row.height,Names[i],selected ? Gold : Light);
            Label(166,row.y,55,row.height,b.Scores[i].ToString(),Light,Center,Large);
            Bar(220,row.center.y-13,44,26,Ink);
            Label(220,row.y,44,row.height,Signed(Effects.Mod(b.Scores[i])),Gold,Center);
            TooltipHandler.TipRegion(row,Names[i]+" ("+(Ability)i+")\nModifier = floor((score − 10) / 2).");
            if(Widgets.ButtonInvisible(row)){index=i;scroll=Vector2.zero;}
        }
    }

    void EffectsPanel(Rect r,Pawn pawn,Block b,bool all)
    {
        var a=(Ability)index;
        int score=b.Scores[index], baseline=b.Baseline[index];
        string summary=b.Kind switch {
            "Natural"=>"Base "+b.Base[index]+"   /   Background "+Signed(Math.Min(3,b.Child[index]+b.Adult[index]))+
                "   /   Earned "+Signed(pawn.GetComp<OriginComp>().Build.Spent(index)),
            "Species"=>"Species "+baseline+"   /   Individual "+Signed(score-baseline),
            _=>b.Kind
        };
        Label(r.x+5,r.y,180,31,all?"All effects":Names[index],Gold,TextAnchor.MiddleLeft,Large);
        Label(r.x+182,r.y,r.width-192,31,all?"Combined changes from all six abilities":summary,Muted,Right);
        float width=r.width-18;
        float source=width-302, change=width-194, current=width-94;
        Label(r.x+8,r.y+32,source-10,26,"Stat",Muted);
        Label(r.x+source,r.y+32,106,26,"Sources",Muted,Center);
        Label(r.x+change,r.y+32,94,26,"Change",Muted,Right);
        Label(r.x+current,r.y+32,86,26,"Current",Muted,Right);
        TooltipHandler.TipRegion(new Rect(r.x+change,r.y+32,186,26),
            "Change combines all contributing abilities. Current is the final RimWorld stat, including other modifiers and limits.");
        var list=Registry.Stats.Where(k=>(all || Effects.All[k.Key].Uses(a)) &&
            (!pawn.RaceProps.Animal || k.Value.showOnAnimals)).ToList();
        if(!all)
        {
            int lead=list.FindIndex(k=>k.Key==Signature[index]);
            if(lead>0) (list[lead],list[0])=(list[0],list[lead]);
        }
        var view=new Rect(r.x,r.y+60,r.width,r.height-60);
        const int step=30;
        Widgets.BeginScrollView(view,ref scroll,new Rect(0,0,width,64+list.Count*step));
        try
        {
            float y=0;
            for(int track=0;track<2;track++)
            {
                bool major=track==0;
                if(!list.Any(k=>Effects.All[k.Key].Major==major)) continue;
                string caption=major ? "Major effects" : "Minor effects";
                Label(7,y,120,32,caption,Gold);
                Bar(120,y+16,width-260,1,Bronze);
                Label(width-140,y,132,32,major ? "Every two points" : "Every point",Muted,Right);
                if(!all && major)
                    TooltipHandler.TipRegion(new Rect(0,y,width,32),
                        Names[index]+" "+score+"   /   Next major improvement at "+(score+2-score%2)+
                        ".\nEach contributing ability uses its own even-score threshold.");
                y+=32;
                foreach(var item in list)
                {
                    var e=Effects.All[item.Key];
                    if(e.Major!=major) continue;
                    var row=new Rect(0,y,width,step-2);
                    y+=step;
                    if(row.yMax<scroll.y || row.y>scroll.y+view.height) continue;
                    var stat=item.Value;
                    bool off=stat.Worker.IsDisabledFor(pawn);
                    double value=e.Value(b.Scores,b.Baseline);
                    double gain=(value-(e.Offset?0:1))*(LowerBetter.Contains(item.Key)?-1:1);
                    Color tint=off || Math.Abs(gain)<0.000001 ? Muted : gain>0 ? Good : Bad;
                    Widgets.DrawBoxSolid(row,Panel);
                    Widgets.DrawHighlightIfMouseover(row);
                    Label(8,row.y,source-10,row.height,stat.LabelCap.ToString(),off ? Muted : Light);
                    Label(source,row.y,106,row.height,e.Sources(),Muted,Center);
                    Label(change,row.y,94,row.height,off?"—":e.Format(value),tint,Right);
                    Label(current,row.y,86,row.height,off?"Disabled":stat.Worker.ValueToStringFor(pawn),off ? Muted : Light,Right);
                    if(Mouse.IsOver(row))
                    {
                        string tip=stat.LabelCap+"\n"+stat.description+"\n";
                        for(int i=0;i<6;i++) if(e.Uses((Ability)i))
                        {
                            double weight=e.Weight(b.Scores,b.Baseline,(Ability)i);
                            tip+="\n"+(Ability)i+"   "+e.Describe((Ability)i)+"   ("+weight.ToString("0.##")+")";
                        }
                        tip+="\n\n"+(major?"Changes at even ability scores.":"Changes with each ability point.")+
                            "\npp = percentage points. Ratings apply before the vanilla curve.";
                        TooltipHandler.TipRegion(row,tip);
                    }
                }
            }
        }
        finally { Widgets.EndScrollView(); }
    }

    void OriginsPanel(Rect r,Pawn pawn,Block b)
    {
        bool human=b.Kind=="Natural";
        string[] heads=human ? new[]{"Base","Childhood","Adulthood","Earned","Score","Modifier"} :
            new[]{"Baseline","Variation","Score","Modifier"};
        float step=(r.width-187)/heads.Length;
        Label(r.x+13,r.y,164,29,"Ability",Muted);
        for(int j=0;j<heads.Length;j++) Label(r.x+187+j*step,r.y,step,29,heads[j],Muted,Center);
        float stride=Math.Min(51,(r.height-100)/6);
        for(int i=0;i<6;i++)
        {
            Rect row=new(r.x,r.y+31+i*stride,r.width,stride-3);
            Widgets.DrawBoxSolid(row,Panel);
            Widgets.DrawHighlightIfMouseover(row);
            float icon=Math.Min(26,row.height-3);
            AbilityMarks.Draw(i,row.x+14,row.center.y-icon/2,icon,Gold);
            Label(row.x+54,row.y,130,row.height,Names[i],Light);
            int[] values=human ? new[]{b.Base[i],b.Child[i],b.Adult[i],pawn.GetComp<OriginComp>().Build.Spent(i),b.Scores[i],Effects.Mod(b.Scores[i])} :
                new[]{b.Baseline[i],b.Scores[i]-b.Baseline[i],b.Scores[i],Effects.Mod(b.Scores[i])};
            for(int j=0;j<values.Length;j++)
            {
                bool total=j==values.Length-2;
                int v=values[j];
                string text=total || j==0 ? v.ToString() : v==0 && j<values.Length-1 ? "—" : Signed(v);
                Label(row.x+187+j*step,row.y,step,row.height,text,total ? Gold : j==0 || j==values.Length-1 ? Light :
                    v>0 ? Good : v<0 ? Bad : Muted,Center,total ? Large : GameFont.Small);
            }
            if(Widgets.ButtonInvisible(row)){index=i;page=0;scroll=Vector2.zero;}
        }
        float foot=r.y+33+6*stride;
        Bar(r.x,foot,r.width,human?60:34,Ink);
        Rule(r.x,foot,r.width);
        if(human)
        {
            Label(r.x+8,foot+4,r.width/2-10,27,"Childhood   /   "+(pawn.story?.Childhood?.TitleCapFor(pawn.gender) ?? "—"),Gold);
            Label(r.center.x,foot+4,r.width/2-8,27,"Adulthood   /   "+(pawn.story?.Adulthood?.TitleCapFor(pawn.gender) ?? "—"),Gold);
            Label(r.x+8,foot+31,r.width-16,27,"Childhood and adulthood together can add up to 3 points per ability.",Muted);
        }
        else Label(r.x+8,foot+6,r.width-16,25,b.Kind=="Species" ? "Effects use variation from this species’ normal scores." : b.Kind+"   •   No attribute adjustments",Muted);
    }
}
