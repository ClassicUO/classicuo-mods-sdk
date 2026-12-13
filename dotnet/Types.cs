// Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0.

// Own namespace; mods opt in with `using CuoModSdk.Types;`. Every shape is emitted
// `partial` so the hand-written SDK can hang constructors off it (see Types.Ui.cs,
// which owns Node.Abs / Val.Px / Color.Rgba) without a second, drifting type.
namespace CuoModSdk.Types;

// Payload types for every registered type-path, member for member the host's own
// type; they cross as the cuo:modding/types records (Typed.g.cs). Host value types
// stay structs here so a default instance is the host's default, not nulls.

/// <remarks><c>TinyEcs.Bevy.UI.AlignContent</c> — crosses the boundary as a number.</remarks>
public enum AlignContent : byte
{
    Start = 0,
    Center = 1,
    End = 2,
    Stretch = 3,
    SpaceBetween = 4,
    SpaceAround = 5,
    SpaceEvenly = 6,
    LogicalStart = 7,
    LogicalEnd = 8,
}

/// <remarks><c>TinyEcs.Bevy.UI.AlignItems</c> — crosses the boundary as a number.</remarks>
public enum AlignItems : byte
{
    Start = 0,
    Center = 1,
    End = 2,
    Stretch = 3,
    Baseline = 4,
    LogicalStart = 5,
    LogicalEnd = 6,
}

/// <remarks><c>TinyEcs.Bevy.UI.AlignSelf</c> — crosses the boundary as a number.</remarks>
public enum AlignSelf : byte
{
    Auto = 0,
    Start = 1,
    Center = 2,
    End = 3,
    Stretch = 4,
    Baseline = 5,
    LogicalStart = 6,
    LogicalEnd = 7,
}

/// <summary><c>cuo:ent/amount</c></summary>
public partial struct Amount
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/amount";

    public int Value;
}

/// <summary><c>cuo:ent/auto-opened-corpse</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct AutoOpenedCorpse
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/auto-opened-corpse";
}

/// <summary><c>cuo:ui/bg-color</c></summary>
public partial struct BackgroundColor
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/bg-color";

    public Color Value;
}

/// <summary><c>cuo:gump/book</c>
/// <para>Presence-only marker: reads as its default; a mod can't insert it.</para>
/// </summary>
public partial struct BookWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/book";
}

/// <summary><c>cuo:ui/border-color</c></summary>
public partial struct BorderColor
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/border-color";

    public float R;
    public float G;
    public float B;
    public float A;
}

/// <summary><c>cuo:ui/border-radius</c></summary>
public partial struct BorderRadius
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/border-radius";

    public float TopLeft;
    public float TopRight;
    public float BottomLeft;
    public float BottomRight;
}

/// <remarks><c>TinyEcs.Bevy.UI.BoxSizing</c> — crosses the boundary as a number.</remarks>
public enum BoxSizing : byte
{
    BorderBox = 0,
    ContentBox = 1,
}

/// <summary><c>cuo:gump/buff</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct BuffGumpUI
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/buff";
}

/// <summary><c>cuo:gump/bulletin-board</c>
/// <para>Presence-only marker: reads as its default; a mod can't insert it.</para>
/// </summary>
public partial struct BulletinBoardWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/bulletin-board";
}

/// <summary><c>cuo:scene/character-creation</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct CharCreationScene
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/character-creation";
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.CharInfoDto</c>).</summary>
public partial struct CharInfo
{
    public string Name;
    public uint Index;
}

/// <summary><c>cuo:scene/character-list</c></summary>
public partial struct CharacterSelection
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/character-list";

    public CharInfo[] Characters;
    public TownInfo[] Towns;
}

/// <summary><c>cuo:scene/character-selection</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct CharacterSelectionScene
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/character-selection";
}

/// <remarks><c>ClassicUO.Ecs.Modding.ChatKind</c> — crosses the boundary as a number.</remarks>
public enum ChatKind : byte
{
    Overhead = 0,
    System = 1,
}

/// <summary><c>cuo:ecs/child-of</c></summary>
public partial struct ChildOf
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ecs/child-of";

    public ulong Parent;
}

/// <remarks><c>TinyEcs.Bevy.UI.Clear</c> — crosses the boundary as a number.</remarks>
public enum Clear : byte
{
    None = 0,
    Left = 1,
    Right = 2,
    Both = 3,
}

/// <summary><c>cuo:ui/clipboard</c>, sent by a mod. <c>Entity</c> 0: puts <c>Text</c> on the
/// system clipboard. Otherwise a copy (<c>Action</c> 0), cut (1) or paste (2) in that text
/// input, as its context menu does; ignored once the input lost focus.</summary>
public partial struct Clipboard
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/clipboard";

    public ulong Entity;
    public int Action;
    public string Text;
}

/// <summary>Nested payload type (<c>Clay.Color</c>).</summary>
public partial struct Color
{
    public float R;
    public float G;
    public float B;
    public float A;
    /// <remarks>Host-computed: written by the host, ignored when a mod sets it.</remarks>
    public bool IsVisible;
}

/// <summary><c>cuo:gump/combat-book</c></summary>
public partial struct CombatBookWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/combat-book";

    public int Page;
    public int SoundedPage;
    public int PageCount;
    public int DictPages;
    public int AbilityCount;
    public bool Dirty;
    public ulong Content;
    public ulong Left;
    public ulong Right;
}

/// <summary><c>cuo:ui/computed</c></summary>
public partial struct ComputedNode
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/computed";

    public Vector2 Size;
    public Vector2 Position;
    public uint LayoutId;
    public int PaintOrder;
}

/// <summary><c>cuo:ent/contained-into</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct ContainedInto
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/contained-into";
}

/// <summary><c>cuo:gump/container-event</c>: a container window opened (<c>Opened</c>;
/// <c>Graphic</c> is its gump, 0xFFFF when the agent opened it) or closed
/// (<c>UserInitiated</c>: by the player).</summary>
public partial struct ContainerEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/container-event";

    public uint Serial;
    public bool Opened;
    public ushort Graphic;
    public bool UserInitiated;
}

/// <summary><c>cuo:gump/container-tag</c></summary>
public partial struct ContainerGumpTag
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/container-tag";

    public ushort Graphic;
    public ushort OriginalGraphic;
    public float Scale;
    public int BoundsX;
    public int BoundsY;
    public int BoundsW;
    public int BoundsH;
}

/// <summary><c>cuo:ui/container-item</c></summary>
public partial struct ContainerItemUI
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/container-item";

    public ulong Container;
    public uint Serial;
    public Vector3 OriginalHue;
    public Vector3 HoverHue;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ContainerPositionDto</c>).</summary>
public partial struct ContainerPosition
{
    public uint Serial;
    public int X;
    public int Y;
}

/// <summary><c>cuo:gump/container-positions</c></summary>
public partial struct ContainerPositions
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/container-positions";

    public ContainerPosition[] Saved;
}

/// <remarks><c>ClassicUO.Ecs.ContainerSlotAction</c> — crosses the boundary as a number.</remarks>
public enum ContainerSlotAction : byte
{
    Add = 0,
    Remove = 1,
}

/// <summary><c>cuo:gump/container-slot</c></summary>
public partial struct ContainerSlotEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/container-slot";

    /// <summary>enum ContainerSlotAction (0=Add, 1=Remove)</summary>
    public ContainerSlotAction Action;
    public uint ContainerSerial;
    public uint ItemSerial;
    public ushort Graphic;
    public ushort Hue;
    public ushort X;
    public ushort Y;
    public ushort Amount;
}

/// <summary><c>cuo:ent/slot-position</c></summary>
public partial struct ContainerSlotPosition
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/slot-position";

    public ushort X;
    public ushort Y;
    public byte GridIndex;
}

/// <summary><c>cuo:gump/container</c></summary>
public partial struct ContainerWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/container";

    public uint Serial;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.ContextMenuEntry</c>).</summary>
public partial struct ContextMenuEntry
{
    public ushort Index;
    public int Cliloc;
    public string Text;
    /// <summary>enum ContextMenuFlags (0=None, 1=Disabled, 2=Arrow, 32=Hued)</summary>
    public ContextMenuFlags Flags;
    public ushort Hue;
}

/// <summary><c>cuo:gump/context-menu</c></summary>
public partial struct ContextMenuEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/context-menu";

    public uint Serial;
    public ContextMenuEntry[] Entries;
}

/// <remarks><c>ClassicUO.Ecs.ContextMenuFlags</c> — crosses the boundary as a number.</remarks>
public enum ContextMenuFlags : ushort
{
    None = 0,
    Disabled = 1,
    Arrow = 2,
    Hued = 32,
}

/// <remarks><c>ClassicUO.Game.Data.Direction</c> — crosses the boundary as a number.</remarks>
public enum Direction : byte
{
    North = 0,
    Right = 1,
    East = 2,
    Down = 3,
    South = 4,
    Left = 5,
    West = 6,
    Up = 7,
    Mask = 7,
    Running = 128,
    NONE = 237,
}

