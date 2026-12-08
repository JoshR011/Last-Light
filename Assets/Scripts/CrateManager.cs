/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-03
 * Date Last Updated: 2026-11-20
 * Summary: Collects active crates and selects the winning crate for the scene.
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CrateManager : MonoBehaviour
{
    public static CrateManager instance;

    [Header("Scene Crates")]
    public List<Crate> crates;

    [Header("Winning Crate")]
    [FormerlySerializedAs("realCrate")]
    public Crate winningCrate;
    [SerializeField] private GeneratorPartPickup generatorFuse;

    public bool IsSolved { get; private set; }

    private void Awake()
    {
        // Keep the first registered manager as the shared reference used by crate callbacks.
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        // Build the candidate list before choosing a winner so selection uses this scene's crates.
        CollectActiveCrates();
        SelectWinningCrate();
    }

    private void CollectActiveCrates()
    {
        crates = new List<Crate>();
        foreach (Crate crate in FindObjectsByType<Crate>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (crate.isActiveAndEnabled && crate.gameObject.scene == gameObject.scene)
            {
                crates.Add(crate);
            }
        }
    }

    private void SelectWinningCrate()
    {
        // An Inspector assignment lets a scene use a predetermined winning crate.
        if (crates.Contains(winningCrate)) return;

        if (crates.Count == 0)
        {
            winningCrate = null;
            Debug.LogWarning("CrateManager found no active crates for the puzzle.", this);
            return;
        }

        // Select once at startup so every later hint points toward the same crate.
        winningCrate = crates[Random.Range(0, crates.Count)];
    }

    internal Crate ResolveCrateBreak(Crate brokenCrate, out GeneratorPartPickup fuseDrop)
    {
        fuseDrop = null;
        if (crates == null || !crates.Remove(brokenCrate) || IsSolved) return null;
        if (brokenCrate != winningCrate) return winningCrate;

        fuseDrop = generatorFuse;
        CompletePuzzle();
        Debug.Log("You found the right crate!", this);
        return null;
    }

    public void CompletePuzzle()
    {
        // The winning crate is about to be destroyed; later breaks must not target it.
        IsSolved = true;
        winningCrate = null;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
