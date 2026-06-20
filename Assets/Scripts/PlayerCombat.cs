using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public int attackDamage = 25;
    public float attackCooldown = 1f;
    public LayerMask enemyLayer;
    public Transform attackPoint;

    [Header("UI Feedback")]
    public GameObject attackHitUI;

    private float lastAttackTime = -99f;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (attackPoint == null)
        {
            GameObject ap = new GameObject("AttackPoint");
            ap.transform.SetParent(transform);
            ap.transform.localPosition = new Vector3(0f, 0.5f, 0.8f);
            attackPoint = ap.transform;
        }
        if (attackHitUI != null)
        {
            attackHitUI.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown)
            return;

        lastAttackTime = Time.time;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
        else
        {
            PerformAttack();
        }
    }

    // Called by Attack animation event if animator exists, otherwise called directly
    public void PerformAttack()
    {
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayer);

        if (hitEnemies.Length > 0)
        {
            foreach (Collider enemy in hitEnemies)
            {
                EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(attackDamage);
                }
            }
            ShowAttackHitFeedback();
        }
    }

    void ShowAttackHitFeedback()
    {
        if (attackHitUI != null)
        {
            StartCoroutine(FlashAttackHitUI());
        }
    }

    System.Collections.IEnumerator FlashAttackHitUI()
    {
        attackHitUI.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        attackHitUI.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}