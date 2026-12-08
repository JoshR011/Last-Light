using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Life))]
public sealed class BossVictory : MonoBehaviour
{
    private Life bossLife;

    private void Awake()
    {
        bossLife = GetComponent<Life>();
        bossLife.onBreak?.AddListener(HandleDefeat);
    }

    private void HandleDefeat()
    {
        FindFirstObjectByType<GameSession>()?.HandleBossDefeat();
    }

    private void OnDestroy()
    {
        if (bossLife != null) bossLife.onBreak?.RemoveListener(HandleDefeat);
    }
}
