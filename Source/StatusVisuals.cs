using RimWorld;
using UnityEngine;
using Verse;
using C = RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    // Kept separate so loading the comp on a worker never creates Unity resources.
    static class StatusInk
    {
        static Material Ink(float r, float g, float b, float a = .85f) =>
            SolidColorMaterials.SimpleSolidColorMaterial(new Color(r,g,b,a));

        internal static readonly Material Armor = Ink(.60f,.44f,1f,.72f),
            Shield = Ink(.32f,.89f,1f), Light = Ink(.91f,1f,1f),
            Speed = Ink(.35f,1f,.72f), Rage = Ink(1f,.24f,.09f),
            Gold = Ink(1f,.81f,.31f), Halo = Ink(1f,.75f,.26f,.52f);
    }

    bool ProjectsAura => build?.Rank(C.Paladin) >= 6 && Caster.IsFreeColonist && Ready;
    bool ProjectsGuidance => guidedUntil > PowerTick && WarCleric && Ready;

    bool VisibleStatus => Caster.Spawned && !Caster.Dead && Caster.Map == Find.CurrentMap &&
        !Caster.Position.Fogged(Caster.Map) && !Caster.IsPsychologicallyInvisible();

    // Cosmetic motes only. The silhouettes below also remain visible when paused.
    void StatusParticles()
    {
        bool stun=Caster.stances?.stunner?.Stunned==true;
        bool ward=Armored && !HasShield;
        if(!ward && !Shielded && !Hasted && !Raging && !ProjectsAura && !ProjectsGuidance &&
           !stun && inspiredUntil<=PowerTick)return;
        if(!VisibleStatus || !Find.CameraDriver.CurrentViewRect.Contains(Caster.Position))return;
        float angle=(PowerTick*3+Caster.thingIDNumber)%360;
        var offset=Vector3Utility.FromAngleFlat(angle)*.62f;
        var data=FleckMaker.GetDataStatic(Caster.DrawPos+offset,Caster.Map,FleckDefOf.MicroSparksFast,.64f);
        data.instanceColor=stun ? new Color(1f,.35f,.65f) : Shielded ? new Color(.24f,.87f,1f) :
            ward ? new Color(.69f,.42f,1f) : Raging ? new Color(1f,.27f,.04f) :
            Hasted ? new Color(.24f,1f,.61f) : new Color(1f,.78f,.17f);
        data.velocitySpeed=.6f;
        data.velocityAngle=stun?180f:0f;
        Caster.Map.flecks.CreateFleck(data);
    }

    public override void PostDrawExtraSelectionOverlays()
    {
        if (ProjectsAura && VisibleStatus)
            GenDraw.DrawRadiusRing(Caster.Position, build.Rank(C.Paladin) >= 18 ? 12f : 6f);
        if (ProjectsGuidance && VisibleStatus)
            GenDraw.DrawRadiusRing(Caster.Position, 9f);
    }

    public override void PostDraw()
    {
        if(build==null && inspiredUntil==0 && guidedBy==null)return;
        int now = PowerTick;
        bool aura = ProjectsAura || ProjectsGuidance;
        bool boon = inspiredUntil > now || Surging || Guarding || ArmedPrecision;
        if (guidedBy != null)
            foreach (var g in guidedBy)
                if (g.guidedUntil > now && g.Caster.Spawned && g.Caster.Map == Caster.Map && !g.Caster.Downed && g.Active)
                { boon = true; break; }
        if (!boon && heroUntil?.Count > 0)
            foreach (var pair in heroUntil)
                if (pair.Key != C.Barbarian && pair.Value > now) { boon = true; break; }

        bool impaired=Caster.stances?.stunner?.Stunned==true && Active;
        if (!impaired && !aura && !boon && !Armored && !Shielded && !Hasted && !Raging) return;
        if (!VisibleStatus || (!Active && !boon)) return;
        Vector3 p = Caster.DrawPos;
        float t = ((now + Caster.thingIDNumber * 17) % 360) * (Mathf.PI / 180f);
        float pulse = Mathf.Sin(t * 3f);
        if (aura)
        {
            p.y = AltitudeLayer.MoteLow.AltitudeFor();
            p.z -= .22f;
            for (int i = 0; i < 4; i++)
            {
                float a = t + i * Mathf.PI * .5f;
                StatusArc(p, .77f, .46f, a, 1.32f, 5, StatusInk.Halo, .045f);
                StatusArc(p, .77f, .46f, a, .2f, 1, StatusInk.Gold, .065f);
            }
            p.z += .22f;
        }
        p.y = AltitudeLayer.MoteOverheadLow.AltitudeFor();
        if (Armored && !HasShield)
        {
            // Amethyst facets leave a gap over the face and below the feet.
            for (int i = 0; i < 2; i++)
            {
                float a = i * Mathf.PI;
                StatusArc(p, .51f, .61f, a - 1.05f, 2.1f, 4, StatusInk.Armor, .079f);
                StatusArc(p, .55f, .65f, a - .24f, .48f, 2, StatusInk.Light, .028f);
            }
        }
        if (Shielded)
        {
            float r = .68f + .018f * pulse;
            StatusArc(p,r,r,0f,2f*Mathf.PI,24,StatusInk.Shield,.046f);
            for (int i = 0; i < 3; i++)
                StatusArc(p, r+.045f, r+.045f, t*2 + i*2.0944f, .45f, 3, StatusInk.Light, .04f);
        }
        if (impaired) StatusChevrons(p,t,StatusInk.Rage,true);
        if (Hasted) StatusChevrons(p, t, StatusInk.Speed, false);
        if (boon) StatusSpark(p + new Vector3(.38f,0,.43f+.055f*pulse), StatusInk.Gold, .14f);
        if (Raging)
            for (int i = 0; i < 6; i++)
            {
                float age = Mathf.Repeat(t * 1.4323945f + i * .37f, 1f);
                float side = i % 2 == 0 ? -1f : 1f;
                Vector3 basePoint = p + new Vector3(side*(.34f+.1f*Mathf.Sin(i+age*4f)),0,age*.84f-.47f);
                Vector3 tip = basePoint + new Vector3(side*.06f,0,.17f);
                GenDraw.DrawLineBetween(basePoint, tip, StatusInk.Rage, .08f*(1f-age));
                GenDraw.DrawLineBetween(basePoint, Vector3.Lerp(basePoint,tip,.45f), StatusInk.Gold, .036f*(1f-age));
            }
    }

    // A negative status can reuse the glyph with downward motion and its own ink.
    static void StatusChevrons(Vector3 p, float phase, Material ink, bool downward)
    {
        float sign = downward ? -1f : 1f;
        for (int i = 0; i < 2; i++)
        {
            Vector3 tip = p + new Vector3(-.42f,0,sign*(i*.18f-.23f+.09f*Mathf.Sin(phase*6f)));
            for (int side = -1; side <= 1; side += 2)
                GenDraw.DrawLineBetween(tip, tip + new Vector3(side*.14f,0,-sign*.105f), ink, .062f);
        }
    }

    static void StatusSpark(Vector3 p, Material ink, float size)
    {
        Vector3 h = new Vector3(size*.72f,0,0), v = new Vector3(0,0,size);
        GenDraw.DrawLineBetween(p-h,p+h,ink,.048f);
        GenDraw.DrawLineBetween(p-v,p+v,ink,.048f);
    }

    static void StatusArc(Vector3 p, float rx, float rz, float start, float sweep, int count, Material ink, float width)
    {
        Vector3 last = p + new Vector3(rx*Mathf.Cos(start),0,rz*Mathf.Sin(start));
        for (int i = 1; i <= count; i++)
        {
            float a = start + i*sweep/count;
            Vector3 next = p + new Vector3(rx*Mathf.Cos(a),0,rz*Mathf.Sin(a));
            GenDraw.DrawLineBetween(last,next,ink,width);
            last = next;
        }
    }
}
