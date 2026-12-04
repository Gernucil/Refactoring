using System;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<Type, List<Delegate>> _handlers = new();
    private static readonly Dictionary<Type, List<Delegate>> _toRemove = new();

    public static void Subscribe<T>(Action<T> handler) where T : IEvent
    {
        var type = typeof(T);
        if (!_handlers.TryGetValue(type, out var list))
        {
            list = new List<Delegate>();
            _handlers[type] = list;
        }

        list.Add(handler);
    }

    public static void Unsubscribe<T>(Action<T> handler) where T : IEvent
    {
        if (_handlers.TryGetValue(typeof(T), out var list))
        {
            var type = typeof(T);
            // Помечаем для удаления, но не удаляем сразу
            if (!_toRemove.TryGetValue(typeof(T), out var removeList))
            {
                removeList = new List<Delegate>();
                _toRemove[type] = removeList;
            }
            removeList.Add(handler);
        }
    }

    public static void Publish<T>(T eventData) where T : IEvent
    {
        var type = typeof(T);
        if (!_handlers.TryGetValue(type, out var list)) return;

        // Безопасная итерация без ToList
        for (int i = 0; i < list.Count; i++)
        {
            ((Action<T>)list[i])?.Invoke(eventData);
        }

        // Чистим отписавшиеся после итерации
        if (_toRemove.TryGetValue(type, out var removeList) && removeList.Count > 0)
        {
            for (int i = 0; i < removeList.Count; i++)
                list.Remove(removeList[i]);
            removeList.Clear();
        }
    }
}

/*public class OldEventBus()
{
    public static event Action<Tower_SearchTarget, Vector3> OnEnemyDetected;

    public static event Action<Camp_AttackManagment, Vector3> GoToPoint;

    public static event Action<Enemy_Stats> IsEnemyDead;
    public static event Action<float> OnEnemyDied;
    public static event Action<bool> AttackTime;

    public static void InvokeEnemyDetected(Tower_SearchTarget tower, Vector3 pos)
    {
        OnEnemyDetected?.Invoke(tower, pos);
    }

    public static void SetPointToGo(Camp_AttackManagment camp, Vector3 point)
    {
        GoToPoint?.Invoke(camp, point);
    }

    public static void SendEnemyKill(float costUnit)
    {
        OnEnemyDied?.Invoke(costUnit);
    }

    public static void SendBehavior(bool IsAttackTime)
    {
        AttackTime?.Invoke(IsAttackTime);
    }

    public static void SendDeadGameObject(Enemy_Stats enemy_Stats)
    {
        IsEnemyDead?.Invoke(enemy_Stats);
    }
}*/
