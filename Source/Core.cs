using MelonLoader;

[assembly: MelonInfo(typeof(Core), "Spark in the Dark Map", "1.0.0", "Pekar", null)]
[assembly: MelonGame("Stellar Fish", "Spark in the Dark")]

public class Core : MelonMod
{
    internal static MelonLogger.Instance Logger;

    public override void OnInitializeMelon()
    {
        Logger = LoggerInstance;
    }
}