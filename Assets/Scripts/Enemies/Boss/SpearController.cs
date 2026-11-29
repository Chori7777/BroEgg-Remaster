using UnityEngine;

public class SpearController : MonoBehaviour
{
    [SerializeField] private Transform owner;
    [SerializeField] private float restDistance = 0.8f;
    [SerializeField] private float reach = 1.5f;
    [SerializeField] private float angleOffset = 0f;     // el que ya habias ajustado
    [SerializeField] private float aimTurnSpeed = 900f;  // grados por segundo al seguir al jugador

    private float aimAngle;
    private float targetAngle;
    private float extension;
    private bool damageActive;
    private bool hitThisStrike;
    private int damage;

    // snap = true gira de golpe (se usa al fijar la estocada)
    public void Aim(Vector2 direction, bool snap = false)
    {
        if (direction.sqrMagnitude < 0.0001f) return;
        targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (snap) aimAngle = targetAngle;
    }

    public void SetExtension(float value) { extension = value; }

    public void SetDamageActive(bool active, int strikeDamage = 0)
    {
        damageActive = active;
        damage = strikeDamage;
        if (active) hitThisStrike = false;
    }

    private void LateUpdate()
    {
        aimAngle = Mathf.MoveTowardsAngle(aimAngle, targetAngle, aimTurnSpeed * Time.deltaTime);

        float rad = aimAngle * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

        transform.position = owner.position + (Vector3)(dir * (restDistance + reach * extension));
        transform.rotation = Quaternion.Euler(0f, 0f, aimAngle + angleOffset);

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(owner.localScale.x);
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!damageActive || hitThisStrike) return;
        if (!collision.CompareTag("Player")) return;

        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            hitThisStrike = true;
        }
    }
}