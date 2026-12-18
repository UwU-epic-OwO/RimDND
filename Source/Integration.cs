using RimWorld;
using Verse;
using UnityEngine;
using System;
using System.Collections.Generic;

namespace RimDND;

public enum WorldMode { Living, Neutral, ClassesOnly }

public sealed class Options : ModSettings
{
    public WorldMode mode;
    public SheetTheme theme;
    public bool autoTemplates=true,normalizeAnimals;
    public bool showSaveHistory=true,showSaveText=true;
    public string excluded = "";
    public override void ExposeData()
    {
        Scribe_Values.Look(ref showSaveHistory,"rrSaveHistory",true);
        Scribe_Values.Look(ref showSaveText,"rrSaveText",true);
        Scribe_Values.Look(ref mode, "mode", WorldMode.Living);
        Scribe_Values.Look(ref theme, "sheetTheme", SheetTheme.Moonrise);
        Scribe_Values.Look(ref autoTemplates,"autoTemplates",true);
        Scribe_Values.Look(ref normalizeAnimals,"normalizeAnimals");
        Scribe_Values.Look(ref excluded, "excluded", "");
    }
}

public sealed class RimDndMod : Mod
{
    internal static Options Settings;
    static readonly HashSet<string> Exclusions = new(StringComparer.OrdinalIgnoreCase);
    internal static bool Included(Pawn p) => p is not SummonedPawn && !Exclusions.Contains(p.def.defName);
    internal static bool Enabled(Pawn p) => Included(p) && (Settings?.mode != WorldMode.ClassesOnly ||
        p.GetComp<OriginComp>()?.Build.Level > 0);
    public RimDndMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<Options>();
        Refresh();
    }
    static void Refresh()
    {
        Exclusions.Clear();
        foreach (string id in (Settings.excluded ?? "").Split(',')) Exclusions.Add(id.Trim());
    }
    public override string SettingsCategory() => "RimRealms";
    public override void WriteSettings()
    {
        base.WriteSettings();
        Refresh();
        foreach (var stat in Registry.Affected) stat.Worker.TryClearCache();
    }
    Vector2 settingsScroll;
    public override void DoSettingsWindowContents(Rect rect)
    {
        var menu = new Listing_Standard();
        var content=new Rect(0,0,rect.width-20,Math.Max(rect.height,685));
        Widgets.BeginScrollView(rect,ref settingsScroll,content);
        menu.Begin(content);
        menu.Label("Character sheet theme");
        foreach (SheetTheme theme in Enum.GetValues<SheetTheme>())
            if (menu.RadioButton(theme.ToString(),Settings.theme==theme)) Settings.theme=theme;
        menu.GapLine();
        menu.Label("Saving throws");
        menu.CheckboxLabeled("Show save results above pawns",ref Settings.showSaveText,
            "Briefly show the ability and outcome. No combat prompts.");
        menu.CheckboxLabeled("Keep and display saving throw history",ref Settings.showSaveHistory,
            "Keep the last 200 rolls in this colony. Turning this off pauses recording and hides existing rolls. Roll outcomes are unaffected.");
        menu.GapLine();
        menu.Label("Attribute rules for all saves");
        menu.Gap();
        if (menu.RadioButton("Living world   •   Generated abilities and stat effects", Settings.mode == WorldMode.Living))
            Settings.mode = WorldMode.Living;
        if (menu.RadioButton("Neutral   •   Display six 10s and leave stats unchanged", Settings.mode == WorldMode.Neutral))
            Settings.mode = WorldMode.Neutral;
        if (menu.RadioButton("Classes only   •   Only classed pawns receive attributes. Use Choose class to enroll.", Settings.mode == WorldMode.ClassesOnly))
            Settings.mode = WorldMode.ClassesOnly;
        menu.GapLine();
        menu.CheckboxLabeled("Infer missing animal templates and backstory bonuses",ref Settings.autoTemplates,
            "Uses loaded race stats and backstory skills, including those from mods. Existing rolls are preserved.");
        menu.CheckboxLabeled("Normalize animal effects against the human score curve",ref Settings.normalizeAnimals,
            "Off compares individual scores with the species template. On applies the human curve and removes the typical species bonus. Both keep a typical animal at its original stats.");
        menu.Label("Exclude races by ThingDef name, separated by commas (e.g. Human, Bear_Grizzly)");
        Settings.excluded = menu.TextEntry(Settings.excluded);
        menu.Gap();
        menu.Label("Changes apply when settings close. Switching modes preserves previously generated attributes.");
        menu.End();
        Widgets.EndScrollView();
    }
}

