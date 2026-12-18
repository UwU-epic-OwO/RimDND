using System;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    // Stable save bits. An absent field keeps every previously unlocked spell usable.
    int toLearn,unprepared;
    internal static readonly (string id,string name,int rank,int icon,string school,string detail)[] Pages={
        ("bolt","Fire Bolt",0,FeatureArt.Bolt,"Evocation","A free projectile. Gains damage at character levels 5, 11 and 17."),
        ("armor","Mage Armor",1,FeatureArt.Armor,"Abjuration","Clothing and ordinary armor are compatible. The ward ends when its capacity runs out."),
        ("shield","Shield",1,FeatureArt.Slot,"Abjuration","Find this spell in Reactions. Automated casts protect against the triggering hit, after existing wards."),
        ("ray","Scorching Ray",2,FeatureArt.Ray,"Evocation","Each higher slot adds one ray. All ranks share a cooldown and are prepared together."),
        ("haste","Haste",3,FeatureArt.Haste,"Transmutation","Self only. Concentration ends on a failed Constitution save, incapacitation or entering Rage.")
    };
    internal bool HasBook=>Active && ArcaneRank>0;
    internal int NewPages=>System.Numerics.BitOperations.PopCount((uint)toLearn);
    internal string BookLabel=>NewPages==0?"Spellbook":$"Spellbook +{NewPages}";
    internal bool AvailablePage(int i)=>HasBook && Pages[i].rank<=ArcaneRank;
    internal bool Learned(int i)=>AvailablePage(i) && (toLearn & (1<<i))==0;
    internal bool Prepared(string id)
    {
        if((toLearn|unprepared)==0)return true;
        if(id.StartsWith("ray",StringComparison.Ordinal))id="ray";
        for(int i=0;i<Pages.Length;i++)
            if(Pages[i].id==id)return ((toLearn|unprepared)&(1<<i))==0;
        return true;
    }
    void ExposeBook(){
        Scribe_Values.Look(ref toLearn,"rdLearn");
        Scribe_Values.Look(ref unprepared,"rdUnprepared");
    }
    void UnlockPages(int previous){
        if(ArcaneRank<=previous)return;
        // The initial kit is ready immediately. Advanced unlocks wait in the book.
        for(int i=0;i<Pages.Length;i++)
            if(Pages[i].rank>Math.Max(previous,1) && AvailablePage(i))toLearn|=1<<i;
    }
    internal bool ChangePage(int i)
    {
        if(!CanAdvance || (uint)i>=Pages.Length || !AvailablePage(i) || CastingSpell)return false;
        int bit=1<<i;
        if(!Learned(i))toLearn&=~bit;
        else unprepared^=bit;
        trayKinds=null;
        return true;
    }
    internal void OpenBook(){if(HasBook && CanAdvance)Find.WindowStack.Add(new Spellbook(this));}
}