/// <remarks><c>TinyEcs.Bevy.UI.Display</c> — crosses the boundary as a number.</remarks>
public enum Display : byte
{
    Flex = 0,
    None = 1,
    Block = 2,
    Grid = 3,
}

/// <summary><c>cuo:ui/editable-text</c></summary>
public partial struct EditableText
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/editable-text";

    public bool Multiline;
}

/// <summary><c>cuo:ent/name</c></summary>
public partial struct EntityName
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/name";

    public string Value;
}

/// <summary><c>cuo:ent/properties</c></summary>
public partial struct EntityProperties
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/properties";

    public uint Serial;
    public uint Revision;
    public string Name;
    public OplLine[] Lines;
}

/// <summary><c>cuo:ent/equipment</c></summary>
public partial struct EquipmentSlots
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/equipment";

    public uint[] Serials;
}

/// <summary><c>cuo:ent/facing</c></summary>
public partial struct Facing
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/facing";

    /// <summary>enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE)</summary>
    public Direction Value;
}

/// <remarks><c>ClassicUO.Game.Data.Flags</c> — crosses the boundary as a number.</remarks>
public enum Flags : byte
{
    None = 0,
    Frozen = 1,
    Female = 2,
    Poisoned = 4,
    Flying = 4,
    YellowBar = 8,
    IgnoreMobiles = 16,
    Movable = 32,
    WarMode = 64,
    Hidden = 128,
}

/// <remarks><c>TinyEcs.Bevy.UI.FlexDirection</c> — crosses the boundary as a number.</remarks>
public enum FlexDirection : byte
{
    Row = 0,
    Column = 1,
    RowReverse = 2,
    ColumnReverse = 3,
}

/// <remarks><c>TinyEcs.Bevy.UI.FlexWrap</c> — crosses the boundary as a number.</remarks>
public enum FlexWrap : byte
{
    NoWrap = 0,
    Wrap = 1,
    WrapReverse = 2,
}

/// <remarks><c>TinyEcs.Bevy.UI.Float</c> — crosses the boundary as a number.</remarks>
public enum Float : byte
{
    None = 0,
    Left = 1,
    Right = 2,
}

/// <summary><c>cuo:game/context</c></summary>
public partial struct GameContext
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:game/context";

    public uint PlayerSerial;
    public string PlayerName;
    public int Map;
    public byte Season;
    public uint ClientVersion;
    public bool UseOldStatusGump;
    /// <summary>The classicuo.org shard this session plays, set by the launcher (a write
    /// ignores the shard fields): 0 = none.</summary>
    public int ShardId;
    public string ShardName;
    /// <summary>The shard's rules as the shard list sends them (JSON); "" when none.</summary>
    public string ShardRules;
}

/// <summary><c>cuo:scene/game</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct GameScene
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/game";
}

/// <summary><c>cuo:game/settings</c></summary>
public partial struct GameSettings
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:game/settings";

    public int GridLootType;
    public bool SkipEmptyCorpse;
    public bool AutoOpenCorpses;
    public int AutoOpenCorpseRange;
    public int CorpseOpenOptions;
    public bool DoubleClickToLootInsideContainers;
    public bool HoldShiftToSplitStack;
    public bool RelativeDragAndDropItems;
    public ushort SpeechHue;
    public bool AlwaysRun;
    public bool HighlightGameObjects;
}

/// <summary><c>cuo:game/state</c></summary>
public partial struct GameState
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:game/state";

    /// <summary>enum GameStateKind (0=Loading, 1=LoginScreen, 2=ServerSelection, 3=CharacterSelection, 4=CharacterCreation, 5=LoginError, 6=GameScreen)</summary>
    public GameStateKind Current;
}

/// <remarks><c>ClassicUO.Ecs.Modding.GameStateKind</c> — crosses the boundary as a number.</remarks>
public enum GameStateKind : byte
{
    Loading = 0,
    LoginScreen = 1,
    ServerSelection = 2,
    CharacterSelection = 3,
    CharacterCreation = 4,
    LoginError = 5,
    GameScreen = 6,
}

/// <summary><c>cuo:ui/global-z</c></summary>
public partial struct GlobalZIndex
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/global-z";

    public int Value;
}

/// <summary><c>cuo:player/grabbed-item</c></summary>
public sealed partial class GrabbedItem
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/grabbed-item";

    public bool IsActive;
    public uint Serial;
    public ushort Graphic;
    public ushort Hue;
    public int Amount;
    public ulong SourceUiEntity;
    public ushort OriginalGraphic;
    public ushort OriginalHue;
    public ushort OriginalAmount;
    public ushort OriginalX;
    public ushort OriginalY;
    public sbyte OriginalZ;
    public uint OriginalContainer;
    public byte OriginalGridIndex;
    public bool OriginalFromSlot;
    /// <summary>enum Layer (0=Invalid, 1=OneHanded, 2=TwoHanded, 3=Shoes, 4=Pants, 5=Shirt, 6=Helmet, 7=Gloves, 8=Ring, 9=Talisman, 10=Necklace, 11=Hair, 12=Waist, 13=Torso, 14=Bracelet, 15=Face, 16=Beard, 17=Tunic, 18=Earrings, 19=Arms, 20=Cloak, 21=Backpack, 22=Robe, 23=Skirt, 24=Legs, 25=Mount, 26=ShopBuyRestock, 27=ShopBuy, 28=ShopSell, 29=Bank)</summary>
    public Layer OriginalLayer;
    public bool PendingDrop;
    public uint DropTargetSerial;
    public bool FailedDrop;
    public Vector2 MouseOffset;
}

/// <summary><c>cuo:ent/graphic</c></summary>
public partial struct Graphic
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/graphic";

    public ushort Value;
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.GridArea</c>).</summary>
public partial struct GridArea
{
    public string Name;
    public ushort RowStart;
    public ushort RowEnd;
    public ushort ColumnStart;
    public ushort ColumnEnd;
}

/// <remarks><c>TinyEcs.Bevy.UI.GridAutoFlow</c> — crosses the boundary as a number.</remarks>
public enum GridAutoFlow : byte
{
    Row = 0,
    Column = 1,
    RowDense = 2,
    ColumnDense = 3,
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.GridBreadth</c>).</summary>
public partial struct GridBreadth
{
    /// <summary>enum GridBreadthKind (0=Auto, 1=Px, 2=Percent, 3=Fr, 4=MinContent, 5=MaxContent)</summary>
    public GridBreadthKind Kind;
    public float Value;
}

/// <remarks><c>TinyEcs.Bevy.UI.GridBreadthKind</c> — crosses the boundary as a number.</remarks>
public enum GridBreadthKind : byte
{
    Auto = 0,
    Px = 1,
    Percent = 2,
    Fr = 3,
    MinContent = 4,
    MaxContent = 5,
}

/// <summary><c>cuo:gump/grid-container</c></summary>
public partial struct GridContainerWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/grid-container";

    public uint Serial;
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.GridLineNames</c>).</summary>
public partial struct GridLineNames
{
    public string[] Names;
}

/// <summary><c>cuo:gump/grid-loot</c></summary>
public partial struct GridLootWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/grid-loot";

    public uint CorpseSerial;
    public ulong CorpseEntity;
    public int ContentSig;
}

/// <summary><c>cuo:ui/no-pickup</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct NoPickup
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/no-pickup";
}

/// <summary><c>cuo:ui/grid-placement</c></summary>
public partial struct GridPlacement
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/grid-placement";

    public short ColumnStart;
    public ushort ColumnSpan;
    public short RowStart;
    public ushort RowSpan;
    public short ColumnEnd;
    public short RowEnd;
}

/// <summary><c>cuo:ui/grid-placement-names</c></summary>
public partial struct GridPlacementNames
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/grid-placement-names";

    public string ColumnStart;
    public string ColumnEnd;
    public string RowStart;
    public string RowEnd;
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.GridRepeat</c>).</summary>
public partial struct GridRepeat
{
    /// <summary>enum GridRepeatKind (0=Count, 1=AutoFill, 2=AutoFit)</summary>
    public GridRepeatKind Kind;
    public ushort Count;
    public GridTrack[] Tracks;
    public GridLineNames[] LineNames;
}

/// <remarks><c>TinyEcs.Bevy.UI.GridRepeatKind</c> — crosses the boundary as a number.</remarks>
public enum GridRepeatKind : byte
{
    Count = 0,
    AutoFill = 1,
    AutoFit = 2,
}

