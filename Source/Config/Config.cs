using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class Config
{
    public static string Path => System.IO.Path.Combine(Utils.RootPath, $"Config.{Serializer.Extension}");

    public List<WorldConfig> Worlds;
    public List<SpriteConfig> Sprites;
    public List<MarkerConfig> Markers;

    public MiniMapConfig MiniMap;

    public static Config CreateNew()
	{
        Config config = new()
        {
            Worlds =
            [
                new WorldConfig()
                {
                    Name = "Level1",
                    Bounds = new Rect() { min = new Vector2(68, 31), max = new Vector2(-268, -311) },
                    File = "Maps\\Level1.png",
                    RotationOffset = 180f,
                },
                new WorldConfig()
                {
                    Name = "Level2",
                    Bounds = new Rect() { min = new Vector2(-13, -19), max = new Vector2(287, 280) },
                    File = "Maps\\Level2.png",
                    RotationOffset = 0f,
                },
                new WorldConfig()
                {
                    Name = "Level3",
                    Bounds = new Rect() { min = new Vector2(436, -13), max = new Vector2(136, -313) },
                    File = "Maps\\Level3.png",
                    RotationOffset = 180f,
                },
            ],

            Sprites =
            [
            // Main
                new ()
                {
                    Name = "Background",
                    File = "Background.png",
                },
                new ()
                {
                    Name = "Line",
                    File = "Line.png",
                },

            // Markers
                new ()
                {
                    Name = "Bed",
                    File = "Markers\\Bed.png",
                },
                new ()
                {
                    Name = "Book",
                    File = "Markers\\Book.png",
                },
                new ()
                {
                    Name = "Chest",
                    File = "Markers\\Chest.png",
                },
                new ()
                {
                    Name = "Closet",
                    File = "Markers\\Closet.png",
                },
                new ()
                {
                    Name = "Door",
                    File = "Markers\\Door.png",
                },
                new ()
                {
                    Name = "Home",
                    File = "Markers\\Home.png",
                },
                new ()
                {
                    Name = "Ladder",
                    File = "Markers\\Ladder.png",
                },
                new ()
                {
                    Name = "Lamp",
                    File = "Markers\\Lamp.png",
                },
                new ()
                {
                    Name = "Note",
                    File = "Markers\\Note.png",
                },
                new ()
                {
                    Name = "Obelisk",
                    File = "Markers\\Obelisk.png",
                },
                new ()
                {
                    Name = "Pass",
                    File = "Markers\\Pass.png",
                },
                new ()
                {
                    Name = "Pendant",
                    File = "Markers\\Pendant.png",
                },
                new ()
                {
                    Name = "Player",
                    File = "Markers\\Player.png",
                },
                new ()
                {
                    Name = "PlayerArrow",
                    File = "Markers\\PlayerArrow.png",
                },
                new ()
                {
                    Name = "Question",
                    File = "Markers\\Question.png",
                },
                new ()
                {
                    Name = "Ring",
                    File = "Markers\\Ring.png",
                },
                new ()
                {
                    Name = "Rope",
                    File = "Markers\\Rope.png",
                },
                new ()
                {
                    Name = "Skull",
                    File = "Markers\\Skull.png",
                },
                new ()
                {
                    Name = "Square",
                    File = "Markers\\Square.png",
                },
                new ()
                {
                    Name = "Switch",
                    File = "Markers\\Switch.png",
                },
                new ()
                {
                    Name = "WaterTap",
                    File = "Markers\\WaterTap.png",
                },
                new ()
                {
                    Name = "X",
                    File = "Markers\\X.png",
                },
            ],

            Markers =
            [
                new ()
                {
                    Name = "X",
                    Key = Key.Z,
                },
                new ()
                {
                    Name = "Chest",
                    Key = Key.X,
                },
                new ()
                {
                    Name = "Skull",
                    Key = Key.C,
                },
                new ()
                {
                    Name = "Home",
                    Key = Key.V,
                },
                new ()
                {
                    Name = "Question",
                    Key = Key.B,
                },
                new ()
                {
                    Name = "Square",
                    Key = Key.N,
                },
            ],

            MiniMap = new()
            {
                RotateWithPlayer = false,
            }
        };

        return config;
    }
}