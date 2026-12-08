/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Reports the boss's defeat to the game session when its health is depleted.
 */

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
