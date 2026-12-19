using System;
using System.Linq;
using C=RimDND.PathClass;
namespace RimDND;

public sealed partial class OriginComp
{
    internal Action PreviewSorcerer(){
        var state=(build,spells,usedCharges,toLearn,unprepared,nextMeta,alwaysMeta);
        nextMeta=alwaysMeta=null;
        spells=new SpellState();
        usedCharges=null;
        toLearn=unprepared=null;
        build=new Progression{XP=355000};
        for(int n=1;n<=18;n++){
            var c=C.Sorcerer;
            if(!build.Take(c,n==1?build.AvailableTrainings(c).First():"","",n==3?"Clockwork":"",null,
                n==4?"War Caster":n==8?"Lucky":""))throw new Exception("Showcase rank "+n);
        }
        Invalidate();
        return ()=>{(build,spells,usedCharges,toLearn,unprepared,nextMeta,alwaysMeta)=state;Invalidate();};
    }
    internal void ProbeTalents(Action<bool,string> check){
        var state=(build,spells,usedCharges,invoke,arcaneWard,innateEnd,tranceEnd,nextMeta,alwaysMeta);
        void Setup(C c,string sub,int max){
            build=new Progression{XP=355000};
            spells=new SpellState();
            usedCharges=null;
            for(int n=1;n<=max;n++)
                if(!build.Take(c,build.NeedsTraining(c)?build.AvailableTrainings(c).First():"","",n==3?sub:""))
                    throw new Exception("Talent setup "+c+" "+n);
        }
        void Use(string id){
            var a=TalentActions().Single(a=>a.Id==id);
            if(a.Disabled!=null)throw new Exception(id+" disabled: "+a.Disabled);
            a.Use();
        }
        try{
            Setup(C.Wizard,"Abjuration",20);
            arcaneWard=0;
            check(GiftCast("armor",1,false)!=null && arcaneWard==0,"Mastery preview is free of side effects");
            PayCast("armor",1);
            check(spells.Used(1)==0 && arcaneWard==12,"Mastery builds an Arcane Ward");
            PayCast("haste",3);
            PayCast("haste",3);
            check(spells.Used(3)==1 && GiftCast("animate",3,false)!=null,"Independent signature uses");
            Setup(C.Cleric,"War",10);
            Use("intervention");
            check(invoke && GiftCast("cure",1,false)!=null && Charges("intervention",1)==1,"Divine Intervention preview");
            PayCast("cure",1);
            check(!invoke && Charges("intervention",1)==0 && spells.Used(1)==0,"Divine Intervention pays on release");
            Setup(C.Sorcerer,"Clockwork",20);
            PaySlot(3);
            Use("font");
            check(spells.Used(3)==0 && Charges("sorcery",20)==16,"Font recovers a spent slot");
            Use("innate");
            nextMeta=alwaysMeta=null;
            SetMeta("hold",Meta.Quickened,2);
            SetMeta("hold",Meta.Heightened,2);
            PlanMeta("hold",2);
            spells.cast="hold";
            releasingMeta=(Meta)spells.meta;
            check(Charges("sorcery",20)==16 && TalentWarmup("hold",60)==20 && CastingDCBonus==6 && spells.metaPrice==0,"Metamagic, Incarnate and Apotheosis");
            releasingMeta=0;CancelCast();
            ReturnCharges(PowerTick+15000,true);
            check(Charges("sorcery",20)==20 && Charges("innate",2)==1,"Short and long resources recover independently");
        }
        finally{
            (build,spells,usedCharges,invoke,arcaneWard,innateEnd,tranceEnd,nextMeta,alwaysMeta)=state;
        }
    }
}
