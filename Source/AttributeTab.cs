using System;
using System.Linq;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

public sealed class AttributeTab : ITab
{
    static readonly string[] Names = {"Strength","Dexterity","Constitution","Intelligence","Wisdom","Charisma"};
    static readonly Color Gold = new(0.97f,0.79f,0.46f);
    static readonly Color Muted = new(0.70f,0.76f,0.81f);
    static readonly Color Ink = new(0.085f,0.11f,0.135f,0.9f);
    static readonly Color Selected = new(0.26f,0.23f,0.17f);
    static readonly Color Light = new(0.94f,0.95f,0.96f);
    int index, pawnId, page;
    Vector2 scroll;
    public AttributeTab()
    {
        labelKey = "RimDND_Attributes";
        size = new Vector2(710, 464);
    }
    public override bool IsVisible => SelThing is Pawn p && RimDndMod.Enabled(p) && p.GetComp<OriginComp>() != null;
    protected override void UpdateSize()
    {
        size = new Vector2(Math.Min(710, UI.screenWidth - 28), Math.Min(464, Math.Max(326, PaneTopY - 48)));
    }
    static void Label(float x, float y, float w, float h, string text, Color color,
        TextAnchor anchor = TextAnchor.MiddleLeft, GameFont font = GameFont.Small)
    {
        Text.Anchor = anchor;
        Text.Font = font;
        GUI.color = color;
        Widgets.Label(new Rect(x,y,w,h), text);
        GUI.color = Color.white;
    }
    static string Signed(int n) => n.ToString("+0;-0;0");
    protected override void FillTab()
    {
        if (SelThing is not Pawn p || p.GetComp<OriginComp>()?.Read() is not Block b) return;
        if (pawnId != p.thingIDNumber)
        {
            scroll = Vector2.zero;
            pawnId = p.thingIDNumber;
            if (p.skills == null && page == 2) page = 0;
        }
        var oldFont = Text.Font;
        var oldAnchor = Text.Anchor;
        bool wrap = Text.WordWrap;
        var oldColor = GUI.color;
        Text.WordWrap = false;
        try
        {
            float w = size.x, h = size.y;
            Label(16,9,w-315,32,p.LabelShortCap.ToString(),Gold,TextAnchor.MiddleLeft,GameFont.Medium);
            string[] pages = { "Effects", "Origins", "Skills" };
            for (int i = 0; i < (p.skills == null ? 2 : 3); i++)
            {
                Rect r = new(w-306+i*91,10,88,30);
                if (page == i) Widgets.DrawBoxSolid(r,Selected);
                Widgets.DrawHighlightIfMouseover(r);
                Label(r.x,r.y,r.width,r.height,pages[i],page == i ? Gold : Muted,TextAnchor.MiddleCenter);
                if (Widgets.ButtonInvisible(r)) { page=i; scroll=Vector2.zero; }
            }
            Widgets.DrawLineHorizontal(14,48,w-28);
            Label(23,51,110,26,"Ability",Muted);
            Label(135,51,47,26,"Score",Muted,TextAnchor.MiddleCenter);
            Label(182,51,42,26,"Mod",Muted,TextAnchor.MiddleCenter);
            float stride=(h-94)/6;
            for (int i=0;i<6;i++)
            {
                Rect row=new(14,78+i*stride,214,stride-4);
                bool active = i==index && page==0;
                Widgets.DrawBoxSolid(row,active ? Selected : Ink);
                if (active) Widgets.DrawBoxSolid(new Rect(row.x,row.y,3,row.height),Gold);
                Widgets.DrawHighlightIfMouseover(row);
                Label(25,row.y,114,row.height,Names[i],active ? Gold : Light);
                Label(139,row.y,43,row.height,b.Scores[i].ToString(),Light,TextAnchor.MiddleCenter,GameFont.Medium);
                Label(182,row.y,42,row.height,Signed(Effects.Mod(b.Scores[i])),Gold,TextAnchor.MiddleCenter);
                TooltipHandler.TipRegion(row,"View "+Names[i]+" effects. Modifier = floor((score − 10) / 2).");
                if (Widgets.ButtonInvisible(row)) { index=i; page=0; scroll=Vector2.zero; }
            }
            Rect body = new(244,58,w-258,h-74);
            if (page==1) OriginsPanel(body,p,b);
            else if (page==2 && p.skills!=null) SkillsPanel(body,p);
            else EffectsPanel(body,b,p);
        }
        finally { GUI.color=oldColor; Text.Font=oldFont; Text.Anchor=oldAnchor; Text.WordWrap=wrap; }
    }
    void EffectsPanel(Rect box, Block b, Pawn pawn)
    {
        Ability a=(Ability)index;
        int score=b.Scores[index], baseline=b.Baseline[index];
        double u=Effects.Minor(score)-Effects.Minor(baseline);
        int m=Effects.Mod(score)-Effects.Mod(baseline);
        Label(box.x,box.y,box.width,28, Names[index]+"   /   "+b.Kind+" "+b.Base[index]+
            (b.Kind=="Species" ? "   •   Species base "+baseline : "   •   Background "+Signed(score-b.Base[index])),Gold);
        Label(box.x+8,box.y+26,box.width-220,22,"Stat",Muted);
        Label(box.x+box.width-233,box.y+26,112,22,"Sources",Muted,TextAnchor.MiddleCenter);
        Label(box.x+box.width-124,box.y+26,98,22,"Combined",Muted,TextAnchor.MiddleRight);
        var list=Registry.Stats.Where(k=>Effects.All[k.Key].Uses(a) &&
            (!pawn.RaceProps.Animal || k.Value.showOnAnimals)).ToList();
        float width=box.width-18;
        Widgets.BeginScrollView(new Rect(box.x,box.y+56,box.width,box.height-56),ref scroll,new Rect(0,0,width,64+list.Count*30));
        try
        {
            float y=0;
            for (int track=0;track<2;track++)
            {
                bool major=track==0;
                string caption=major ? "Major   /   Modifier "+Signed(m) : "Minor   /   Point weight "+u.ToString("+0.##;-0.##;0");
                Label(4,y,width-8,30,caption,Gold);
                y+=30;
                foreach(var item in list)
                {
                    var e=Effects.All[item.Key];
                    if(e.Major!=major) continue;
                    var r=new Rect(0,y,width,28);
                    Widgets.DrawBoxSolid(r,Ink);
                    Widgets.DrawHighlightIfMouseover(r);
                    Label(8,y,width-219,28,item.Value.LabelCap.ToString(),Light);
                    Label(width-215,y,112,28,e.Sources(),Muted,TextAnchor.MiddleCenter);
                    bool disabled=item.Value.Worker.IsDisabledFor(pawn);
                    Label(width-116,y,108,28,disabled ? "Disabled" : e.Format(e.Value(b.Scores,b.Baseline)),disabled ? Muted : Gold,TextAnchor.MiddleRight);
                    TooltipHandler.TipRegion(r,item.Value.LabelCap+"\n"+item.Value.description+"\n\n"+e.Sources()+
                        "\n"+a+"   "+e.Describe(a)+"\nU = point weight. M = ability modifier. pp = percentage points.\nRatings apply before the vanilla curve.");
                    y+=30;
                }
            }
        }
        finally { Widgets.EndScrollView(); }
    }
    static void OriginsPanel(Rect box,Pawn p,Block b)
    {
        float step=(box.width-50)/4;
        string[] heads={"Base","Child","Adult","Total"};
        for(int j=0;j<4;j++) Label(box.x+50+j*step,box.y,step,24,heads[j],Muted,TextAnchor.MiddleCenter);
        float stride=Math.Min(38,(box.height-102)/6);
        for(int i=0;i<6;i++)
        {
            float y=box.y+26+i*stride;
            Widgets.DrawBoxSolid(new Rect(box.x,y,box.width,stride-2),Ink);
            Label(box.x+6,y,44,stride,((Ability)i).ToString(),Gold);
            string[] cols={b.Base[i].ToString(),Signed(b.Child[i]),Signed(b.Adult[i]),b.Scores[i].ToString()};
            for(int j=0;j<4;j++) Label(box.x+50+j*step,y,step,stride,cols[j],j==3 ? Gold : Light,TextAnchor.MiddleCenter);
        }
        float foot=box.y+30+6*stride;
        if (b.Kind=="Natural")
        {
            Label(box.x,foot,box.width,23,"Childhood    "+(p.story?.Childhood?.TitleCapFor(p.gender) ?? "—"),Light);
            Label(box.x,foot+23,box.width,23,"Adulthood    "+(p.story?.Adulthood?.TitleCapFor(p.gender) ?? "—"),Light);
            Label(box.x,foot+46,box.width,23,"Combined background bonus caps at +3 per ability.",Muted);
        }
        else Label(box.x,foot,box.width,24,b.Kind=="Species" ? "Effects use variation from this species’ normal scores." : b.Kind+"   •   No attribute adjustments",Muted);
    }
    void SkillsPanel(Rect box,Pawn p)
    {
        float width=box.width-18;
        Label(box.x+8,box.y,width-160,26,"Skill",Gold);
        Label(box.x+width-150,box.y,42,26,"Level",Gold,TextAnchor.MiddleCenter);
        Label(box.x+width-102,box.y,94,26,"Passion",Gold,TextAnchor.MiddleRight);
        float stride=Math.Clamp((float)Math.Floor((box.height-32)/Math.Max(1,p.skills.skills.Count)),26,30);
        Widgets.BeginScrollView(new Rect(box.x,box.y+32,box.width,box.height-32),ref scroll,new Rect(0,0,width,p.skills.skills.Count*stride));
        try
        {
            float y=0;
            foreach(var skill in p.skills.skills)
            {
                Widgets.DrawBoxSolid(new Rect(0,y,width,stride-2),Ink);
                Label(8,y,width-160,stride,skill.def.LabelCap.ToString(),Light);
                Label(width-150,y,42,stride,skill.TotallyDisabled ? "—" : skill.Level.ToString(),Gold,TextAnchor.MiddleCenter);
                Label(width-102,y,94,stride,skill.TotallyDisabled ? "Disabled" : skill.passion.ToString(),Muted,TextAnchor.MiddleRight);
                y+=stride;
            }
        }
        finally { Widgets.EndScrollView(); }
    }
}
