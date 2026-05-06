## Info

Based on other implementation https://github.com/Flyover-ArtSk/SparkInTheDarkMapMod/tree/master

And enhanced with markers, drag, zoom, etc


## Instalation

#### 1. MelonLoader

Download and install into the game [MelonLoader](https://melonwiki.xyz/#/README)

```bash
Spark In The Dark
├── MelonLoader
├── version.dll
```

#### 2. Create Mods folder

```bash
Spark In The Dark
├── Mods
```

#### 3. Unpack map mod into Mods fodler

```bash
Spark In The Dark
├── Mods
│   ├── SparkInTheDark.MapMod
│   │   ├── Assets
│   ├── SparkInTheDark.MapMod.dll
```

#### 4. Launch the game



## Usage

#### 1. Markers
[M] - Open map
[LMB] - Drag map
[MMB] - Reset map
[RMB] - User marker remove

[Z], [X], [C], [V], [B], [N] - Place user marker under cursor

#### 2. Config
After first launch would be created config.xml
```bash
Spark In The Dark
├── Mods
│   ├── SparkInTheDark.MapMod
│   │   ├── Config.xml
```
where stored all settings and params of the mod

#### 3. Marker Configs
When you place markers, they would be saved as
```bash
Spark In The Dark
├── Mods
│   ├── SparkInTheDark.MapMod
│   │   ├── Markers_Leonard_Level1.xml
```
where file **Markers_Leonard_Level1.xml** conains:
* **Leonard** - character name
* **Level1** - current game level



## Preview
![](README_MiniMap.png)
![](README_MainMap_Default.png)
![](README_Map_Zoomed.png)