using System.Collections;
using UnityEngine;

[DefaultExecutionOrder(-90)]
public class ManagerCoordinator : MonoBehaviour
{
    [Header("Loading")]
    [SerializeField] private LoadingCanvas loadingCanvas;
    [SerializeField] private bool waitForExternalCompletion = true;
    [SerializeField] private bool autoCompleteOnTimeout = true;
    [SerializeField] private float completionDelaySeconds = 15.0f;
    [SerializeField] private bool useUnscaledTime = true;

    private const float MinCompletionDelaySeconds = 15.0f;

    private Manager manager;
    private bool completionStarted;
    private bool completionRequested;
    private bool loadingStarted;
    private bool firstScreenReady;
    private float loadingElapsed;

    protected virtual void OnEnable()
    {
        BindManager();
        if (manager != null && manager.IsFoundationReady)
            HandleFoundationReady();
    }

    protected virtual void OnDisable()
    {
        if (manager != null)
        {
            manager.OnSdkInitializationRequested -= InitializeSdkAsync;
            manager.OnApplicationResumed -= HandleApplicationResumed;
            manager.OnFoundationReady -= HandleFoundationReady;
            manager = null;
        }

        // Disable and destroy both land here. Without the coordinator nothing can finish loading, so never leave it stuck.
        // isActiveAndEnabled skips the call when the whole hierarchy is already deactivating (loading is hidden then anyway).
        if (loadingCanvas != null && loadingCanvas.isActiveAndEnabled)
            loadingCanvas.Hide(0f);
    }

    private void BindManager()
    {
        if (manager != null) return;

        manager = GetComponent<Manager>();
        if (manager == null) return;

        manager.OnSdkInitializationRequested += InitializeSdkAsync;
        manager.OnApplicationResumed += HandleApplicationResumed;
        manager.OnFoundationReady += HandleFoundationReady;
    }

    private void HandleFoundationReady()
    {
        if (firstScreenReady)
            HideLoading(0f);
    }

    private void Update()
    {
        if (!loadingStarted || manager == null || manager.IsFoundationReady)
            return;

        loadingElapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        if (!completionStarted)
            return;

        if (loadingElapsed < Mathf.Max(MinCompletionDelaySeconds, completionDelaySeconds))
            return;

        if (!IsCompletionReady() && !autoCompleteOnTimeout)
            return;

        // Loading stays visible after OnFoundationReady; project hides it via NotifyFirstScreenReady().
        manager.CompleteBootstrap();
    }

    public void BeginLoading()
    {
        BindManager();
        loadingStarted = true;
        loadingElapsed = 0f;
        if (loadingCanvas != null)
            loadingCanvas.Show(null, 0.0f, 0.9f);
    }

    /// <summary>Project calls this once its first screen is open. Hides loading now, or as soon as Foundation is ready.</summary>
    public void NotifyFirstScreenReady()
    {
        firstScreenReady = true;
        if (manager == null || manager.IsFoundationReady)
            HideLoading(0f);
    }

    public void BeginCompletion()
    {
        BindManager();
        completionStarted = true;
        completionRequested = false;
        OnCompletionStarted();
    }

    public void SetCompletionDelay(float seconds)
    {
        completionDelaySeconds = Mathf.Max(MinCompletionDelaySeconds, seconds);
    }

    public void CompleteLoading()
    {
        completionRequested = true;
    }

    public void HideLoading(float delay = 1.0f)
    {
        if (loadingCanvas != null)
            loadingCanvas.Hide(delay);
    }

    public LoadingCanvas LoadingUI() => loadingCanvas;

    protected virtual bool IsCompletionReady()
    {
        return !waitForExternalCompletion || completionRequested;
    }

    protected virtual void OnCompletionStarted()
    {
    }

    protected virtual IEnumerator InitializeSdkAsync()
    {
        yield break;
    }

    protected virtual void HandleApplicationResumed()
    {
    }
}
