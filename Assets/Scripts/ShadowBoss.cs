using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Summons copies of configured BossEnemy prefabs as its skill.
/// </summary>
public class ShadowBoss : BossEnemy
{
    [Header("Boss Clones")]
    [SerializeField] private GameObject[] bossPrefabs;
    [SerializeField, Min(1)] private int clonesPerSummon = 1;
    [SerializeField, Min(1)] private int maxActiveClones = 3;
    [SerializeField, Min(0f)] private float summonRadius = 2f;
    [SerializeField] private AudioClip summonClip;
    [SerializeField, Range(0f, 1f)] private float summonVolume = 1f;

    private readonly List<GameObject> activeClones = new List<GameObject>();
    private AudioSource summonAudioSource;

    protected override void UseSkill()
    {
        nextSkillTime = Time.time + skillCooldown;
        RemoveDestroyedClones();

        if (bossPrefabs == null || bossPrefabs.Length == 0)
        {
            Debug.LogWarning("ShadowBoss: Assign boss prefabs in the Inspector.", this);
            return;
        }

        if (activeClones.Count >= maxActiveClones)
            return;

        PlaySkillAnimation();

        int spawnCount = Mathf.Min(
            clonesPerSummon,
            maxActiveClones - activeClones.Count
        );
        bool summonedClone = false;

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject prefab = GetRandomBossPrefab();
            if (prefab == null)
                continue;

            Vector2 offset = Random.insideUnitCircle * summonRadius;
            GameObject clone = Instantiate(
                prefab,
                (Vector2)transform.position + offset,
                prefab.transform.rotation
            );

            BossEnemy cloneBoss = clone.GetComponentInChildren<BossEnemy>();
            if (cloneBoss == null)
            {
                Debug.LogWarning("ShadowBoss: A clone prefab has no BossEnemy component.", prefab);
                Destroy(clone);
                continue;
            }

            cloneBoss.SetAsClone();
            activeClones.Add(clone);
            summonedClone = true;
        }

        if (summonedClone && summonClip != null)
        {
            if (summonAudioSource == null)
                summonAudioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();

            summonAudioSource.PlayOneShot(summonClip, summonVolume);
        }
    }

    private GameObject GetRandomBossPrefab()
    {
        int validCount = 0;
        foreach (GameObject prefab in bossPrefabs)
        {
            if (prefab != null && prefab.GetComponentInChildren<BossEnemy>() != null)
                validCount++;
        }

        if (validCount == 0)
            return null;

        int selectedIndex = Random.Range(0, validCount);
        foreach (GameObject prefab in bossPrefabs)
        {
            if (prefab == null || prefab.GetComponentInChildren<BossEnemy>() == null)
                continue;

            if (selectedIndex-- == 0)
                return prefab;
        }

        return null;
    }

    private void RemoveDestroyedClones()
    {
        for (int i = activeClones.Count - 1; i >= 0; i--)
        {
            if (activeClones[i] == null)
                activeClones.RemoveAt(i);
        }
    }

    private void OnDestroy()
    {
        // Clones are instantiated as separate objects, so destroying the boss
        // does not destroy them automatically.
        foreach (GameObject clone in activeClones)
        {
            if (clone != null)
                Destroy(clone);
        }

        activeClones.Clear();
    }
}
