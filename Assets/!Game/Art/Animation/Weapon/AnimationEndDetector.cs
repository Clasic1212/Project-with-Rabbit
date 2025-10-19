using UnityEngine;

public class AnimationEndDetector : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var player = animator.transform.parent.parent;
        
        if(player != null) player.GetComponent<SwordCombat>().EndAttack();
    }
}

