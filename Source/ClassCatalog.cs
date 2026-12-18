using System;
using System.Collections.Generic;
using System.Linq;
using static RimDND.PathClass;

namespace RimDND;

public static partial class ClassCatalog
{
    public sealed class Feature
    {
        public int Rank;
        public string Name, Description, Subclass;
        public bool Reserved;
        public readonly Dictionary<string,int> Changes=new();
    }
    static readonly Dictionary<PathClass,string[]> options=new();
    static readonly Dictionary<PathClass,List<Feature>> features=new();
    static ClassCatalog()
    {
        Martial(); MagicClasses(); Decisions();
    }
    public sealed class DecisionDef
    {
        public string Title,Subclass;
        public string[] Options;
        public bool Expertise;
    }
    static readonly Dictionary<(PathClass,int),DecisionDef> decisions=new();
    static readonly Dictionary<string,Feature> choices=new();
    static void Expertise(PathClass c,int rank,string title="Expertise")
    {
        Decision(c,rank,"",title,title);
        decisions[(c,rank)].Expertise=true;
    }
    static void Decision(PathClass c,int rank,string sub,string replaces,string title,params string[] names)
    {
        if(replaces!="")features[c].RemoveAll(f=>f.Rank==rank && f.Subclass==sub && f.Name==replaces);
        decisions.Add((c,rank),new DecisionDef{Title=title,Subclass=sub,Options=names});
    }
    static void Option(string name,string text,params object[] changes)
    {
        var f=new Feature{Name=name,Description=text};
        for(int i=0;i<changes.Length;i+=2)f.Changes.Add((string)changes[i],(int)changes[i+1]);
        choices.Add(name,f);
    }
    public static DecisionDef PickAt(PathClass c,int rank,string sub)=>
        decisions.TryGetValue((c,rank),out var d)&&(d.Subclass==""||d.Subclass==sub)?d:null;
    public static Feature Choice(string name)=>choices[name];
    static void Subclasses(PathClass c,params string[] names)
    {
        options.Add(c,names);
        features.Add(c,new List<Feature>());
    }
    static void Add(PathClass c,int rank,string name,string text,params object[] changes)
        =>Sub(c,"",rank,name,text,changes);
    static void Sub(PathClass c,string sub,int rank,string name,string text,params object[] changes)
    {
        var f=new Feature{Rank=rank,Subclass=sub,Name=name,Description=text,Reserved=changes.Length==0};
        for(int i=0;i<changes.Length;i+=2)f.Changes.Add((string)changes[i],(int)changes[i+1]);
        features[c].Add(f);
    }
    static void Hold(PathClass c,int rank,string name,string text)=>Add(c,rank,name,text);
    static void HoldSub(PathClass c,string sub,int rank,string name,string text)=>Sub(c,sub,rank,name,text);
    public static string[] Options(PathClass c)=>options[c];
    public static IEnumerable<Feature> For(PathClass c,string sub)=>features[c].Where(f=>f.Subclass==""||f.Subclass==sub);
    public static int ExtraAt(PathClass c,string sub)=>c switch{
        Fighter or Monk or Barbarian or Paladin or Ranger=>5,
        Bard when sub=="Valor"=>6,
        _=>99
    };
}