/// <summary><c>cuo:ui/grid-template</c></summary>
public partial struct GridTemplate
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/grid-template";

    public GridTemplateTrack[] Columns;
    public GridTemplateTrack[] Rows;
    public GridTrack[] AutoRows;
    public GridTrack[] AutoColumns;
    /// <summary>enum GridAutoFlow (0=Row, 1=Column, 2=RowDense, 3=ColumnDense)</summary>
    public GridAutoFlow AutoFlow;
    public GridArea[] Areas;
    public GridLineNames[] ColumnNames;
    public GridLineNames[] RowNames;
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.GridTemplateTrack</c>).</summary>
public partial struct GridTemplateTrack
{
    public GridTrack Track;
    public GridRepeat? Repeat;
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.GridTrack</c>).</summary>
public partial struct GridTrack
{
    /// <summary>enum GridTrackKind (0=Auto, 1=Px, 2=Percent, 3=Fr, 4=MinContent, 5=MaxContent, 6=MinMax, 7=FitContent)</summary>
    public GridTrackKind Kind;
    public float Value;
    public GridBreadth Min;
    public GridBreadth Max;
    public Val FitLimit;
}

/// <remarks><c>TinyEcs.Bevy.UI.GridTrackKind</c> — crosses the boundary as a number.</remarks>
public enum GridTrackKind : byte
{
    Auto = 0,
    Px = 1,
    Percent = 2,
    Fr = 3,
    MinContent = 4,
    MaxContent = 5,
    MinMax = 6,
    FitContent = 7,
}

/// <summary><c>cuo:gump/health-bar</c></summary>
public partial struct HealthBarWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/health-bar";

    public uint Serial;
    public bool IsPlayer;
    public bool OutOfRange;
    public bool HpRequested;
    public bool WasDead;
    public bool InParty;
    public bool NameEditable;
}

/// <summary><c>cuo:player/hits</c></summary>
public partial struct Hits
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/hits";

    public ushort Value;
    public ushort MaxValue;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.HostHotkeyDto</c>).</summary>
public partial struct HostHotkey
{
    public Key Key;
    public string Action;
}

/// <summary><c>cuo:input/host-hotkeys</c></summary>
public partial struct HostHotkeys
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/host-hotkeys";

    public HostHotkey[] Hotkeys;
}

/// <summary><c>cuo:gump/house-design</c></summary>
public partial struct HouseDesignWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/house-design";

    public ulong Content;
    public uint Serial;
}

/// <summary><c>cuo:ent/hue</c></summary>
public partial struct Hue
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/hue";

    public ushort Value;
}

/// <summary><c>cuo:ui/focused-input</c></summary>
public sealed partial class InputFocus
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/focused-input";

    public ulong Entity;
}

/// <summary><c>cuo:ui/interaction</c></summary>
public partial struct Interaction
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/interaction";

    /// <summary>enum InteractionState (0=None, 1=Hovered, 2=Pressed)</summary>
    public InteractionState State;
}

/// <remarks><c>ClassicUO.Ecs.Modding.InteractionState</c> — crosses the boundary as a number.</remarks>
public enum InteractionState : byte
{
    None = 0,
    Hovered = 1,
    Pressed = 2,
}

/// <summary><c>cuo:ent/is-container</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct IsContainer
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/is-container";
}

/// <summary><c>cuo:ent/is-multi</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct IsMulti
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/is-multi";
}

/// <summary><c>cuo:item/drop-sent</c></summary>
public partial struct ItemDropSent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:item/drop-sent";

    public uint Serial;
    public ushort X;
    public ushort Y;
    public sbyte Z;
    public uint Container;
}

/// <remarks><c>ClassicUO.Ecs.Modding.ItemMoveOutcome</c> — crosses the boundary as a number.</remarks>
public enum ItemMoveOutcome : byte
{
    Accepted = 0,
    Denied = 1,
    EndDragging = 2,
}

/// <summary><c>cuo:item/move-result</c></summary>
public partial struct ItemMoveResult
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:item/move-result";

    /// <summary>enum ItemMoveOutcome (0=Accepted, 1=Denied, 2=EndDragging)</summary>
    public ItemMoveOutcome Result;
    public byte Code;
}

/// <summary><c>cuo:ent/is-item</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct Items
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/is-item";
}

/// <summary><c>cuo:gump/journal</c></summary>
public partial struct JournalWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/journal";

    public int SpecialHeight;
    public bool Minimized;
    public bool DarkMode;
    public bool ShowSystem;
    public bool ShowObjects;
    public bool ShowClient;
    public bool ShowGuild;
    public int BuiltRevision;
    public int StyleEpoch;
    public int BuiltStyleEpoch;
    public ulong ListEntity;
    public ulong FlagEntity;
    public ulong TopEntity;
    public ulong MidEntity;
    public ulong BottomEntity;
    public ulong TitleEntity;
    public ulong MinimizeEntity;
    public ulong DarkCheckEntity;
    public ulong ExpanderEntity;
    public float Width;
    public float ListWidth;
    public float ContentHeight;
}

/// <remarks><c>TinyEcs.Bevy.UI.JustifyContent</c> — crosses the boundary as a number.</remarks>
public enum JustifyContent : byte
{
    Start = 0,
    Center = 1,
    End = 2,
    SpaceBetween = 3,
    SpaceAround = 4,
    SpaceEvenly = 5,
    LogicalStart = 6,
    LogicalEnd = 7,
    Stretch = 8,
}

/// <summary>The modifiers held with a key.</summary>
public partial struct KeyMods
{
    public bool Ctrl;
    public bool Shift;
    public bool Alt;
}

/// <summary>A key with the modifiers held: its place (<see cref="Code"/>, the same on every
/// layout) and <see cref="Name"/>, what it types on the player's layout unshifted ("ò", "+") or
/// its own name ("F1"). The host fills <see cref="Name"/> and ignores it in what a mod writes.</summary>
public partial struct Key
{
    public KeyCode Code;
    public string Name;
    public KeyMods Mods;
}

/// <summary><c>cuo:input/keyboard</c>: the keys down now, those pressed this frame, and the
/// modifiers held (also with no other key down).</summary>
public partial struct KeyboardInput
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/keyboard";

    public Key[] Pressed;
    public Key[] PressedOnce;
    public KeyMods Mods;
}

/// <remarks><c>ClassicUO.Game.Data.Layer</c> — crosses the boundary as a number.</remarks>
public enum Layer : byte
{
    Invalid = 0,
    OneHanded = 1,
    TwoHanded = 2,
    Shoes = 3,
    Pants = 4,
    Shirt = 5,
    Helmet = 6,
    Gloves = 7,
    Ring = 8,
    Talisman = 9,
    Necklace = 10,
    Hair = 11,
    Waist = 12,
    Torso = 13,
    Bracelet = 14,
    Face = 15,
    Beard = 16,
    Tunic = 17,
    Earrings = 18,
    Arms = 19,
    Cloak = 20,
    Backpack = 21,
    Robe = 22,
    Skirt = 23,
    Legs = 24,
    Mount = 25,
    ShopBuyRestock = 26,
    ShopBuy = 27,
    ShopSell = 28,
    Bank = 29,
}

/// <summary><c>cuo:target/local-result</c></summary>
public partial struct LocalTargetResultEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:target/local-result";

    public ulong Entity;
    public uint Serial;
    public ushort Graphic;
    public ushort X;
    public ushort Y;
    public sbyte Z;
    public bool Cancelled;
}

/// <remarks><c>ClassicUO.Game.Data.Lock</c> — crosses the boundary as a number.</remarks>
public enum Lock : byte
{
    Up = 0,
    Down = 1,
    Locked = 2,
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.LoginErrorInfo</c>).</summary>
public partial struct LoginErrorInfo
{
    public string ErrorMessage;
}

/// <summary><c>cuo:scene/login-error</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct LoginErrorScene
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/login-error";
}

/// <summary><c>cuo:scene/login-error-info</c></summary>
public partial struct LoginErrorsInfoEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/login-error-info";

    public LoginErrorInfo Error;
}

/// <summary><c>cuo:scene/login</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct LoginScene
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/login";
}

/// <summary><c>cuo:gump/logout</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct LogoutGumpWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/logout";
}

/// <summary><c>cuo:player/mana</c></summary>
public partial struct Mana
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/mana";

    public ushort Value;
    public ushort MaxValue;
}

/// <summary><c>cuo:ent/manual-opened-corpse</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct ManualOpenedCorpse
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/manual-opened-corpse";
}

/// <summary><c>cuo:gump/map</c>
/// <para>Presence-only marker: reads as its default; a mod can't insert it.</para>
/// </summary>
public partial struct MapWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/map";
}

/// <summary><c>cuo:gump/menu</c></summary>
public partial struct MenuGumpWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/menu";

    public uint Serial;
    public ushort ServerMenuId;
    public bool IsGray;
    public bool Responded;
}

/// <summary><c>cuo:gump/message-box</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct MessageBoxWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/message-box";
}

/// <remarks><c>ClassicUO.Game.Data.MessageType</c> — crosses the boundary as a number.</remarks>
public enum MessageType : byte
{
    Regular = 0,
    System = 1,
    Emote = 2,
    Limit3Spell = 3,
    Label = 6,
    Focus = 7,
    Whisper = 8,
    Yell = 9,
    Spell = 10,
    Guild = 13,
    Alliance = 14,
    Command = 15,
    GmChat = 16,
    Encoded = 192,
    Party = 255,
}

