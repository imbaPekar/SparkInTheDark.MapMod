using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public partial class Manager : MonoBehaviour
{
    public static Manager Instance { get; private set; }

    public Context Context { get; private set; }

    private MiniMap _miniMap;
    private MainMap _mainMap;

    private State _state;

    private const int _skipUpdates = 30;
    private int _skippedUpdates = 0;
    private bool _isInitialized;

    public static Manager Create(string name, GameObject goParent = null)
    {
        GameObject gameObject = new(name);
        gameObject.transform.parent = goParent?.transform;
        return gameObject.AddComponent<Manager>();
    }

    private void Awake()
    {
        // Singleton
        {
            if (Instance != null)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

        DontDestroyOnLoad(gameObject);

        Context = new Context();

        _miniMap = MiniMap.Create("MiniMap", gameObject);
        _miniMap.Active = (_state == State.Game);

        _mainMap = MainMap.Create("MainMap", gameObject);
        _mainMap.Active = (_state == State.Map);

        SceneManager.sceneLoaded += OnSceneLoaded;

        RegisterMarkerEvents();
    }

    public void SetState(State state)
    {
        if (_state == state)
            return;

        switch (_state)
        {
            case State.Game:
                _miniMap.Active = false;
                break;

            case State.Map:
                Game.SetGamePause(false);
                HideCursor();
                _mainMap.Active = false;
                break;
        }

        switch (state)
        {
            case State.Game:
                _miniMap.Active = true;
                break;

            case State.Map:
                Game.SetGamePause(true);
                ShowCursor();
                _mainMap.Active = true;
                break;
        }

        _state = state;
    }

    protected void OnDestroy()
    {
        // Singleton
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;

        UnregisterMarkerEvents();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!string.Equals(scene.path, SceneManager.GetActiveScene().path))
        {
            return;
        }

        OnSceneChanged();
    }

    public void OnSceneChanged()
    {
        string worldName = SceneManager.GetActiveScene().name;
        Context.Worlds.TryGetValue(worldName, out WorldConfig worldConfig);
        Context.CurrentWorld = worldConfig;

        RemoveMarkersAll();

        if (worldConfig != null)
        {
            _isInitialized = false;
            _skippedUpdates = 0;
        }
    }

    private void Initialize()
    {
        if (_isInitialized)
            return;

        if (_skippedUpdates < _skipUpdates)
        {
            ++_skippedUpdates;
            return;
        }

        _isInitialized = true;

        RemoveMarkersAll();

        if (Context.CurrentWorld != null)
        {
            SetState(State.Game);

            _miniMap.UpdateWorld();
            _mainMap.UpdateWorld();

            RemoveMarkersAll();

            LoadObjectMarkers();
            LoadMarkers();
        }
    }

    public void Update()
    {
        Initialize();

        if ((Keyboard.current != null && Keyboard.current.mKey.wasReleasedThisFrame) || (Gamepad.current != null && Gamepad.current.rightStickButton.wasPressedThisFrame))
        {
            switch (_state)
            {
                case State.Game:
                    SetState(State.Map);
                    break;

                case State.Map:
                    SetState(State.Game);
                    break;
            }
        }
    }

    public static void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public static void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}