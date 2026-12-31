using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HealthUIManager : MonoBehaviour
{
    List<Image> images;
    int activeHearts;

    void Awake()
    {
        images = GetComponentsInChildren<Image>().ToList();
        images.RemoveAt(0);
        activeHearts = images.Count;
    }

    public void RemoveHeart(int damage)
    {
        for (var i = 0; i < damage; i++)
        {
            if (images.Count(i => i.enabled) == 0) return;
            images[activeHearts - 1].enabled = false;
            --activeHearts;
        }
    }

    public void AddHeart(int count)
    {
        for (var i = activeHearts; i < images.Count && count > 0; i++)
        {
            images[activeHearts].enabled = true;
            activeHearts += 1;
            --count;
        }
    }
}
