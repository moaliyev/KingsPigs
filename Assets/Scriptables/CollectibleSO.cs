using UnityEngine;

[CreateAssetMenu(fileName = "CollectibleSO", menuName = "CollectibleSO")]
public class CollectibleSO : ScriptableObject
{
    [SerializeField] int value;
    [SerializeField] CollectibleType type;

    public int Value => value;
    public CollectibleType CollectibleType => type;

}

public enum CollectibleType
{
    BigHeart
}

