using System.Collections;
using UnityEngine;

public class BotIA_FSM : MonoBehaviour
{
    public float attackDistance = 5.0f;
    public float attackCooldown = 1.5f;

    private Transform player;
    private Animator animator;
    private float lastAttackTime = -99f;
    private bool isStunned = false;

    // --- NUEVA FUNCIÓN PARA VISUALIZAR ---
    void OnDrawGizmosSelected()
    {
        // Dibuja una esfera de alambre roja en el editor de escena para ver el rango
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null || isStunned) return;

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(targetPosition);

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        bool isCurrentlyAttacking = stateInfo.IsTag("Attack");
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackDistance && Time.time > lastAttackTime + attackCooldown && !isCurrentlyAttacking)
        {
            Attack();
        }
    }

    void Attack()
    {
        lastAttackTime = Time.time;
        
        if (UnityEngine.Random.value > 0.5f) 
        {
            animator.SetTrigger("DoJabCross");
        }
        else
        {
            animator.SetTrigger("DoJabTorso");
        }
    }

    public void WasHit()
    {
        if (!isStunned)
        {
            Debug.Log("¡BOT GOLPEADO!");
            StartCoroutine(StunRoutine());
        }
    }

    IEnumerator StunRoutine()
    {
        isStunned = true;
        yield return new WaitForSeconds(1.5f);
        isStunned = false;
    }
}