internal sealed class Spellbook : Window
{
    readonly OriginComp owner;
    SheetStyle Style=>owner.PawnStyle;
    static readonly Color Gold=new(1f,.82f,.51f),Light=new(.94f,.94f,.89f),Green=new(.52f,.91f,.71f);
    const TextAnchor Mid=TextAnchor.MiddleCenter;
    internal int selected;
    Vector2 scroll;
    public override Vector2 InitialSize=>new(Math.Min(UI.screenWidth-24,990),Math.Min(UI.screenHeight-24,638));
    protected override float Margin=>0;
    internal Spellbook(OriginComp c){
        owner=c;forcePause=true;doCloseX=true;closeOnAccept=false;absorbInputAroundWindow=true;
        selected=-1;
        for(int i=0;i<OriginComp.Pages.Length;i++)if(c.AvailablePage(i)&&!c.Learned(i)){selected=i;break;}
        if(selected<0)selected=0;
    }
    static void TextLine(Rect r,string s,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool large=false){
        Text.Font=large?GameFont.Medium:GameFont.Small;Text.Anchor=align;GUI.color=color;
        var shown=s.Truncate(r.width);
        Widgets.Label(r,shown);
        if(shown!=s)TooltipHandler.TipRegion(r,s);
        Text.Font=GameFont.Small;Text.Anchor=TextAnchor.UpperLeft;GUI.color=Color.white;
    }
    bool Link(Rect r,string text,bool active=false){
        bool hot=Mouse.IsOver(r);
        if(active||hot)ClassWindow.OverviewWash(r,Style.Selected);
        ClassWindow.OverviewRule(r.x,r.yMax-2,r.width);
        TextLine(r,text,active||hot?Gold:Light,Mid);
        return Widgets.ButtonInvisible(r);
    }
    public override void DoWindowContents(Rect rect){
        if(!owner.HasBook || !owner.CanAdvance){Close();return;}
        var font=Text.Font;var anchor=Text.Anchor;var color=GUI.color;bool wrap=Text.WordWrap;
        try{
            GUI.color=Color.white;Text.WordWrap=false;Style.Paint(rect.size);
            float w=rect.width-92,foot=rect.height-86,left=Math.Min(324,w*.37f);
            float x=46+left+30,rw=w-left-30;
            ClassWindow.OverviewWash(new Rect(-95,10,rect.width+190,100),new Color(.01f,.02f,.04f,.78f));
            FeatureArt.Draw(FeatureArt.Book,44,35,62);
            TextLine(new(120,29,w-258,40),owner.parent.LabelShortCap+"   /   Spellbook",Gold,TextAnchor.MiddleLeft,true);
            TextLine(new(120,68,w-251,27),owner.SlotSummary,Style.Muted);
            owner.ThemeButton(new(46+w-156,46,156,36));
            ClassWindow.OverviewRule(46,107,w);
            int learned=0,ready=0;
            for(int i=0;i<OriginComp.Pages.Length;i++)if(owner.Learned(i)){
                learned++;if(owner.Prepared(OriginComp.Pages[i].id))ready++;
            }
            TextLine(new(46,115,left,32),$"{learned} learned   ·   {ready} prepared   ·   {owner.NewPages} new",Style.Muted);
            float row=Math.Min(76,(foot-155)/OriginComp.Pages.Length);
            for(int i=0;i<OriginComp.Pages.Length;i++){
                var entry=OriginComp.Pages[i];
                bool known=owner.Learned(i),open=owner.AvailablePage(i),on=owner.Prepared(entry.id);
                var r=new Rect(46,149+i*row,left,row-3);
                if(i==selected||Mouse.IsOver(r))ClassWindow.OverviewWash(r,i==selected?Style.Selected:Style.Row);
                float size=Math.Min(49,r.height-7);
                FeatureArt.Draw(entry.icon,r.x+6,r.center.y-size/2,size,open?1f:.48f);
                TextLine(new(r.x+63,r.center.y-24,left-70,24),entry.name,i==selected?Gold:Light);
                string status=!open?"Locked":!known?"Learn now":on?"Prepared":"Stored";
                TextLine(new(r.x+63,r.center.y,left-70,24),(entry.rank==0?"Cantrip":"Rank "+entry.rank)+"   ·   "+status,!open?Style.Muted:!known?Gold:on?Green:Style.Muted);
                if(Widgets.ButtonInvisible(r)){selected=i;scroll=Vector2.zero;}
            }
            var page=OriginComp.Pages[selected];
            var action=owner.SpellActions().FirstOrDefault(a=>a.Id==page.id);
            bool unlocked=owner.AvailablePage(selected);
            FeatureArt.Draw(page.icon,x+rw/2-40,122,80);
            TextLine(new(x,204,rw,40),page.name,Gold,Mid,true);
            TextLine(new(x,244,rw,26),page.school+"   ·   "+(action?.Count??"Rank "+page.rank),Style.Muted,Mid);
            ClassWindow.OverviewRule(x,278,rw);
            string text=(action?.Description??(page.id=="haste"?"Double movement and work speed. Halve aim time and attack cooldowns for 20 seconds.":"Fire three flame projectiles at a target within 24 cells."))+"\n\n"+page.detail;
            if(!unlocked)text+="\n\nUnlock at Wizard or Sorcerer "+(page.rank==2?"3":"5")+", or Eldritch Knight or Arcane Trickster "+(page.rank==2?"7":"13")+".";
            else text+="\n\n"+(owner.Learned(selected)?"Unpreparing removes all ranks from combat and automation. Your Auto settings are kept.":"Learning is free and prepares the spell immediately.");
            var view=new Rect(x,292,rw,Math.Max(40,foot-349));
            Text.WordWrap=true;
            Widgets.BeginScrollView(view,ref scroll,new Rect(0,0,rw-19,Text.CalcHeight(text,rw-20)+5));
            try{GUI.color=Light;Widgets.Label(new Rect(0,0,rw-20,1000),text);}
            finally{Widgets.EndScrollView();GUI.color=Color.white;Text.WordWrap=false;}
            string label=!owner.Learned(selected)?"Learn & prepare":owner.Prepared(page.id)?"Unprepare":"Prepare";
            var control=new Rect(x+rw*.15f,foot-48,rw*.7f,37);
            if(unlocked && !owner.CastingSpell){
                if(Link(control,label,true))owner.ChangePage(selected);
            }else TextLine(control,unlocked?"Finish casting first":"Requires a higher class rank",Style.Muted,Mid);
            ClassWindow.OverviewRule(46,foot,w);
            if(Link(new(46,foot+9,165,36),"Class planner")){Close();Find.WindowStack.WindowOfType<ClassOverview>()?.Close();owner.OpenPlanner();}
            if(Link(new(230,foot+9,135,36),"Overview")){Close();if(Find.WindowStack.WindowOfType<ClassOverview>()==null)owner.OpenOverview();}
            if(Link(new(46+w-125,foot+9,125,36),"Done"))Close();
        }finally{Text.WordWrap=wrap;Text.Font=font;Text.Anchor=anchor;GUI.color=color;}
    }
}
