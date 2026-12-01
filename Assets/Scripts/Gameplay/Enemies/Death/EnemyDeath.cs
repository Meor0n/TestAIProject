using UnityEngine;

// On death turns the enemy into a corpse: AI and sensors off, health bar hidden (falling is Knockdown's job). Everything is switched back on when a pooled enemy is reused.
[RequireComponent(typeof(Health))]
public class EnemyDeath : MonoBehaviour
{
    [SerializeField] Behaviour[] disableOnDeath;
    [SerializeField] GameObject[] hideOnDeath;

    void Awake() => GetComponent<Health>().Died += _ => SetAlive(false);

    void OnEnable() => SetAlive(true);

    void SetAlive(bool alive)
    {
        foreach (Behaviour b in disableOnDeath) b.enabled = alive;
        foreach (GameObject go in hideOnDeath) go.SetActive(alive);
    }
}
