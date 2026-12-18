using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed partial class ClassWindow
{
    // An isolated design fixture. No Pawn, OriginComp, Scribe or combat state is held here.
    internal sealed partial class WizardPreview : Window
    {
        internal enum Page { Overview, Attributes, Spellbook, Level }
        internal Page page=Page.Level;
        readonly SheetStyle theme=SheetStyle.For(SheetTheme.Moonrise);
        static readonly string[] tabs={"Overview","Attributes","Spellbook","Level up"};
        static readonly string[] names={"Strength","Dexterity","Constitution","Intelligence","Wisdom","Charisma"};
        readonly int[] scores={9,14,13,18,15,11};
        readonly int[] pending=new int[6];
        int ability=3, reward=0, pickedFeat, featView, previewRank=8;
        bool advanced;
        int points;
        int Level=>advanced?8:7;
        internal int Remaining=>points-pending.Sum();
        internal int Score(int i)=>scores[i]+pending[i];
        int Modifier=>Effects.Mod(scores[3]);
        string Signed(int n)=>n.ToString("+0;-0;0");
        int Learning=>advanced?2-learned.Count:0;
        Vector2 scroll, effectsScroll;
        public override Vector2 InitialSize=>new(Math.Min(UI.screenWidth-24,1130),Math.Min(UI.screenHeight-24,768));
        protected override float Margin=>0;
        internal WizardPreview()
        {
            forcePause=true;doCloseX=true;absorbInputAroundWindow=true;closeOnAccept=false;
        }
        internal void ShowFeats(){if(!advanced)reward=1;}
        internal void Advance()
        {
            if(advanced) return;
            advanced=true;
            if(reward==0) points=2;
            page=reward==0?Page.Attributes:Page.Overview;
        }
        internal void Adjust(int i,int delta)
        {
            ability=i;effectsScroll=Vector2.zero;
            if(delta==1 && Remaining>0 && Score(i)<20) pending[i]++;
            if(delta==-1 && pending[i]>0) pending[i]--;
        }
        internal void Apply()
        {
            points=Remaining;
            for(int i=0;i<6;i++){scores[i]+=pending[i];pending[i]=0;}
        }
        bool Button(Rect r,string label,bool hot=false,bool enabled=true)
        {
            if(hot || enabled && Mouse.IsOver(r)) Wash(r,theme.Selected);
            if(hot) Rule(r.x,r.yMax-2,r.width);
            TextAt(r.x,r.y,r.width,r.height,label,!enabled?Dim:hot||Mouse.IsOver(r)?Gold:Light,Mid,label=="+" || label=="−");
            return enabled && Widgets.ButtonInvisible(r);
        }
        void Title(float x,float y,float w,string label)=>TextAt(x,y,w,34,label,Gold,TextAnchor.MiddleLeft,true);
        static Texture2D spellAtlas;
        static void Art(int icon,float x,float y,float size)
        {
            if(icon>=0) FeatureArt.Draw(icon,x,y,size);
            else
            {
                int id=-1-icon;
                var atlas=spellAtlas??=ContentFinder<Texture2D>.Get("RimDND/Spells");
                GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),atlas,new Rect((id%4)*.25f+.003f,(3-id/4)*.25f+.004f,.244f,.243f));
            }
        }
        bool Row(float x,float y,float width,float height,int icon,string label,string text,bool active)
        {
            var r=new Rect(x,y,width,height);
            if(active||Mouse.IsOver(r)) Wash(r,active?theme.Selected:theme.Row);
            if(active) Rule(x,y+height-3,width);
            Art(icon,x+7,y+height/2-21,42);
            TextAt(x+58,y+4,width-62,25,label,active?Gold:Light);
            Paragraph(new Rect(x+58,y+27,width-63,height-31),text,theme.Muted);
            return Widgets.ButtonInvisible(r);
        }
        public override void DoWindowContents(Rect rect)
        {
            var font=Text.Font;var anchor=Text.Anchor;var color=GUI.color;bool wrap=Text.WordWrap;
            try
            {
                GUI.color=Color.white;Text.WordWrap=false;
                theme.Paint(rect.size);
                float w=rect.width-96;
                Wash(new Rect(0,7,420,106),Dark);
                Art(-16,50,30,65);
                Title(124,30,230,"Ilyra Vale");
                TextAt(125,62,262,26,"Wizard "+Level+"    /    Evocation",Light);
                Wash(new Rect(rect.width-398,4,416,110),Dark);
                Art(FeatureArt.Level,rect.width-333,24,76);
                TextAt(rect.width-333,44,76,38,Level.ToString(),Light,Mid,true);
                Title(rect.width-246,29,195,advanced?"Level gained":"Level available");
                TextAt(rect.width-245,62,190,25,advanced?"0 / 4800 XP":"4200 / 4200 XP",theme.Muted);
                Wash(new Rect(-90,51,rect.width+180,rect.height),new Color(.01f,.03f,.04f,.84f));
                float step=w/4;
                for(int i=0;i<4;i++)
                {
                    string suffix=i==1 && points>0?(pending.Sum()>0?"   ·   Draft":"   ·   "+Remaining+" points"):i==2 && Learning>0?"   ·   Learn "+Learning:"";
                    if(Button(new Rect(48+i*step,107,step,43),tabs[i]+suffix,page==(Page)i)) {if(i==2 && page!=Page.Spellbook)OpenBook(Learning>0);else page=(Page)i;scroll=Vector2.zero;}
                }
                var box=new Rect(48,162,w,rect.height-246);
                float width=Math.Max(950,w-18);
                Widgets.BeginScrollView(box,ref scroll,new Rect(0,0,width,510));
                try{
                    switch(page){
                        case Page.Level: LevelPage(width);break;
                        case Page.Attributes: Abilities(width);break;
                        case Page.Overview: Overview(width);break;
                        default: Spells(width);break;
                    }
                } finally {Widgets.EndScrollView();}
                float y=rect.height-74;
                Rule(44,y-4,rect.width-88);
                TextAt(76,y,310,40,"PREVIEW    /    Sample character only",theme.Muted);
                if(Button(new Rect(rect.width-249,y,166,39),"Exit preview")) Close();
            }
            finally {Text.Font=font; Text.Anchor=anchor; GUI.color=color; Text.WordWrap=wrap;}
        }
        static readonly string[] feats={"Spell Sniper","Alert","Resilient"};
        static readonly string[] traits={"Gain extra range on aimed spells.","React faster when combat starts.","Improve resistance to hostile magic."};
        static readonly int[] marks={-1,-7,FeatureArt.Armor};
        void LevelPage(float w)
        {
            float l=335,x=l+30,v=w-x;
            Fill(l,8,1,482,new Color(.9f,.7f,.4f,.45f));
            Title(4,2,l,"Wizard   /   Rank 8");
            TextAt(5,38,l,27,advanced?"Chosen reward":"Choose a reward",theme.Muted);
            if(Row(0,72,l-13,81,FeatureArt.ASI,"Ability score improvement","Bank 2 points. Spend them later on the Attributes page.",reward==0)&&!advanced)reward=0;
            if(Row(0,159,l-13,76,FeatureArt.Training,"Choose a feat","Gain one permanent feature.",reward==1)&&!advanced)reward=1;
            if(reward==1)
            {
                for(int j=0;j<3;j++)
                    if(Row(0,241+j*65,l-13,64,marks[j],feats[j],traits[j],pickedFeat==j)&&!advanced)pickedFeat=j;
            }
            else
            {
                Rule(8,259,l-25);
                Title(5,270,l,"Automatic gains");
                Row(0,311,l-14,62,FeatureArt.Slot,"Tier 4 spell slots","1  →  2 slots per rest",false);
                Row(0,377,l-14,65,FeatureArt.Book,"Spellbook expanded","Learn 2 spells in the spellbook.",false);
            }
            if(Button(new Rect(2,454,l-18,44),advanced?"Open spellbook":"Take Wizard 8",true))
            {
                if(advanced)OpenBook(Learning>0);else Advance();
            }
            Title(x,2,v,"Character progression");
            TextAt(x,40,v,22,"LEVEL                CLASS                         FEATURES",theme.Muted);
            Rule(x,68,v);
            string[] labels={"Tier 3 slots","Sculpt Spells","Tier 4 slots","ASI or feat","Tier 5 slots","Empowered Evocation"};
            int[] icons={11,6,11,reward==0?9:8,11,6};
            for(int i=0;i<6;i++)
            {
                int n=i+5;float y=75+i*50;
                var r=new Rect(x,y,v,49);
                if(n==previewRank||Mouse.IsOver(r)) Wash(r,theme.Selected);
                if(n==Level){
                    Art(15,x+2,y,48);TextAt(x+2,y,48,49,n.ToString(),Light,Mid);
                } else TextAt(x,y,66,49,n==8?"NEXT  8":n.ToString(),n==8?Gold:Dim,Mid);
                TextAt(x+91,y,129,49,"Wizard "+n,n<=Level?Green:n==8?Gold:theme.Muted);
                Art(icons[i],x+221,y+7,35);
                TextAt(x+266,y,v-408,49,n==8&&advanced?reward==0?"ASI +2":feats[pickedFeat]:labels[i],Accent(icons[i],Light));
                {
                    Art(14,x+v-140,y+8,32);
                    TextAt(x+v-102,y,102,49,"+2 spells",theme.Muted);
                }
                if(Widgets.ButtonInvisible(r))previewRank=n;
            }
            Rule(x,388,v);
            Art(icons[previewRank-5],x+3,410,65);
            Title(x+85,399,v-90,previewRank==8?"Wizard 8    /    Spellcraft":labels[previewRank-5]);
            string[] details={"Tier 3 spells become available to learn.","Protect allies near the edge of your area spells.","Learn spells up to tier 4 and gain one tier 4 slot.","Gain a second tier 4 slot. Select your two new spells in the spellbook after leveling.","Tier 5 spells become available to learn.","Your Intelligence modifier increases damage dealt by evocation spells."};
            Paragraph(new Rect(x+86,434,v-91,62),details[previewRank-5],Light);
        }
        void Abilities(float w)
        {
            float l=440,x=l+32,v=w-x;
            Title(5,3,l,"Ability scores");
            Art(9,l-174,4,33);
            TextAt(l-134,5,130,32,Remaining+" points left",Gold);
            TextAt(6,44,166,25,"ABILITY",theme.Muted);
            TextAt(172,44,80,25,"SCORE",theme.Muted,Mid);
            TextAt(259,44,65,25,"MOD",theme.Muted,Mid);
            Rule(4,76,l-8);
            for(int i=0;i<6;i++){
                float y=81+i*55;
                if(i==ability) Wash(new Rect(0,y,l,53),theme.Selected);
                AbilityMarks.Draw(i,10,y+11,30,i==ability?Gold:Light);
                TextAt(52,y,120,52,names[i],i==ability?Gold:Light);
                TextAt(164,y,95,52,pending[i]==0?scores[i].ToString():scores[i]+" → "+Score(i),pending[i]>0?Green:Light,Mid,true);
                TextAt(259,y,65,52,Signed(Effects.Mod(Score(i))),Gold,Mid);
                if(Widgets.ButtonInvisible(new Rect(3,y,320,52))){ability=i;effectsScroll=Vector2.zero;}
                if(Button(new Rect(332,y+6,42,40),"−",false,pending[i]>0)) Adjust(i,-1);
                if(Button(new Rect(385,y+6,42,40),"+",Remaining>0&&Score(i)<20,Remaining>0&&Score(i)<20)) Adjust(i,1);
            }
            Rule(4,419,l-8);
            TextAt(4,428,l,26,"Maximum score 20    ·    Unspent points stay available.",theme.Muted);
            if(Button(new Rect(5,462,135,39),"Reset draft",false,pending.Sum()>0))Array.Clear(pending,0,6);
            if(Button(new Rect(182,462,248,39),"Apply "+pending.Sum()+" points",pending.Sum()>0,pending.Sum()>0))Apply();
            Fill(l+9,7,1,482,new Color(.9f,.7f,.4f,.45f));
            Title(x,3,v,names[ability]+"    /    Changes");
            TextAt(x,43,v,26,"Ability bonuses before other RimWorld modifiers",theme.Muted);
            Rule(x,76,v);
            int[] after=scores.Select((n,i)=>n+pending[i]).ToArray();
            var rows=Registry.Stats.Where(k=>Effects.All[k.Key].Uses((Ability)ability)).OrderByDescending(k=>Effects.All[k.Key].Major).ToList();
            Widgets.BeginScrollView(new Rect(x,84,v,335),ref effectsScroll,new Rect(0,0,v-18,rows.Count*38+66));
            try{
                float y=0;
                foreach(bool major in new[]{true,false}){
                    TextAt(0,y,v-182,31,major?"Major effects":"Minor effects",Gold);
                    TextAt(v-204,y,87,31,"Current",theme.Muted,Right);
                    TextAt(v-112,y,87,31,"Preview",theme.Muted,Right);y+=33;
                    foreach(var k in rows){
                        var e=Effects.All[k.Key];if(e.Major!=major)continue;
                        string a=e.Format(e.Value(scores,null)),b=e.Format(e.Value(after,null));
                        TextAt(0,y,v-215,38,k.Value.LabelCap.ToString(),Light);
                        TextAt(v-204,y,87,38,a,theme.Muted,Right);
                        TextAt(v-112,y,87,38,b,a==b?Light:Green,Right);y+=38;
                    }
                }
            }finally{Widgets.EndScrollView();}
            Rule(x,423,v);
            Art(14,x,441,48);
            TextAt(x+62,436,v-64,29,"Wizard spell save difficulty",Gold);
            TextAt(x+62,467,v-64,27,$"{11+Modifier}  →  {11+Effects.Mod(after[3])}     ·     Intelligence governs wizard spells",Light);
        }
        void Overview(float w)
        {
            float l=344,x=l+38,v=w-x;
            Art(-16,6,5,68);
            Title(88,8,l-88,"School of Evocation");
            TextAt(89,44,l-88,28,"Wizard "+Level+"    /    Scholar",theme.Muted);
            Rule(0,92,l);
            string[] keys={"Spellcasting ability","Spell save difficulty","Prepared spells","Known spells + cantrips","Unspent ASI points"};
            string[] values={"INT  "+scores[3],(11+Modifier).ToString(),prepared.Count+" / 10",(12+learned.Count)+" + 3",points.ToString()};
            for(int i=0;i<keys.Length;i++){
                TextAt(8,102+i*39,l-121,39,keys[i],Light);
                TextAt(l-117,102+i*39,110,39,values[i],Gold,Right);
            }
            Rule(0,306,l);
            Title(7,318,l-9,"Spell slots");
            Slots(6,365,l-10);
            if(Button(new Rect(8,449,l-16,44),Learning>0?$"Learn {Learning} new spells":"Open spellbook",true))OpenBook(Learning>0);
            Fill(l+17,4,1,488,new Color(.9f,.7f,.4f,.45f));
            Title(x,2,v,"Feats & class features");
            TextAt(x,41,v,28,"Select a feature to inspect its effects.",theme.Muted);
            string[] labels={"War Caster","Scholarship","Arcane Recovery","Evocation","Sculpt Spells",reward==0?"Ability score improvement":feats[pickedFeat]};
            int[] icons={-2,8,5,6,-4,reward==0?9:marks[pickedFeat]};
            string[] sources={"Feat   ·   Level 4","Training   ·   Level 1","Wizard   ·   Level 2","School   ·   Level 3","School   ·   Level 6","Level 8"};
            string[] details={"Keep concentration more easily when injured.","Research speed +4% and reading speed +4%.","Recover spent spell slots once per rest.","Add 2 damage to each hit from an evocation spell.","Allies near the edge of your blast take less damage. Fire on the ground can still spread.",reward==0?"Gain two points to spend on the Attributes page.":traits[pickedFeat]};
            for(int i=0;i<(advanced?6:5);i++)
                if(Row(x+(i%2)*v/2,86+(i/2)*88,v/2-5,81,icons[i],labels[i],sources[i],featView==i))featView=i;
            Rule(x,367,v);
            Art(icons[featView],x,395,70);
            Title(x+87,384,v-89,labels[featView]);
            Paragraph(new Rect(x+88,421,v-90,74),details[featView],Light);
        }
        readonly HashSet<int> learned=new(),prepared=new(){0,1,2,4,5,7,8,10};
        int filter,spell=12,tier;
        internal void Cantrips(){OpenBook();filter=3;spell=18;}
        Vector2 bookScroll;
        static readonly (string name,int icon,int tier,string school,string range,string effect)[] spells={
            ("Mage Armor",4,1,"Abjuration","Self   ·   6 hours","Absorb up to 30 ranged damage. Wearing a shield belt suspends this barrier."),
            ("Magic Missile",-1,1,"Evocation","28 cells   ·   Instant","Launch three guided darts that strike for 5 damage each."),
            ("Shield",-2,1,"Abjuration","Self   ·   5 seconds","Deflect incoming shots with a brief arcane ward."),
            ("Feather Fall",-5,1,"Transmutation","Ally   ·   20 seconds","Slow a fall and reduce stagger after a hard landing."),
            ("Misty Step",-6,2,"Conjuration","12 cells   ·   Instant","Teleport to a visible unoccupied cell."),
            ("Scorching Ray",7,2,"Evocation","24 cells   ·   Instant","Fire three burning rays. Allies caught in the firing line can be hit."),
            ("See Invisibility",-7,2,"Divination","Self   ·   1 hour","Reveal hidden enemies close to the caster."),
            ("Fireball",12,3,"Evocation","28 cells   ·   4 cell radius","Explode on impact for 35 flame damage. Ignites terrain and can hit allies."),
            ("Haste",13,3,"Transmutation","24 cells   ·   60 seconds","Double movement and work speed. Halve aiming time and attack recovery."),
            ("Fly",-12,3,"Transmutation","Ally   ·   60 seconds","Travel over obstacles and difficult terrain."),
            ("Counterspell",-9,3,"Abjuration","18 cells   ·   Reaction","Interrupt an enemy spell before it takes effect."),
            ("Blight",-13,4,"Necromancy","16 cells   ·   Instant","Drain life from a target. Plants are especially vulnerable."),
            ("Wall of Fire",-11,4,"Evocation","26 cells   ·   30 seconds","Raise a 9-cell curtain of flame. Crossing it burns allies and enemies alike. Nearby fuel can ignite."),
            ("Ice Storm",-3,4,"Evocation","28 cells   ·   5 cell radius","Hail deals cold and blunt damage and slows movement through the impact zone."),
            ("Lightning Bolt",-8,3,"Evocation","30 cells   ·   Line","A lightning strike pierces pawns in a straight line and can stun mechanoids."),
            ("Levitate",-10,2,"Transmutation","18 cells   ·   20 seconds","Suspend a pawn above the ground, preventing movement."),
            ("Greater Invisibility",-15,4,"Illusion","Ally   ·   30 seconds","Conceal an ally even while they attack."),
            ("Arcane Blade",-14,2,"Conjuration","Self   ·   60 seconds","Summon an enchanted blade for close combat."),
            ("Fire Bolt",3,0,"Evocation","24 cells   ·   5 second cooldown","Hurl a bolt of fire. It can ignite targets and hit allies in its path."),
            ("Mage Hand",-4,0,"Conjuration","12 cells   ·   10 seconds","Move a small item to a nearby empty cell without approaching it."),
            ("Ray of Frost",-3,0,"Evocation","18 cells   ·   5 second cooldown","Chill a target, slowing its movement for a few seconds.")
        };
        bool Known(int id)=>id<12||spells[id].tier==0||learned.Contains(id);
        internal bool Learn(int id)=>Learning>0 && !Known(id) && learned.Add(id);
        internal bool Prepare(int id)=>spells[id].tier>0 && Known(id) && (prepared.Remove(id) || prepared.Count<10 && prepared.Add(id));
        internal void OpenBook(bool study=false)
        {
            page=Page.Spellbook;filter=study?2:0;spell=study?12:8;tier=0;bookScroll=Vector2.zero;
        }
        void Slots(float x,float y,float w)
        {
            for(int j=0;j<4;j++){
                float a=x+j*w/4;
                TextAt(a,y,w/4,24,"Tier "+(j+1),theme.Muted,Mid);
                int max=j==0?4:j<3?3:advanced?2:1;
                for(int k=0;k<max;k++) Art(11,a+w/8+(k-max*.5f)*18,y+27,18);
            }
        }
        void Spells(float w)
        {
            float l=w*.596f,x=l+28,v=w-x;
            Title(2,3,l-4,"Wizard spellbook");
            TextAt(l-224,5,218,31,$"Prepared   {prepared.Count} / 10",Green,Right);
            string[] filters={"Grimoire","Prepared","Learn   ·   "+Learning+" left","Cantrips"};
            for(int i=0;i<4;i++)
                if(Button(new Rect(i*l/4,48,l/4-9,39),filters[i],filter==i))
                {filter=i;tier=0;bookScroll=Vector2.zero;spell=i==2?12:8;}
            if(filter==3) TextAt(7,96,l-14,29,"Always available. Cantrips use no spell slots.",theme.Muted);
            else for(int i=0;i<=4;i++)
                if(Button(new Rect(i*l/5,96,l/5-8,29),i==0?"All tiers":"Tier "+i,tier==i))
                {tier=i;bookScroll=Vector2.zero;}
            var ids=Enumerable.Range(0,spells.Length).Where(i=>(tier==0||spells[i].tier==tier) &&
                (filter==3?spells[i].tier==0:spells[i].tier>0 && (filter==0?Known(i):filter==1?prepared.Contains(i):!Known(i)))).ToList();
            if(!ids.Contains(spell) && ids.Count>0)spell=ids[0];
            float col=(l-22)/2;
            Widgets.BeginScrollView(new Rect(0,136,l,353),ref bookScroll,new Rect(0,0,l-18,((ids.Count+1)/2)*70));
            try{
                if(ids.Count==0)TextAt(7,20,l-32,40,"No spells match this filter.",theme.Muted);
                for(int k=0;k<ids.Count;k++){
                    int id=ids[k];var s=spells[id];
                    float a=(k%2)*col,b=(k/2)*70;
                    if(Row(a,b,col-3,68,s.icon,s.name,s.tier==0?s.school:$"Tier {s.tier}   ·   {s.school}",spell==id))spell=id;
                    if(prepared.Contains(id)) TextAt(a+col-25,b,20,27,"◆",Green,Mid);
                }
            }finally{Widgets.EndScrollView();}
            Fill(l+10,9,1,484,new Color(.9f,.7f,.4f,.45f));
            Slots(x,3,v);
            Rule(x,67,v);
            if(ids.Count==0)return;
            var info=spells[spell];
            Art(info.icon,x+(v-102)/2,80,102);
            TextAt(x,193,v,34,info.name,Gold,Mid,true);
            TextAt(x,229,v,26,info.tier==0?"Cantrip    /    "+info.school:$"Tier {info.tier}    /    {info.school}",theme.Muted,Mid);
            TextAt(x,260,v,26,info.range,Light,Mid);
            Rule(x,300,v);
            Paragraph(new Rect(x+13,312,v-26,70),info.effect,Light);
            if(info.tier==0){ TextAt(x,399,v,36,"At will    /    No preparation required",Green,Mid);return; }
            bool known=Known(spell),ready=prepared.Contains(spell);
            TextAt(x,387,v,28,known?ready?"Prepared   ·   Ready to cast":"In your grimoire":Learning>0?$"{Learning} spell choices remaining":"No spell choices remaining",theme.Muted,Mid);
            bool enabled=known?ready||prepared.Count<10:Learning>0;
            if(Button(new Rect(x+24,433,v-48,48),known?ready?"Unprepare spell":"Prepare spell":"Learn spell",enabled,enabled)){
                if(known)Prepare(spell);else Learn(spell);
            }
        }
    }
}
