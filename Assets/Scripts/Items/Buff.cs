using UnityEngine;

[CreateAssetMenu]
public class Buff : ScriptableObject
{
    public Sprite buffSprite;
    public string buffName;
    public int buffAmount;

    public Buff(string buffName, int buffAmount)
    {
        this.buffName = buffName;
        this.buffAmount = buffAmount;
    }
}
