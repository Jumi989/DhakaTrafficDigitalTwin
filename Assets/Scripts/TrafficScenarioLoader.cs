using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class TrafficScenarioLoader : MonoBehaviour
{
    [SerializeField] private TextAsset scenario;

    private void Awake()
    {
        if (scenario == null)
        {
            Debug.LogError("Select a scenario CSV on ScenarioLoader.");
            return;
        }

        string[] lines = scenario.text.Trim().Split('\n');
        var settings = new Dictionary<VehicleMovement, (float delay, float speed, float pause)>();

        for (int i = 1; i < lines.Length; i++) // Row 0 contains the headings.
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] cells = lines[i].Trim().Split(',');
            if (cells.Length != 4 ||
                !ReadNumber(cells[1], out float delay) ||
                !ReadNumber(cells[2], out float speed) ||
                !ReadNumber(cells[3], out float pause) ||
                speed <= 0)
            {
                Debug.LogError($"Check the four values on CSV line {i + 1}.");
                return;
            }

            string vehicleName = cells[0].Trim();
            GameObject obj = GameObject.Find(vehicleName);
            if (obj == null || !obj.TryGetComponent(out VehicleMovement vehicle))
            {
                Debug.LogError($"CSV line {i + 1}: can't find a vehicle named '{vehicleName}'.");
                return;
            }

            if (!settings.TryAdd(vehicle, (delay, speed, pause)))
            {
                Debug.LogError($"CSV line {i + 1}: '{vehicleName}' appears twice.");
                return;
            }
        }

        foreach (var entry in settings)
        {
            var row = entry.Value;
            entry.Key.ApplyScenario(row.delay, row.speed, row.pause);
        }

        Debug.Log($"Loaded {scenario.name} for {settings.Count} vehicles.");
    }

    private static bool ReadNumber(string text, out float value)
    {
        return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture,
                              out value) && value >= 0 && !float.IsInfinity(value);
    }
}