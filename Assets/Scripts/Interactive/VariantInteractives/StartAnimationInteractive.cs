using UnityEngine;


//[ReplacementComponent(typeof(Animator))]
//[ReplacementComponent(typeof(AnimationClip))]
public class StartAnimationInteractive : Interactive
{
    [Header("Анимация для прогирыша")]
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _animation;
    private bool _isShowAnimation;
    protected override void StartInteractive()
    {
        if (_isShowAnimation)
            return;

        InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Disable();
        HideInteractive();

        _isShowAnimation = true;
        _animator.Play(_animation.name);

        Debug.Log("Я начинаю анимацию");
    }

    public override void ShowInteractive()
    {
        if (_isShowAnimation)
            return;

        base.ShowInteractive();
    }

    private void Update()
    {
        if (!_isShowAnimation) return;

        AnimationFinished(); // is better to call via the clip
    }

    private void AnimationFinished()
    {
        if (!_isShowAnimation)
            return;

        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(_animation.name) && stateInfo.normalizedTime >= 1f)
        {
            InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Enable();

            Debug.Log("Анимация закончилась");
            this.enabled = false;
        }
    }
}


