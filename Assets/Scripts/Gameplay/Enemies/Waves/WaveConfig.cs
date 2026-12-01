using System;
using UnityEngine;

// Wave setup: delay before the first wave, break between waves, and what each wave spawns.
// The number of waves is the length of the waves list.
[CreateAssetMenu(menuName = "Gameplay/Wave Config")]
public class WaveConfig : ScriptableObject
{
    public float firstWaveDelay = 10f;
    public float breakBetweenWaves = 15f;
    public float spawnInterval = 0.5f;
    public Wave[] waves;

    [Serializable]
    public class Wave
    {
        public Group[] groups;
    }

    // Zombie type (prefab) and how many of it.
    [Serializable]
    public class Group
    {
        public GameObject prefab;
        public int count = 5;
    }
}
