using UnityEngine;
using UnityEngine.UI;

public class AnimationEvents : MonoBehaviour
{

    // Make A Varible for Animation Controller
    public Animator targetAnimator;

    // Make ButtonClick event to Set JumpBool to True
    public void OnJumpClick(){
        targetAnimator.SetBool("JumpBool", true);
    }

    // Make ButtonClick event to Set JumpBool to False
    public void OnIdleClick(){
        targetAnimator.SetBool("JumpBool", false);
    }

}