/// <summary><c>cuo:gump/minimap</c></summary>
public partial struct MiniMapWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/minimap";

    public bool UseLargeMap;
}

/// <summary><c>cuo:ent/animation</c></summary>
public partial struct MobAnimation
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/animation";

    public int Index;
    public int FramesCount;
    public int Interval;
    public int RepeatMode;
    public int RepeatModeCount;
    public bool Repeat;
    public bool IsFromServer;
    public bool ForwardDirection;
    public byte Action;
    public byte MountAction;
    /// <summary>enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE)</summary>
    public Direction Direction;
    public float Time;
    public bool Run;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.MobStepDto</c>).</summary>
public partial struct MobStep
{
    public int X;
    public int Y;
    public sbyte Z;
    /// <summary>enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE)</summary>
    public Direction Direction;
    public bool Run;
}

/// <summary><c>cuo:ent/mob-steps</c></summary>
public partial struct MobileSteps
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/mob-steps";

    public int Index;
    public float Time;
    public MobStep[] Steps;
}

/// <summary><c>cuo:ent/is-mobile</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct Mobiles
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/is-mobile";
}

/// <summary><c>cuo:chat/message</c></summary>
public partial struct ModChatMessage
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:chat/message";

    public uint Serial;
    public string Text;
    public string Name;
    public ushort Hue;
    public byte Font;
    public bool IsUnicode;
    /// <summary>enum MessageType (0=Regular, 1=System, 2=Emote, 3=Limit3Spell, 6=Label, 7=Focus, 8=Whisper, 9=Yell, 10=Spell, 13=Guild, 14=Alliance, 15=Command, 16=GmChat, 192=Encoded, 255=Party)</summary>
    public MessageType MessageType;
    public float Time;
    /// <summary>enum ChatKind (0=Overhead, 1=System)</summary>
    public ChatKind Kind;
}

/// <summary><c>cuo:ui/click</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct ModClick
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/click";
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ModHotkeyBinding</c>).</summary>
public sealed partial class ModHotkeyBinding
{
    public string Name = "";
    /// <summary>A key binding (<c>Key.Code</c> set, <see cref="Mouse"/> 0) or a mouse one
    /// (<c>Key.Code</c> <c>Unidentified</c>, the modifiers in <c>Key.Mods</c>).</summary>
    public Key Key;
    public int Mouse;
    public bool Consume;
}

/// <summary><c>cuo:input/mod-hotkeys</c></summary>
public partial struct ModHotkeyBindings
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/mod-hotkeys";

    public ModHotkeyBinding[] Bindings;
    public bool ConsumeKeys;
}

/// <summary><c>cuo:input/hotkey</c></summary>
public partial struct ModHotkeyFired
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/hotkey";

    public string Name;
    public Key Key;
    public int Mouse;
    public bool FromMod;
}

/// <summary><c>cuo:ui/hover</c></summary>
public partial struct ModHover
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/hover";

    public bool Over;
}

/// <summary><c>cuo:input/consume</c></summary>
public partial struct ModInputConsume
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/consume";

    public byte Mouse;
    public KeyCode Key;
}

/// <summary><c>cuo:player/move-request</c></summary>
public partial struct ModMoveRequest
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/move-request";

    /// <summary>enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE)</summary>
    public Direction Direction;
    public bool Run;
    public byte Sequence;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ModOptionDto</c>).</summary>
public partial struct ModOption
{
    public string Key;
    public string Label;
    public string Group;
    public string Keywords;
    /// <summary>enum ModOptionKind (0=Toggle, 1=Slider, 2=Stepper, 3=Cycle)</summary>
    public ModOptionKind Kind;
    public int Min;
    public int Max;
    public int Step;
    public int Default;
    public string[] Choices;
}

/// <remarks><c>ClassicUO.Ecs.Modding.ModOptionKind</c> — crosses the boundary as a number.</remarks>
public enum ModOptionKind : byte
{
    Toggle = 0,
    Slider = 1,
    Stepper = 2,
    Cycle = 3,
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ModOptionValueDto</c>).</summary>
public partial struct ModOptionValue
{
    public string Key;
    public int Value;
}

/// <summary><c>cuo:options/schema</c></summary>
public partial struct ModOptionsSchema
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:options/schema";

    public ModOption[] Options;
}

/// <summary><c>cuo:options/values</c></summary>
public partial struct ModOptionsValues
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:options/values";

    public ModOptionValue[] Values;
}

/// <summary><c>cuo:ui/right-click</c></summary>
public partial struct ModRightClick
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/right-click";

    public float X;
    public float Y;
}

/// <summary><c>cuo:ui/supersedes</c></summary>
public partial struct ModSupersedes
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/supersedes";

    public string Feature;
}

/// <summary><c>cuo:input/mouse</c></summary>
public partial struct MouseInput
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/mouse";

    public float X;
    public float Y;
    public bool Left;
    public bool Right;
    public bool Middle;
    public bool X1;
    public bool X2;
    public float Wheel;
    public bool LeftPressed;
    public bool LeftReleased;
    public bool LeftDouble;
    public bool RightPressed;
    public bool RightReleased;
    public bool MiddlePressed;
    public bool MiddleReleased;
    public bool X1Pressed;
    public bool X2Pressed;
}

/// <summary><c>cuo:ent/serial</c></summary>
public partial struct NetworkSerial
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/serial";

    public uint Value;
}

/// <summary><c>cuo:ui/node</c></summary>
public partial struct Node
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/node";

    /// <summary>enum Display (0=Flex, 1=None, 2=Block, 3=Grid)</summary>
    public Display Display;
    /// <summary>enum PositionType (0=Relative, 1=Absolute)</summary>
    public PositionType PositionType;
    /// <summary>enum Overflow (0=Visible, 1=Clip, 2=Scroll)</summary>
    public Overflow Overflow;
    /// <summary>enum FlexDirection (0=Row, 1=Column, 2=RowReverse, 3=ColumnReverse)</summary>
    public FlexDirection FlexDirection;
    /// <summary>enum JustifyContent (0=Start, 1=Center, 2=End, 3=SpaceBetween, 4=SpaceAround, 5=SpaceEvenly, 6=LogicalStart, 7=LogicalEnd, 8=Stretch)</summary>
    public JustifyContent JustifyContent;
    /// <summary>enum AlignItems (0=Start, 1=Center, 2=End, 3=Stretch, 4=Baseline, 5=LogicalStart, 6=LogicalEnd)</summary>
    public AlignItems AlignItems;
    public Val Width;
    public Val Height;
    public Val MinWidth;
    public Val MinHeight;
    public Val MaxWidth;
    public Val MaxHeight;
    public Val Left;
    public Val Top;
    public Val Right;
    public Val Bottom;
    public UiRect Padding;
    public UiRect Border;
    public Val Gap;
    public float AspectRatio;
    public UiRect Margin;
    public float? FlexGrow;
    public float? FlexShrink;
    public Val FlexBasis;
    /// <summary>enum FlexWrap (0=NoWrap, 1=Wrap, 2=WrapReverse)</summary>
    public FlexWrap FlexWrap;
    /// <summary>enum AlignSelf (0=Auto, 1=Start, 2=Center, 3=End, 4=Stretch, 5=Baseline, 6=LogicalStart, 7=LogicalEnd)</summary>
    public AlignSelf AlignSelf;
    /// <summary>enum BoxSizing (0=BorderBox, 1=ContentBox)</summary>
    public BoxSizing BoxSizing;
    public Val? RowGap;
    public Val? ColumnGap;
    /// <summary>enum AlignContent (0=Start, 1=Center, 2=End, 3=Stretch, 4=SpaceBetween, 5=SpaceAround, 6=SpaceEvenly, 7=LogicalStart, 8=LogicalEnd)</summary>
    public AlignContent? AlignContent;
    /// <summary>enum AlignItems (0=Start, 1=Center, 2=End, 3=Stretch, 4=Baseline, 5=LogicalStart, 6=LogicalEnd)</summary>
    public AlignItems? JustifyItems;
    /// <summary>enum AlignSelf (0=Auto, 1=Start, 2=Center, 3=End, 4=Stretch, 5=Baseline, 6=LogicalStart, 7=LogicalEnd)</summary>
    public AlignSelf JustifySelf;
    /// <summary>enum Overflow (0=Visible, 1=Clip, 2=Scroll)</summary>
    public Overflow? OverflowX;
    /// <summary>enum Overflow (0=Visible, 1=Clip, 2=Scroll)</summary>
    public Overflow? OverflowY;
    public float ScrollbarWidth;
    public bool RelativeInsets;
    public bool BorderInLayout;
    /// <summary>enum Float (0=None, 1=Left, 2=Right)</summary>
    public Float Float;
    /// <summary>enum Clear (0=None, 1=Left, 2=Right, 3=Both)</summary>
    public Clear Clear;
    /// <summary>enum UiDirection (0=Ltr, 1=Rtl)</summary>
    public UiDirection Direction;
}

