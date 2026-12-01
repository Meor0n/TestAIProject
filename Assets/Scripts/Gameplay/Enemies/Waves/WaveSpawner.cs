using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Runs the waves from a WaveConfig: waits firstWaveDelay, spawns a wave at random spawn points,
// waits until every zombie of it is dead, sinks the corpses, takes a break, then the next wave. Zombies come from PrefabPool.
public class WaveSpawner : MonoBehaviour
{
    [SerializeField] WaveConfig config;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] Transform[] objectives;

    readonly List<Health> spawned = new(); // current wave, dead ones stay until the wave ends

    float nextWaveAt;
    int waveSize;

    public int CurrentWave { get; private set; }
    public int WaveCount => config.waves.Length;
    public bool HasNextWave => CurrentWave < WaveCount;
    // Seconds until the next wave starts; 0 while a wave is running.
    public float TimeToNextWave => Mathf.Max(0f, nextWaveAt - Time.time);
    public bool InWave { get; private set; }

    // Zombies of the current wave not killed yet, including those still to spawn.
    public int ZombiesLeft
    {
        get
        {
            int left = waveSize;
            foreach (Health z in spawned) if (z.IsDead) left--;
            return left;
        }
    }

    IEnumerator Start()
    {
        for (int i = 0; i < config.waves.Length; i++)
        {
            float delay = i == 0 ? config.firstWaveDelay : config.breakBetweenWaves;
            nextWaveAt = Time.time + delay;
            yield return new WaitForSeconds(delay);
            CurrentWave = i + 1;
            InWave = true;
            waveSize = 0;
            foreach (WaveConfig.Group group in config.waves[i].groups) waveSize += group.count;

            foreach (WaveConfig.Group group in config.waves[i].groups)
                for (int n = 0; n < group.count; n++)
                {
                    Spawn(group.prefab);
                    yield return new WaitForSeconds(config.spawnInterval);
                }

            yield return new WaitUntil(() => spawned.TrueForAll(z => z.IsDead));
            foreach (Health z in spawned)
                if (z.TryGetComponent(out CorpseSink sink)) sink.Sink();
            spawned.Clear();
            InWave = false;
        }
    }

    void Spawn(GameObject prefab)
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject zombie = PrefabPool.Get(prefab, point.position, point.rotation);
        if (zombie.TryGetComponent(out ObjectiveSequence sequence)) sequence.SetObjectives(objectives);
        spawned.Add(zombie.GetComponent<Health>());
    }
}
