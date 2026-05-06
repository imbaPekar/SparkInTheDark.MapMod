using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public partial class Manager
{
    private readonly HashSet<MarkerData> _markers = [];
    public IReadOnlyCollection<MarkerData> Markers => _markers;

    private bool _suppressEvents;

    private void RegisterMarkerEvents()
    {
        _mainMap.AddMarkerEvent += AddMarker;
        _mainMap.RemoveMarkerEvent += RemoveMarker;
    }

    private void UnregisterMarkerEvents()
    {
        _mainMap.AddMarkerEvent -= AddMarker;
        _mainMap.RemoveMarkerEvent -= RemoveMarker;
    }

    private void AddMarker(MarkerData markerData)
    {
        if (_markers.Contains(markerData))
            return;

        _markers.Add(markerData);

        _miniMap.AddMarker(markerData);
        _mainMap.AddMarker(markerData);

        if (!_suppressEvents)
        {
            SaveMarkers();
        }
    }

    public void RemoveMarker(MarkerData markerData)
    {
        if (!_markers.Contains(markerData))
            return;

        _markers.Remove(markerData);

        _miniMap.RemoveMarker(markerData);
        _mainMap.RemoveMarker(markerData);

        if (!_suppressEvents)
        {
            SaveMarkers();
        }
    }

    public void RemoveMarkersAll()
    {
        foreach (MarkerData markerData in _markers)
        {
            _miniMap.RemoveMarker(markerData);
            _mainMap.RemoveMarker(markerData);
        }

        _markers.Clear();
    }

    public void RemoveMarker<TType>(Func<TType, bool> predicate)
        where TType : MarkerData
    {
        List<TType> markersData = [.. _markers.OfType<TType>().Where(predicate)];
        foreach (TType markerData in markersData)
        {
            RemoveMarker(markerData);
        }
    }

    public void RemoveObjectMarker(GameObject gameObject)
    {
        RemoveMarker<ObjectMarkerData>(markerData => markerData.GameObject == gameObject);
    }

    private void AddObjectMarker(GameObject gameObject, ObjectMarkerData markerData, SpriteConfig spriteConfig, Color color)
    {
        markerData ??= new ObjectMarkerData();

        markerData.GameObject = gameObject;
        markerData.Name = gameObject.name;
        markerData.Position = new(gameObject.transform.position.x, gameObject.transform.position.z);
        markerData.Color = color;
        markerData.SpriteName = spriteConfig.Name;
        markerData.Sprite = spriteConfig.Sprite;

        AddMarker(markerData);
    }

    private void AddObjectMarker<TType>(TType obj, SpriteConfig spriteConfig, Color color)
        where TType : MonoBehaviour
    {
        ObjectMarkerData markerData = null;

        switch (obj)
        {
            case Actions.BoxAction _box:
            {
                Lock @lock = _box.GetComponent<Lock>();
                if (@lock == null || !@lock.IsLocked)
                    return;
                break;
            }

            case Actions.DoorAction _door:
            {
                if (!_door.IsLocked())
                    return;
                break;
            }

            case Actions.OpenHiddenDoor _hidderDoor:
            {
                bool isOpened = Utils.GetPrivateField<bool>(_hidderDoor, "_isOpened");
                if (isOpened)
                    return;

                break;
            }

            case Actions.TextPlateAction _textPlate:
            {
                int poemLevel = Game.GetLevelNumber();

                List<Poem> poems = MainChar.Instance.Inventory.GetPoems();
                Poem poem = poems.Find(poem => poem.PoemId == _textPlate.PoemId && poem.PoemLevel == poemLevel);
                if (poem != null)
                    return;

                markerData = new PoemMarkerData()
                { 
                    PoemId = _textPlate.PoemId,
                    PoemLevel = poemLevel,
                };
                break;
            }

            case Actions.SwitchAction _switch:
            {
                ObjectInteraction objectInteraction = Utils.GetPrivateField<ObjectInteraction>(_switch, "_objectInteraction");
                if (objectInteraction == null || !objectInteraction.enabled)
                    return;

                break;
            }

            case Actions.StaticLampAction _staticLamp:
            {
                const int LampStateDestroyed = 3;

                int lampState = Utils.GetPrivateField<int>(_staticLamp, "_lampState");
                if (lampState == LampStateDestroyed)
                    return;

                break;
            }

            case Actions.AltarConsole:
            case Actions.AltarWarriorAction:
            case Actions.AvallorTombAction:
            case Actions.PedestalAction:
            case Actions.SithClockAction:
            case Actions.SoolObeliskAction:
            case Actions.StellarAnvilAction:
            {
                bool isActivated = Utils.GetPrivateField<bool>(obj, "_isActivated");
                if (isActivated)
                    return;

                break;
            }

            case Actions.BatteryBoxAction:
            case Actions.EnergyCoreSegmentAction:
            case Actions.HeroPedestalAction:
            {
                bool isActivated = Utils.GetPrivateProperty<bool>(obj, "IsActivated");
                if (isActivated)
                    return;

                break;
            }

            case Actions.CortStatueAction:
            case Actions.DistilleryMachineAction:
            case Actions.StoneCoffinAction:
            {
                ObjectInteraction objectInteraction = obj.GetComponent<ObjectInteraction>();
                if (objectInteraction == null || !objectInteraction.enabled)
                    return;

                break;
            }

            case Actions.AltarBurialAction _altarBurial:
            {
                Actions.StoneCoffinAction stoneCoffinAction = _altarBurial.StoneCoffinAction;
                if (stoneCoffinAction == null || !stoneCoffinAction.IsBurried || stoneCoffinAction.IsRemainsAvailable())
                    return;

                break;
            }
        }

        AddObjectMarker(obj.gameObject, markerData, spriteConfig, color);
    }

    private void AddObjectMarkers<TType>(SpriteConfig spriteConfig, Color color)
        where TType : MonoBehaviour
    {
        foreach (TType obj in FindObjectsByType<TType>(FindObjectsSortMode.None))
        {
            AddObjectMarker(obj, spriteConfig, color);
        }
    }

    private void LoadObjectMarkers()
    {
        Color lightBrownColor = Utils.HexToColor("#C89D7C");
        Color lightBlueColor = Utils.HexToColor("#90D5FF");
        Color orangeColor = Utils.HexToColor("#FF8C00");

        _suppressEvents = true;
        {
            AddObjectMarkers<Actions.StaticLampAction>(Context.LampSprite, lightBlueColor);
            AddObjectMarkers<Actions.SleepingPlace>(Context.BedSprite, orangeColor);
            AddObjectMarkers<Actions.ReservoirTapAction>(Context.WaterTapSprite, Color.cyan);
            AddObjectMarkers<Actions.SwitchAction>(Context.SwitchSprite, Color.cyan);

            AddObjectMarkers<Actions.BoxAction>(Context.ChestSprite, lightBrownColor);
            AddObjectMarkers<Actions.DoorAction>(Context.DoorSprite, lightBrownColor);
            AddObjectMarkers<Actions.OpenHiddenDoor>(Context.DoorSprite, Color.cyan);

            AddObjectMarkers<HandItems.Note>(Context.NoteSprite, Color.yellow);
            AddObjectMarkers<HandItems.Diary>(Context.NoteSprite, Color.yellow);
            AddObjectMarkers<HandItems.Book>(Context.BookSprite, Color.yellow);
            AddObjectMarkers<Actions.TextPlateAction>(Context.NoteSprite, Color.yellow);

            AddObjectMarkers<HandItems.Talisman>(Context.PendantSprite, Color.green);
            AddObjectMarkers<HandItems.Ring>(Context.RingSprite, Color.green);
            AddObjectMarkers<HandItems.Artifact>(Context.SquareSprite, Color.red);

            AddObjectMarkers<Actions.LadderTransition>(Context.LadderSprite, Color.magenta);
            AddObjectMarkers<Actions.GrillTransition>(Context.PassSprite, Color.magenta);
            AddObjectMarkers<Actions.RopeTransition>(Context.RopeSprite, Color.magenta);
            AddObjectMarkers<Actions.NextLevelAction>(Context.PassSprite, Color.red);

            AddObjectMarkers<Actions.AltarBurialAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.AltarConsole>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.AltarWarriorAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.AvallorTombAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.BatteryBoxAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.CortStatueAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.DistilleryMachineAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.EnergyCoreSegmentAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.HeroPedestalAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.PedestalAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.SithClockAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.SoolObeliskAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.StellarAnvilAction>(Context.ObeliskSprite, Color.red);
            AddObjectMarkers<Actions.StoneCoffinAction>(Context.ObeliskSprite, Color.red);
        }
        _suppressEvents = false;
    }

    private void SaveMarkers()
    {
        UserMarkersData markersData = new();
        foreach (MarkerData markerData in _markers)
        {
            if (markerData is UserMarkerData userMarkerData)
            {
                markersData.Markers.Add(userMarkerData);
            }
        }

        string path = Path.Combine(Utils.RootPath, $"Markers_{MainChar.Instance.Character.CharacterName}_{Context.CurrentWorld.Name}.{Serializer.Extension}");
        Serializer.Save(markersData, path);
    }

    private void LoadMarkers()
    {
        string path = Path.Combine(Utils.RootPath, $"Markers_{MainChar.Instance.Character.CharacterName}_{Context.CurrentWorld.Name}.{Serializer.Extension}");
        UserMarkersData userMarkersData = Serializer.Load<UserMarkersData>(path);

        if (userMarkersData?.Markers is null)
            return;

        _suppressEvents = true;
        {
            foreach (UserMarkerData marker in userMarkersData.Markers)
            {
                if (string.IsNullOrEmpty(marker.SpriteName))
                    continue;

                Context.Sprites.TryGetValue(marker.SpriteName, out SpriteConfig spriteConfig);

                marker.Color = Color.white;
                marker.Sprite = spriteConfig?.Sprite;

                AddMarker(marker);
            }
        }
        _suppressEvents = false;
    }
}