/// <summary><c>cuo:ent/notoriety</c></summary>
public partial struct Notoriety
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/notoriety";

    /// <summary>enum NotorietyFlag (0=Unknown, 1=Innocent, 2=Ally, 3=Gray, 4=Criminal, 5=Enemy, 6=Murderer, 7=Invulnerable)</summary>
    public NotorietyFlag Value;
}

/// <remarks><c>ClassicUO.Game.Data.NotorietyFlag</c> — crosses the boundary as a number.</remarks>
public enum NotorietyFlag : byte
{
    Unknown = 0,
    Innocent = 1,
    Ally = 2,
    Gray = 3,
    Criminal = 4,
    Enemy = 5,
    Murderer = 6,
    Invulnerable = 7,
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.OplLineDto</c>).</summary>
public partial struct OplLine
{
    public int Cliloc;
    public string Args;
    public string Text;
}

/// <summary><c>cuo:ui/options-window</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct OptionsWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/options-window";
}

/// <remarks><c>TinyEcs.Bevy.UI.Overflow</c> — crosses the boundary as a number.</remarks>
public enum Overflow : byte
{
    Visible = 0,
    Clip = 1,
    Scroll = 2,
}

/// <summary><c>cuo:gump/paperdoll</c></summary>
public partial struct PaperdollWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/paperdoll";

    public uint Serial;
    public bool IsPlayer;
    public bool CanLift;
    public bool Minimized;
}

/// <summary><c>cuo:player/party</c></summary>
public partial struct Party
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/party";

    public uint Leader;
    public PartyMember[] Members;
    public bool InParty;
    public bool CanLoot;
}

/// <summary><c>cuo:gump/party-invite</c></summary>
public partial struct PartyInviteWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/party-invite";

    public uint Inviter;
}

/// <summary><c>cuo:gump/party-manifest</c></summary>
public partial struct PartyManifestWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/party-manifest";

    public bool CanLoot;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.PartyMemberDto</c>).</summary>
public partial struct PartyMember
{
    public uint Serial;
    public string Name;
}

/// <summary><c>cuo:player/player</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct Player
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/player";
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.PlayerBuffDto</c>).</summary>
public partial struct PlayerBuff
{
    public int Type;
    public ushort Graphic;
    public float ExpiresAt;
    public string Text;
}

/// <summary><c>cuo:player/buffs</c></summary>
public partial struct PlayerBuffs
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/buffs";

    public PlayerBuff[] Buffs;
}

/// <summary><c>cuo:player/data</c></summary>
public partial struct PlayerData
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/data";

    public ushort Str;
    public ushort StrMax;
    public ushort Dex;
    public ushort DexMax;
    public ushort Int;
    public ushort IntMax;
    public short StatsCap;
    public byte Followers;
    public byte FollowersMax;
    public ushort Weight;
    public ushort WeightMax;
    public uint Gold;
    public uint ThithingPoints;
    public ushort Luck;
    public short DamageMin;
    public short DamageMax;
    public short PhysicalRes;
    public short FireRes;
    public short ColdRes;
    public short PoisonRes;
    public short EnergyRes;
    public bool IsFemale;
    /// <summary>enum RaceType (1=HUMAN, 2=ELF, 3=GARGOYLE)</summary>
    public RaceType Race;
    public short MaxPhysicalRes;
    public short MaxFireRes;
    public short MaxColdRes;
    public short MaxPoisonRes;
    public short MaxEnergyRes;
    public short DefenseChanceInc;
    public short MaxDefenseChanceInc;
    public short HitChanceInc;
    public short SwingSpeedInc;
    public short DamageInc;
    public short LowerReagentCost;
    public short SpellDamageInc;
    public short FasterCastRecovery;
    public short FasterCasting;
    public short LowerManaCost;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.PlayerSkillDto</c>).</summary>
public partial struct PlayerSkill
{
    public int Index;
    public ushort Value;
    public ushort Base;
    public ushort Cap;
    /// <summary>enum Lock (0=Up, 1=Down, 2=Locked)</summary>
    public Lock Lock;
}

/// <summary><c>cuo:player/skills</c></summary>
public partial struct PlayerSkills
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/skills";

    public bool HasData;
    public PlayerSkill[] Skills;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.PlayerStepDto</c>).</summary>
public partial struct PlayerStep
{
    public byte Sequence;
    /// <summary>enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE)</summary>
    public Direction Direction;
    public ushort X;
    public ushort Y;
    public sbyte Z;
}

/// <summary><c>cuo:player/steps</c></summary>
public partial struct PlayerSteps
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/steps";

    public float LastStep;
    public int Count;
    public byte Sequence;
    public bool ResyncSent;
    public PlayerStep[] Steps;
}

/// <remarks><c>TinyEcs.Bevy.UI.PositionType</c> — crosses the boundary as a number.</remarks>
public enum PositionType : byte
{
    Relative = 0,
    Absolute = 1,
}

/// <summary><c>cuo:gump/profile</c></summary>
public partial struct ProfileWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/profile";

    public uint Serial;
    public int SpecialHeight;
    public float Width;
    public ulong MidEntity;
    public ulong BottomEntity;
    public ulong ExpanderEntity;
    public ulong FooterEntity;
    public int FooterOffsetFromBottom;
    public bool Minimized;
    public ulong KnobEntity;
}

/// <summary><c>cuo:chat/prompt</c></summary>
public partial struct PromptOpenedEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:chat/prompt";

    public uint Serial;
    public uint PromptId;
    public bool Unicode;
    public string Text;
}

/// <remarks><c>ClassicUO.Game.Data.RaceType</c> — crosses the boundary as a number.</remarks>
public enum RaceType : byte
{
    HUMAN = 1,
    ELF = 2,
    GARGOYLE = 3,
}

/// <summary><c>cuo:gump/racial-book</c></summary>
public partial struct RacialBookWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/racial-book";

    public int Page;
    public int SoundedPage;
    public int PageCount;
    public int DictPages;
    public int AbilityCount;
    /// <summary>enum RaceType (1=HUMAN, 2=ELF, 3=GARGOYLE)</summary>
    public RaceType Race;
    public bool Dirty;
    public ulong Content;
    public ulong Left;
    public ulong Right;
}

/// <summary><c>cuo:ui/read-only-text</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct ReadOnlyText
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/read-only-text";
}

/// <summary><c>cuo:ui/scroll</c></summary>
public partial struct ScrollPosition
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/scroll";

    public float OffsetX;
    public float OffsetY;
}

/// <summary><c>cuo:ent/server-flags</c></summary>
public partial struct ServerFlags
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/server-flags";

    /// <summary>enum Flags (0=None, 1=Frozen, 2=Female, 4=Poisoned, 4=Flying, 8=YellowBar, 16=IgnoreMobiles, 32=Movable, 64=WarMode, 128=Hidden)</summary>
    public Flags Value;
}

/// <summary><c>cuo:gump/server</c></summary>
public partial struct ServerGump
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/server";

    public uint Serial;
    public uint GumpId;
    public int Page;
    public int X;
    public int Y;
    public string[] Layout;
    public string[] Texts;
    public ServerGumpButton[] Buttons;
    public ServerGumpTextEntry[] TextEntries;
    public ServerGumpSwitch[] Switches;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ServerGumpButtonDto</c>).</summary>
public partial struct ServerGumpButton
{
    public int Id;
    public float X;
    public float Y;
    public float W;
    public float H;
}

/// <summary><c>cuo:gump/server-closed</c></summary>
public partial struct ServerGumpClosedEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/server-closed";

    public uint Serial;
    public uint GumpId;
}

/// <summary><c>cuo:gump/server-opened</c></summary>
public partial struct ServerGumpOpenedEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/server-opened";

    public uint Serial;
    public uint GumpId;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ServerGumpSwitchDto</c>).</summary>
public partial struct ServerGumpSwitch
{
    public uint Id;
    public bool Checked;
    public bool IsRadio;
    public int Group;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.ServerGumpTextEntryDto</c>).</summary>
public partial struct ServerGumpTextEntry
{
    public ushort Id;
    public string Text;
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.ServerInfo</c>).</summary>
public partial struct ServerInfo
{
    public int Index;
    public string Name;
    public byte PercentFull;
    public byte TimeZone;
    public uint Ip;
}

/// <summary><c>cuo:scene/server-list</c></summary>
public partial struct ServerSelectionInfoEvent
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/server-list";

    public ServerInfo[] Servers;
}

/// <summary><c>cuo:scene/server-selection</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct ServerSelectionScene
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:scene/server-selection";
}

/// <summary><c>cuo:gump/skills</c></summary>
public partial struct SkillsWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/skills";

    public int SpecialHeight;
    public bool Minimized;
    public bool ShowReal;
    public bool ShowCaps;
    public bool Dirty;
    public int Width;
    public float ListWidth;
    public float ContentHeight;
    public ulong ListEntity;
    public ulong TopEntity;
    public ulong MidEntity;
    public ulong BottomEntity;
    public ulong TitleEntity;
    public ulong MinimizeEntity;
    public ulong ExpanderEntity;
    public ulong SumLabelEntity;
    public ulong FlagEntity;
    public float LastSum;
}

