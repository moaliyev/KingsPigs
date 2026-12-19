using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] int health = 50;
    [SerializeField] Object attackAnimmations;
    IAttackAnimmations _attackAnimmations;

    void Awake()
    {
        _attackAnimmations = attackAnimmations as IAttackAnimmations;
    }

    public void GetHit(int damage)
    {
        health -= damage;
        if (health <= 0) Die();
        else
        {
            _attackAnimmations.SetHitTrigger();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    void OnValidate()
    {
        if (attackAnimmations == null) return;

        if (attackAnimmations is GameObject go && go.TryGetComponent<IAttackAnimmations>(out var component))
        {
            attackAnimmations = component as Object;
        }
        else if (attackAnimmations is not IAttackAnimmations)
        {
            Debug.LogWarning($"{attackAnimmations.name} does not implement IWeapon.");
            attackAnimmations = null;
        }
    }
}
