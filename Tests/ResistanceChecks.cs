using System;
using System.Linq;
using RimWorld;
using Verse;
using C = RimDND.PathClass;
using D = RimDND.DamageFamily;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeResistance(Action<bool,string> check)
    {
        var old=(build,heroUntil,poisonWardEnd);
        void Add(C path,string sub,int ranks)
        {
            for(int i=1;i<=ranks;i++){
                build.XP=build.Cost;
                string training=build.NeedsTraining(path)?build.AvailableTrainings(path).First():"";
                if(!build.Take(path,training,"",i==3?sub:""))
                    throw new InvalidOperationException($"Resistance setup failed for {path} {i}");
            }
        }
        float Hit(DamageDef def,string spell=null)
        {
            var hit=new DamageInfo(def,20);
            bool absorbed=false;
            using(spell==null?null:TypedResistance.Spell(Caster,null,def,spell))
                TypedDamage(ref hit,ref absorbed);
            return absorbed?0:hit.Amount;
        }
        try{
            build=new Progression();
            heroUntil=new();
            poisonWardEnd=0;
            if(ModsConfig.BiotechActive){
                var genes=new[]{"fiend","celestial","aberration"}.Select(id=>Caster.genes.AddGene(
                    DefDatabase<GeneDef>.GetNamed("RimRealms_"+id+"Blood"),true)).ToArray();
                try{
                    check(Hit(DamageDefOf.Burn)==10 && Hit(RadiantDamage,"spirits")==10 &&
                        Hit(NecroticDamage)==10 && Hit(DamageDefOf.Blunt,"mindLash")==10 &&
                        Hit(DamageDefOf.Bullet)==20,"Biotech ancestry resistances");
                    Add(C.Sorcerer,"Draconic",6);
                    check(Hit(DamageDefOf.Burn)==10,"Ancestry and class halve once");
                    build=new Progression();
                }finally{foreach(var gene in genes)Caster.genes.RemoveGene(gene);}
            }
            Add(C.Barbarian,"Wild Heart",3);
            check(Hit(DamageDefOf.Bullet)==20,"Inactive Bear has no protection");
            heroUntil[C.Barbarian]=PowerTick+60;
            check(Hit(DamageDefOf.Bullet)==10 && Hit(DamageDefOf.Burn)==10 &&
                Hit(DamageDefOf.Cut,"steel")==20,"Bear, bullets and force wounds");
            var custom=new DamageDef{defName="TestAcid",modExtensions=new(){new DamageFamilyExtension{family=D.Acid}}};
            check(TypedResistance.Family(custom)==D.Acid && Hit(RadiantDamage)==20,"Extension mapping and unmapped beam");
            Add(C.Sorcerer,"Draconic",6);
            build=Progression.Unpack(build.Pack());
            check(Hit(DamageDefOf.Burn,"bolt")==10 && Hit(DamageDefOf.Burn,"strike")==15,
                "Multiclass resistance after reload and mixed Flame Strike");
            heroUntil.Clear();
            build=new Progression();
            Add(C.Wizard,"Abjuration",14);
            check(Hit(RadiantDamage,"spirits")==10 && Hit(RadiantDamage)==20 &&
                Hit(DamageDefOf.Burn,"ray")==10 && Hit(DamageDefOf.Burn)==20,
                "Source-less pulse and projectile tags do not leak into vanilla hits");
            poisonWardEnd=PowerTick+60;
            check(CloudkillFactor==1,"Toxic stat already includes poison ward");
            build=new Progression();
            Add(C.Druid,"Land",10);
            check(CloudkillFactor==0 && Protection().Factor(D.Poison)==0,
                "Poison immunity overrides resistance");
        }finally{
            (build,heroUntil,poisonWardEnd)=old;
        }
    }
}
