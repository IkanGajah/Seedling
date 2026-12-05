using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour {
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stopDistance = 0.5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackInterval = 1.5f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    
    private Transform targetTransform;
    private bool isAttacking;
    private bool firstArrive = true;
    private float attackTimer = 0f;

    public void SetTarget(Transform target) {
        targetTransform = target;
        if (spriteRenderer != null && target != null)
        {
            float dx = target.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.01f) spriteRenderer.flipX = dx < 0f;
        }
    }

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update() {
        if (targetTransform == null) return;

        if (!isAttacking) {
            MoveToTarget();
        } else {
            AttackTarget();
        }
    }

    private void MoveToTarget() {
        Vector3 treePos = targetTransform.position;
        treePos.y = (float)(treePos.y - 2);
        float distance = Vector3.Distance(transform.position, treePos);
       
        if (distance > stopDistance) {
            transform.position = Vector3.MoveTowards(
                transform.position,
                treePos,
                moveSpeed * Time.deltaTime
            );

            Vector3 direction = treePos - transform.position;
            if (Mathf.Abs(direction.x) > 0.01f)
            {
                spriteRenderer.flipX = direction.x < 0f;
            }
        } else {
            isAttacking = true;
        }
    }

    private void AttackTarget() {
        attackTimer += Time.deltaTime;

        // Eksekusi hit setiap jeda 'attackInterval' detik
        if (attackTimer >= attackInterval || firstArrive) {
            firstArrive = false;
            attackTimer = 0f;

            if (targetTransform.TryGetComponent<Seedling>(out Seedling seedling)) {
                seedling.TakeDamage(damage);
            }
        }
    }
}