/// <remarks><c>ClassicUO.Ecs.SpellBookType</c> — crosses the boundary as a number.</remarks>
public enum SpellBookType : byte
{
    Magery = 0,
    Necromancy = 1,
    Chivalry = 2,
    Bushido = 4,
    Ninjitsu = 5,
    Spellweaving = 6,
    Mysticism = 7,
    Mastery = 8,
    Unknown = 255,
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.SpellbookDto</c>).</summary>
public partial struct Spellbook
{
    public uint Serial;
    /// <summary>enum SpellBookType (0=Magery, 1=Necromancy, 2=Chivalry, 4=Bushido, 5=Ninjitsu, 6=Spellweaving, 7=Mysticism, 8=Mastery, 255=Unknown)</summary>
    public SpellBookType BookType;
    public int[] Spells;
}

/// <summary><c>cuo:gump/spellbook</c></summary>
public partial struct SpellbookWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/spellbook";

    public uint Serial;
    /// <summary>enum SpellBookType (0=Magery, 1=Necromancy, 2=Chivalry, 4=Bushido, 5=Ninjitsu, 6=Spellweaving, 7=Mysticism, 8=Mastery, 255=Unknown)</summary>
    public SpellBookType School;
    public int Page;
    public int SoundedPage;
    public int PageCount;
    public int BuiltRevision;
    public bool Dirty;
    public ulong ContentEntity;
    public ulong LeftCorner;
    public ulong RightCorner;
    public bool Minimized;
}

/// <summary><c>cuo:player/spellbook</c></summary>
public partial struct Spellbooks
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/spellbook";

    public int Revision;
    public Spellbook[] Books;
}

/// <summary><c>cuo:gump/split-menu</c></summary>
public partial struct SplitMenuWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/split-menu";

    public uint Serial;
    public int MaxAmount;
    public ulong Slider;
    public ulong Text;
    public ulong Ok;
    public int LastSlider;
    public string LastText;
    public ushort Graphic;
    public ushort Hue;
    public ulong SourceUiEntity;
    public uint SourceContainer;
    public ushort OriginalGraphic;
    public ushort OriginalHue;
    public ushort OriginalAmount;
    public ushort OriginalX;
    public ushort OriginalY;
    public sbyte OriginalZ;
    public uint OriginalContainer;
    public byte OriginalGridIndex;
    public bool OriginalFromSlot;
}

/// <summary><c>cuo:player/stamina</c></summary>
public partial struct Stamina
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/stamina";

    public ushort Value;
    public ushort MaxValue;
}

/// <remarks><c>ClassicUO.Ecs.Stat</c> — crosses the boundary as a number.</remarks>
public enum Stat : byte
{
    Str = 0,
    Dex = 1,
    Int = 2,
}

/// <summary><c>cuo:ui/stat-lock-button</c></summary>
public partial struct StatLockButton
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/stat-lock-button";

    /// <summary>enum Stat (0=Str, 1=Dex, 2=Int)</summary>
    public Stat Stat;
}

/// <summary><c>cuo:player/stat-locks</c></summary>
public partial struct StatLocks
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:player/stat-locks";

    /// <summary>enum Lock (0=Up, 1=Down, 2=Locked)</summary>
    public Lock Str;
    /// <summary>enum Lock (0=Up, 1=Down, 2=Locked)</summary>
    public Lock Dex;
    /// <summary>enum Lock (0=Up, 1=Down, 2=Locked)</summary>
    public Lock Int;
}

/// <summary><c>cuo:ui/statusbar-window</c></summary>
public partial struct StatusBarWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/statusbar-window";

    public float MinimizeX;
    public float MinimizeY;
}

/// <remarks><c>ClassicUO.Ecs.TargetMode</c> — crosses the boundary as a number.</remarks>
public enum TargetMode : byte
{
    Object = 0,
    Position = 1,
    Multi = 2,
}

/// <remarks><c>ClassicUO.Ecs.TargetType</c> — crosses the boundary as a number.</remarks>
public enum TargetType : byte
{
    Neutral = 0,
    Harmful = 1,
    Beneficial = 2,
    Cancel = 3,
}

/// <summary><c>cuo:target/state</c></summary>
public sealed partial class TargetingState
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:target/state";

    public bool IsTargeting;
    /// <summary>enum TargetMode (0=Object, 1=Position, 2=Multi)</summary>
    public TargetMode Mode;
    public bool Local;
    public uint CursorId;
    /// <summary>enum TargetType (0=Neutral, 1=Harmful, 2=Beneficial, 3=Cancel)</summary>
    public TargetType CursorType;
    public bool JustTargeted;
    public ushort MultiId;
    public short MultiOffsetX;
    public short MultiOffsetY;
    public short MultiOffsetZ;
    public ushort MultiHue;
    public ushort PreviewBuiltId;
    public bool HasLocalResult;
    public uint LocalSerial;
    public ushort LocalGraphic;
    public ushort LocalX;
    public ushort LocalY;
    public sbyte LocalZ;
    public bool LocalCancelled;
}

/// <summary><c>cuo:ui/text</c></summary>
public partial struct Text
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text";

    public string Value;
}

/// <summary><c>cuo:ui/text-caret</c></summary>
public partial struct TextCaret
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-caret";

    public ulong Entity;
    public int Cursor;
    public int SelectStart;
    public int SelectEnd;
    public int Line;
    public int Column;
    public float ScreenX;
    public float ScreenY;
    public float RowHeight;
}

/// <summary><c>cuo:ui/text-color</c></summary>
public partial struct TextColor
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-color";

    public Color Value;
}

/// <summary><c>cuo:ui/text-completion</c>: the suggestions under the caret of a text input.</summary>
public sealed partial class TextCompletion
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-completion";

    public ulong Entity;
    public string Prefix = "";
    public string[] Items = [];
    /// <summary>The row the player highlighted; -1 none, or nothing focused (host-owned: a write ignores it).</summary>
    public int Selected;
    /// <summary>Write it set to put that item in the input, applied once; reads give null. Leave it null when only offering items.</summary>
    public uint? Pick;
}

/// <summary><c>cuo:ui/text-font</c></summary>
public partial struct TextFont
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-font";

    public ushort FontId;
    public ushort Size;
}

/// <summary><c>cuo:ui/text-hue</c></summary>
public partial struct TextHue
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-hue";

    public ushort Value;
}

/// <summary><c>cuo:ui/text-input</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct TextInput
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-input";
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.TextSpan</c>).</summary>
public partial struct TextSpan
{
    public int Start;
    public int Length;
    public Color Color;
}

/// <summary><c>cuo:ui/text-spans</c></summary>
public partial struct TextSpans
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-spans";

    public TextSpan[] Spans;
}

/// <summary><c>cuo:ui/text-wrap</c></summary>
public partial struct TextWrap
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/text-wrap";

    /// <summary>enum TextWrapKind (0=Words, 1=Newlines, 2=None)</summary>
    public TextWrapKind Kind;
}

/// <remarks><c>TinyEcs.Bevy.UI.TextWrapKind</c> — crosses the boundary as a number.</remarks>
public enum TextWrapKind : byte
{
    Words = 0,
    Newlines = 1,
    None = 2,
}

/// <summary><c>cuo:engine/time</c></summary>
public sealed partial class Time
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:engine/time";

    public float Total;
    public float Frame;
}

/// <summary><c>cuo:gump/tip-notice</c></summary>
public partial struct TipNoticeWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/tip-notice";

    public ushort TipSerial;
    public int SpecialHeight;
    public float Width;
    public ulong MidEntity;
    public ulong BottomEntity;
    public ulong ExpanderEntity;
    public ulong PrevEntity;
    public ulong NextEntity;
}

/// <summary><c>cuo:ui/topbar</c></summary>
public partial struct TopBar
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/topbar";

    /// <summary>enum TopBarPart (0=Root, 1=Bg, 2=Full, 3=Button)</summary>
    public TopBarPart Part;
}

/// <summary>The part of the top bar an entity is: the bar itself (<c>Root</c>), its drag
/// handle (<c>Bg</c>), the full-width row (<c>Full</c>) or a button on it (<c>Button</c>).</summary>
public enum TopBarPart : byte
{
    Root = 0,
    Bg = 1,
    Full = 2,
    Button = 3,
}

/// <summary>Nested payload type (<c>ClassicUO.Ecs.Modding.TownInfoDto</c>).</summary>
public partial struct TownInfo
{
    public byte Index;
    public string Name;
    public string Building;
    public ushort X;
    public ushort Y;
    public sbyte Z;
    public uint Map;
    public uint ClilocDescription;
}

