using UnityEngine;


[RequireComponent(typeof(Animator))]
public class StartAnimationInteractive : Interactive
{
    [Header("Анимация для прогирыша")]
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _animation;

    [Header("Чек, если нужно вернуть движение игроку по окончанию")]
    [SerializeField] private bool _returmMovePlayer;

    [Header("Чек, если анимация многоразовая")]
    [SerializeField] private bool _loop;

    private bool _isShowAnimation;

    public override MouseVariant CursorVariant => MouseVariant.Interactive;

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
            if (_returmMovePlayer)
                InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Enable();

            Debug.Log("Анимация закончилась");

            if(!_loop)
                this.enabled = false;
            else
                _isShowAnimation = false;
        }
    }
}


