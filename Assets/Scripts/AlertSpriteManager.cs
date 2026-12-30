using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AlertSpriteManager : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnAnimationStart()
    {
        spriteRenderer.enabled = true;
    }

    void OnAnimationEnd()
    {
        StartCoroutine(DisableSprite());
    }

    IEnumerator DisableSprite()
    {
        yield return new WaitForSeconds(0.3f);
        spriteRenderer.enabled = false;
    }
}