/// <summary><c>cuo:gump/trade</c></summary>
public partial struct TradeWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/trade";

    public uint Serial;
    public uint Id1;
    public uint Id2;
    public bool ImAccepting;
    public bool HeIsAccepting;
    public bool IsNew;
}

/// <summary><c>cuo:ui/button</c></summary>
public partial struct UOButton
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/button";

    public ushort Normal;
    public ushort Pressed;
    public ushort Over;
}

/// <remarks><c>ClassicUO.Ecs.UOCustomKind</c> — crosses the boundary as a number.</remarks>
public enum UOCustomKind : byte
{
    Gump = 0,
    GumpNinePatch = 1,
    GumpTiled = 2,
    Art = 3,
    Land = 4,
    Animation = 5,
    MiniMap = 6,
    None = 7,
    WrappedText = 8,
    GumpSlice = 9,
    HueGrid = 10,
    DynTexture = 11,
    WorldMap = 12,
}

/// <summary><c>cuo:ui/anchorable</c></summary>
public partial struct UiAnchorable
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/anchorable";

    public int Kind;
}

/// <summary><c>cuo:ui/contains-by-bounds</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiContainsByBounds
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/contains-by-bounds";
}

/// <summary><c>cuo:ui/custom</c></summary>
public partial struct UiCustom
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/custom";

    /// <summary>enum UOCustomKind (0=Gump, 1=GumpNinePatch, 2=GumpTiled, 3=Art, 4=Land, 5=Animation, 6=MiniMap, 7=None, 8=WrappedText, 9=GumpSlice, 10=HueGrid, 11=DynTexture, 12=WorldMap)</summary>
    public UOCustomKind Kind;
    public uint AssetId;
    public float HueX;
    public float HueY;
    public float HueZ;
    public bool Stacked;
}

/// <remarks><c>TinyEcs.Bevy.UI.UiDirection</c> — crosses the boundary as a number.</remarks>
public enum UiDirection : byte
{
    Ltr = 0,
    Rtl = 1,
}

/// <summary><c>cuo:ui/hover-tint</c></summary>
public partial struct UiHoverTint
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/hover-tint";

    public Color Normal;
    public Color Hover;
}

/// <summary><c>cuo:ui/movable</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiMovable
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/movable";
}

/// <summary><c>cuo:ui/movable-no-drag</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiMovableNoDrag
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/movable-no-drag";
}

/// <summary><c>cuo:ui/name</c></summary>
public partial struct UiName
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/name";

    public string Value;
}

/// <summary><c>cuo:ui/no-blur</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiNoBlur
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/no-blur";
}

/// <summary><c>cuo:ui/no-right-click-close</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiNoRightClickClose
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/no-right-click-close";
}

/// <summary><c>cuo:ui/no-window-drag</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiNoWindowDrag
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/no-window-drag";
}

/// <summary><c>cuo:ui/pick</c></summary>
public partial struct UiPick
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/pick";

    public ulong Entity;
    public ulong Root;
    public int PaintOrder;
    public float X;
    public float Y;
}

/// <summary><c>cuo:ui/popup</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct UiPopup
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/popup";
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.UiRect</c>).</summary>
public partial struct UiRect
{
    public Val Left;
    public Val Right;
    public Val Top;
    public Val Bottom;
}

/// <summary><c>cuo:ui/resizable</c></summary>
public partial struct UiResizable
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/resizable";

    public float MinW;
    public float MinH;
    public float MaxW;
    public float MaxH;
    public float Grip;
    public float GripInset;
    public bool WholePixels;
}

/// <summary><c>cuo:ui/scrollbar</c></summary>
public partial struct UiScrollbar
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/scrollbar";

    public float Width;
    /// <summary>enum UiScrollbarStyle (0=Skinned, 1=Flat)</summary>
    public UiScrollbarStyle Style;
}

/// <remarks><c>TinyEcs.Bevy.UI.UiScrollbarStyle</c> — crosses the boundary as a number.</remarks>
public enum UiScrollbarStyle : byte
{
    Skinned = 0,
    Flat = 1,
}

/// <summary><c>cuo:ui/surface</c></summary>
public partial struct UiSurface
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/surface";

    public float W;
    public float H;
}

/// <summary><c>cuo:ui/tooltip</c></summary>
public partial struct UiTooltip
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ui/tooltip";

    public string Text;
    public int MaxWidth;
    /// <summary>Not 0: the properties of that object (the server's tooltip) instead of <c>Text</c>.</summary>
    public uint Serial;
}

/// <summary>Nested payload type (<c>TinyEcs.Bevy.UI.Val</c>).</summary>
public partial struct Val
{
    /// <summary>enum ValType (0=Auto, 1=Px, 2=Percent, 3=Grow)</summary>
    public ValType Type;
    public float Value;
    /// <remarks>Host-computed: written by the host, ignored when a mod sets it.</remarks>
    public bool IsAuto;
}

/// <remarks><c>TinyEcs.Bevy.UI.ValType</c> — crosses the boundary as a number.</remarks>
public enum ValType : byte
{
    Auto = 0,
    Px = 1,
    Percent = 2,
    Grow = 3,
}

/// <summary>Nested payload type (<c>System.Numerics.Vector2</c>).</summary>
public partial struct Vector2
{
    public float X;
    public float Y;
}

/// <summary>Nested payload type (<c>System.Numerics.Vector3</c>).</summary>
public partial struct Vector3
{
    public float X;
    public float Y;
    public float Z;
}

/// <summary><c>cuo:gump/vendor</c>
/// <para>Presence-only marker: reads as its default; a mod can't insert it.</para>
/// </summary>
public partial struct VendorWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/vendor";
}

/// <summary><c>cuo:worldmap/marker</c></summary>
public partial struct WorldMapMarker
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:worldmap/marker";

    public string Name;
    public int X;
    public int Y;
    public int Map;
    public Color Color;
    public ushort NameHue;
}

/// <summary><c>cuo:worldmap/self-label</c></summary>
public partial struct WorldMapSelfLabel
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:worldmap/self-label";

    public string Name;
}

/// <summary><c>cuo:gump/worldmap</c>
/// <para>Zero-size tag: no value crosses, only its presence.</para>
/// </summary>
public partial struct WorldMapWindow
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:gump/worldmap";
}

/// <summary><c>cuo:ent/world-position</c></summary>
public partial struct WorldPosition
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:ent/world-position";

    public ushort X;
    public ushort Y;
    public sbyte Z;
}

/// <summary><c>cuo:input/world-single-click</c></summary>
public partial struct WorldSingleClick
{
    /// <summary>The registry type-path this payload belongs to.</summary>
    public const string Path = "cuo:input/world-single-click";

    public uint Serial;
    public ulong AtMs;
}

