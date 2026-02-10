using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MetricsTracker : MonoBehaviour
{
    [Serializable]
    public class EnemyTTK
    {
        public string enemyId;
        public float timeToKill;
        public string killingWeapon;
    }

    [Serializable]
    public class MetricsSnapshot
    {
        public int buffShotsFired;
        public int payoffShotsFired;
        public int buffKills;
        public int payoffKills;
        public int switchCount;
        public int killsWithinWindowAfterSwitch;
        public float switchKillWindowSec;
        public List<EnemyTTK> enemyTtk = new();
    }

    [SerializeField] private float switchKillWindowSec = 2.5f;

    public MetricsSnapshot Snapshot { get; private set; } = new();

    private float lastSwitchTime = -999f;

    private void Awake()
    {
        Snapshot.switchKillWindowSec = switchKillWindowSec;
    }

    public void RecordShot(bool isBuff)
    {
        if (isBuff) Snapshot.buffShotsFired++;
        else Snapshot.payoffShotsFired++;
    }

    public void RecordSwitch()
    {
        Snapshot.switchCount++;
        lastSwitchTime = Time.time;
    }

    public void RecordKill(bool isBuff, EnemyHealth enemy)
    {
        if (isBuff) Snapshot.buffKills++;
        else Snapshot.payoffKills++;

        Snapshot.enemyTtk.Add(new EnemyTTK
        {
            enemyId = enemy.name,
            timeToKill = enemy.TimeSinceSpawn,
            killingWeapon = isBuff ? "Buff Gun" : "Payoff Gun"
        });

        if (Time.time - lastSwitchTime <= switchKillWindowSec)
        {
            Snapshot.killsWithinWindowAfterSwitch++;
        }
    }

    public string BuildSummary()
    {
        float avgTtk = 0f;
        if (Snapshot.enemyTtk.Count > 0)
        {
            foreach (var ttk in Snapshot.enemyTtk) avgTtk += ttk.timeToKill;
            avgTtk /= Snapshot.enemyTtk.Count;
        }

        return
            $"Shots - Buff: {Snapshot.buffShotsFired}, Payoff: {Snapshot.payoffShotsFired}\n" +
            $"Kills - Buff: {Snapshot.buffKills}, Payoff: {Snapshot.payoffKills}\n" +
            $"Switches: {Snapshot.switchCount}, Kills<= {Snapshot.switchKillWindowSec:0.0}s After Switch: {Snapshot.killsWithinWindowAfterSwitch}\n" +
            $"Avg TTK: {avgTtk:0.00}s";
    }

    public string SaveJsonToPersistentDataPath()
    {
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = $"buff_payoff_metrics_{timestamp}.json";
        string fullPath = Path.Combine(Application.persistentDataPath, fileName);
        string json = JsonUtility.ToJson(Snapshot, true);
        File.WriteAllText(fullPath, json);
        return fullPath;
    }
}
