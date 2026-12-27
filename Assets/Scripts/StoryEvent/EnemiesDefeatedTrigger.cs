using UnityEngine;
using UnityEngine.Events;

public class EnemiesDefeatedTrigger : StoryTriggerBase
{
    [SerializeField] public DefeatableEnemy[] Enemies;
    private bool _triggered = false;
    private void CheckAllDefeated()
    {
        if (_triggered) return;
        if (EnemiesDefeatedCheck())
        {
            _triggered = true;
            Trigger();
        }
    }
    private bool EnemiesDefeatedCheck()
    {
        if (Enemies == null || Enemies.Length == 0) return false;
        foreach (DefeatableEnemy enemy in Enemies)
        {
            if (enemy == null || !enemy.defeated) return false;
        }
        return true;
    }


    public void Trigger()
    {
        GameplaySignal.Raise(SignalId.EnemiesDefeated);
        NotifyController();
    }

    private void OnEnable()
    {
        if (Enemies == null) return;
        foreach (var enemy in Enemies)
        {
            if (enemy != null)
                enemy.OnDefeated += CheckAllDefeated;
        }
        GameplaySignal.Subscribe(SignalId.EnemiesDefeated, CheckAllDefeated);
    }

    private void OnDisable()
    {
        if (Enemies == null) return;
        foreach (var enemy in Enemies)
        {
            if (enemy != null)
                enemy.OnDefeated -= CheckAllDefeated;
        }
        GameplaySignal.Unsubscribe(SignalId.EnemiesDefeated, CheckAllDefeated);
    }
}