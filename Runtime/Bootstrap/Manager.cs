using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Manager : SingletonGlobal<Manager>
{
    [Header("Logging")]
    public bool DisableLogsInReleaseBuild = false;

    [Header("References")]
    [SerializeField] private ManagerCoordinator managerCoordinator;
    [SerializeField] private MonoBehaviour[] extensionModules;

    private bool foundationCompleted;
    public event Func<IEnumerator> OnSdkInitializationRequested;
    public event Action OnFoundationReady;
    public event Action OnApplicationResumed;

    protected override void Awake()
    {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 60;
        base.Awake();

        RuntimeStorageData.ReadData();
        DateTime now = DateTime.Now;
        if (RuntimeStorageData.PLAYER.LastLogin.Date != now.Date)
        {
            RuntimeStorageData.PLAYER.LastLogin = now;
            RuntimeStorageData.PLAYER.LoginDayCount += 1;
            RuntimeStorageData.SaveAllData();
        }

        if (DisableLogsInReleaseBuild)
            Debug.unityLogger.logEnabled = false;
    }

    private void Start()
    {
        Time.timeScale = 1;
        managerCoordinator?.BeginLoading();
        StartCoroutine(InitializeBootstrap());
    }

    private IEnumerator InitializeBootstrap()
    {
        // SDK init (ads, Firebase...) never gates Foundation ready or the first screen.
        StartSdkInitialization();
        yield return InitializeExtensionModules();

        if (managerCoordinator == null)
        {
            CompleteBootstrap();
            yield break;
        }

        managerCoordinator.BeginCompletion();
        yield return new WaitUntil(() => foundationCompleted);
    }

    // One coroutine per handler: a slow or failing SDK cannot delay the others.
    private void StartSdkInitialization()
    {
        var handlers = OnSdkInitializationRequested?.GetInvocationList();
        if (handlers == null) return;

        foreach (Func<IEnumerator> handler in handlers)
        {
            IEnumerator routine = handler();
            if (routine != null)
                StartCoroutine(routine);
        }
    }

    private IEnumerator InitializeExtensionModules()
    {
        foreach (var module in GetExtensionModules())
        {
            LogSystem.LogSuccess($"[Manager] Extension Module: {module.GetType().Name.AddSpaceBeforeUppercase()}");
            yield return module.Initialize();
        }
    }

    private IEnumerable<IGameFoundationModule> GetExtensionModules()
    {
        var sceneModules = extensionModules == null
            ? Enumerable.Empty<IGameFoundationModule>()
            : extensionModules.OfType<IGameFoundationModule>();

        return GameFoundationModuleRegistry.MergeWith(sceneModules);
    }

    public bool IsFoundationReady => foundationCompleted;

    public void SetBootstrapCompletion()
    {
        managerCoordinator?.SetCompletionDelay(15.0f);
    }

    public void SetBootstrapCompletionDelay(float seconds)
    {
        managerCoordinator?.SetCompletionDelay(seconds);
    }

    /// <summary>Call after the project's first screen is open; hides LoadingCanvas.</summary>
    public void NotifyFirstScreenReady()
    {
        if (managerCoordinator != null)
            managerCoordinator.NotifyFirstScreenReady();
    }

    public void CompleteBootstrap()
    {
        if (foundationCompleted) return;
        foundationCompleted = true;
        OnFoundationReady?.Invoke();

        LogSystem.LogSuccess("Foundation ready");
    }

    private void OnApplicationPause(bool pause)
    {
        RuntimeStorageData.SaveAllData();
        if (!pause) OnApplicationResumed?.Invoke();
    }

    private void OnApplicationQuit()
    {
        RuntimeStorageData.SaveAllData();
    }
}
