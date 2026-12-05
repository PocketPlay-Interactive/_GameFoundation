using System;
using UnityEngine;

public class LoadingCanvas : MonoBehaviour
{
    private bool _isFilling;
    private float _fillTimer;
    private float _fillDuration;
    private Action _onFillComplete;
    private bool _waitingToHide;
    private float _hideAt;

    public void Show(Action CALLBACK_PROGRESS_COMPLETE, float startValue = 0f, float endValue = 1f, float fillTime = 1f)
    {
        _waitingToHide = false;
        gameObject.Show();
        // Loading is always fully opaque; guards scenes that serialized alpha = 0 (black gap).
        if (TryGetComponent(out CanvasGroup group))
            group.alpha = 1f;
        _isFilling = true;
        _fillTimer = 0f;
        _fillDuration = fillTime;
        _onFillComplete = CALLBACK_PROGRESS_COMPLETE;
    }

    public void Hide(float delay = 1.0f)
    {
        if (delay <= 0f || !isActiveAndEnabled)
        {
            gameObject.Hide();
            return;
        }

        _waitingToHide = true;
        _hideAt = Time.realtimeSinceStartup + delay;
    }

    private void Update()
    {
        if (_isFilling)
        {
            _fillTimer += Time.unscaledDeltaTime;
            if (_fillTimer >= _fillDuration)
            {
                _isFilling = false;
                Action callback = _onFillComplete;
                _onFillComplete = null;
                callback?.Invoke();
            }
        }

        if (_waitingToHide && Time.realtimeSinceStartup >= _hideAt)
        {
            _waitingToHide = false;
            gameObject.Hide();
        }
    }

    private void OnDisable()
    {
        _isFilling = false;
        _onFillComplete = null;
        if (_waitingToHide)
        {
            _waitingToHide = false;
            gameObject.Hide();
        }
    }
}
