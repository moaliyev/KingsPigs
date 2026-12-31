using System;
using UnityEngine;
[RequireComponent(typeof(Animator))]

[RequireComponent(typeof(Collider2D))]
public class CollectibleManager : MonoBehaviour
{
    private static readonly int HitHash = Animator.StringToHash("Hit");
    [SerializeField] CollectibleSO collectibleSO;
    Collider2D collider2D;
    public CollectibleSO CollectibleSO => collectibleSO;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        collider2D = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        collider2D.enabled = false;
        switch (collectibleSO.CollectibleType)
        {
            case CollectibleType.BigHeart:
                HandleBigHeart();
                break;
        }
    }

    private void HandleBigHeart()
    {
        var healthUIManager = FindAnyObjectByType<HealthUIManager>();
        healthUIManager.AddHeart(collectibleSO.Value);
        animator.SetTrigger(HitHash);
    }

    public void GetDestroyed()
    {
        Destroy(gameObject);
    }
}
