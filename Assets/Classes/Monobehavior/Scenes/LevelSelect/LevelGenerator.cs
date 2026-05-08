using UnityEngine;

public static class LevelGenerator
{
    private static readonly string[] prefixes =
    {
        "Sisli", "Küllü", "Demir", "Yitik", "Parlak", "Kadim", "Gölgeli", "Kýzýl"
    };

    private static readonly string[] suffixes =
    {
        "Vadi", "Geçit", "Kale", "Çarklar", "Uçurum", "Ova", "Koridor", "Siper"
    };

    public static RuntimeLevelData Generate(int levelIndex)
    {
        RuntimeLevelData data = new RuntimeLevelData();

        data.levelIndex = levelIndex;
        data.levelName = GetLevelName(levelIndex);

        data.waveCount = 3 + Mathf.FloorToInt(levelIndex / 2f);
        data.baseDiamondReward = 2 + Mathf.FloorToInt(levelIndex * 0.5f);
        data.bonusDiamondReward = Mathf.FloorToInt(levelIndex / 5f);

        data.enemyCountMultiplier = 1f + (levelIndex - 1) * 0.08f;
        data.spawnSpeedMultiplier = 1f + (levelIndex - 1) * 0.03f;
        data.enemyHealthMultiplier = 1f + (levelIndex - 1) * 0.10f;

        return data;
    }

    private static string GetLevelName(int levelIndex)
    {
        string prefix = prefixes[(levelIndex - 1) % prefixes.Length];
        string suffix = suffixes[((levelIndex - 1) / prefixes.Length) % suffixes.Length];

        return $"{levelIndex}. {prefix} {suffix}";
    }
}