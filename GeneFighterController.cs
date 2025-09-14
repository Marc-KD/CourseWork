using UnityEngine;
using UnityEngine.AI;

public enum TeamSide { A, B }

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Fighter))]
public class GeneFighterController : MonoBehaviour
{
    public TeamSide side;
    public Fighter enemy;

    [Header("ƒвижение")]
    public float strafeSpeed = 2.6f;

    private NavMeshAgent agent;
    private Fighter self;
    private CombatGene gene;
    private float thinkTimer;

    public void Init(CombatGene g, Fighter enemyFighter)
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (self == null) self = GetComponent<Fighter>();

        gene = g;
        enemy = enemyFighter;
        thinkTimer = Random.Range(0f, gene.reactionTime);
    }

    void Update()
    {
        if (agent == null || self == null || enemy == null) return;
        if (self.IsDead() || enemy.IsDead()) { agent.isStopped = true; return; }

        thinkTimer -= Time.deltaTime;
        if (thinkTimer <= 0f)
        {
            thinkTimer = gene.reactionTime;
            Decide();
        }
    }

    void Decide()
    {
        float dist = Vector3.Distance(transform.position, enemy.transform.position);

        // подвод/отход
        if (dist > gene.attackDistance * 1.05f)
        {
            agent.isStopped = false;
            agent.speed = 3.5f;
            agent.SetDestination(enemy.transform.position);
            self.SetBlocking(false);
        }
        else if (dist < gene.retreatDistance)
        {
            Vector3 away = (transform.position - enemy.transform.position).normalized;
            agent.isStopped = false;
            agent.speed = 3.2f;
            agent.SetDestination(transform.position + away * 1.2f);
            self.SetBlocking(Random.value < gene.blockChance * 0.5f);
        }
        else
        {
            // маневрирование
            if (Random.value < gene.strafeChance)
            {
                Vector3 sideDir = Vector3.Cross((enemy.transform.position - transform.position).normalized, Vector3.up);
                if (Random.value < 0.5f) sideDir = -sideDir;
                Vector3 target = transform.position + sideDir * 1.0f;
                agent.isStopped = false;
                agent.speed = strafeSpeed;
                agent.SetDestination(target);
            }
            else
            {
                agent.isStopped = true;
            }

            // решение об атаке/блоке
            if (Random.value < gene.aggression)
            {
                self.SetBlocking(false);
                self.TryAttack(enemy);
            }
            else
            {
                self.SetBlocking(Random.value < gene.blockChance);
            }
        }

        // повернутьс€ лицом к противнику
        Vector3 look = new Vector3(enemy.transform.position.x, transform.position.y, enemy.transform.position.z);
        transform.LookAt(look);
    }
}
