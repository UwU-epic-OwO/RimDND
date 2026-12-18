using System;
using System.IO;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

[StaticConstructorOnStartup]
internal static class ProbeStartup
{
    static ProbeStartup()
    {
        if (!GenCommandLine.CommandLineArgPassed("rimdndprobe")) return;
        File.AppendAllText(Path.Combine(GenFilePaths.SaveDataFolderPath,"probe.txt"),
            $"Defs loaded. {Registry.Stats.Count} stat parts, tab registered = {ThingDefOf.Human.inspectorTabsResolved.Any(t=>t is AttributeTab)}\n");
    }
}

// Only compiled by Build.ps1 -Smoke and explicitly enabled in an isolated quicktest.
public sealed class GameProbe : GameComponent
{
    int frames;
    AttributeTab sheet;
    void Capture()
    {
        int frame = ++frames;
        if (frame == 15)
        {
            Find.TickManager.Pause();
            RimDndMod.Settings.theme=SheetTheme.Moonrise;
            var p = Find.CurrentMap.mapPawns.FreeColonists.OrderByDescending(x =>
                x.skills.skills.Count(s=>!s.TotallyDisabled)).First();
            Find.Selector.Select(p);
            sheet = (AttributeTab)InspectPaneUtility.OpenTab(typeof(AttributeTab));
        }
        if (frame == 36 || frame == 56 || frame == 76)
        {
            if(frame==56) RimDndMod.Settings.theme=SheetTheme.Ember;
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            typeof(AttributeTab).GetField("page",flags).SetValue(sheet,frame==36 ? 1 : frame==56 ? 2 : 0);
            if (frame==76) typeof(AttributeTab).GetField("index",flags).SetValue(sheet,1);
        }
        if(frame==95)
        {
            RimDndMod.Settings.theme=SheetTheme.Classic;
        }
        if(frame==115)
        {
            RimDndMod.Settings.theme=SheetTheme.Moonrise;
            var animal=Find.CurrentMap.mapPawns.AllPawnsSpawned.FirstOrDefault(p=>p.RaceProps.Animal);
            if(animal!=null)
            {
                Find.Selector.ClearSelection();
                Find.Selector.Select(animal);
                sheet=(AttributeTab)InspectPaneUtility.OpenTab(typeof(AttributeTab));
                typeof(AttributeTab).GetField("page",System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance).SetValue(sheet,1);
            }
        }
        string name = frame switch { 30=>"Strength",50=>"Origins",70=>"AllEffects",90=>"Dexterity",
            110=>"Classic",135 when Find.Selector.SingleSelectedThing is Pawn p && p.RaceProps.Animal=>"Animal",_=>null };
        if(name!=null) UnityEngine.ScreenCapture.CaptureScreenshot(Path.Combine(GenFilePaths.SaveDataFolderPath,name+".png"));
        if(frame==155) UnityEngine.Application.Quit();
    }
    public GameProbe(Game game) {}
    public override void GameComponentUpdate()
    {
        if (GenCommandLine.CommandLineArgPassed("rimdndscreens")) { Capture(); return; }
        if (!GenCommandLine.CommandLineArgPassed("rimdndprobe") || ++frames > 160 || frames%40!=0) return;
        string file = Path.Combine(GenFilePaths.SaveDataFolderPath,"probe.txt");
        try
        {
            Pawn p = Find.CurrentMap.mapPawns.FreeColonists.First();
            if (frames==40)
            {
                Block b=p.GetComp<OriginComp>().Read();
                File.AppendAllText(file, $"Pawn {b.Pack()}  stats {Registry.Stats.Count}\n");
                foreach (var entry in Registry.Stats)
                {
                    if(entry.Value.Worker.IsDisabledFor(p)) continue;
                    float n=p.GetStatValue(entry.Value);
                    if (!float.IsFinite(n)) throw new Exception(entry.Key);
                    entry.Value.Worker.GetExplanationUnfinalized(StatRequest.For(p),ToStringNumberSense.Absolute);
                }
                Find.Selector.Select(p);
                if (InspectPaneUtility.OpenTab(typeof(AttributeTab)) is not AttributeTab) throw new Exception("Tab unavailable");
                File.AppendAllText(file,"Opened sheet\n");
            }
            if(frames==80)
            {
                var active = p.GetComp<OriginComp>().Read();
                RimDndMod.Settings.mode = WorldMode.Neutral;
                if (p.GetComp<OriginComp>().Read() != Block.Neutral) throw new Exception("Neutral mode");
                RimDndMod.Settings.mode = WorldMode.ClassesOnly;
                if (p.GetComp<OriginComp>().Read() != null) throw new Exception("Compatibility mode");
                RimDndMod.Settings.mode = WorldMode.Living;
                if (active != p.GetComp<OriginComp>().Read()) throw new Exception("Origin changed");
                File.AppendAllText(file,"Modes passed\n");
                GameDataSaveLoader.SaveGame("RimDND-Check");
            }
            if(frames==160)
            {
                foreach(var log in Log.Messages)
                    if(log.type.ToString()!="Message") File.AppendAllText(file,log.type+" "+log.text+"\n");
                File.AppendAllText(file,"Complete\n");
                UnityEngine.Application.Quit();
            }
        }
        catch (Exception e) { File.AppendAllText(file,e.ToString()+"\n"); }
    }
}
