using System;
using System.Collections.Generic;
using UnityEngine;

// Cuenta hasta dos soluciones conectadas; aborta si se agota el presupuesto.
public sealed class HashiSolutionCounter
{
    public enum Outcome { NoSolution, Unique, Multiple, SearchLimit }
    private struct Edge
    {
        public int a, b;
        public Edge(int a, int b) { this.a = a; this.b = b; }
    }
    private readonly List<Vector2Int> nodes = new List<Vector2Int>();
    private readonly List<int> clues = new List<int>();
    private readonly List<Edge> edges = new List<Edge>();
    private List<int>[] incident, crossing;
    private int remainingStates;
    private bool limitHit;
    private int[] firstSolution;

    public static Outcome Count(MapData map, int maxStates = 100000)
    {
        if (map == null || map.data == null) throw new ArgumentNullException("map");
        if (maxStates < 1) throw new ArgumentOutOfRangeException("maxStates");
        var solver = new HashiSolutionCounter();
        return solver.CountInternal(map, maxStates);
    }

    // Solo expone la solución si se ha demostrado que es única.
    public static Outcome FindUnique(MapData map, out List<HashiLevelGenerator.SolutionBridge> result, int maxStates = 100000)
    {
        if (map == null || map.data == null) throw new ArgumentNullException("map");
        if (maxStates < 1) throw new ArgumentOutOfRangeException("maxStates");
        result = null;
        var solver = new HashiSolutionCounter();
        var outcome = solver.CountInternal(map, maxStates);
        if (outcome != Outcome.Unique) return outcome;
        result = new List<HashiLevelGenerator.SolutionBridge>();
        for (int i = 0; i < solver.edges.Count; i++)
        {
            int count = Min(solver.firstSolution[i]);
            if (count > 0)
            {
                var edge = solver.edges[i];
                result.Add(new HashiLevelGenerator.SolutionBridge(solver.nodes[edge.a], solver.nodes[edge.b], count));
            }
        }
        return outcome;
    }

    private Outcome CountInternal(MapData map, int maxStates)
    {
        int w = map.Width(), h = map.Height();
        int[,] index = new int[w,h];
        for (int x=0; x<w; x++) for (int y=0; y<h; y++) index[x,y]=-1;
        for (int x=0; x<w; x++) for (int y=0; y<h; y++)
        {
            int value = map.data[x,y];
            if (value < 0 || value > 8) return Outcome.NoSolution;
            if (value > 0) { index[x,y]=nodes.Count; nodes.Add(new Vector2Int(x,y)); clues.Add(value); }
        }
        if (nodes.Count < 2) return Outcome.NoSolution;
        for (int i=0; i<nodes.Count; i++)
        {
            var p = nodes[i];
            for (int x=p.x+1; x<w; x++) if(index[x,p.y]>=0) { edges.Add(new Edge(i,index[x,p.y])); break; }
            for (int y=p.y+1; y<h; y++) if(index[p.x,y]>=0) { edges.Add(new Edge(i,index[p.x,y])); break; }
        }
        incident = new List<int>[nodes.Count];
        for (int i=0;i<incident.Length;i++) incident[i]=new List<int>();
        crossing = new List<int>[edges.Count];
        for (int i=0;i<edges.Count;i++)
        {
            crossing[i]=new List<int>();
            incident[edges[i].a].Add(i); incident[edges[i].b].Add(i);
        }
        for (int i=0;i<edges.Count;i++) for(int j=0;j<i;j++)
        {
            if (Crosses(edges[i],edges[j])) { crossing[i].Add(j); crossing[j].Add(i); }
        }
        remainingStates=maxStates; limitHit=false;
        int[] domains=new int[edges.Count];
        for(int i=0;i<domains.Length;i++) domains[i]=7; // Bits 0,1,2 = posibles cantidades.
        int count=Search(domains);
        if (limitHit) return Outcome.SearchLimit;
        return count==0 ? Outcome.NoSolution : count==1 ? Outcome.Unique : Outcome.Multiple;
    }
    private int Search(int[] domains)
    {
        if (remainingStates-- <= 0) { limitHit=true; return 0; }
        if (!Propagate(domains)) return 0;
        if (!CanConnect(domains)) return 0;
        int chosen=-1, best=4;
        for(int i=0;i<domains.Length;i++)
        {
            int count=BitCount(domains[i]);
            if(count>1 && count<best) { chosen=i; best=count; }
        }
        if(chosen<0) {
            if(firstSolution==null) firstSolution=(int[])domains.Clone();
            return 1; // CanConnect es ahora la conectividad de los puentes reales.
        }
        int solutions=0;
        for(int k=0;k<=2;k++) if((domains[chosen] & (1<<k))!=0)
        {
            var copy=(int[])domains.Clone(); copy[chosen]=1<<k;
            solutions += Search(copy);
            if(limitHit || solutions>=2) return Math.Min(solutions,2);
        }
        return solutions;
    }
    private bool Propagate(int[] domains)
    {
        bool changed;
        do
        {
            changed=false;
            for(int n=0;n<nodes.Count && !changed;n++)
            {
                int min=0,max=0;
                foreach(int e in incident[n]) { min+=Min(domains[e]); max+=Max(domains[e]); }
                if(min>clues[n] || max<clues[n]) return false;
                foreach(int e in incident[n])
                {
                    int allowed=0;
                    for(int k=0;k<=2;k++) if((domains[e] & (1<<k))!=0 &&
                        min-Min(domains[e])+k<=clues[n] && max-Max(domains[e])+k>=clues[n]) allowed |= 1<<k;
                    if(allowed==0) return false;
                    if(allowed!=domains[e]) { domains[e]=allowed; changed=true; break; }
                }
            }
            if(changed) continue;
            for(int e=0;e<edges.Count && !changed;e++) if((domains[e]&1)==0)
            {
                foreach(int other in crossing[e])
                {
                    if((domains[other]&1)==0) return false;
                    if(domains[other]!=1) { domains[other]=1; changed=true; break; }
                }
            }
        } while(changed);
        return true;
    }
    private bool CanConnect(int[] domains)
    {
        var visited=new bool[nodes.Count]; var queue=new Queue<int>();
        visited[0]=true; queue.Enqueue(0); int seen=1;
        while(queue.Count>0)
        {
            int n=queue.Dequeue();
            foreach(int i in incident[n]) if((domains[i]&6)!=0)
            {
                Edge edge=edges[i]; int other=edge.a==n ? edge.b : edge.a;
                if(!visited[other]) { visited[other]=true; seen++; queue.Enqueue(other); }
            }
        }
        return seen==nodes.Count;
    }
    private bool Crosses(Edge e,Edge f)
    {
        Vector2Int a=nodes[e.a], b=nodes[e.b], c=nodes[f.a], d=nodes[f.b];
        if(a.x==b.x && c.y==d.y) return Between(a.x,c.x,d.x) && Between(c.y,a.y,b.y);
        if(a.y==b.y && c.x==d.x) return Between(c.x,a.x,b.x) && Between(a.y,c.y,d.y);
        return false;
    }
    private static bool Between(int v,int a,int b) { return v>Math.Min(a,b) && v<Math.Max(a,b); }
    private static int Min(int mask) { return (mask&1)!=0 ? 0 : (mask&2)!=0 ? 1 : 2; }
    private static int Max(int mask) { return (mask&4)!=0 ? 2 : (mask&2)!=0 ? 1 : 0; }
    private static int BitCount(int mask) { return (mask&1)+((mask>>1)&1)+((mask>>2)&1); }
}
