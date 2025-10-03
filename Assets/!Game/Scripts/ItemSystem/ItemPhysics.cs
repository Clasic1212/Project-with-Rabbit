using PrimeTween;
using UnityEngine;

public class ItemPhysics : MonoBehaviour
{
    public void DoDrop()
    {
        float randX = Random.Range(-1f, 1f);
        float randY = Random.Range(-1f, 1f);

        randX += transform.position.x;
        randY += transform.position.y;

        Tween.Position(transform, new Vector3(randX,randY,0f), 0.2f);
    }
}
