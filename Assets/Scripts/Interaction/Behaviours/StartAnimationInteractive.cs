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
    private bool _keepMovementBlocked;

    public override MouseVariant CursorVariant => MouseVariant.Interactive;

    protected override void StartInteractive()
    {
        if (_isShowAnimation)
            return;

        _keepMovementBlocked = false;
        InputManagerTransformPlayer.Instance.SetBlocked(this, true);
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

    protected new void OnDisable()
    {
        base.OnDisable();
        if (!_keepMovementBlocked && InputManagerTransformPlayer.Instance != null)
            InputManagerTransformPlayer.Instance.SetBlocked(this, false);
    }

    protected new void OnDestroy()
    {
        if (InputManagerTransformPlayer.Instance != null)
            InputManagerTransformPlayer.Instance.SetBlocked(this, false);

        base.OnDestroy();
    }

    private void AnimationFinished()
    {
        if (!_isShowAnimation)
            return;

        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(_animation.name) && stateInfo.normalizedTime >= 1f)
        {
            _keepMovementBlocked = !_returmMovePlayer;
            if (_returmMovePlayer)
                InputManagerTransformPlayer.Instance.SetBlocked(this, false);

            Debug.Log("Анимация закончилась");

            if(!_loop)
                this.enabled = false;
            else
                _isShowAnimation = false;
        }
    }
}