/// <summary>Type → registry type-path, for the payload types registered under exactly
/// one path. Same value as the type's own <c>Path</c> constant, reachable generically.</summary>
public static class TypePaths
{
    private static readonly System.Collections.Generic.Dictionary<System.Type, string> Map = new()
    {
        [typeof(Amount)] = "cuo:ent/amount",
        [typeof(AutoOpenedCorpse)] = "cuo:ent/auto-opened-corpse",
        [typeof(BackgroundColor)] = "cuo:ui/bg-color",
        [typeof(BookWindow)] = "cuo:gump/book",
        [typeof(BorderColor)] = "cuo:ui/border-color",
        [typeof(BorderRadius)] = "cuo:ui/border-radius",
        [typeof(BuffGumpUI)] = "cuo:gump/buff",
        [typeof(BulletinBoardWindow)] = "cuo:gump/bulletin-board",
        [typeof(CharCreationScene)] = "cuo:scene/character-creation",
        [typeof(CharacterSelection)] = "cuo:scene/character-list",
        [typeof(CharacterSelectionScene)] = "cuo:scene/character-selection",
        [typeof(ChildOf)] = "cuo:ecs/child-of",
        [typeof(Clipboard)] = "cuo:ui/clipboard",
        [typeof(CombatBookWindow)] = "cuo:gump/combat-book",
        [typeof(ComputedNode)] = "cuo:ui/computed",
        [typeof(ContainedInto)] = "cuo:ent/contained-into",
        [typeof(ContainerEvent)] = "cuo:gump/container-event",
        [typeof(ContainerGumpTag)] = "cuo:gump/container-tag",
        [typeof(ContainerItemUI)] = "cuo:ui/container-item",
        [typeof(ContainerPositions)] = "cuo:gump/container-positions",
        [typeof(ContainerSlotEvent)] = "cuo:gump/container-slot",
        [typeof(ContainerSlotPosition)] = "cuo:ent/slot-position",
        [typeof(ContainerWindow)] = "cuo:gump/container",
        [typeof(ContextMenuEvent)] = "cuo:gump/context-menu",
        [typeof(EditableText)] = "cuo:ui/editable-text",
        [typeof(EntityName)] = "cuo:ent/name",
        [typeof(EntityProperties)] = "cuo:ent/properties",
        [typeof(EquipmentSlots)] = "cuo:ent/equipment",
        [typeof(Facing)] = "cuo:ent/facing",
        [typeof(GameContext)] = "cuo:game/context",
        [typeof(GameScene)] = "cuo:scene/game",
        [typeof(GameSettings)] = "cuo:game/settings",
        [typeof(GameState)] = "cuo:game/state",
        [typeof(GlobalZIndex)] = "cuo:ui/global-z",
        [typeof(GrabbedItem)] = "cuo:player/grabbed-item",
        [typeof(Graphic)] = "cuo:ent/graphic",
        [typeof(GridContainerWindow)] = "cuo:gump/grid-container",
        [typeof(GridLootWindow)] = "cuo:gump/grid-loot",
        [typeof(GridPlacement)] = "cuo:ui/grid-placement",
        [typeof(GridPlacementNames)] = "cuo:ui/grid-placement-names",
        [typeof(GridTemplate)] = "cuo:ui/grid-template",
        [typeof(HealthBarWindow)] = "cuo:gump/health-bar",
        [typeof(Hits)] = "cuo:player/hits",
        [typeof(HostHotkeys)] = "cuo:input/host-hotkeys",
        [typeof(HouseDesignWindow)] = "cuo:gump/house-design",
        [typeof(Hue)] = "cuo:ent/hue",
        [typeof(InputFocus)] = "cuo:ui/focused-input",
        [typeof(Interaction)] = "cuo:ui/interaction",
        [typeof(IsContainer)] = "cuo:ent/is-container",
        [typeof(IsMulti)] = "cuo:ent/is-multi",
        [typeof(ItemDropSent)] = "cuo:item/drop-sent",
        [typeof(ItemMoveResult)] = "cuo:item/move-result",
        [typeof(Items)] = "cuo:ent/is-item",
        [typeof(JournalWindow)] = "cuo:gump/journal",
        [typeof(KeyboardInput)] = "cuo:input/keyboard",
        [typeof(LocalTargetResultEvent)] = "cuo:target/local-result",
        [typeof(LoginErrorScene)] = "cuo:scene/login-error",
        [typeof(LoginErrorsInfoEvent)] = "cuo:scene/login-error-info",
        [typeof(LoginScene)] = "cuo:scene/login",
        [typeof(LogoutGumpWindow)] = "cuo:gump/logout",
        [typeof(Mana)] = "cuo:player/mana",
        [typeof(ManualOpenedCorpse)] = "cuo:ent/manual-opened-corpse",
        [typeof(MapWindow)] = "cuo:gump/map",
        [typeof(MenuGumpWindow)] = "cuo:gump/menu",
        [typeof(MessageBoxWindow)] = "cuo:gump/message-box",
        [typeof(MiniMapWindow)] = "cuo:gump/minimap",
        [typeof(MobAnimation)] = "cuo:ent/animation",
        [typeof(MobileSteps)] = "cuo:ent/mob-steps",
        [typeof(Mobiles)] = "cuo:ent/is-mobile",
        [typeof(ModChatMessage)] = "cuo:chat/message",
        [typeof(ModClick)] = "cuo:ui/click",
        [typeof(ModHotkeyBindings)] = "cuo:input/mod-hotkeys",
        [typeof(ModHotkeyFired)] = "cuo:input/hotkey",
        [typeof(ModHover)] = "cuo:ui/hover",
        [typeof(ModInputConsume)] = "cuo:input/consume",
        [typeof(ModMoveRequest)] = "cuo:player/move-request",
        [typeof(ModOptionsSchema)] = "cuo:options/schema",
        [typeof(ModOptionsValues)] = "cuo:options/values",
        [typeof(ModRightClick)] = "cuo:ui/right-click",
        [typeof(ModSupersedes)] = "cuo:ui/supersedes",
        [typeof(MouseInput)] = "cuo:input/mouse",
        [typeof(NetworkSerial)] = "cuo:ent/serial",
        [typeof(NoPickup)] = "cuo:ui/no-pickup",
        [typeof(Node)] = "cuo:ui/node",
        [typeof(Notoriety)] = "cuo:ent/notoriety",
        [typeof(OptionsWindow)] = "cuo:ui/options-window",
        [typeof(PaperdollWindow)] = "cuo:gump/paperdoll",
        [typeof(Party)] = "cuo:player/party",
        [typeof(PartyInviteWindow)] = "cuo:gump/party-invite",
        [typeof(PartyManifestWindow)] = "cuo:gump/party-manifest",
        [typeof(Player)] = "cuo:player/player",
        [typeof(PlayerBuffs)] = "cuo:player/buffs",
        [typeof(PlayerData)] = "cuo:player/data",
        [typeof(PlayerSkills)] = "cuo:player/skills",
        [typeof(PlayerSteps)] = "cuo:player/steps",
        [typeof(ProfileWindow)] = "cuo:gump/profile",
        [typeof(PromptOpenedEvent)] = "cuo:chat/prompt",
        [typeof(RacialBookWindow)] = "cuo:gump/racial-book",
        [typeof(ReadOnlyText)] = "cuo:ui/read-only-text",
        [typeof(ScrollPosition)] = "cuo:ui/scroll",
        [typeof(ServerFlags)] = "cuo:ent/server-flags",
        [typeof(ServerGump)] = "cuo:gump/server",
        [typeof(ServerGumpClosedEvent)] = "cuo:gump/server-closed",
        [typeof(ServerGumpOpenedEvent)] = "cuo:gump/server-opened",
        [typeof(ServerSelectionInfoEvent)] = "cuo:scene/server-list",
        [typeof(ServerSelectionScene)] = "cuo:scene/server-selection",
        [typeof(SkillsWindow)] = "cuo:gump/skills",
        [typeof(SpellbookWindow)] = "cuo:gump/spellbook",
        [typeof(Spellbooks)] = "cuo:player/spellbook",
        [typeof(SplitMenuWindow)] = "cuo:gump/split-menu",
        [typeof(Stamina)] = "cuo:player/stamina",
        [typeof(StatLockButton)] = "cuo:ui/stat-lock-button",
        [typeof(StatLocks)] = "cuo:player/stat-locks",
        [typeof(StatusBarWindow)] = "cuo:ui/statusbar-window",
        [typeof(TargetingState)] = "cuo:target/state",
        [typeof(Text)] = "cuo:ui/text",
        [typeof(TextCaret)] = "cuo:ui/text-caret",
        [typeof(TextColor)] = "cuo:ui/text-color",
        [typeof(TextCompletion)] = "cuo:ui/text-completion",
        [typeof(TextFont)] = "cuo:ui/text-font",
        [typeof(TextHue)] = "cuo:ui/text-hue",
        [typeof(TextInput)] = "cuo:ui/text-input",
        [typeof(TextSpans)] = "cuo:ui/text-spans",
        [typeof(TextWrap)] = "cuo:ui/text-wrap",
        [typeof(Time)] = "cuo:engine/time",
        [typeof(TipNoticeWindow)] = "cuo:gump/tip-notice",
        [typeof(TopBar)] = "cuo:ui/topbar",
        [typeof(TradeWindow)] = "cuo:gump/trade",
        [typeof(UOButton)] = "cuo:ui/button",
        [typeof(UiAnchorable)] = "cuo:ui/anchorable",
        [typeof(UiContainsByBounds)] = "cuo:ui/contains-by-bounds",
        [typeof(UiCustom)] = "cuo:ui/custom",
        [typeof(UiHoverTint)] = "cuo:ui/hover-tint",
        [typeof(UiMovable)] = "cuo:ui/movable",
        [typeof(UiMovableNoDrag)] = "cuo:ui/movable-no-drag",
        [typeof(UiName)] = "cuo:ui/name",
        [typeof(UiNoBlur)] = "cuo:ui/no-blur",
        [typeof(UiNoRightClickClose)] = "cuo:ui/no-right-click-close",
        [typeof(UiNoWindowDrag)] = "cuo:ui/no-window-drag",
        [typeof(UiPick)] = "cuo:ui/pick",
        [typeof(UiPopup)] = "cuo:ui/popup",
        [typeof(UiResizable)] = "cuo:ui/resizable",
        [typeof(UiScrollbar)] = "cuo:ui/scrollbar",
        [typeof(UiSurface)] = "cuo:ui/surface",
        [typeof(UiTooltip)] = "cuo:ui/tooltip",
        [typeof(VendorWindow)] = "cuo:gump/vendor",
        [typeof(WorldMapMarker)] = "cuo:worldmap/marker",
        [typeof(WorldMapSelfLabel)] = "cuo:worldmap/self-label",
        [typeof(WorldMapWindow)] = "cuo:gump/worldmap",
        [typeof(WorldPosition)] = "cuo:ent/world-position",
        [typeof(WorldSingleClick)] = "cuo:input/world-single-click",
    };

    public static string Of<T>() => Map[typeof(T)];

    /// <summary>Of&lt;T&gt; without the throw — the SDK turns a miss into a message naming T.</summary>
    public static bool TryOf<T>(out string path) => Map.TryGetValue(typeof(T), out path!);
}
