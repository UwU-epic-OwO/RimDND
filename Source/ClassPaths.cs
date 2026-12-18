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
        internal float Height=>Math.Max(46,10+cells.Max(c=>c.Count)*32);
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
            firstRank=Math.Max(1,requestedRank-2);
            var cells=paths[selectedRow].cells;
            int nearest=Enumerable.Range(1,20).Where(n=>cells[n].Count>0)
                .OrderBy(n=>Math.Abs(n-requestedRank)).First();
            Highlight(selectedRow,nearest,0);
        }
    }
    internal void Highlight(int row,int n,int index)
    {
        selectedRow=row;selectedRank=n;selectedIndex=index;
    }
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
            Proposal(n,11,"Feat or ability increase","Choose a feat or improve your ability scores. The available options are still in design.");
        if(c==PathClass.Fighter)
        {
            Proposal(5,0,"Extra Attack","Shorter attack recovery for sustained weapon combat.");
            Proposal(11,0,"Extra Attack II","Further improve attack speed with equipped weapons.");
            Proposal(17,6,"Greater Action Surge","Gain another burst of speed before you need to recharge.");
            Proposal(20,5,"Legendary fighter","Reach the highest tier of sustained weapon attacks.");
        }
        else
        {
            Proposal(5,7,"Fireball","Unlock an area spell that can ignite targets and terrain. Allies in the blast are at risk.");
            Proposal(5,1,"Haste","Temporarily accelerate movement, work, aiming and attacks.");
            Proposal(11,9,"Sixth-tier magic","Unlock higher-tier spell choices in the spellbook.");
            Proposal(17,9,"Ninth-tier magic","Unlock the most powerful spells, including large-scale battlefield magic.");
            Proposal(20,3,"Signature spells","Specialize in favorite spells to cast them more often.");
        }
        return row;
    }
    void DrawPaths(float w,float h)
    {
        Fill(0,0,w,h,Dark);
        const float left=138, top=81;
        float width=w-left-24;
        int count=Math.Clamp((int)(width/36),1,20);
        firstRank=Math.Clamp(firstRank,1,21-count);
        float step=width/count;
        TextAt(14,5,175,36,"Class paths",Gold,TextAnchor.MiddleLeft,true);
        TextAt(188,6,w-300,34,"Compare class ranks independently of character level.",Theme.Muted);
        if(count<20)
        {
            if(Pick(new Rect(w-102,7,42,30),"<",false,"Earlier ranks",firstRank>1)) firstRank=Math.Max(1,firstRank-count);
            if(Pick(new Rect(w-53,7,42,30),">",false,"Later ranks",firstRank+count<=20)) firstRank=Math.Min(21-count,firstRank+count);
        }
        Fill(10,45,w-20,33,Theme.Row);
        TextAt(19,45,left-22,33,"Class rank",Gold);
        for(int n=firstRank;n<firstRank+count;n++)
            TextAt(left+(n-firstRank)*step,45,step-2,33,n.ToString(),n==selectedRank?Gold:Light,Mid);
        float viewport=h-top-152;
        float total=paths.Sum(p=>p.Height);
        pathScroll.y=Math.Clamp(pathScroll.y,0,Math.Max(0,total-viewport));
        Widgets.BeginScrollView(new Rect(0,top,w,viewport),ref pathScroll,new Rect(0,0,w-18,total));
        try
        {
            float y=0;
            for(int r=0;r<paths.Length;r++)
            {
                var row=paths[r];
                float rh=row.Height;
                if(y+rh>=pathScroll.y && y<=pathScroll.y+viewport)
                {
                    Fill(10,y,left-13,rh-3,r==selectedRow?Theme.Selected:Theme.Row);
                    TextAt(18,y,left-45,rh-3,row.name,r==selectedRow?Gold:Light);
                    TextAt(left-30,y,24,rh-3,row.earned.ToString(),Green,Mid);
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
                            var b=new Rect(x+(step-32)/2,y+(rh-items.Count*32)/2+32*k,30,30);
                            bool selected=r==selectedRow && n==selectedRank && k==selectedIndex;
                            Widgets.DrawBoxSolid(b,Dark);
                            if(selected)
                            {
                                Fill(b.x,b.y,b.width,2,Light);
                                Fill(b.x,b.yMax-2,b.width,2,Light);
                            }
                            Widgets.DrawHighlightIfMouseover(b);
                            AbilityMarks.Draw(item.icon,b.x+3,b.y+3,24,item.color);
                            TooltipHandler.TipRegion(b,row.name+" "+n+"   /   "+item.title+"\n"+item.state+"\n"+item.description);
                            if(Widgets.ButtonInvisible(b)) Highlight(r,n,k);
                        }
                    }
                }
                y+=rh;
            }
        }
        finally { Widgets.EndScrollView(); }
        float bottom=h-146;
        TextAt(16,bottom,w-32,30,"Green   Earned        Gold   Next        Grey   Forecast        Ranks 4–20 are proposals only. Dots mark undecided ranks.",Theme.Muted);
        var current=paths[selectedRow];
        var info=current.cells[selectedRank][selectedIndex];
        Fill(10,bottom+35,w-20,101,Theme.Row);
        AbilityMarks.Draw(info.icon,24,bottom+60,48,Gold);
        TextAt(88,bottom+39,w-398,34,current.name+" "+selectedRank+"    /    "+info.title,Gold,TextAnchor.MiddleLeft,true);
        TextAt(w-304,bottom+40,278,32,info.state,Light,Right);
        Text.WordWrap=true;Text.Anchor=TextAnchor.UpperLeft;Text.Font=GameFont.Small;
        Widgets.Label(new Rect(88,bottom+76,w-114,58),info.description);
        Text.WordWrap=false;
    }
}
