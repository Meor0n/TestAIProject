using UnityEngine;

// Drives the model's Animator: "Speed" from how fast the body actually moves, "Attack" trigger when MeleeAttack swings.
// Death is a ragdoll (Knockdown), not an animation.
public class EnemyAnimator : MonoBehaviour
{
    static readonly int Speed = Animator.StringToHash("Speed");
    static readonly int Attack = Animator.StringToHash("Attack");

    Animator animator;
    Vector3 lastPosition;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (TryGetComponent(out MeleeAttack melee)) melee.AttackStarted += () => animator.SetTrigger(Attack);
    }

    void OnEnable() => lastPosition = transform.position;

    void Update()
    {
        Vector3 delta = Vector3.ProjectOnPlane(transform.position - lastPosition, Vector3.up);
        lastPosition = transform.position;
        if (Time.deltaTime > 0f) animator.SetFloat(Speed, delta.magnitude / Time.deltaTime, 0.1f, Time.deltaTime);
    }
}
