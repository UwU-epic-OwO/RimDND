using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    // Store exceptions by stable spell ID. Reordering the book cannot shift preparation.
    HashSet<string> toLearn,unprepared;
    internal const int ArcanePages=5;
    internal static readonly (string id,string name,int rank,int icon,string school,string detail)[] Pages={
        ("bolt","Fire Bolt",0,FeatureArt.Bolt,"Evocation","A free projectile. Gains damage at character levels 5, 11 and 17."),
        ("armor","Mage Armor",1,FeatureArt.Armor,"Abjuration","Clothing and ordinary armor are compatible. The ward ends when its capacity runs out."),
        ("shield","Shield",1,FeatureArt.Slot,"Abjuration","Find this spell in Reactions. Automated casts protect against the triggering hit, after existing wards."),
        ("ray","Scorching Ray",2,FeatureArt.Ray,"Evocation","Each higher slot adds one ray. All ranks share a cooldown and are prepared together."),
        ("haste","Haste",3,FeatureArt.Haste,"Transmutation","Self only. Concentration ends on a failed Constitution save, incapacitation or entering Rage."),
        ("spare", "Spare the Dying", 0, 100, "Necromancy", "Stabilize a bleeding patient without restoring lost health."),
        ("sacred", "Sacred Flame", 0, 101, "Evocation", "A focused strike of light. No projectile, splash or ignition."),
        ("word", "Healing Word", 1, 102, "Abjuration", "A quick rescue from behind the firing line."),
        ("cure", "Cure Wounds", 1, 103, "Abjuration", "Close the distance for stronger healing."),
        ("bless", "Bless", 1, 104, "Enchantment", "Cast on a firing line before battle. Repeated blessings do not stack."),
        ("restore", "Lesser Restoration", 2, 105, "Abjuration", "Hover over a patient to see the condition. Press Tab to cycle through eligible treatments."),
        ("massWord", "Mass Healing Word", 3, 106, "Abjuration", "Center the prayer on a wounded patient. The most urgent cases come first."),
        ("deathWard", "Death Ward", 4, 107, "Abjuration", "Protect a frontline pawn before a dangerous charge. Smaller hits still hurt."),
        ("massCure", "Mass Cure Wounds", 5, 108, "Abjuration", "Restore a wounded squad without moving into melee."),
        ("heal", "Heal", 6, 109, "Abjuration", "Focus your power on one badly wounded patient."),
        ("regenerate", "Regenerate", 7, 110, "Transmutation", "Sustained healing for a patient with multiple wounds."),
        ("holyAura", "Holy Aura", 8, 111, "Abjuration", "Bless allies within sight at the moment of casting. Protection travels with them."),
        ("massHeal", "Mass Heal", 9, 112, "Abjuration", "Reach every wounded ally in the area."),
        ("revivify", "Revivify", 3, 113, "Necromancy", "Reach the body before the one-minute window closes."),
        ("raise", "Raise Dead", 5, 114, "Necromancy", "Refrigeration keeps a body fresh, but does not stop the ten-day clock."),
        ("resurrect", "Resurrection", 7, 115, "Necromancy", "Rebuild lost natural parts. Installed replacements stay in place."),
        ("trueReturn", "True Resurrection", 9, 116, "Necromancy", "Even a skeleton can return. The body must still exist on the map."),
        ("guiding", "Guiding Bolt", 1, 117, "Evocation", "Time the strike just before an ally fires."),
        ("inflict", "Inflict Wounds", 1, 118, "Necromancy", "A close-range answer to armored attackers."),
        ("silence", "Silence", 2, 119, "Illusion", "Break enemy spell warmups without silencing your own side."),
        ("spirits", "Spirit Guardians", 3, 120, "Conjuration", "Move with the front line to keep enemies in the circle."),
        ("strike", "Flame Strike", 5, 121, "Evocation", "Call down a column of light on a cluster of foes."),
        ("blade", "Blade Barrier", 6, 122, "Evocation", "Protect your flanks with a moving ring of blades."),
        ("sun", "Sunburst", 8, 123, "Evocation", "Stun a wave of attackers and give allies time to retreat."),
        ("lifePrayer", "Prayer of Healing", 2, 124, "Abjuration", "A group prayer for wounded allies."),
        ("flare", "Scorching Light", 2, 125, "Evocation", "Sear a tightly packed group of attackers."),
        ("mirror", "Mirror Image", 2, 126, "Illusion", "Three illusory doubles intercept incoming attacks."),
        ("weapon", "Spiritual Weapon", 2, 127, "Evocation", "A spectral weapon fights alongside you."),
        ("guidance", "Guidance", 0, 128, "Divination", "Help an ally finish an urgent job. Does not stack with itself."),
        ("food", "Create Food and Water", 3, 129, "Conjuration", "Creates ordinary perishable food. Core RimWorld has no separate thirst need."),
        ("repose", "Gentle Repose", 2, 130, "Necromancy", "Preserves time left on revival spells. Renew for another 10 days. Cannot reverse decay or reopen an expired window."),
        ("greater", "Greater Restoration", 5, 131, "Abjuration", "Press Tab while aiming to choose a condition. Restoring a bad back leaves the pawn’s biological age unchanged."),
        ("antidote", "Protection from Poison", 2, 132, "Abjuration", "Toxic fallout continues. Shelter and protective clothing still help."),
        ("chill","Chill Touch",0,133,"Necromancy","Necrotic wounds bypass armor. Doctors can still tend wounds. Natural recovery continues."),
        ("falseLife","False Life",1,134,"Necromancy","A temporary reserve. Does not mend existing wounds."),
        ("enfeeble","Ray of Enfeeblement",2,135,"Necromancy","Ranged attacks and explosions retain their strength."),
        ("animate","Animate Dead",3,136,"Necromancy","Bind a humanlike corpse or skeleton. The original body stays available for revival. Gentle Repose ends the binding. Gear drops when the servant dissolves."),
        ("drain","Vampiric Touch",3,137,"Necromancy","Each cast delivers one armor-bypassing strike. Only recoverable injuries can close."),
        ("blight","Blight",4,138,"Necromancy","Withers living tissue through armor. Ineffective against mechanoids."),
        ("unseen","Unseen Servant",1,139,"Conjuration","One per Wizard. Persists until dismissed, destroyed or its master dies or leaves the colony. Cannot fight or equip gear."),
        ("familiar","Find Familiar",1,140,"Conjuration","Call one spirit cat. Select the familiar to dismiss it."),
        ("grease","Grease",1,141,"Conjuration","Slick a choke point. Everyone can slip, including allies."),
        ("misty","Misty Step",2,142,"Conjuration","Escape melee or cross a gap. Pick a visible, empty landing cell."),
        ("web","Web",2,143,"Conjuration","Slow a group to a crawl. Allies are also caught in the strands."),
        ("daggers","Cloud of Daggers",2,144,"Conjuration","Seal a narrow passage with whirling blades. Friendly fire."),
        ("door","Dimension Door",4,145,"Conjuration","Cross walls to explored ground. Only the caster travels."),
        ("tentacles","Black Tentacles",4,146,"Conjuration","Crush and entangle everyone within reach. Friendly fire."),
        ("cloudkill","Cloudkill",5,147,"Conjuration","A poison bank drifts away from you. Toxic resistance protects living targets. Friendly fire.")
    };
    internal int DivineRank=>Math.Min(9,((build?.Rank(PathClass.Cleric)??0)+1)/2);
    internal bool HasBook=>Active && (ArcaneRank>0 || DivineRank>0);
    internal static string DomainFor(string id)=>id switch{
        "lifePrayer"=>"Life","flare"=>"Light","mirror"=>"Trickery","weapon"=>"War",_=>null
    };
    internal static bool GraveSpell(string id)=>id is "animate" or "chill" or "falseLife" or "enfeeble" or "drain" or "blight";
    internal static bool WizardOnly(string id)=>id is "unseen" or "familiar" || GroundSpell(id) || GraveSpell(id);
    int WizardRank=>Math.Min(9,(Wizard+1)/2);
    static int PageRank(int i,int arcane,int divine,int wizard)=>i<ArcanePages?arcane:
        Pages[i].id=="repose"?Math.Max(wizard,divine):WizardOnly(Pages[i].id)?wizard:divine;
    internal bool InBook(int i)=>PageRank(i,ArcaneRank,DivineRank,WizardRank)>0 &&
        (DomainFor(Pages[i].id) is not string domain || build.Subclass(PathClass.Cleric)==domain);
    internal int NewPages=>toLearn?.Count??0;
    internal string BookLabel=>NewPages==0?"Spellbook":$"Spellbook +{NewPages}";
    internal bool AvailablePage(int i)=>HasBook && InBook(i) && Pages[i].rank<=PageRank(i,ArcaneRank,DivineRank,WizardRank);
    internal bool Learned(int i)=>AvailablePage(i) && toLearn?.Contains(Pages[i].id)!=true;
    internal bool Prepared(string id)
    {
        if(id.StartsWith("ray",StringComparison.Ordinal))id="ray";
        return toLearn?.Contains(id)!=true && unprepared?.Contains(id)!=true;
    }
    void ExposeBook(){
        Scribe_Collections.Look(ref toLearn,"rdNewSpells",LookMode.Value);
        Scribe_Collections.Look(ref unprepared,"rdStoredSpells",LookMode.Value);
        if(Scribe.mode!=LoadSaveMode.LoadingVars)return;
        int learn=0,stored=0;
        Scribe_Values.Look(ref learn,"rdLearn");
        Scribe_Values.Look(ref stored,"rdUnprepared");
        string[] legacy={"bolt","armor","shield","ray","haste"};
        for(int i=0;i<legacy.Length;i++){
            if((learn&(1<<i))!=0)(toLearn??=new()).Add(legacy[i]);
            if((stored&(1<<i))!=0)(unprepared??=new()).Add(legacy[i]);
        }
    }
    void UnlockPages(int previous,int divine,int wizard){
        // The initial kit is ready immediately. Advanced unlocks wait in the book.
        for(int i=0;i<Pages.Length;i++)
            if(Pages[i].rank>Math.Max(PageRank(i,previous,divine,wizard),1) && AvailablePage(i))(toLearn??=new()).Add(Pages[i].id);
    }
    internal bool ChangePage(int i)
    {
        if(!CanAdvance || (uint)i>=Pages.Length || !AvailablePage(i) || CastingSpell)return false;
        string id=Pages[i].id;
        if(!Learned(i))toLearn.Remove(id);
        else if(!(unprepared??=new()).Add(id))unprepared.Remove(id);
        trayKinds=null;
        return true;
    }
    internal void OpenBook(){if(HasBook && CanAdvance)CharacterSheet.Open(Caster,SheetPage.Book);}
}

