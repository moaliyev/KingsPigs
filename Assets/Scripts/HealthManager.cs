using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] int health = 50;
    [SerializeField] Object attackAnimmations;
    [SerializeField] AudioClip deathAudio;
    [SerializeField] HealthUIManager healthUIManager;
    IAttackAnimmations _attackAnimmations;

    void Awake()
    {
        _attackAnimmations = attackAnimmations as IAttackAnimmations;
    }

    public void GetHit(int damage)
    {
        health -= damage;
        if (healthUIManager != null) healthUIManager.RemoveHeart(damage);
        if (health <= 0) Die();
        else
        {
            _attackAnimmations.SetHitTrigger();
        }
    }

    private void Die()
    {
        if (deathAudio != null) AudioManager.Instance.PlaySfx(deathAudio);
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
