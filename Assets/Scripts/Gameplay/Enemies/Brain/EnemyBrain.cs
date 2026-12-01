using UnityEngine;

// Decides where the enemy walks: a detected target (the player) wins over the base objective.
[RequireComponent(typeof(KinematicMover), typeof(ObjectiveSequence), typeof(TargetDetector))]
public class EnemyBrain : MonoBehaviour
{
    KinematicMover mover;
    ObjectiveSequence objectives;
    TargetDetector detector;

    void Awake()
    {
        mover = GetComponent<KinematicMover>();
        objectives = GetComponent<ObjectiveSequence>();
        detector = GetComponent<TargetDetector>();
    }

    void Update() => mover.Target = detector.Target != null ? detector.Target : objectives.Current;
}
