
public struct EnemyDeathEvent : IEvent
{
    public Enemy_Data enemy_Data;
    public float Reward;
}

public struct  OreDestroyedEvent : IEvent
{
    public Ore_Stats ore_Stats;
    public float Reward;
} 

