using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed partial class ClassWindow
{
    // This view never writes to Progression. The smoke test supplies additional rows
    // through the same layout without adding playable classes to the release.
    internal sealed class PathRow
    {
        internal string name;
        internal int earned;
        internal readonly List<Unlock>[] cells=Enumerable.Range(0,21).Select(_=>new List<Unlock>()).ToArray();
        internal PathRow(string title,int ranks){ name=title; earned=ranks; }
        internal void Add(int n,int icon,string title,string description,string state,Color color)
            => cells[n].Add(new Unlock{icon=icon,title=title,description=description,state=state,color=color});
        internal float Height=>Math.Max(46,6+cells.Max(c=>c.Count)*38);
    }
    internal sealed class Unlock
    {
        internal int icon;
        internal string title,description,state;
        internal Color color;
    }
    PathRow[] paths;
    Vector2 pathScroll;
    int firstRank=1,selectedRow,selectedRank,selectedIndex;
    internal bool Comparing=>paths!=null;
    internal void ViewPaths(PathRow[] rows=null,int requestedRank=0)
    {
        paths=rows??Enum.GetValues(typeof(PathClass)).Cast<PathClass>().Select(CreateRow).ToArray();
        pathScroll=Vector2.zero;
        firstRank=1;
        Highlight((int)path,Math.Min(3,Rank),0);
        if(requestedRank>0)
        {
            var cells=paths[selectedRow].cells;
            int nearest=Enumerable.Range(1,20).Where(n=>cells[n].Count>0)
                .OrderBy(n=>Math.Abs(n-requestedRank)).First();
            Highlight(selectedRow,nearest,0);
        }
    }
    internal void Highlight(int row,int n,int index)
    {
        selectedRow=row;selectedRank=n;selectedIndex=index;
        revealSelection=true;
    }
    bool revealSelection;
    internal void ReturnToBuild()=>paths=null;
    internal void ScrollPaths(float offset)=>pathScroll.y=offset;
    internal float PathOffset=>pathScroll.y;
    PathRow CreateRow(PathClass c)
    {
        var row=new PathRow(c.ToString(),c==PathClass.Fighter ? Build.Fighter : Build.Wizard);
        for(int i=1;i<order.Length;i++)
        {
            if(order[i]!=c) continue;
            string state=(i<Next?"Earned":i==Next?"Next":"Forecast")+" at character level "+i;
            Color color=i<Next?Green:i==Next?Gold:Dim;
            void Add(Gift g)
            {
                var data=cards[(int)g];
                row.Add(rank[i],data.icon,data.name,Description(i,g),state,color);
            }
            foreach(var g in Features(i)) Add(g);
            if(TrainingAt(i)) Add(Gift.Training);
        }
        // Design sketches only. Keep them separate from live grants and save data.
        void Proposal(int n,int icon,string title,string text)
            =>row.Add(n,icon,title,text,"Proposed   /   Unavailable",new Color(.47f,.49f,.54f));
        foreach(int n in new[]{4,8,12,16})
            Proposal(n,FeatureArt.ASI,"ASI or feat","Ability Score Improvement (ASI) raises your ability scores. Alternatively, choose a feat.");
        if(c==PathClass.Fighter)
        {
            Proposal(5,FeatureArt.Attack,"Extra Attack","Shorter attack recovery for sustained weapon combat.");
            Proposal(11,FeatureArt.Attack,"Extra Attack II","Further improve attack speed with equipped weapons.");
            Proposal(17,FeatureArt.Surge,"Surge II","Gain another burst of speed before you need to recharge.");
            Proposal(20,FeatureArt.Champion,"Legend","Reach the highest tier of sustained weapon attacks.");
        }
        else
        {
            Proposal(5,FeatureArt.Fireball,"Fireball","Unlock an area spell that can ignite targets and terrain. Allies in the blast are at risk.");
            Proposal(5,FeatureArt.Haste,"Haste","Temporarily accelerate movement, work, aiming and attacks.");
            for(int tier=3;tier<=9;tier++)
                Proposal(2*tier-1,FeatureArt.Slot,$"Tier {tier} slots",$"Unlock tier {tier} spell slots. Ranked slots are planned. The current build uses a shared pool.");
            Proposal(20,FeatureArt.Book,"Signature spells","Specialize in favorite spells to cast them more often.");
        }
        return row;
    }
    void DrawPaths(float w,float h)
    {
        Fill(0,0,w,h,Dark);
        const float left=122, top=121;
        float width=w-left-24;
        int count=Math.Clamp((int)(width/162),1,5);
        if(revealSelection && (selectedRank<firstRank || selectedRank>=firstRank+count))
            firstRank=1+(selectedRank-1)/count*count;
        revealSelection=false;
        firstRank=Math.Clamp(firstRank,1,21-count);
        float step=width/count;
        TextAt(14,5,175,36,"Class paths",Gold,TextAnchor.MiddleLeft,true);
        TextAt(178,6,w-390,34,"Each row follows one class, independent of total level.",Theme.Muted);
        TextAt(w-220,6,105,34,$"{firstRank}–{firstRank+count-1} of 20",Gold,Right);
        if(count<20)
        {
            if(Pick(new Rect(w-102,7,42,30),"<",false,"Earlier ranks",firstRank>1)) firstRank=Math.Max(1,firstRank-count);
            if(Pick(new Rect(w-53,7,42,30),">",false,"Later ranks",firstRank+count<=20)) firstRank=Math.Min(21-count,firstRank+count);
        }
        TextAt(16,44,left-18,33,"Jump to rank",Theme.Muted);
        for(int n=1;n<=20;n++)
        {
            var jump=new Rect(left+(n-1)*width/20,44,width/20-2,31);
            bool onPage=n>=firstRank && n<firstRank+count;
            Widgets.DrawBoxSolid(jump,onPage ? Theme.Selected : Theme.Row);
            if(onPage) Fill(jump.x,jump.yMax-2,jump.width,2,Gold);
            Widgets.DrawHighlightIfMouseover(jump);
            TextAt(jump.x,jump.y,jump.width,30,n.ToString(),onPage?Gold:Light,Mid);
            if(Widgets.ButtonInvisible(jump)) firstRank=Math.Min(21-count,1+(n-1)/count*count);
        }
        Fill(10,86,w-20,33,Theme.Row);
        TextAt(19,86,left-22,33,"Class rank",Gold);
        for(int n=firstRank;n<firstRank+count;n++)
            TextAt(left+(n-firstRank)*step,86,step-2,33,"Rank "+n,n==selectedRank?Gold:Light,Mid);
        float viewport=Math.Max(46,h-top-143);
        float surplus=Math.Max(0,viewport-paths.Sum(p=>p.Height))/paths.Length;
        float total=paths.Sum(p=>p.Height)+surplus*paths.Length;
        pathScroll.y=Math.Clamp(pathScroll.y,0,Math.Max(0,total-viewport));
        Widgets.BeginScrollView(new Rect(0,top,w,viewport),ref pathScroll,new Rect(0,0,w-18,total));
        try
        {
            float y=0;
            for(int r=0;r<paths.Length;r++)
            {
                var row=paths[r];
                float rh=row.Height+surplus;
                if(y+rh>=pathScroll.y && y<=pathScroll.y+viewport)
                {
                    Fill(10,y,left-13,rh-3,r==selectedRow?Theme.Selected:Theme.Row);
                    TextAt(16,y+rh/2-24,left-20,24,row.name,r==selectedRow?Gold:Light,Mid);
                    TextAt(16,y+rh/2,left-20,21,"Rank "+row.earned,Green,Mid);
                    TooltipHandler.TipRegion(new Rect(10,y,left-13,rh-3),row.name+"   /   "+row.earned+" ranks earned");
                    for(int n=firstRank;n<firstRank+count;n++)
                    {
                        float x=left+(n-firstRank)*step;
                        Fill(x,y,step-2,rh-3,n==selectedRank && r==selectedRow?Theme.Selected:Theme.Row);
                        var items=row.cells[n];
                        if(items.Count==0) TextAt(x,y,step-2,rh-3,"·",Dim,Mid);
                        for(int k=0;k<items.Count;k++)
                        {
                            var item=items[k];
                            float spacing=Math.Min(52,(rh-4)/items.Count);
                            var b=new Rect(x+2,y+(rh-items.Count*spacing)/2+spacing*k,step-6,spacing-3);
                            bool selected=r==selectedRow && n==selectedRank && k==selectedIndex;
                            Color accent=item.icon switch {
                                FeatureArt.ASI=>new Color(.52f,1f,.69f),
                                FeatureArt.Attack=>new Color(1f,.72f,.45f),
                                FeatureArt.Slot=>new Color(.54f,.84f,1f),
                                _=>Color.clear
                            };
                            bool major=accent.a>0;
                            if(major)
                            {
                                Widgets.DrawBoxSolid(b,new Color(accent.r,accent.g,accent.b,.12f));
                                Fill(b.x,b.y,3,b.height,accent);
                            }
                            if(selected) Fill(b.x,b.yMax-2,b.width,2,Gold);
                            Widgets.DrawHighlightIfMouseover(b);
                            bool future=n>row.earned && item.color!=Gold;
                            float size=Math.Min(b.height,major?39:33);
                            FeatureArt.Draw(item.icon,b.x+5,b.y+(b.height-size)/2,size,selected||major||!future ? 1f:.78f);
                            Text.WordWrap=true;Text.Font=GameFont.Small;Text.Anchor=TextAnchor.MiddleLeft;
                            GUI.color=major?accent:selected?Gold:future?new Color(.78f,.81f,.84f):item.color;
                            Widgets.Label(new Rect(b.x+47,b.y,b.width-48,b.height),item.title);
                            Text.WordWrap=false;GUI.color=Color.white;
                            TooltipHandler.TipRegion(b,row.name+" "+n+"   /   "+item.title+"\n"+item.state+"\n"+item.description);
                            if(Widgets.ButtonInvisible(b)) Highlight(r,n,k);
                        }
                    }
                }
                y+=rh;
            }
        }
        finally { Widgets.EndScrollView(); }
        float bottom=h-141;
        void Key(float x,int icon,string label)
        {
            FeatureArt.Draw(icon,x,bottom+3,24);
            TextAt(x+30,bottom,116,30,label,Light);
        }
        Key(16,FeatureArt.ASI,"ASI or feat");
        Key(151,FeatureArt.Attack,"Extra Attack");
        Key(298,FeatureArt.Slot,"Spell slots");
        TextAt(436,bottom,w-458,30,"Ranks 4–20 are proposals only.",Theme.Muted,Right);
        var current=paths[selectedRow];
        var info=current.cells[selectedRank][selectedIndex];
        Fill(10,bottom+35,w-20,101,Theme.Row);
        FeatureArt.Draw(info.icon,21,bottom+57,54);
        TextAt(88,bottom+39,w-398,34,current.name+" "+selectedRank+"    /    "+info.title,Gold,TextAnchor.MiddleLeft,true);
        TextAt(w-304,bottom+40,278,32,info.state,Light,Right);
        Text.WordWrap=true;Text.Anchor=TextAnchor.UpperLeft;Text.Font=GameFont.Small;
        Widgets.Label(new Rect(88,bottom+76,w-114,58),info.description);
        Text.WordWrap=false;
    }
}