internal sealed partial class Spellbook
{
    readonly OriginComp owner;
    SheetStyle Style=>owner.PawnStyle;
    static readonly Color Gold=new(1f,.82f,.51f),Light=new(.94f,.94f,.89f),Green=new(.52f,.91f,.71f);
    const TextAnchor Mid=TextAnchor.MiddleCenter;
    internal int selected;
    Vector2 scroll,listScroll;
    readonly int[] all;
    int[] indices;
    static readonly string[] Labels={"School","Rank","Class","Action"};
    readonly string[] filters=new string[Labels.Length];
    readonly string[][][] tags=new string[OriginComp.Pages.Length][][];
    IEnumerable<string> Classes(int i){
        var id=OriginComp.Pages[i].id;
        bool arcane=i<OriginComp.ArcanePages;
        if(owner.Wizard>0 && (arcane || id=="repose" || OriginComp.WizardOnly(id)))yield return "Wizard";
        if(!arcane){
            if(owner.DivineRank>0 && !OriginComp.WizardOnly(id))yield return "Cleric";
            yield break;
        }
        if(owner.Build.Rank(PathClass.Sorcerer)>0)yield return "Sorcerer";
        if(owner.Build.Subclass(PathClass.Fighter)=="Eldritch Knight")yield return "Eldritch Knight";
        if(owner.Build.Subclass(PathClass.Rogue)=="Arcane Trickster")yield return "Arcane Trickster";
    }
    static IEnumerable<string> Actions(string id,int rank){
        if(!OriginComp.Ritual(id,rank))yield return id=="shield"?"Reaction":"Regular";
        if(OriginComp.OptionalRitual(id) || OriginComp.Ritual(id,rank))yield return "Ritual";
    }
    bool Matches(int i,int skip=-1){
        for(int f=0;f<filters.Length;f++)
            if(f!=skip && filters[f]!=null && !tags[i][f].Contains(filters[f]))return false;
        return true;
    }
    void Filter(int f,string value){
        filters[f]=value;
        indices=all.Where(i=>Matches(i)).ToArray();
        if(!indices.Contains(selected))selected=indices[0];
        FocusSelection();
    }
    void FocusSelection(){
        scroll=Vector2.zero;
        listScroll=new Vector2(0,Math.Max(0,Array.IndexOf(indices,selected)-2)*62);
    }
    internal void ShowSchool(string school,string id){
        Array.Clear(filters,0,filters.Length);
        Filter(0,all.Any(i=>OriginComp.Pages[i].school==school)?school:null);
        selected=indices.Where(i=>OriginComp.Pages[i].id==id).DefaultIfEmpty(indices[0]).First();
        FocusSelection();
    }
    void Dropdown(Rect r,int f){
        bool active=filters[f]!=null;
        if(active || Mouse.IsOver(r))ClassWindow.OverviewWash(r,Style.Selected);
        ClassWindow.OverviewRule(r.x,r.yMax-2,r.width);
        TextLine(new(r.x+5,r.y,r.width-25,r.height),filters[f]??Labels[f],active?Gold:Light);
        TextLine(new(r.xMax-21,r.y,20,r.height),"▼",Style.Muted,Mid);
        TooltipHandler.TipRegion(r,Labels[f]+" · "+(filters[f]??"All"));
        if(!Widgets.ButtonInvisible(r))return;
        var menu=new List<FloatMenuOption>{new("All",()=>Filter(f,null))};
        var choices=all.Where(i=>Matches(i,f)).SelectMany(i=>tags[i][f]).Distinct();
        if(f!=1)choices=choices.OrderBy(s=>s);
        foreach(var value in choices)menu.Add(new FloatMenuOption(value,()=>Filter(f,value)));
        Find.WindowStack.Add(new FloatMenu(menu));
    }
    internal Spellbook(OriginComp c){
        owner=c;
        all=indices=Enumerable.Range(0,OriginComp.Pages.Length).Where(c.InBook)
            .OrderBy(i=>OriginComp.Pages[i].rank).ThenBy(i=>OriginComp.Pages[i].name).ToArray();
        foreach(int i in all){
            var page=OriginComp.Pages[i];
            tags[i]=new[]{new[]{page.school},new[]{page.rank==0?"Cantrip":"Rank "+page.rank},
                Classes(i).ToArray(),Actions(page.id,page.rank).ToArray()};
        }
        selected=-1;
        for(int i=0;i<OriginComp.Pages.Length;i++)if(c.AvailablePage(i)&&!c.Learned(i)){selected=i;break;}
        if(selected<0)selected=indices[0];
        FocusSelection();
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
    internal void Draw(Rect area)
    {
        Widgets.BeginGroup(area);
        try{
            float w=area.width,foot=area.height,left=Math.Min(304,w*.36f);
            float x=left+26,rw=w-x;
            int learned=0,ready=0;
            for(int i=0;i<OriginComp.Pages.Length;i++)if(owner.Learned(i)){
                learned++;if(owner.Prepared(OriginComp.Pages[i].id))ready++;
            }
            if(indices.Length==all.Length && filters.All(f=>f==null))
                TextLine(new(2,0,left,29),$"{learned} learned   ·   {ready} prepared   ·   {owner.NewPages} new",Style.Muted);
            else{
                TextLine(new(2,0,left-94,29),$"{indices.Length} of {all.Length} spells",Style.Muted);
                if(Link(new(left-94,0,90,27),"Clear filters")){
                    Array.Clear(filters,0,filters.Length);
                    Filter(0,null);
                }
            }
            const float row=62;
            const float top=94;
            for(int f=0;f<filters.Length;f++)
                Dropdown(new Rect((f%2)*left/2,30+(f/2)*30,left/2-4,28),f);
            Widgets.BeginScrollView(new Rect(0,top,left,foot-top-1),ref listScroll,new Rect(0,0,left-19,indices.Length*row));
            left-=19;
            try{for(int n=0;n<indices.Length;n++){
                int i=indices[n];
                var entry=OriginComp.Pages[i];
                bool known=owner.Learned(i),open=owner.AvailablePage(i),on=owner.Prepared(entry.id);
                var r=new Rect(0,n*row,left,row-3);
                if(i==selected||Mouse.IsOver(r))ClassWindow.OverviewWash(r,i==selected?Style.Selected:Style.Row);
                float size=Math.Min(49,r.height-7);
                FeatureArt.Draw(entry.icon,r.x+6,r.center.y-size/2,size,open?1f:.48f);
                TextLine(new(r.x+63,r.center.y-24,left-70,24),entry.name,i==selected?Gold:Light);
                string status=!open?"Locked":!known?"Learn now":on?"Prepared":"Stored";
                TextLine(new(r.x+63,r.center.y,left-70,24),(entry.rank==0?"Cantrip":"Rank "+entry.rank)+"   ·   "+status,!open?Style.Muted:!known?Gold:on?Green:Style.Muted);
                if(Widgets.ButtonInvisible(r)){selected=i;scroll=Vector2.zero;}
            }
            }finally{Widgets.EndScrollView();}
            var page=OriginComp.Pages[selected];
            var action=owner.SpellActions().FirstOrDefault(a=>a.Id==page.id);
            bool unlocked=owner.AvailablePage(selected);
            TextLine(new(x,0,rw,29),owner.SlotSummary,Style.Muted,Mid);
            FeatureArt.Draw(page.icon,x+rw/2-34,32,68);
            TextLine(new(x,100,rw,34),page.name,Gold,Mid,true);
            TextLine(new(x,134,rw,26),page.school+"   ·   "+(action?.Count??"Rank "+page.rank),Style.Muted,Mid);
            ClassWindow.OverviewRule(x,165,rw);
            string text=(action?.Description??(page.icon>=100?owner.DivineDescription(page.id):page.id=="haste"?"Double movement and work speed. Halve aim time and attack cooldowns for 20 seconds.":"Fire three flame projectiles at a target within 24 cells."))+"\n\n"+page.detail;
            text+="\n\n"+owner.CastingNotes(page.id);
            if(!unlocked && page.icon>=100)text+="\n\nUnlock at "+(page.id=="repose"?"Wizard or Cleric ":OriginComp.WizardOnly(page.id)?"Wizard ":"Cleric ")+(page.rank*2-1)+".";
            else if(!unlocked)text+="\n\nUnlock at Wizard or Sorcerer "+(page.rank==2?"3":"5")+", or Eldritch Knight or Arcane Trickster "+(page.rank==2?"7":"13")+".";
            else if(!owner.Learned(selected))text+="\n\nLearning is free and prepares the spell immediately.";
            else if(action?.CanAuto==true)text+="\n\nUnpreparing hides the spell and pauses Auto. Your settings are kept.";
            else text+="\n\nManual cast from the Spells tray.";
            var view=new Rect(x,175,rw,Math.Max(40,foot-227));
            Text.WordWrap=true;
            Widgets.BeginScrollView(view,ref scroll,new Rect(0,0,rw-19,Text.CalcHeight(text,rw-20)+5));
            try{GUI.color=Light;Widgets.Label(new Rect(0,0,rw-20,1000),text);}
            finally{Widgets.EndScrollView();GUI.color=Color.white;Text.WordWrap=false;}
            string label=!owner.Learned(selected)?"Learn & prepare":owner.Prepared(page.id)?"Unprepare":"Prepare";
            var control=new Rect(x+rw*.15f,foot-48,rw*.7f,37);
            if(unlocked && !owner.CastingSpell){
                if(Link(control,label,true))owner.ChangePage(selected);
            }else TextLine(control,unlocked?"Finish casting first":"Requires a higher class rank",Style.Muted,Mid);
        }finally{Widgets.EndGroup();}
    }
}
