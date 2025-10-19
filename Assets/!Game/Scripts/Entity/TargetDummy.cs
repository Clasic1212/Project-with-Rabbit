using PrimeTween;
using UnityEngine;

public class TargetDummy : EntityDamageable
{
    protected override void GetDestroyed()
    {
        
    }

    protected override void PlayDamageAnimations()
    {
        Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 10), .3f);
    }
}
