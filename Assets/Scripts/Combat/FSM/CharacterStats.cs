using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterStats
{
    public int MaxHealth;
    public float Evasion;
    public float Defense;

    public float AttackRange = 1;
    public float AttackSpeed = 1;
    public int Damage;
    public float CritChance;
    public float CritFactor;
    public float MoveSpeed;

    public void AddStats(CharacterStats other)
    {
        if (other != null)
        {
            MaxHealth += other.MaxHealth;
            Evasion += other.Evasion;
            Defense += other.Defense;
            AttackRange += other.AttackRange;
            //AttackSpeed += other.AttackSpeed;
            Damage += other.Damage;
            CritChance += other.CritChance;
            CritFactor += other.CritFactor;
            MoveSpeed += other.MoveSpeed;
        }
    }
    

    public override string ToString()
    {
        var defaultStats = new CharacterStats();
        var currentStats = this;
        var descriptionParts = new List<string>();

        AddStatIfDifferent(descriptionParts, "Max Health", currentStats.MaxHealth, defaultStats.MaxHealth);
        AddStatIfDifferent(descriptionParts, "Evasion", currentStats.Evasion, defaultStats.Evasion, true);
        AddStatIfDifferent(descriptionParts, "Defense", currentStats.Defense, defaultStats.Defense);
        AddStatIfDifferent(descriptionParts, "Attack Range", currentStats.AttackRange, defaultStats.AttackRange);
        AddStatIfDifferent(descriptionParts, "Damage", currentStats.Damage, defaultStats.Damage);
        AddStatIfDifferent(descriptionParts, "Crit Chance", currentStats.CritChance, defaultStats.CritChance, true);
        AddStatIfDifferent(descriptionParts, "Crit Factor", currentStats.CritFactor, defaultStats.CritFactor, true);
        AddStatIfDifferent(descriptionParts, "Move Speed", currentStats.MoveSpeed, defaultStats.MoveSpeed);

        return descriptionParts.Count > 0
            ? string.Join("\n", descriptionParts)
            : "No stat modifications";
    }
    private void AddStatIfDifferent(List<string> descriptionParts, string statName, float current, float defaultValue, bool isPercentage = false)
    {
        if (Math.Abs(current - defaultValue) > 0.001f)
        {
            string format = isPercentage ? $"{statName}: {{0:+#0.##%;-#0.##%;0}}" : $"{statName}: {{0:+0.##;-0.##;0}}";
            descriptionParts.Add(string.Format(format, current - defaultValue));
        }
    }
}

public class TempStatsModifier : CharacterStats
{
    public float Duration;



   
}

public class AttackModifier : TempStatsModifier
{
   
}