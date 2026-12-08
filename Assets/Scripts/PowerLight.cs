/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Keeps a warehouse light off until the outdoor generator is running.
 */

using UnityEngine;

[RequireComponent(typeof(Light))]
public class PowerLight : MonoBehaviour
{
    private Light warehouseLight;

    private void Awake()
    {
        warehouseLight = GetComponent<Light>();
    }

    private void OnEnable()
    {
        // The warehouse loads after the generator may already be running, so check the state straight away.
        WarehouseGenerator.PowerChanged += ApplyGeneratorPowerState;
        ApplyGeneratorPowerState();
    }

    private void OnDisable()
    {
        WarehouseGenerator.PowerChanged -= ApplyGeneratorPowerState;
    }

    private void ApplyGeneratorPowerState()
    {
        warehouseLight.enabled = WarehouseGenerator.IsPowered;
    }
}
