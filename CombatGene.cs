using System;

[Serializable]
public class CombatGene
{
    // Вероятности 0..1
    public float aggression;      // склонность атаковать
    public float blockChance;     // склонность ставить блок на оптимальной дистанции
    public float strafeChance;    // шанс обходить вокруг соперника

    // Тайминги/дистанции
    public float reactionTime;    // раз в сколько сек пересчитывать решение
    public float attackDistance;  // желаемая дистанция атаки
    public float retreatDistance; // дистанция, ближе которой пытаемся отойти

    public CombatGene Clone() => (CombatGene)MemberwiseClone();

    public static CombatGene RandomGene(System.Random rng = null)
    {
        rng ??= new System.Random();
        float R() => 0.1f + (float)rng.NextDouble() * 0.9f;
        return new CombatGene
        {
            aggression = R(),
            blockChance = R(),
            strafeChance = R(),
            reactionTime = 0.15f + R() * 0.85f,
            attackDistance = 1.0f + R() * 1.5f,  
            retreatDistance = 0.8f + R() * 0.8f
        };
    }
}
