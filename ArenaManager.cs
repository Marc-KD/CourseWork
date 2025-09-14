using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    public static ArenaManager Instance;

    [Header("Префабы и точки спавна")]
    public GameObject fighterPrefab;
    public GameObject fighter2Prefab;
    public Transform spawnA;
    public Transform spawnB;

    [Header("Управление раундами")]
    public float postRoundDelay = 0.8f;

    private GameObject goA, goB;
    private Fighter fA, fB;
    private GeneFighterController cA, cB;

    private int indexA = 0, indexB = 0; // индексы текущих особей
    private bool roundRunning;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }

    void Start() { Invoke(nameof(StartRound), postRoundDelay); }

    void SpawnFighters()
    {
        goA = Instantiate(fighterPrefab, spawnA.position, spawnA.rotation);
        goB = Instantiate(fighter2Prefab, spawnB.position, spawnB.rotation);

        fA = goA.GetComponent<Fighter>(); fB = goB.GetComponent<Fighter>();
        cA = goA.GetComponent<GeneFighterController>(); cB = goB.GetComponent<GeneFighterController>();

        cA.side = TeamSide.A; cB.side = TeamSide.B;

        var geneA = GeneticManager.Instance.GetGeneA(indexA);
        var geneB = GeneticManager.Instance.GetGeneB(indexB);

        cA.Init(geneA, fB);
        cB.Init(geneB, fA);

        // подписки на завершение
        fA.onDeath.AddListener(() => OnRoundEnd(false));
        fB.onDeath.AddListener(() => OnRoundEnd(true));
    }

    public void StartRound()
    {
        if (roundRunning) return;
        roundRunning = true;
        SpawnFighters();
        UIOverlay.Instance?.SetStatus($"Раунд: {indexA}");
        Time.timeScale = 1f;
    }

    void OnRoundEnd(bool aWins)
    {
        if (!roundRunning) return;
        roundRunning = false;

        float scoreA = (aWins ? 40f : 0f) + fA.CurrentHP() + fA.DamageDealt * 0.5f;
        float scoreB = (!aWins ? 40f : 0f) + fB.CurrentHP() + fB.DamageDealt * 0.5f;

        GeneticManager.Instance.ReportRoundResult(indexA, indexB, scoreA, scoreB);

        indexA = (indexA + 1) % GeneticManager.Instance.populationSize;
        indexB = (indexB + 1) % GeneticManager.Instance.populationSize;

        //GeneticManager.Instance.EvolveBoth();

        Destroy(goA); Destroy(goB);
        Invoke(nameof(StartRound), postRoundDelay);
    }

    // Кнопки UI
    public void Pause() { Time.timeScale = 0f; UIOverlay.Instance?.ShowPaused(true); }
    public void Resume() { Time.timeScale = 1f; UIOverlay.Instance?.ShowPaused(false); }
    public void ResetArena()
    {
        Time.timeScale = 1f;
        CancelInvoke();
        if (goA) Destroy(goA);
        if (goB) Destroy(goB);
        indexA = indexB = 0;
        GeneticManager.Instance.Start(); // «сброс» состояния
        UIOverlay.Instance?.ShowPaused(false);
        SpawnFighters();
        UIOverlay.Instance?.SetStatus($"Раунд: {indexA}");
        StartRound();
    }
}
