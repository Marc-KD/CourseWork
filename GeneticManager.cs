using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GeneticManager : MonoBehaviour
{
    public static GeneticManager Instance;

    [Header("Популяции")]
    public int populationSize = 5;
    public int eliteCount = 3;
    public float mutationRate = 0.2f;
    public float mutationRange = 0.25f;

    // Две независимые популяции (команда A и команда B)
    public List<CombatGene> popA = new();
    public List<CombatGene> popB = new();
    public List<float> fitA = new();
    public List<float> fitB = new();

    public int generation { get; private set; }
    private int roundCounter = 0; // сколько боёв прошло в текущем поколении
    private System.Random rng = new();

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
    }

    public void Start()
    {
        generation = 0;
        roundCounter = 0;
        InitPopulation(popA, fitA);
        InitPopulation(popB, fitB);
    }

    void InitPopulation(List<CombatGene> pop, List<float> fit)
    {
        pop.Clear(); fit.Clear();
        for (int i = 0; i < populationSize; i++)
        {
            pop.Add(CombatGene.RandomGene(rng));
            fit.Add(0f);
        }
    }

    public CombatGene GetGeneA(int index) => popA[index % popA.Count];
    public CombatGene GetGeneB(int index) => popB[index % popB.Count];

    /// <summary>Вызывается ареной после окончания боя.</summary>
    public void ReportRoundResult(int idxA, int idxB, float scoreA, float scoreB)
    {
        fitA[idxA % fitA.Count] += scoreA;
        fitB[idxB % fitB.Count] += scoreB;

        roundCounter++;

        // Если все особи использованы → эволюция
        if (roundCounter >= populationSize)
        {
            EvolveBoth();
            roundCounter = 0;
        }
    }

    /// <summary>Эволюция обеих популяций после каждого боя.</summary>
    public void EvolveBoth()
    {
        popA = Evolve(popA, fitA, "A");
        popB = Evolve(popB, fitB, "B");
        generation++;
    }

    List<CombatGene> Evolve(List<CombatGene> pop, List<float> fit, string tag)
    {
        var sorted = pop.Select((g, i) => (g, f: fit[i])).OrderByDescending(t => t.f).ToList();

        float best = sorted[0].f;
        float avg = fit.Average();
        Debug.Log($"[{tag}] Gen {generation} → Best {best:F1} | Avg {avg:F1}");

        List<CombatGene> next = new();
        for (int i = 0; i < eliteCount; i++) next.Add(sorted[i].g.Clone());

        while (next.Count < pop.Count)
        {
            var pa = sorted[Random.Range(0, eliteCount)].g;
            var pb = sorted[Random.Range(0, eliteCount)].g;
            var child = Crossover(pa, pb);
            Mutate(child);
            next.Add(child);
        }

        for (int i = 0; i < fit.Count; i++) fit[i] = 0f; // сброс фитнесов
        return next;
    }

    CombatGene Crossover(CombatGene a, CombatGene b)
    {
        float Pick(float x, float y) => Random.value > 0.5f ? x : y;
        return new CombatGene
        {
            aggression = Pick(a.aggression, b.aggression),
            blockChance = Pick(a.blockChance, b.blockChance),
            strafeChance = Pick(a.strafeChance, b.strafeChance),
            reactionTime = (a.reactionTime + b.reactionTime) * 0.5f,
            attackDistance = (a.attackDistance + b.attackDistance) * 0.5f,
            retreatDistance = (a.retreatDistance + b.retreatDistance) * 0.5f
        };
    }

    void Mutate(CombatGene g)
    {
        void Mut01(ref float v) { if (Random.value < mutationRate) v = Mathf.Clamp01(v + Random.Range(-mutationRange, mutationRange)); }
        void MutPos(ref float v, float min, float max) { if (Random.value < mutationRate) v = Mathf.Clamp(v + Random.Range(-mutationRange, mutationRange), min, max); }

        Mut01(ref g.aggression);
        Mut01(ref g.blockChance);
        Mut01(ref g.strafeChance);
        MutPos(ref g.reactionTime, 0.1f, 1.2f);
        MutPos(ref g.attackDistance, 0.7f, 3.2f);
        MutPos(ref g.retreatDistance, 0.4f, 2.5f);
    }
}
