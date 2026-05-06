using UnityEngine;
using UnityEngine.InputSystem;

public class Context
{
	public IReadOnlyDictionary<string, WorldConfig> Worlds;
    public IReadOnlyDictionary<string, SpriteConfig> Sprites;
	public IReadOnlyDictionary<Key, MarkerConfig> Markers;

    public MiniMapConfig MiniMapConfig;


    public WorldConfig CurrentWorld;

    // Map Sprites
    public SpriteConfig BackgroundSprite { get; }
    public SpriteConfig LineSprite { get; }

    // Marker sprites
    public SpriteConfig BedSprite { get; }
    public SpriteConfig BookSprite { get; }
    public SpriteConfig ChestSprite { get; }
    public SpriteConfig ClosetSprite { get; }
    public SpriteConfig DoorSprite { get; }
    public SpriteConfig LadderSprite { get; }
    public SpriteConfig LampSprite { get; }
    public SpriteConfig NoteSprite { get; }
    public SpriteConfig ObeliskSprite { get; }
    public SpriteConfig PassSprite { get; }
    public SpriteConfig PendantSprite { get; }
    public SpriteConfig RingSprite { get; }
    public SpriteConfig PlayerArrowSprite { get; }
    public SpriteConfig RopeSprite { get; }
    public SpriteConfig SquareSprite { get; }
    public SpriteConfig SwitchSprite { get; }
    public SpriteConfig WaterTapSprite { get; }

    public Context()
	{
        if (!File.Exists(Config.Path))
        {
            Config newConfig = Config.CreateNew();
            Serializer.Save(newConfig, Config.Path);
        }


        Config config = Serializer.Load<Config>(Config.Path);

        MiniMapConfig = config.MiniMap;

        // Worlds config
        {
            Dictionary<string, WorldConfig> worlds = [];
            foreach (WorldConfig world in config.Worlds)
            {
                world.Load();
                worlds.Add(world.Name, world);
            }
            Worlds = worlds;
        }

        // Sprites config
        {
            Dictionary<string, SpriteConfig> sprites = [];
            foreach (SpriteConfig sprite in config.Sprites)
            {
                sprite.Load();
                sprites.Add(sprite.Name, sprite);
            }
            Sprites = sprites;
        }

        // System sprites
        {
            // Map sprites
            {
                Sprites.TryGetValue("Background", out SpriteConfig backgroundSprite);
                BackgroundSprite = backgroundSprite;

                Sprites.TryGetValue("Line", out SpriteConfig lineSprite);
                LineSprite = lineSprite;
            }

            // Marker sprites
            {
                Sprites.TryGetValue("Bed", out SpriteConfig bedSprite);
                BedSprite = bedSprite;

                Sprites.TryGetValue("Book", out SpriteConfig bookSprite);
                BookSprite = bookSprite;

                Sprites.TryGetValue("Chest", out SpriteConfig chestSprite);
                ChestSprite = chestSprite;

                Sprites.TryGetValue("Closet", out SpriteConfig closetSprite);
                ClosetSprite = closetSprite;

                Sprites.TryGetValue("Door", out SpriteConfig doorSprite);
                DoorSprite = doorSprite;

                Sprites.TryGetValue("Ladder", out SpriteConfig ladderSprite);
                LadderSprite = ladderSprite;

                Sprites.TryGetValue("Lamp", out SpriteConfig lampSprite);
                LampSprite = lampSprite;

                Sprites.TryGetValue("Note", out SpriteConfig noteSprite);
                NoteSprite = noteSprite;

                Sprites.TryGetValue("Obelisk", out SpriteConfig obeliskSprite);
                ObeliskSprite = obeliskSprite;

                Sprites.TryGetValue("Pass", out SpriteConfig passSprite);
                PassSprite = passSprite;

                Sprites.TryGetValue("Pendant", out SpriteConfig pendantSprite);
                PendantSprite = pendantSprite;

                Sprites.TryGetValue("Ring", out SpriteConfig ringSprite);
                RingSprite = ringSprite;

                Sprites.TryGetValue("PlayerArrow", out SpriteConfig playerArrowSprite);
                PlayerArrowSprite = playerArrowSprite;

                Sprites.TryGetValue("Rope", out SpriteConfig ropeSprite);
                RopeSprite = ropeSprite;

                Sprites.TryGetValue("Square", out SpriteConfig squareSprite);
                SquareSprite = squareSprite;

                Sprites.TryGetValue("Switch", out SpriteConfig switchSprite);
                SwitchSprite = switchSprite;

                Sprites.TryGetValue("WaterTap", out SpriteConfig waterTapSprite);
                WaterTapSprite = waterTapSprite;
            }
        }

        Dictionary<Key, MarkerConfig> markers = [];
        foreach (MarkerConfig marker in config.Markers)
        {
            Sprites.TryGetValue(marker.Name, out SpriteConfig spriteConfig);
            marker.SpriteConfig = spriteConfig;

            markers.Add(marker.Key, marker);
        }
        Markers = markers;
    }
}