[StaticConstructorOnStartup]
internal static class Registry
{
    internal static readonly Dictionary<string,StatDef> Stats = new();
    internal static readonly List<StatDef> Affected = new();
    static Registry()
    {
        var caravan=WorldObjectDefOf.Caravan;
        caravan.comps=caravan.comps==null?new():new(caravan.comps);
        caravan.comps.Add(new WorldObjectCompProperties{compClass=typeof(CaravanMagic)});
        var tab = InspectTabManager.GetSharedInstance(typeof(AttributeTab));
        foreach (ThingDef race in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if(race.thingClass!=null && typeof(Corpse).IsAssignableFrom(race.thingClass) && race.comps!=null){
                int rot=race.comps.FindIndex(c=>c.compClass==typeof(CompRottable));
                if(rot>=0){
                    race.comps=new(race.comps);
                    race.comps.Insert(rot,new CompProperties(typeof(ReposeComp)));
                    race.comps.Insert(rot+2,new CompProperties(typeof(ReposeEndComp)));
                }
            }
            if (race.race == null || race.thingClass == null || !typeof(Pawn).IsAssignableFrom(race.thingClass)) continue;
            // Copy lists so inherited or shared race definitions cannot mutate each other.
            race.comps = race.comps == null ? new() : new(race.comps);
            race.comps.Add(new CompProperties(typeof(OriginComp)));
            race.inspectorTabsResolved = race.inspectorTabsResolved == null ? new() : new(race.inspectorTabsResolved);
            race.inspectorTabsResolved.Add(tab);
        }
        var toxic=StatDefOf.ToxicResistance;
        toxic.parts=toxic.parts==null?new():new(toxic.parts);
        toxic.parts.Add(new PoisonWardPart());
        foreach (var pair in Effects.All)
        {
            var stat = DefDatabase<StatDef>.GetNamedSilentFail(pair.Key);
            if (stat == null) { Log.Warning("[RimRealms] Missing stat " + pair.Key); continue; }
            Stats.Add(pair.Key, stat);
            Affected.Add(stat);
            stat.parts = stat.parts == null ? new() : new(stat.parts);
            stat.parts.Add(new AttributePart { parentStat = stat, effect = pair.Value });
        }
        foreach (string id in new[]{"WorkSpeedGlobal","SmoothingSpeed"})
        {
            var stat=DefDatabase<StatDef>.GetNamed(id);
            stat.parts=stat.parts==null ? new() : new(stat.parts);
            Affected.Add(stat);
        }
        foreach (var stat in Affected)
            stat.parts.Add(new ClassPart { parentStat=stat });
    }
}

public sealed class AttributePart : StatPart
{
    internal Effect effect;
    bool Get(StatRequest request, out double change)
    {
        change = 0;
        if (request.Thing is not Pawn p || RimDndMod.Settings?.mode == WorldMode.Neutral) return false;
        var data = p.GetComp<OriginComp>()?.Read();
        if (data == null) return false;
        change = data.Value(effect);
        return Math.Abs(change - (effect.Offset ? 0 : 1)) > 0.000001;
    }
    public override void TransformValue(StatRequest req, ref float val)
    {
        if (Get(req, out double change)) val = (float)(effect.Offset ? val + change : val * change);
    }
    public override string ExplanationPart(StatRequest req)
    {
        if (!Get(req, out double value)) return null;
        return "RimRealms · " + effect.Sources() + "   " + effect.Format(value);
    }
    public override bool ForceShow(StatRequest req) =>
        parentStat.showOnPawns && parentStat.hideAtValue == 1f && req.Thing is Pawn p &&
        (parentStat.showOnAnimals || !p.RaceProps.Animal) &&
        !parentStat.Worker.IsDisabledFor(p) && Get(req, out _);
}
