using UnityEngine;

/// <summary>
/// Enemy that follows the player, pauses briefly, then dashes in the
/// player's direction. Inherits health, pathfinding and death behavior.
/// </summary>
public class ShadowEnemy : Enemy
{
    [Header("Dash")]
    [SerializeField, Min(0f)] private float dashRange = 4f;
    [SerializeField, Min(0f)] private float dashSpeed = 8f;
    [SerializeField, Min(0f)] private float dashDuration = 0.35f;
    [SerializeField, Min(0f)] private float windupDuration = 0.5f;
    [SerializeField, Min(0f)] private float dashCooldown = 2f;
    [SerializeField, Min(0f)] private float dashDamage = 20f;

    [Header("Energy Drop")]
    [SerializeField] private GameObject energyPrefab;
    [SerializeField, Min(0f)] private float energyLifetime = 7f;

    [Header("Dash Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string windupParameter = "IsWindingUp";
    [SerializeField] private string dashParameter = "IsDashing";

    private int windupParameterHash;
    private int dashParameterHash;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        windupParameterHash = Animator.StringToHash(windupParameter);
        dashParameterHash = Animator.StringToHash(dashParameter);
    }

    private enum DashState { Chasing, Windup, Dashing, Cooldown }

    private DashState state = DashState.Chasing;
    private Vector2 dashDirection;
    private float stateTimer;
    private bool hitPlayerThisDash;

    protected override void Update()
    {
        if (isDead || player == null)
            return;

        FlipEnemy();

        switch (state)
        {
            case DashState.Chasing:
                MoveToPlayer();
                if (Vector2.Distance(transform.position, player.transform.position) <= dashRange)
                {
                    dashDirection = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
                    if (dashDirection.sqrMagnitude > 0f)
                    {
                        state = DashState.Windup;
                        stateTimer = windupDuration;
                        SetAnimationState(windingUp: true, dashing: false);
                    }
                }
                break;

            case DashState.Windup:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    state = DashState.Dashing;
                    stateTimer = dashDuration;
                    hitPlayerThisDash = false;
                    SetAnimationState(windingUp: false, dashing: true);
                }
                break;

            case DashState.Dashing:
                transform.position += (Vector3)(dashDirection * dashSpeed * Time.deltaTime);
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                    EndDash();
                break;

            case DashState.Cooldown:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                    state = DashState.Chasing;
                else
                    MoveToPlayer();
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    private void TryHitPlayer(Collider2D other)
    {
        if (state != DashState.Dashing || hitPlayerThisDash || !other.CompareTag("Player"))
            return;

        Player target = other.GetComponentInParent<Player>();
        if (target == null)
            return;

        target.TakeDamage(dashDamage);
        hitPlayerThisDash = true;
        EndDash();
    }

    private void EndDash()
    {
        state = DashState.Cooldown;
        stateTimer = dashCooldown;
        SetAnimationState(windingUp: false, dashing: false);
    }

    private void SetAnimationState(bool windingUp, bool dashing)
    {
        if (animator == null)
            return;

        animator.SetBool(windupParameterHash, windingUp);
        animator.SetBool(dashParameterHash, dashing);
    }

    protected override void Die()
    {
        if (isDead)
            return;

        if (energyPrefab != null)
        {
            GameObject energy = Instantiate(
                energyPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(energy, energyLifetime);
        }

        base.Die();
    }
}
