using UnityEngine;

public abstract class GearBehavior : MonoBehaviour
{
    protected Gear gear;

    // Gear referansýný alýr
    public virtual void Initialize(Gear owner)
    {
        gear = owner;
    }

    // Artýk sürekli deðil — sadece sen çaðýrdýðýnda çalýþacak
    public abstract void Execute(Gear gear);
}
