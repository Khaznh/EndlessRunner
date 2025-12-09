using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade Stats", menuName = "Upgrade/Upgrade Stats")]
public class UpgradeStats : ScriptableObject
{
    public string upgradeName;
    public Sprite upgradeIcon;
    public List<LevelUpgrade> levelUp = new();
}

[System.Serializable]
public class LevelUpgrade
{
    public int level;
    public int cost;
}

