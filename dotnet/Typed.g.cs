// Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0.
// The host types' codecs (cuo:modding/components): each maps one DTO onto its record's
// canonical-ABI layout and calls the raw imports. Every registered path is here: a
// column / write / insert / resource / event value crosses only this way.
#pragma warning disable
using System.Runtime.InteropServices;

namespace CuoModSdk;

internal static unsafe partial class TypedCodecs
{
    internal static TypedCodec<T>? Of<T>()
    {
        object? c =
            typeof(T) == typeof(global::CuoModSdk.Types.Hits) ? new CodecHits() :
            typeof(T) == typeof(global::CuoModSdk.Types.Mana) ? new CodecMana() :
            typeof(T) == typeof(global::CuoModSdk.Types.Stamina) ? new CodecStamina() :
            typeof(T) == typeof(global::CuoModSdk.Types.PlayerData) ? new CodecData() :
            typeof(T) == typeof(global::CuoModSdk.Types.NetworkSerial) ? new CodecSerial() :
            typeof(T) == typeof(global::CuoModSdk.Types.Graphic) ? new CodecGraphic() :
            typeof(T) == typeof(global::CuoModSdk.Types.Hue) ? new CodecHue() :
            typeof(T) == typeof(global::CuoModSdk.Types.WorldPosition) ? new CodecWorldPosition() :
            typeof(T) == typeof(global::CuoModSdk.Types.Notoriety) ? new CodecNotoriety() :
            typeof(T) == typeof(global::CuoModSdk.Types.EntityName) ? new CodecName() :
            typeof(T) == typeof(global::CuoModSdk.Types.Amount) ? new CodecAmount() :
            typeof(T) == typeof(global::CuoModSdk.Types.Node) ? new CodecNode() :
            typeof(T) == typeof(global::CuoModSdk.Types.Text) ? new CodecText() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextFont) ? new CodecTextFont() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextColor) ? new CodecTextColor() :
            typeof(T) == typeof(global::CuoModSdk.Types.BackgroundColor) ? new CodecBgColor() :
            typeof(T) == typeof(global::CuoModSdk.Types.BorderRadius) ? new CodecBorderRadius() :
            typeof(T) == typeof(global::CuoModSdk.Types.ChildOf) ? new CodecChildOf() :
            typeof(T) == typeof(global::CuoModSdk.Types.GlobalZIndex) ? new CodecGlobalZ() :
            typeof(T) == typeof(global::CuoModSdk.Types.Interaction) ? new CodecInteraction() :
            typeof(T) == typeof(global::CuoModSdk.Types.MouseInput) ? new CodecMouse() :
            typeof(T) == typeof(global::CuoModSdk.Types.KeyboardInput) ? new CodecKeyboard() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModChatMessage) ? new CodecMessage() :
            typeof(T) == typeof(global::CuoModSdk.Types.PromptOpenedEvent) ? new CodecPrompt() :
            typeof(T) == typeof(global::CuoModSdk.Types.Time) ? new CodecTime() :
            typeof(T) == typeof(global::CuoModSdk.Types.EquipmentSlots) ? new CodecEquipment() :
            typeof(T) == typeof(global::CuoModSdk.Types.Facing) ? new CodecFacing() :
            typeof(T) == typeof(global::CuoModSdk.Types.EntityProperties) ? new CodecProperties() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerFlags) ? new CodecServerFlags() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerSlotPosition) ? new CodecSlotPosition() :
            typeof(T) == typeof(global::CuoModSdk.Types.GameContext) ? new CodecContext() :
            typeof(T) == typeof(global::CuoModSdk.Types.GameSettings) ? new CodecSettings() :
            typeof(T) == typeof(global::CuoModSdk.Types.GameState) ? new CodecState() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerWindow) ? new CodecContainer() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerEvent) ? new CodecContainerEvent() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerPositions) ? new CodecContainerPositions() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerSlotEvent) ? new CodecContainerSlot() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerGumpTag) ? new CodecContainerTag() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContextMenuEvent) ? new CodecContextMenu() :
            typeof(T) == typeof(global::CuoModSdk.Types.GridContainerWindow) ? new CodecGridContainer() :
            typeof(T) == typeof(global::CuoModSdk.Types.GridLootWindow) ? new CodecGridLoot() :
            typeof(T) == typeof(global::CuoModSdk.Types.HealthBarWindow) ? new CodecHealthBar() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerGump) ? new CodecServer() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModInputConsume) ? new CodecConsume() :
            typeof(T) == typeof(global::CuoModSdk.Types.HostHotkeys) ? new CodecHostHotkeys() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModHotkeyFired) ? new CodecHotkey() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModHotkeyBindings) ? new CodecModHotkeys() :
            typeof(T) == typeof(global::CuoModSdk.Types.WorldSingleClick) ? new CodecWorldSingleClick() :
            typeof(T) == typeof(global::CuoModSdk.Types.ItemDropSent) ? new CodecDropSent() :
            typeof(T) == typeof(global::CuoModSdk.Types.ItemMoveResult) ? new CodecMoveResult() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModOptionsSchema) ? new CodecSchema() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModOptionsValues) ? new CodecValues() :
            typeof(T) == typeof(global::CuoModSdk.Types.PlayerBuffs) ? new CodecBuffs() :
            typeof(T) == typeof(global::CuoModSdk.Types.GrabbedItem) ? new CodecGrabbedItem() :
            typeof(T) == typeof(global::CuoModSdk.Types.PlayerSkills) ? new CodecSkills() :
            typeof(T) == typeof(global::CuoModSdk.Types.StatLocks) ? new CodecStatLocks() :
            typeof(T) == typeof(global::CuoModSdk.Types.LocalTargetResultEvent) ? new CodecLocalResult() :
            typeof(T) == typeof(global::CuoModSdk.Types.TargetingState) ? new CodecTargetState() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiAnchorable) ? new CodecAnchorable() :
            typeof(T) == typeof(global::CuoModSdk.Types.BorderColor) ? new CodecBorderColor() :
            typeof(T) == typeof(global::CuoModSdk.Types.UOButton) ? new CodecButton() :
            typeof(T) == typeof(global::CuoModSdk.Types.ComputedNode) ? new CodecComputed() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerItemUI) ? new CodecContainerItem() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiCustom) ? new CodecCustom() :
            typeof(T) == typeof(global::CuoModSdk.Types.EditableText) ? new CodecEditableText() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModHover) ? new CodecHover() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiHoverTint) ? new CodecHoverTint() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiName) ? new CodecUiName() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiPick) ? new CodecPick() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiResizable) ? new CodecResizable() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModRightClick) ? new CodecRightClick() :
            typeof(T) == typeof(global::CuoModSdk.Types.ScrollPosition) ? new CodecScroll() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiScrollbar) ? new CodecScrollbar() :
            typeof(T) == typeof(global::CuoModSdk.Types.StatLockButton) ? new CodecStatLockButton() :
            typeof(T) == typeof(global::CuoModSdk.Types.StatusBarWindow) ? new CodecStatusbarWindow() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModSupersedes) ? new CodecSupersedes() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiSurface) ? new CodecSurface() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextCaret) ? new CodecTextCaret() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextHue) ? new CodecTextHue() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextSpans) ? new CodecTextSpans() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextWrap) ? new CodecTextWrap() :
            typeof(T) == typeof(global::CuoModSdk.Types.UiTooltip) ? new CodecTooltip() :
            typeof(T) == typeof(global::CuoModSdk.Types.TopBar) ? new CodecTopBar() :
            typeof(T) == typeof(global::CuoModSdk.Types.MobAnimation) ? new CodecAnimation() :
            typeof(T) == typeof(global::CuoModSdk.Types.MobileSteps) ? new CodecMobSteps() :
            typeof(T) == typeof(global::CuoModSdk.Types.CombatBookWindow) ? new CodecCombatBook() :
            typeof(T) == typeof(global::CuoModSdk.Types.HouseDesignWindow) ? new CodecHouseDesign() :
            typeof(T) == typeof(global::CuoModSdk.Types.JournalWindow) ? new CodecJournal() :
            typeof(T) == typeof(global::CuoModSdk.Types.MenuGumpWindow) ? new CodecMenu() :
            typeof(T) == typeof(global::CuoModSdk.Types.MiniMapWindow) ? new CodecMinimap() :
            typeof(T) == typeof(global::CuoModSdk.Types.PaperdollWindow) ? new CodecPaperdoll() :
            typeof(T) == typeof(global::CuoModSdk.Types.PartyInviteWindow) ? new CodecPartyInvite() :
            typeof(T) == typeof(global::CuoModSdk.Types.PartyManifestWindow) ? new CodecPartyManifest() :
            typeof(T) == typeof(global::CuoModSdk.Types.ProfileWindow) ? new CodecProfile() :
            typeof(T) == typeof(global::CuoModSdk.Types.RacialBookWindow) ? new CodecRacialBook() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerGumpClosedEvent) ? new CodecServerClosed() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerGumpOpenedEvent) ? new CodecServerOpened() :
            typeof(T) == typeof(global::CuoModSdk.Types.SkillsWindow) ? new CodecGumpSkills() :
            typeof(T) == typeof(global::CuoModSdk.Types.SpellbookWindow) ? new CodecSpellbook() :
            typeof(T) == typeof(global::CuoModSdk.Types.SplitMenuWindow) ? new CodecSplitMenu() :
            typeof(T) == typeof(global::CuoModSdk.Types.TipNoticeWindow) ? new CodecTipNotice() :
            typeof(T) == typeof(global::CuoModSdk.Types.TradeWindow) ? new CodecTrade() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModMoveRequest) ? new CodecMoveRequest() :
            typeof(T) == typeof(global::CuoModSdk.Types.Party) ? new CodecParty() :
            typeof(T) == typeof(global::CuoModSdk.Types.Spellbooks) ? new CodecPlayerSpellbook() :
            typeof(T) == typeof(global::CuoModSdk.Types.PlayerSteps) ? new CodecSteps() :
            typeof(T) == typeof(global::CuoModSdk.Types.CharacterSelection) ? new CodecCharacterList() :
            typeof(T) == typeof(global::CuoModSdk.Types.LoginErrorsInfoEvent) ? new CodecLoginErrorInfo() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerSelectionInfoEvent) ? new CodecServerList() :
            typeof(T) == typeof(global::CuoModSdk.Types.Clipboard) ? new CodecClipboard() :
            typeof(T) == typeof(global::CuoModSdk.Types.InputFocus) ? new CodecFocusedInput() :
            typeof(T) == typeof(global::CuoModSdk.Types.GridPlacement) ? new CodecGridPlacement() :
            typeof(T) == typeof(global::CuoModSdk.Types.GridPlacementNames) ? new CodecGridPlacementNames() :
            typeof(T) == typeof(global::CuoModSdk.Types.GridTemplate) ? new CodecGridTemplate() :
            typeof(T) == typeof(global::CuoModSdk.Types.TextCompletion) ? new CodecTextCompletion() :
            typeof(T) == typeof(global::CuoModSdk.Types.WorldMapMarker) ? new CodecMarker() :
            typeof(T) == typeof(global::CuoModSdk.Types.WorldMapSelfLabel) ? new CodecSelfLabel() :
            null;
        return (TypedCodec<T>?)c;
    }

    /// <summary>A writable curated tag (inserted through its builder method).</summary>
    internal static TagCodec? TagOf<T>() =>
        typeof(T) == typeof(global::CuoModSdk.Types.UiMovable) ? new TagCodec("cuo:ui/movable", &TypedImports.Tag_Movable) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiNoWindowDrag) ? new TagCodec("cuo:ui/no-window-drag", &TypedImports.Tag_NoWindowDrag) :
        typeof(T) == typeof(global::CuoModSdk.Types.Player) ? new TagCodec("cuo:player/player", &TypedImports.Tag_Player) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiContainsByBounds) ? new TagCodec("cuo:ui/contains-by-bounds", &TypedImports.Tag_ContainsByBounds) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiMovableNoDrag) ? new TagCodec("cuo:ui/movable-no-drag", &TypedImports.Tag_MovableNoDrag) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiNoBlur) ? new TagCodec("cuo:ui/no-blur", &TypedImports.Tag_NoBlur) :
        typeof(T) == typeof(global::CuoModSdk.Types.NoPickup) ? new TagCodec("cuo:ui/no-pickup", &TypedImports.Tag_NoPickup) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiNoRightClickClose) ? new TagCodec("cuo:ui/no-right-click-close", &TypedImports.Tag_NoRightClickClose) :
        typeof(T) == typeof(global::CuoModSdk.Types.OptionsWindow) ? new TagCodec("cuo:ui/options-window", &TypedImports.Tag_OptionsWindow) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiPopup) ? new TagCodec("cuo:ui/popup", &TypedImports.Tag_Popup) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextInput) ? new TagCodec("cuo:ui/text-input", &TypedImports.Tag_TextInput) :
        typeof(T) == typeof(global::CuoModSdk.Types.BuffGumpUI) ? new TagCodec("cuo:gump/buff", &TypedImports.Tag_Buff) :
        typeof(T) == typeof(global::CuoModSdk.Types.LogoutGumpWindow) ? new TagCodec("cuo:gump/logout", &TypedImports.Tag_Logout) :
        typeof(T) == typeof(global::CuoModSdk.Types.MessageBoxWindow) ? new TagCodec("cuo:gump/message-box", &TypedImports.Tag_MessageBox) :
        typeof(T) == typeof(global::CuoModSdk.Types.WorldMapWindow) ? new TagCodec("cuo:gump/worldmap", &TypedImports.Tag_Worldmap) :
        typeof(T) == typeof(global::CuoModSdk.Types.CharCreationScene) ? new TagCodec("cuo:scene/character-creation", &TypedImports.Tag_CharacterCreation) :
        typeof(T) == typeof(global::CuoModSdk.Types.CharacterSelectionScene) ? new TagCodec("cuo:scene/character-selection", &TypedImports.Tag_CharacterSelection) :
        typeof(T) == typeof(global::CuoModSdk.Types.GameScene) ? new TagCodec("cuo:scene/game", &TypedImports.Tag_Game) :
        typeof(T) == typeof(global::CuoModSdk.Types.LoginScene) ? new TagCodec("cuo:scene/login", &TypedImports.Tag_Login) :
        typeof(T) == typeof(global::CuoModSdk.Types.LoginErrorScene) ? new TagCodec("cuo:scene/login-error", &TypedImports.Tag_LoginError) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerSelectionScene) ? new TagCodec("cuo:scene/server-selection", &TypedImports.Tag_ServerSelection) :
        typeof(T) == typeof(global::CuoModSdk.Types.ReadOnlyText) ? new TagCodec("cuo:ui/read-only-text", &TypedImports.Tag_ReadOnlyText) :
        null;

    /// <summary>A curated tag component (zero-size or presence-only): it reads as default, with no host call.</summary>
    internal static bool IsTag<T>() =>
        typeof(T) == typeof(global::CuoModSdk.Types.UiMovable)
        || typeof(T) == typeof(global::CuoModSdk.Types.UiNoWindowDrag)
        || typeof(T) == typeof(global::CuoModSdk.Types.AutoOpenedCorpse)
        || typeof(T) == typeof(global::CuoModSdk.Types.ContainedInto)
        || typeof(T) == typeof(global::CuoModSdk.Types.IsContainer)
        || typeof(T) == typeof(global::CuoModSdk.Types.Items)
        || typeof(T) == typeof(global::CuoModSdk.Types.Mobiles)
        || typeof(T) == typeof(global::CuoModSdk.Types.ManualOpenedCorpse)
        || typeof(T) == typeof(global::CuoModSdk.Types.VendorWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.Player)
        || typeof(T) == typeof(global::CuoModSdk.Types.UiContainsByBounds)
        || typeof(T) == typeof(global::CuoModSdk.Types.UiMovableNoDrag)
        || typeof(T) == typeof(global::CuoModSdk.Types.UiNoBlur)
        || typeof(T) == typeof(global::CuoModSdk.Types.NoPickup)
        || typeof(T) == typeof(global::CuoModSdk.Types.UiNoRightClickClose)
        || typeof(T) == typeof(global::CuoModSdk.Types.OptionsWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.UiPopup)
        || typeof(T) == typeof(global::CuoModSdk.Types.TextInput)
        || typeof(T) == typeof(global::CuoModSdk.Types.IsMulti)
        || typeof(T) == typeof(global::CuoModSdk.Types.BookWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.BuffGumpUI)
        || typeof(T) == typeof(global::CuoModSdk.Types.BulletinBoardWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.LogoutGumpWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.MapWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.MessageBoxWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.WorldMapWindow)
        || typeof(T) == typeof(global::CuoModSdk.Types.CharCreationScene)
        || typeof(T) == typeof(global::CuoModSdk.Types.CharacterSelectionScene)
        || typeof(T) == typeof(global::CuoModSdk.Types.GameScene)
        || typeof(T) == typeof(global::CuoModSdk.Types.LoginScene)
        || typeof(T) == typeof(global::CuoModSdk.Types.LoginErrorScene)
        || typeof(T) == typeof(global::CuoModSdk.Types.ServerSelectionScene)
        || typeof(T) == typeof(global::CuoModSdk.Types.ReadOnlyText);

    internal static TypedEvent<T>? EventOf<T>()
    {
        object? e =
            typeof(T) == typeof(global::CuoModSdk.Types.ModChatMessage) ? new EventMessage() :
            typeof(T) == typeof(global::CuoModSdk.Types.PromptOpenedEvent) ? new EventPrompt() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerEvent) ? new EventContainerEvent() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContainerSlotEvent) ? new EventContainerSlot() :
            typeof(T) == typeof(global::CuoModSdk.Types.ContextMenuEvent) ? new EventContextMenu() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModInputConsume) ? new EventConsume() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModHotkeyFired) ? new EventHotkey() :
            typeof(T) == typeof(global::CuoModSdk.Types.ItemDropSent) ? new EventDropSent() :
            typeof(T) == typeof(global::CuoModSdk.Types.ItemMoveResult) ? new EventMoveResult() :
            typeof(T) == typeof(global::CuoModSdk.Types.LocalTargetResultEvent) ? new EventLocalResult() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModClick) ? new EventClick() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModHover) ? new EventHover() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModRightClick) ? new EventRightClick() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerGumpClosedEvent) ? new EventServerClosed() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerGumpOpenedEvent) ? new EventServerOpened() :
            typeof(T) == typeof(global::CuoModSdk.Types.ModMoveRequest) ? new EventMoveRequest() :
            typeof(T) == typeof(global::CuoModSdk.Types.CharacterSelection) ? new EventCharacterList() :
            typeof(T) == typeof(global::CuoModSdk.Types.LoginErrorsInfoEvent) ? new EventLoginErrorInfo() :
            typeof(T) == typeof(global::CuoModSdk.Types.ServerSelectionInfoEvent) ? new EventServerList() :
            typeof(T) == typeof(global::CuoModSdk.Types.Clipboard) ? new EventClipboard() :
            null;
        return (TypedEvent<T>?)e;
    }

    /// <summary>A component / event an observer reacts to: its record and how it crosses as the export's flat params.</summary>
    internal static TypedTrigger? TriggerOf<T>() =>
        typeof(T) == typeof(global::CuoModSdk.Types.Hits) ? new TypedTrigger("hits", 4, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort")], new CodecHits()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Mana) ? new TypedTrigger("mana", 4, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort")], new CodecMana()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Stamina) ? new TypedTrigger("stamina", 4, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort")], new CodecStamina()) :
        typeof(T) == typeof(global::CuoModSdk.Types.PlayerData) ? new TypedTrigger("player-data", 76, 4, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort"), new TypedFlat("int", 4, "ushort"), new TypedFlat("int", 6, "ushort"), new TypedFlat("int", 8, "ushort"), new TypedFlat("int", 10, "ushort"), new TypedFlat("int", 12, "short"), new TypedFlat("int", 14, "byte"), new TypedFlat("int", 15, "byte"), new TypedFlat("int", 16, "ushort"), new TypedFlat("int", 18, "ushort"), new TypedFlat("int", 20, "uint"), new TypedFlat("int", 24, "uint"), new TypedFlat("int", 28, "ushort"), new TypedFlat("int", 30, "short"), new TypedFlat("int", 32, "short"), new TypedFlat("int", 34, "short"), new TypedFlat("int", 36, "short"), new TypedFlat("int", 38, "short"), new TypedFlat("int", 40, "short"), new TypedFlat("int", 42, "short"), new TypedFlat("int", 44, "byte"), new TypedFlat("int", 45, "byte"), new TypedFlat("int", 46, "short"), new TypedFlat("int", 48, "short"), new TypedFlat("int", 50, "short"), new TypedFlat("int", 52, "short"), new TypedFlat("int", 54, "short"), new TypedFlat("int", 56, "short"), new TypedFlat("int", 58, "short"), new TypedFlat("int", 60, "short"), new TypedFlat("int", 62, "short"), new TypedFlat("int", 64, "short"), new TypedFlat("int", 66, "short"), new TypedFlat("int", 68, "short"), new TypedFlat("int", 70, "short"), new TypedFlat("int", 72, "short"), new TypedFlat("int", 74, "short")], new CodecData()) :
        typeof(T) == typeof(global::CuoModSdk.Types.NetworkSerial) ? new TypedTrigger("serial", 4, 4, [new TypedFlat("int", 0, "uint")], new CodecSerial()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Graphic) ? new TypedTrigger("graphic", 2, 2, [new TypedFlat("int", 0, "ushort")], new CodecGraphic()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Hue) ? new TypedTrigger("hue", 2, 2, [new TypedFlat("int", 0, "ushort")], new CodecHue()) :
        typeof(T) == typeof(global::CuoModSdk.Types.WorldPosition) ? new TypedTrigger("world-position", 6, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort"), new TypedFlat("int", 4, "sbyte")], new CodecWorldPosition()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Notoriety) ? new TypedTrigger("notoriety", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecNotoriety()) :
        typeof(T) == typeof(global::CuoModSdk.Types.EntityName) ? new TypedTrigger("entity-name", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecName()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Amount) ? new TypedTrigger("amount", 4, 4, [new TypedFlat("int", 0, "int")], new CodecAmount()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Node) ? new TypedTrigger("node", 272, 4, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 1, "byte"), new TypedFlat("int", 2, "byte"), new TypedFlat("int", 3, "byte"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 5, "byte"), new TypedFlat("int", 8, "byte"), new TypedFlat("float", 12, "float"), new TypedFlat("int", 16, "byte"), new TypedFlat("float", 20, "float"), new TypedFlat("int", 24, "byte"), new TypedFlat("float", 28, "float"), new TypedFlat("int", 32, "byte"), new TypedFlat("float", 36, "float"), new TypedFlat("int", 40, "byte"), new TypedFlat("float", 44, "float"), new TypedFlat("int", 48, "byte"), new TypedFlat("float", 52, "float"), new TypedFlat("int", 56, "byte"), new TypedFlat("float", 60, "float"), new TypedFlat("int", 64, "byte"), new TypedFlat("float", 68, "float"), new TypedFlat("int", 72, "byte"), new TypedFlat("float", 76, "float"), new TypedFlat("int", 80, "byte"), new TypedFlat("float", 84, "float"), new TypedFlat("int", 88, "byte"), new TypedFlat("float", 92, "float"), new TypedFlat("int", 96, "byte"), new TypedFlat("float", 100, "float"), new TypedFlat("int", 104, "byte"), new TypedFlat("float", 108, "float"), new TypedFlat("int", 112, "byte"), new TypedFlat("float", 116, "float"), new TypedFlat("int", 120, "byte"), new TypedFlat("float", 124, "float"), new TypedFlat("int", 128, "byte"), new TypedFlat("float", 132, "float"), new TypedFlat("int", 136, "byte"), new TypedFlat("float", 140, "float"), new TypedFlat("int", 144, "byte"), new TypedFlat("float", 148, "float"), new TypedFlat("int", 152, "byte"), new TypedFlat("float", 156, "float"), new TypedFlat("float", 160, "float"), new TypedFlat("int", 164, "byte"), new TypedFlat("float", 168, "float"), new TypedFlat("int", 172, "byte"), new TypedFlat("float", 176, "float"), new TypedFlat("int", 180, "byte"), new TypedFlat("float", 184, "float"), new TypedFlat("int", 188, "byte"), new TypedFlat("float", 192, "float"), new TypedFlat("int", 196, "byte"), new TypedFlat("float", 200, "float"), new TypedFlat("int", 204, "byte"), new TypedFlat("float", 208, "float"), new TypedFlat("int", 212, "byte"), new TypedFlat("float", 216, "float"), new TypedFlat("int", 220, "byte"), new TypedFlat("int", 221, "byte"), new TypedFlat("int", 222, "byte"), new TypedFlat("int", 224, "byte"), new TypedFlat("int", 228, "byte"), new TypedFlat("float", 232, "float"), new TypedFlat("int", 236, "byte"), new TypedFlat("int", 240, "byte"), new TypedFlat("float", 244, "float"), new TypedFlat("int", 248, "byte"), new TypedFlat("int", 249, "byte"), new TypedFlat("int", 250, "byte"), new TypedFlat("int", 251, "byte"), new TypedFlat("int", 252, "byte"), new TypedFlat("int", 253, "byte"), new TypedFlat("int", 254, "byte"), new TypedFlat("int", 255, "byte"), new TypedFlat("int", 256, "byte"), new TypedFlat("float", 260, "float"), new TypedFlat("int", 264, "byte"), new TypedFlat("int", 265, "byte"), new TypedFlat("int", 266, "byte"), new TypedFlat("int", 267, "byte"), new TypedFlat("int", 268, "byte")], new CodecNode()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Text) ? new TypedTrigger("text", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecText()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextFont) ? new TypedTrigger("text-font", 4, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort")], new CodecTextFont()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextColor) ? new TypedTrigger("text-color", 16, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float")], new CodecTextColor()) :
        typeof(T) == typeof(global::CuoModSdk.Types.BackgroundColor) ? new TypedTrigger("background-color", 16, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float")], new CodecBgColor()) :
        typeof(T) == typeof(global::CuoModSdk.Types.BorderRadius) ? new TypedTrigger("border-radius", 16, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float")], new CodecBorderRadius()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ChildOf) ? new TypedTrigger("child-of", 8, 8, [new TypedFlat("long", 0, "ulong")], new CodecChildOf()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiMovable) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiNoWindowDrag) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.GlobalZIndex) ? new TypedTrigger("global-z-index", 4, 4, [new TypedFlat("int", 0, "int")], new CodecGlobalZ()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Interaction) ? new TypedTrigger("interaction", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecInteraction()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModChatMessage) ? new TypedTrigger("chat-message", 36, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "ushort"), new TypedFlat("int", 22, "byte"), new TypedFlat("int", 23, "byte"), new TypedFlat("int", 24, "byte"), new TypedFlat("float", 28, "float"), new TypedFlat("int", 32, "byte")], new CodecMessage()) :
        typeof(T) == typeof(global::CuoModSdk.Types.PromptOpenedEvent) ? new TypedTrigger("prompt-opened-event", 20, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "uint"), new TypedFlat("int", 8, "byte"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int")], new CodecPrompt()) :
        typeof(T) == typeof(global::CuoModSdk.Types.AutoOpenedCorpse) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainedInto) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.EquipmentSlots) ? new TypedTrigger("equipment-slots", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecEquipment()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Facing) ? new TypedTrigger("facing", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecFacing()) :
        typeof(T) == typeof(global::CuoModSdk.Types.IsContainer) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.Items) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.Mobiles) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.ManualOpenedCorpse) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.EntityProperties) ? new TypedTrigger("entity-properties", 24, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "uint"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int")], new CodecProperties()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerFlags) ? new TypedTrigger("server-flags", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecServerFlags()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainerSlotPosition) ? new TypedTrigger("container-slot-position", 6, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort"), new TypedFlat("int", 4, "byte")], new CodecSlotPosition()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainerWindow) ? new TypedTrigger("container-window", 4, 4, [new TypedFlat("int", 0, "uint")], new CodecContainer()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainerEvent) ? new TypedTrigger("container-event", 12, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 6, "ushort"), new TypedFlat("int", 8, "byte")], new CodecContainerEvent()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainerSlotEvent) ? new TypedTrigger("container-slot-event", 24, 4, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 4, "uint"), new TypedFlat("int", 8, "uint"), new TypedFlat("int", 12, "ushort"), new TypedFlat("int", 14, "ushort"), new TypedFlat("int", 16, "ushort"), new TypedFlat("int", 18, "ushort"), new TypedFlat("int", 20, "ushort")], new CodecContainerSlot()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainerGumpTag) ? new TypedTrigger("container-gump-tag", 24, 4, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort"), new TypedFlat("float", 4, "float"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int")], new CodecContainerTag()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContextMenuEvent) ? new TypedTrigger("context-menu-event", 12, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int")], new CodecContextMenu()) :
        typeof(T) == typeof(global::CuoModSdk.Types.GridContainerWindow) ? new TypedTrigger("grid-container-window", 4, 4, [new TypedFlat("int", 0, "uint")], new CodecGridContainer()) :
        typeof(T) == typeof(global::CuoModSdk.Types.GridLootWindow) ? new TypedTrigger("grid-loot-window", 24, 8, [new TypedFlat("int", 0, "uint"), new TypedFlat("long", 8, "ulong"), new TypedFlat("int", 16, "int")], new CodecGridLoot()) :
        typeof(T) == typeof(global::CuoModSdk.Types.HealthBarWindow) ? new TypedTrigger("health-bar-window", 12, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 5, "byte"), new TypedFlat("int", 6, "byte"), new TypedFlat("int", 7, "byte"), new TypedFlat("int", 8, "byte"), new TypedFlat("int", 9, "byte")], new CodecHealthBar()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerGump) ? new TypedTrigger("server-gump", 60, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "uint"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int"), new TypedFlat("int", 24, "int"), new TypedFlat("int", 28, "int"), new TypedFlat("int", 32, "int"), new TypedFlat("int", 36, "int"), new TypedFlat("int", 40, "int"), new TypedFlat("int", 44, "int"), new TypedFlat("int", 48, "int"), new TypedFlat("int", 52, "int"), new TypedFlat("int", 56, "int")], new CodecServer()) :
        typeof(T) == typeof(global::CuoModSdk.Types.VendorWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModInputConsume) ? new TypedTrigger("input-consume", 2, 1, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 1, "byte")], new CodecConsume()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModHotkeyFired) ? new TypedTrigger("mod-hotkey-fired", 32, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "byte"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "byte"), new TypedFlat("int", 21, "byte"), new TypedFlat("int", 22, "byte"), new TypedFlat("int", 24, "int"), new TypedFlat("int", 28, "byte")], new CodecHotkey()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ItemDropSent) ? new TypedTrigger("item-drop-sent", 16, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "ushort"), new TypedFlat("int", 6, "ushort"), new TypedFlat("int", 8, "sbyte"), new TypedFlat("int", 12, "uint")], new CodecDropSent()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ItemMoveResult) ? new TypedTrigger("item-move-result", 2, 1, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 1, "byte")], new CodecMoveResult()) :
        typeof(T) == typeof(global::CuoModSdk.Types.Player) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.StatLocks) ? new TypedTrigger("stat-locks", 3, 1, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 1, "byte"), new TypedFlat("int", 2, "byte")], new CodecStatLocks()) :
        typeof(T) == typeof(global::CuoModSdk.Types.LocalTargetResultEvent) ? new TypedTrigger("local-target-result-event", 24, 8, [new TypedFlat("long", 0, "ulong"), new TypedFlat("int", 8, "uint"), new TypedFlat("int", 12, "ushort"), new TypedFlat("int", 14, "ushort"), new TypedFlat("int", 16, "ushort"), new TypedFlat("int", 18, "sbyte"), new TypedFlat("int", 19, "byte")], new CodecLocalResult()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiAnchorable) ? new TypedTrigger("ui-anchorable", 4, 4, [new TypedFlat("int", 0, "int")], new CodecAnchorable()) :
        typeof(T) == typeof(global::CuoModSdk.Types.BorderColor) ? new TypedTrigger("border-color", 16, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float")], new CodecBorderColor()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UOButton) ? new TypedTrigger("uo-button", 6, 2, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 2, "ushort"), new TypedFlat("int", 4, "ushort")], new CodecButton()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModClick) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.ComputedNode) ? new TypedTrigger("computed-node", 24, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float"), new TypedFlat("int", 16, "uint"), new TypedFlat("int", 20, "int")], new CodecComputed()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ContainerItemUI) ? new TypedTrigger("container-item-ui", 40, 8, [new TypedFlat("long", 0, "ulong"), new TypedFlat("int", 8, "uint"), new TypedFlat("float", 12, "float"), new TypedFlat("float", 16, "float"), new TypedFlat("float", 20, "float"), new TypedFlat("float", 24, "float"), new TypedFlat("float", 28, "float"), new TypedFlat("float", 32, "float")], new CodecContainerItem()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiContainsByBounds) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiCustom) ? new TypedTrigger("ui-custom", 24, 4, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 4, "uint"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float"), new TypedFlat("float", 16, "float"), new TypedFlat("int", 20, "byte")], new CodecCustom()) :
        typeof(T) == typeof(global::CuoModSdk.Types.EditableText) ? new TypedTrigger("editable-text", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecEditableText()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModHover) ? new TypedTrigger("ui-hover", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecHover()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiHoverTint) ? new TypedTrigger("ui-hover-tint", 32, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float"), new TypedFlat("float", 16, "float"), new TypedFlat("float", 20, "float"), new TypedFlat("float", 24, "float"), new TypedFlat("float", 28, "float")], new CodecHoverTint()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiMovableNoDrag) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiName) ? new TypedTrigger("ui-name", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecUiName()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiNoBlur) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.NoPickup) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiNoRightClickClose) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.OptionsWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiPopup) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiResizable) ? new TypedTrigger("ui-resizable", 28, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float"), new TypedFlat("float", 8, "float"), new TypedFlat("float", 12, "float"), new TypedFlat("float", 16, "float"), new TypedFlat("float", 20, "float"), new TypedFlat("int", 24, "byte")], new CodecResizable()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModRightClick) ? new TypedTrigger("ui-right-click", 8, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float")], new CodecRightClick()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ScrollPosition) ? new TypedTrigger("scroll-position", 8, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float")], new CodecScroll()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiScrollbar) ? new TypedTrigger("ui-scrollbar", 8, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("int", 4, "byte")], new CodecScrollbar()) :
        typeof(T) == typeof(global::CuoModSdk.Types.StatLockButton) ? new TypedTrigger("stat-lock-button", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecStatLockButton()) :
        typeof(T) == typeof(global::CuoModSdk.Types.StatusBarWindow) ? new TypedTrigger("status-bar-window", 8, 4, [new TypedFlat("float", 0, "float"), new TypedFlat("float", 4, "float")], new CodecStatusbarWindow()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModSupersedes) ? new TypedTrigger("mod-supersedes", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecSupersedes()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextHue) ? new TypedTrigger("text-hue", 2, 2, [new TypedFlat("int", 0, "ushort")], new CodecTextHue()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextInput) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextSpans) ? new TypedTrigger("text-spans", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecTextSpans()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TextWrap) ? new TypedTrigger("text-wrap", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecTextWrap()) :
        typeof(T) == typeof(global::CuoModSdk.Types.UiTooltip) ? new TypedTrigger("ui-tooltip", 16, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "uint")], new CodecTooltip()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TopBar) ? new TypedTrigger("top-bar", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecTopBar()) :
        typeof(T) == typeof(global::CuoModSdk.Types.MobAnimation) ? new TypedTrigger("mob-animation", 36, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "byte"), new TypedFlat("int", 21, "byte"), new TypedFlat("int", 22, "byte"), new TypedFlat("int", 23, "byte"), new TypedFlat("int", 24, "byte"), new TypedFlat("int", 25, "byte"), new TypedFlat("float", 28, "float"), new TypedFlat("int", 32, "byte")], new CodecAnimation()) :
        typeof(T) == typeof(global::CuoModSdk.Types.IsMulti) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.MobileSteps) ? new TypedTrigger("mobile-steps", 16, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("float", 4, "float"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int")], new CodecMobSteps()) :
        typeof(T) == typeof(global::CuoModSdk.Types.BookWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.BuffGumpUI) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.BulletinBoardWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.CombatBookWindow) ? new TypedTrigger("combat-book-window", 48, 8, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "byte"), new TypedFlat("long", 24, "ulong"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong")], new CodecCombatBook()) :
        typeof(T) == typeof(global::CuoModSdk.Types.HouseDesignWindow) ? new TypedTrigger("house-design-window", 16, 8, [new TypedFlat("long", 0, "ulong"), new TypedFlat("int", 8, "uint")], new CodecHouseDesign()) :
        typeof(T) == typeof(global::CuoModSdk.Types.JournalWindow) ? new TypedTrigger("journal-window", 112, 8, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 5, "byte"), new TypedFlat("int", 6, "byte"), new TypedFlat("int", 7, "byte"), new TypedFlat("int", 8, "byte"), new TypedFlat("int", 9, "byte"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int"), new TypedFlat("long", 24, "ulong"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong"), new TypedFlat("long", 48, "ulong"), new TypedFlat("long", 56, "ulong"), new TypedFlat("long", 64, "ulong"), new TypedFlat("long", 72, "ulong"), new TypedFlat("long", 80, "ulong"), new TypedFlat("long", 88, "ulong"), new TypedFlat("float", 96, "float"), new TypedFlat("float", 100, "float"), new TypedFlat("float", 104, "float")], new CodecJournal()) :
        typeof(T) == typeof(global::CuoModSdk.Types.LogoutGumpWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.MapWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.MenuGumpWindow) ? new TypedTrigger("menu-gump-window", 8, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "ushort"), new TypedFlat("int", 6, "byte"), new TypedFlat("int", 7, "byte")], new CodecMenu()) :
        typeof(T) == typeof(global::CuoModSdk.Types.MessageBoxWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.MiniMapWindow) ? new TypedTrigger("mini-map-window", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecMinimap()) :
        typeof(T) == typeof(global::CuoModSdk.Types.PaperdollWindow) ? new TypedTrigger("paperdoll-window", 8, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 5, "byte"), new TypedFlat("int", 6, "byte")], new CodecPaperdoll()) :
        typeof(T) == typeof(global::CuoModSdk.Types.PartyInviteWindow) ? new TypedTrigger("party-invite-window", 4, 4, [new TypedFlat("int", 0, "uint")], new CodecPartyInvite()) :
        typeof(T) == typeof(global::CuoModSdk.Types.PartyManifestWindow) ? new TypedTrigger("party-manifest-window", 1, 1, [new TypedFlat("int", 0, "byte")], new CodecPartyManifest()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ProfileWindow) ? new TypedTrigger("profile-window", 64, 8, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "int"), new TypedFlat("float", 8, "float"), new TypedFlat("long", 16, "ulong"), new TypedFlat("long", 24, "ulong"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong"), new TypedFlat("int", 48, "int"), new TypedFlat("int", 52, "byte"), new TypedFlat("long", 56, "ulong")], new CodecProfile()) :
        typeof(T) == typeof(global::CuoModSdk.Types.RacialBookWindow) ? new TypedTrigger("racial-book-window", 48, 8, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "byte"), new TypedFlat("int", 21, "byte"), new TypedFlat("long", 24, "ulong"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong")], new CodecRacialBook()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerGumpClosedEvent) ? new TypedTrigger("server-gump-closed-event", 8, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "uint")], new CodecServerClosed()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerGumpOpenedEvent) ? new TypedTrigger("server-gump-opened-event", 8, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "uint")], new CodecServerOpened()) :
        typeof(T) == typeof(global::CuoModSdk.Types.SkillsWindow) ? new TypedTrigger("skills-window", 104, 8, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 5, "byte"), new TypedFlat("int", 6, "byte"), new TypedFlat("int", 7, "byte"), new TypedFlat("int", 8, "int"), new TypedFlat("float", 12, "float"), new TypedFlat("float", 16, "float"), new TypedFlat("long", 24, "ulong"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong"), new TypedFlat("long", 48, "ulong"), new TypedFlat("long", 56, "ulong"), new TypedFlat("long", 64, "ulong"), new TypedFlat("long", 72, "ulong"), new TypedFlat("long", 80, "ulong"), new TypedFlat("long", 88, "ulong"), new TypedFlat("float", 96, "float")], new CodecGumpSkills()) :
        typeof(T) == typeof(global::CuoModSdk.Types.SpellbookWindow) ? new TypedTrigger("spellbook-window", 64, 8, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "byte"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int"), new TypedFlat("int", 24, "byte"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong"), new TypedFlat("long", 48, "ulong"), new TypedFlat("int", 56, "byte")], new CodecSpellbook()) :
        typeof(T) == typeof(global::CuoModSdk.Types.SplitMenuWindow) ? new TypedTrigger("split-menu-window", 80, 8, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "int"), new TypedFlat("long", 8, "ulong"), new TypedFlat("long", 16, "ulong"), new TypedFlat("long", 24, "ulong"), new TypedFlat("int", 32, "int"), new TypedFlat("int", 36, "int"), new TypedFlat("int", 40, "int"), new TypedFlat("int", 44, "ushort"), new TypedFlat("int", 46, "ushort"), new TypedFlat("long", 48, "ulong"), new TypedFlat("int", 56, "uint"), new TypedFlat("int", 60, "ushort"), new TypedFlat("int", 62, "ushort"), new TypedFlat("int", 64, "ushort"), new TypedFlat("int", 66, "ushort"), new TypedFlat("int", 68, "ushort"), new TypedFlat("int", 70, "sbyte"), new TypedFlat("int", 72, "uint"), new TypedFlat("int", 76, "byte"), new TypedFlat("int", 77, "byte")], new CodecSplitMenu()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TipNoticeWindow) ? new TypedTrigger("tip-notice-window", 56, 8, [new TypedFlat("int", 0, "ushort"), new TypedFlat("int", 4, "int"), new TypedFlat("float", 8, "float"), new TypedFlat("long", 16, "ulong"), new TypedFlat("long", 24, "ulong"), new TypedFlat("long", 32, "ulong"), new TypedFlat("long", 40, "ulong"), new TypedFlat("long", 48, "ulong")], new CodecTipNotice()) :
        typeof(T) == typeof(global::CuoModSdk.Types.TradeWindow) ? new TypedTrigger("trade-window", 16, 4, [new TypedFlat("int", 0, "uint"), new TypedFlat("int", 4, "uint"), new TypedFlat("int", 8, "uint"), new TypedFlat("int", 12, "byte"), new TypedFlat("int", 13, "byte"), new TypedFlat("int", 14, "byte")], new CodecTrade()) :
        typeof(T) == typeof(global::CuoModSdk.Types.WorldMapWindow) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.ModMoveRequest) ? new TypedTrigger("mod-move-request", 3, 1, [new TypedFlat("int", 0, "byte"), new TypedFlat("int", 1, "byte"), new TypedFlat("int", 2, "byte")], new CodecMoveRequest()) :
        typeof(T) == typeof(global::CuoModSdk.Types.CharCreationScene) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.CharacterSelection) ? new TypedTrigger("character-selection", 16, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int")], new CodecCharacterList()) :
        typeof(T) == typeof(global::CuoModSdk.Types.CharacterSelectionScene) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.GameScene) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.LoginScene) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.LoginErrorScene) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.LoginErrorsInfoEvent) ? new TypedTrigger("login-errors-info-event", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecLoginErrorInfo()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerSelectionInfoEvent) ? new TypedTrigger("server-selection-info-event", 8, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int")], new CodecServerList()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ServerSelectionScene) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.GridPlacement) ? new TypedTrigger("grid-placement", 12, 2, [new TypedFlat("int", 0, "short"), new TypedFlat("int", 2, "ushort"), new TypedFlat("int", 4, "short"), new TypedFlat("int", 6, "ushort"), new TypedFlat("int", 8, "short"), new TypedFlat("int", 10, "short")], new CodecGridPlacement()) :
        typeof(T) == typeof(global::CuoModSdk.Types.GridPlacementNames) ? new TypedTrigger("grid-placement-names", 32, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int"), new TypedFlat("int", 24, "int"), new TypedFlat("int", 28, "int")], new CodecGridPlacementNames()) :
        typeof(T) == typeof(global::CuoModSdk.Types.GridTemplate) ? new TypedTrigger("grid-template", 60, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("int", 20, "int"), new TypedFlat("int", 24, "int"), new TypedFlat("int", 28, "int"), new TypedFlat("int", 32, "byte"), new TypedFlat("int", 36, "int"), new TypedFlat("int", 40, "int"), new TypedFlat("int", 44, "int"), new TypedFlat("int", 48, "int"), new TypedFlat("int", 52, "int"), new TypedFlat("int", 56, "int")], new CodecGridTemplate()) :
        typeof(T) == typeof(global::CuoModSdk.Types.ReadOnlyText) ? new TypedTrigger(null, 0, 1, [], null) :
        typeof(T) == typeof(global::CuoModSdk.Types.Clipboard) ? new TypedTrigger("clipboard", 24, 8, [new TypedFlat("long", 0, "ulong"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int")], new CodecClipboard()) :
        typeof(T) == typeof(global::CuoModSdk.Types.WorldMapMarker) ? new TypedTrigger("world-map-marker", 40, 4, [new TypedFlat("int", 0, "int"), new TypedFlat("int", 4, "int"), new TypedFlat("int", 8, "int"), new TypedFlat("int", 12, "int"), new TypedFlat("int", 16, "int"), new TypedFlat("float", 20, "float"), new TypedFlat("float", 24, "float"), new TypedFlat("float", 28, "float"), new TypedFlat("float", 32, "float"), new TypedFlat("int", 36, "ushort")], new CodecMarker()) :
        null;
}

internal static unsafe class TypedGen
{
    // hits: 4 bytes, align 2
    internal static global::CuoModSdk.Types.Hits LiftHits(byte* p)
    {
        var v = new global::CuoModSdk.Types.Hits
        {
            Value = *(ushort*)(p + 0),
            MaxValue = *(ushort*)(p + 2),
        };
        return v;
    }

    internal static void LowerHits(in global::CuoModSdk.Types.Hits v, byte* p)
    {
        *(ushort*)(p + 0) = v.Value;
        *(ushort*)(p + 2) = v.MaxValue;
    }

    internal static bool EqHits(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2);

    // mana: 4 bytes, align 2
    internal static global::CuoModSdk.Types.Mana LiftMana(byte* p)
    {
        var v = new global::CuoModSdk.Types.Mana
        {
            Value = *(ushort*)(p + 0),
            MaxValue = *(ushort*)(p + 2),
        };
        return v;
    }

    internal static void LowerMana(in global::CuoModSdk.Types.Mana v, byte* p)
    {
        *(ushort*)(p + 0) = v.Value;
        *(ushort*)(p + 2) = v.MaxValue;
    }

    internal static bool EqMana(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2);

    // stamina: 4 bytes, align 2
    internal static global::CuoModSdk.Types.Stamina LiftStamina(byte* p)
    {
        var v = new global::CuoModSdk.Types.Stamina
        {
            Value = *(ushort*)(p + 0),
            MaxValue = *(ushort*)(p + 2),
        };
        return v;
    }

    internal static void LowerStamina(in global::CuoModSdk.Types.Stamina v, byte* p)
    {
        *(ushort*)(p + 0) = v.Value;
        *(ushort*)(p + 2) = v.MaxValue;
    }

    internal static bool EqStamina(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2);

    // player-data: 76 bytes, align 4
    internal static global::CuoModSdk.Types.PlayerData LiftPlayerData(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerData
        {
            Str = *(ushort*)(p + 0),
            StrMax = *(ushort*)(p + 2),
            Dex = *(ushort*)(p + 4),
            DexMax = *(ushort*)(p + 6),
            Int = *(ushort*)(p + 8),
            IntMax = *(ushort*)(p + 10),
            StatsCap = *(short*)(p + 12),
            Followers = *(p + 14),
            FollowersMax = *(p + 15),
            Weight = *(ushort*)(p + 16),
            WeightMax = *(ushort*)(p + 18),
            Gold = *(uint*)(p + 20),
            ThithingPoints = *(uint*)(p + 24),
            Luck = *(ushort*)(p + 28),
            DamageMin = *(short*)(p + 30),
            DamageMax = *(short*)(p + 32),
            PhysicalRes = *(short*)(p + 34),
            FireRes = *(short*)(p + 36),
            ColdRes = *(short*)(p + 38),
            PoisonRes = *(short*)(p + 40),
            EnergyRes = *(short*)(p + 42),
            IsFemale = *(p + 44) != 0,
            Race = (global::CuoModSdk.Types.RaceType)(*(byte*)(p + 45)),
            MaxPhysicalRes = *(short*)(p + 46),
            MaxFireRes = *(short*)(p + 48),
            MaxColdRes = *(short*)(p + 50),
            MaxPoisonRes = *(short*)(p + 52),
            MaxEnergyRes = *(short*)(p + 54),
            DefenseChanceInc = *(short*)(p + 56),
            MaxDefenseChanceInc = *(short*)(p + 58),
            HitChanceInc = *(short*)(p + 60),
            SwingSpeedInc = *(short*)(p + 62),
            DamageInc = *(short*)(p + 64),
            LowerReagentCost = *(short*)(p + 66),
            SpellDamageInc = *(short*)(p + 68),
            FasterCastRecovery = *(short*)(p + 70),
            FasterCasting = *(short*)(p + 72),
            LowerManaCost = *(short*)(p + 74),
        };
        return v;
    }

    internal static void LowerPlayerData(in global::CuoModSdk.Types.PlayerData v, byte* p)
    {
        *(ushort*)(p + 0) = v.Str;
        *(ushort*)(p + 2) = v.StrMax;
        *(ushort*)(p + 4) = v.Dex;
        *(ushort*)(p + 6) = v.DexMax;
        *(ushort*)(p + 8) = v.Int;
        *(ushort*)(p + 10) = v.IntMax;
        *(short*)(p + 12) = v.StatsCap;
        *(p + 14) = v.Followers;
        *(p + 15) = v.FollowersMax;
        *(ushort*)(p + 16) = v.Weight;
        *(ushort*)(p + 18) = v.WeightMax;
        *(uint*)(p + 20) = v.Gold;
        *(uint*)(p + 24) = v.ThithingPoints;
        *(ushort*)(p + 28) = v.Luck;
        *(short*)(p + 30) = v.DamageMin;
        *(short*)(p + 32) = v.DamageMax;
        *(short*)(p + 34) = v.PhysicalRes;
        *(short*)(p + 36) = v.FireRes;
        *(short*)(p + 38) = v.ColdRes;
        *(short*)(p + 40) = v.PoisonRes;
        *(short*)(p + 42) = v.EnergyRes;
        *(p + 44) = (byte)(v.IsFemale ? 1 : 0);
        *(byte*)(p + 45) = (byte)v.Race;
        *(short*)(p + 46) = v.MaxPhysicalRes;
        *(short*)(p + 48) = v.MaxFireRes;
        *(short*)(p + 50) = v.MaxColdRes;
        *(short*)(p + 52) = v.MaxPoisonRes;
        *(short*)(p + 54) = v.MaxEnergyRes;
        *(short*)(p + 56) = v.DefenseChanceInc;
        *(short*)(p + 58) = v.MaxDefenseChanceInc;
        *(short*)(p + 60) = v.HitChanceInc;
        *(short*)(p + 62) = v.SwingSpeedInc;
        *(short*)(p + 64) = v.DamageInc;
        *(short*)(p + 66) = v.LowerReagentCost;
        *(short*)(p + 68) = v.SpellDamageInc;
        *(short*)(p + 70) = v.FasterCastRecovery;
        *(short*)(p + 72) = v.FasterCasting;
        *(short*)(p + 74) = v.LowerManaCost;
    }

    internal static bool EqPlayerData(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && *(ushort*)(a + 6) == *(ushort*)(b + 6)
        && *(ushort*)(a + 8) == *(ushort*)(b + 8)
        && *(ushort*)(a + 10) == *(ushort*)(b + 10)
        && *(ushort*)(a + 12) == *(ushort*)(b + 12)
        && *(a + 14) == *(b + 14)
        && *(a + 15) == *(b + 15)
        && *(ushort*)(a + 16) == *(ushort*)(b + 16)
        && *(ushort*)(a + 18) == *(ushort*)(b + 18)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && *(uint*)(a + 24) == *(uint*)(b + 24)
        && *(ushort*)(a + 28) == *(ushort*)(b + 28)
        && *(ushort*)(a + 30) == *(ushort*)(b + 30)
        && *(ushort*)(a + 32) == *(ushort*)(b + 32)
        && *(ushort*)(a + 34) == *(ushort*)(b + 34)
        && *(ushort*)(a + 36) == *(ushort*)(b + 36)
        && *(ushort*)(a + 38) == *(ushort*)(b + 38)
        && *(ushort*)(a + 40) == *(ushort*)(b + 40)
        && *(ushort*)(a + 42) == *(ushort*)(b + 42)
        && (*(a + 44) != 0) == (*(b + 44) != 0)
        && *(a + 45) == *(b + 45)
        && *(ushort*)(a + 46) == *(ushort*)(b + 46)
        && *(ushort*)(a + 48) == *(ushort*)(b + 48)
        && *(ushort*)(a + 50) == *(ushort*)(b + 50)
        && *(ushort*)(a + 52) == *(ushort*)(b + 52)
        && *(ushort*)(a + 54) == *(ushort*)(b + 54)
        && *(ushort*)(a + 56) == *(ushort*)(b + 56)
        && *(ushort*)(a + 58) == *(ushort*)(b + 58)
        && *(ushort*)(a + 60) == *(ushort*)(b + 60)
        && *(ushort*)(a + 62) == *(ushort*)(b + 62)
        && *(ushort*)(a + 64) == *(ushort*)(b + 64)
        && *(ushort*)(a + 66) == *(ushort*)(b + 66)
        && *(ushort*)(a + 68) == *(ushort*)(b + 68)
        && *(ushort*)(a + 70) == *(ushort*)(b + 70)
        && *(ushort*)(a + 72) == *(ushort*)(b + 72)
        && *(ushort*)(a + 74) == *(ushort*)(b + 74);

    // serial: 4 bytes, align 4
    internal static global::CuoModSdk.Types.NetworkSerial LiftSerial(byte* p)
    {
        var v = new global::CuoModSdk.Types.NetworkSerial
        {
            Value = *(uint*)(p + 0),
        };
        return v;
    }

    internal static void LowerSerial(in global::CuoModSdk.Types.NetworkSerial v, byte* p)
    {
        *(uint*)(p + 0) = v.Value;
    }

    internal static bool EqSerial(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // graphic: 2 bytes, align 2
    internal static global::CuoModSdk.Types.Graphic LiftGraphic(byte* p)
    {
        var v = new global::CuoModSdk.Types.Graphic
        {
            Value = *(ushort*)(p + 0),
        };
        return v;
    }

    internal static void LowerGraphic(in global::CuoModSdk.Types.Graphic v, byte* p)
    {
        *(ushort*)(p + 0) = v.Value;
    }

    internal static bool EqGraphic(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0);

    // hue: 2 bytes, align 2
    internal static global::CuoModSdk.Types.Hue LiftHue(byte* p)
    {
        var v = new global::CuoModSdk.Types.Hue
        {
            Value = *(ushort*)(p + 0),
        };
        return v;
    }

    internal static void LowerHue(in global::CuoModSdk.Types.Hue v, byte* p)
    {
        *(ushort*)(p + 0) = v.Value;
    }

    internal static bool EqHue(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0);

    // world-position: 6 bytes, align 2
    internal static global::CuoModSdk.Types.WorldPosition LiftWorldPosition(byte* p)
    {
        var v = new global::CuoModSdk.Types.WorldPosition
        {
            X = *(ushort*)(p + 0),
            Y = *(ushort*)(p + 2),
            Z = *(sbyte*)(p + 4),
        };
        return v;
    }

    internal static void LowerWorldPosition(in global::CuoModSdk.Types.WorldPosition v, byte* p)
    {
        *(ushort*)(p + 0) = v.X;
        *(ushort*)(p + 2) = v.Y;
        *(sbyte*)(p + 4) = v.Z;
    }

    internal static bool EqWorldPosition(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(a + 4) == *(b + 4);

    // notoriety: 1 bytes, align 1
    internal static global::CuoModSdk.Types.Notoriety LiftNotoriety(byte* p)
    {
        var v = new global::CuoModSdk.Types.Notoriety
        {
            Value = (global::CuoModSdk.Types.NotorietyFlag)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerNotoriety(in global::CuoModSdk.Types.Notoriety v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Value;
    }

    internal static bool EqNotoriety(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // entity-name: 8 bytes, align 4
    internal static global::CuoModSdk.Types.EntityName LiftEntityName(byte* p)
    {
        var v = new global::CuoModSdk.Types.EntityName
        {
            Value = TypedCodecs.ReadString(p + 0),
        };
        return v;
    }

    internal static void LowerEntityName(in global::CuoModSdk.Types.EntityName v, byte* p)
    {
        TypedCodecs.WriteString(v.Value, p + 0);
    }

    internal static void FreeEntityName(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqEntityName(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0);

    // amount: 4 bytes, align 4
    internal static global::CuoModSdk.Types.Amount LiftAmount(byte* p)
    {
        var v = new global::CuoModSdk.Types.Amount
        {
            Value = *(int*)(p + 0),
        };
        return v;
    }

    internal static void LowerAmount(in global::CuoModSdk.Types.Amount v, byte* p)
    {
        *(int*)(p + 0) = v.Value;
    }

    internal static bool EqAmount(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // val: 8 bytes, align 4
    internal static global::CuoModSdk.Types.Val LiftVal(byte* p)
    {
        var v = new global::CuoModSdk.Types.Val
        {
            Type = (global::CuoModSdk.Types.ValType)(*(byte*)(p + 0)),
            Value = *(float*)(p + 4),
        };
        v.IsAuto = v.Type == global::CuoModSdk.Types.ValType.Auto;
        return v;
    }

    internal static void LowerVal(in global::CuoModSdk.Types.Val v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Type;
        *(float*)(p + 4) = v.Value;
    }

    internal static bool EqVal(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // ui-rect: 32 bytes, align 4
    internal static global::CuoModSdk.Types.UiRect LiftUiRect(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiRect
        {
            Left = LiftVal(p + 0),
            Right = LiftVal(p + 8),
            Top = LiftVal(p + 16),
            Bottom = LiftVal(p + 24),
        };
        return v;
    }

    internal static void LowerUiRect(in global::CuoModSdk.Types.UiRect v, byte* p)
    {
        LowerVal(v.Left, p + 0);
        LowerVal(v.Right, p + 8);
        LowerVal(v.Top, p + 16);
        LowerVal(v.Bottom, p + 24);
    }

    internal static bool EqUiRect(byte* a, byte* b) =>
        EqVal(a + 0, b + 0)
        && EqVal(a + 8, b + 8)
        && EqVal(a + 16, b + 16)
        && EqVal(a + 24, b + 24);

    // node: 272 bytes, align 4
    internal static global::CuoModSdk.Types.Node LiftNode(byte* p)
    {
        var v = new global::CuoModSdk.Types.Node
        {
            Display = (global::CuoModSdk.Types.Display)(*(byte*)(p + 0)),
            PositionType = (global::CuoModSdk.Types.PositionType)(*(byte*)(p + 1)),
            Overflow = (global::CuoModSdk.Types.Overflow)(*(byte*)(p + 2)),
            FlexDirection = (global::CuoModSdk.Types.FlexDirection)(*(byte*)(p + 3)),
            JustifyContent = (global::CuoModSdk.Types.JustifyContent)(*(byte*)(p + 4)),
            AlignItems = (global::CuoModSdk.Types.AlignItems)(*(byte*)(p + 5)),
            Width = LiftVal(p + 8),
            Height = LiftVal(p + 16),
            MinWidth = LiftVal(p + 24),
            MinHeight = LiftVal(p + 32),
            MaxWidth = LiftVal(p + 40),
            MaxHeight = LiftVal(p + 48),
            Left = LiftVal(p + 56),
            Top = LiftVal(p + 64),
            Right = LiftVal(p + 72),
            Bottom = LiftVal(p + 80),
            Padding = LiftUiRect(p + 88),
            Border = LiftUiRect(p + 120),
            Gap = LiftVal(p + 152),
            AspectRatio = *(float*)(p + 160),
            Margin = LiftUiRect(p + 164),
            FlexGrow = LiftOption0(p + 196),
            FlexShrink = LiftOption1(p + 204),
            FlexBasis = LiftVal(p + 212),
            FlexWrap = (global::CuoModSdk.Types.FlexWrap)(*(byte*)(p + 220)),
            AlignSelf = (global::CuoModSdk.Types.AlignSelf)(*(byte*)(p + 221)),
            BoxSizing = (global::CuoModSdk.Types.BoxSizing)(*(byte*)(p + 222)),
            RowGap = LiftOption2(p + 224),
            ColumnGap = LiftOption3(p + 236),
            AlignContent = LiftOption4(p + 248),
            JustifyItems = LiftOption5(p + 250),
            JustifySelf = (global::CuoModSdk.Types.AlignSelf)(*(byte*)(p + 252)),
            OverflowX = LiftOption6(p + 253),
            OverflowY = LiftOption7(p + 255),
            ScrollbarWidth = *(float*)(p + 260),
            RelativeInsets = *(p + 264) != 0,
            BorderInLayout = *(p + 265) != 0,
            Float = (global::CuoModSdk.Types.Float)(*(byte*)(p + 266)),
            Clear = (global::CuoModSdk.Types.Clear)(*(byte*)(p + 267)),
            Direction = (global::CuoModSdk.Types.UiDirection)(*(byte*)(p + 268)),
        };
        return v;
    }

    internal static void LowerNode(in global::CuoModSdk.Types.Node v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Display;
        *(byte*)(p + 1) = (byte)v.PositionType;
        *(byte*)(p + 2) = (byte)v.Overflow;
        *(byte*)(p + 3) = (byte)v.FlexDirection;
        *(byte*)(p + 4) = (byte)v.JustifyContent;
        *(byte*)(p + 5) = (byte)v.AlignItems;
        LowerVal(v.Width, p + 8);
        LowerVal(v.Height, p + 16);
        LowerVal(v.MinWidth, p + 24);
        LowerVal(v.MinHeight, p + 32);
        LowerVal(v.MaxWidth, p + 40);
        LowerVal(v.MaxHeight, p + 48);
        LowerVal(v.Left, p + 56);
        LowerVal(v.Top, p + 64);
        LowerVal(v.Right, p + 72);
        LowerVal(v.Bottom, p + 80);
        LowerUiRect(v.Padding, p + 88);
        LowerUiRect(v.Border, p + 120);
        LowerVal(v.Gap, p + 152);
        *(float*)(p + 160) = v.AspectRatio;
        LowerUiRect(v.Margin, p + 164);
        LowerOption0(v.FlexGrow, p + 196);
        LowerOption1(v.FlexShrink, p + 204);
        LowerVal(v.FlexBasis, p + 212);
        *(byte*)(p + 220) = (byte)v.FlexWrap;
        *(byte*)(p + 221) = (byte)v.AlignSelf;
        *(byte*)(p + 222) = (byte)v.BoxSizing;
        LowerOption2(v.RowGap, p + 224);
        LowerOption3(v.ColumnGap, p + 236);
        LowerOption4(v.AlignContent, p + 248);
        LowerOption5(v.JustifyItems, p + 250);
        *(byte*)(p + 252) = (byte)v.JustifySelf;
        LowerOption6(v.OverflowX, p + 253);
        LowerOption7(v.OverflowY, p + 255);
        *(float*)(p + 260) = v.ScrollbarWidth;
        *(p + 264) = (byte)(v.RelativeInsets ? 1 : 0);
        *(p + 265) = (byte)(v.BorderInLayout ? 1 : 0);
        *(byte*)(p + 266) = (byte)v.Float;
        *(byte*)(p + 267) = (byte)v.Clear;
        *(byte*)(p + 268) = (byte)v.Direction;
    }

    internal static bool EqNode(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(a + 1) == *(b + 1)
        && *(a + 2) == *(b + 2)
        && *(a + 3) == *(b + 3)
        && *(a + 4) == *(b + 4)
        && *(a + 5) == *(b + 5)
        && EqVal(a + 8, b + 8)
        && EqVal(a + 16, b + 16)
        && EqVal(a + 24, b + 24)
        && EqVal(a + 32, b + 32)
        && EqVal(a + 40, b + 40)
        && EqVal(a + 48, b + 48)
        && EqVal(a + 56, b + 56)
        && EqVal(a + 64, b + 64)
        && EqVal(a + 72, b + 72)
        && EqVal(a + 80, b + 80)
        && EqUiRect(a + 88, b + 88)
        && EqUiRect(a + 120, b + 120)
        && EqVal(a + 152, b + 152)
        && *(uint*)(a + 160) == *(uint*)(b + 160)
        && EqUiRect(a + 164, b + 164)
        && EqOption0(a + 196, b + 196)
        && EqOption1(a + 204, b + 204)
        && EqVal(a + 212, b + 212)
        && *(a + 220) == *(b + 220)
        && *(a + 221) == *(b + 221)
        && *(a + 222) == *(b + 222)
        && EqOption2(a + 224, b + 224)
        && EqOption3(a + 236, b + 236)
        && EqOption4(a + 248, b + 248)
        && EqOption5(a + 250, b + 250)
        && *(a + 252) == *(b + 252)
        && EqOption6(a + 253, b + 253)
        && EqOption7(a + 255, b + 255)
        && *(uint*)(a + 260) == *(uint*)(b + 260)
        && (*(a + 264) != 0) == (*(b + 264) != 0)
        && (*(a + 265) != 0) == (*(b + 265) != 0)
        && *(a + 266) == *(b + 266)
        && *(a + 267) == *(b + 267)
        && *(a + 268) == *(b + 268);

    // text: 8 bytes, align 4
    internal static global::CuoModSdk.Types.Text LiftText(byte* p)
    {
        var v = new global::CuoModSdk.Types.Text
        {
            Value = TypedCodecs.ReadString(p + 0),
        };
        return v;
    }

    internal static void LowerText(in global::CuoModSdk.Types.Text v, byte* p)
    {
        TypedCodecs.WriteString(v.Value, p + 0);
    }

    internal static void FreeText(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqText(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0);

    // text-font: 4 bytes, align 2
    internal static global::CuoModSdk.Types.TextFont LiftTextFont(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextFont
        {
            FontId = *(ushort*)(p + 0),
            Size = *(ushort*)(p + 2),
        };
        return v;
    }

    internal static void LowerTextFont(in global::CuoModSdk.Types.TextFont v, byte* p)
    {
        *(ushort*)(p + 0) = v.FontId;
        *(ushort*)(p + 2) = v.Size;
    }

    internal static bool EqTextFont(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2);

    // color: 16 bytes, align 4
    internal static global::CuoModSdk.Types.Color LiftColor(byte* p)
    {
        var v = new global::CuoModSdk.Types.Color
        {
            R = *(float*)(p + 0),
            G = *(float*)(p + 4),
            B = *(float*)(p + 8),
            A = *(float*)(p + 12),
        };
        v.IsVisible = v.A > 0;
        return v;
    }

    internal static void LowerColor(in global::CuoModSdk.Types.Color v, byte* p)
    {
        *(float*)(p + 0) = v.R;
        *(float*)(p + 4) = v.G;
        *(float*)(p + 8) = v.B;
        *(float*)(p + 12) = v.A;
    }

    internal static bool EqColor(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12);

    // text-color: 16 bytes, align 4
    internal static global::CuoModSdk.Types.TextColor LiftTextColor(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextColor
        {
            Value = LiftColor(p + 0),
        };
        return v;
    }

    internal static void LowerTextColor(in global::CuoModSdk.Types.TextColor v, byte* p)
    {
        LowerColor(v.Value, p + 0);
    }

    internal static bool EqTextColor(byte* a, byte* b) =>
        EqColor(a + 0, b + 0);

    // background-color: 16 bytes, align 4
    internal static global::CuoModSdk.Types.BackgroundColor LiftBackgroundColor(byte* p)
    {
        var v = new global::CuoModSdk.Types.BackgroundColor
        {
            Value = LiftColor(p + 0),
        };
        return v;
    }

    internal static void LowerBackgroundColor(in global::CuoModSdk.Types.BackgroundColor v, byte* p)
    {
        LowerColor(v.Value, p + 0);
    }

    internal static bool EqBackgroundColor(byte* a, byte* b) =>
        EqColor(a + 0, b + 0);

    // border-radius: 16 bytes, align 4
    internal static global::CuoModSdk.Types.BorderRadius LiftBorderRadius(byte* p)
    {
        var v = new global::CuoModSdk.Types.BorderRadius
        {
            TopLeft = *(float*)(p + 0),
            TopRight = *(float*)(p + 4),
            BottomLeft = *(float*)(p + 8),
            BottomRight = *(float*)(p + 12),
        };
        return v;
    }

    internal static void LowerBorderRadius(in global::CuoModSdk.Types.BorderRadius v, byte* p)
    {
        *(float*)(p + 0) = v.TopLeft;
        *(float*)(p + 4) = v.TopRight;
        *(float*)(p + 8) = v.BottomLeft;
        *(float*)(p + 12) = v.BottomRight;
    }

    internal static bool EqBorderRadius(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12);

    // child-of: 8 bytes, align 8
    internal static global::CuoModSdk.Types.ChildOf LiftChildOf(byte* p)
    {
        var v = new global::CuoModSdk.Types.ChildOf
        {
            Parent = *(ulong*)(p + 0),
        };
        return v;
    }

    internal static void LowerChildOf(in global::CuoModSdk.Types.ChildOf v, byte* p)
    {
        *(ulong*)(p + 0) = v.Parent;
    }

    internal static bool EqChildOf(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0);

    // global-z-index: 4 bytes, align 4
    internal static global::CuoModSdk.Types.GlobalZIndex LiftGlobalZIndex(byte* p)
    {
        var v = new global::CuoModSdk.Types.GlobalZIndex
        {
            Value = *(int*)(p + 0),
        };
        return v;
    }

    internal static void LowerGlobalZIndex(in global::CuoModSdk.Types.GlobalZIndex v, byte* p)
    {
        *(int*)(p + 0) = v.Value;
    }

    internal static bool EqGlobalZIndex(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // interaction: 1 bytes, align 1
    internal static global::CuoModSdk.Types.Interaction LiftInteraction(byte* p)
    {
        var v = new global::CuoModSdk.Types.Interaction
        {
            State = (global::CuoModSdk.Types.InteractionState)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerInteraction(in global::CuoModSdk.Types.Interaction v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.State;
    }

    internal static bool EqInteraction(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // mouse-input: 32 bytes, align 4
    internal static global::CuoModSdk.Types.MouseInput LiftMouseInput(byte* p)
    {
        var v = new global::CuoModSdk.Types.MouseInput
        {
            X = *(float*)(p + 0),
            Y = *(float*)(p + 4),
            Left = *(p + 8) != 0,
            Right = *(p + 9) != 0,
            Middle = *(p + 10) != 0,
            X1 = *(p + 11) != 0,
            X2 = *(p + 12) != 0,
            Wheel = *(float*)(p + 16),
            LeftPressed = *(p + 20) != 0,
            LeftReleased = *(p + 21) != 0,
            LeftDouble = *(p + 22) != 0,
            RightPressed = *(p + 23) != 0,
            RightReleased = *(p + 24) != 0,
            MiddlePressed = *(p + 25) != 0,
            MiddleReleased = *(p + 26) != 0,
            X1Pressed = *(p + 27) != 0,
            X2Pressed = *(p + 28) != 0,
        };
        return v;
    }

    internal static void LowerMouseInput(in global::CuoModSdk.Types.MouseInput v, byte* p)
    {
        *(float*)(p + 0) = v.X;
        *(float*)(p + 4) = v.Y;
        *(p + 8) = (byte)(v.Left ? 1 : 0);
        *(p + 9) = (byte)(v.Right ? 1 : 0);
        *(p + 10) = (byte)(v.Middle ? 1 : 0);
        *(p + 11) = (byte)(v.X1 ? 1 : 0);
        *(p + 12) = (byte)(v.X2 ? 1 : 0);
        *(float*)(p + 16) = v.Wheel;
        *(p + 20) = (byte)(v.LeftPressed ? 1 : 0);
        *(p + 21) = (byte)(v.LeftReleased ? 1 : 0);
        *(p + 22) = (byte)(v.LeftDouble ? 1 : 0);
        *(p + 23) = (byte)(v.RightPressed ? 1 : 0);
        *(p + 24) = (byte)(v.RightReleased ? 1 : 0);
        *(p + 25) = (byte)(v.MiddlePressed ? 1 : 0);
        *(p + 26) = (byte)(v.MiddleReleased ? 1 : 0);
        *(p + 27) = (byte)(v.X1Pressed ? 1 : 0);
        *(p + 28) = (byte)(v.X2Pressed ? 1 : 0);
    }

    internal static bool EqMouseInput(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && (*(a + 8) != 0) == (*(b + 8) != 0)
        && (*(a + 9) != 0) == (*(b + 9) != 0)
        && (*(a + 10) != 0) == (*(b + 10) != 0)
        && (*(a + 11) != 0) == (*(b + 11) != 0)
        && (*(a + 12) != 0) == (*(b + 12) != 0)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && (*(a + 20) != 0) == (*(b + 20) != 0)
        && (*(a + 21) != 0) == (*(b + 21) != 0)
        && (*(a + 22) != 0) == (*(b + 22) != 0)
        && (*(a + 23) != 0) == (*(b + 23) != 0)
        && (*(a + 24) != 0) == (*(b + 24) != 0)
        && (*(a + 25) != 0) == (*(b + 25) != 0)
        && (*(a + 26) != 0) == (*(b + 26) != 0)
        && (*(a + 27) != 0) == (*(b + 27) != 0)
        && (*(a + 28) != 0) == (*(b + 28) != 0);

    // key-mods: 3 bytes, align 1
    internal static global::CuoModSdk.Types.KeyMods LiftKeyMods(byte* p)
    {
        var v = new global::CuoModSdk.Types.KeyMods
        {
            Ctrl = *(p + 0) != 0,
            Shift = *(p + 1) != 0,
            Alt = *(p + 2) != 0,
        };
        return v;
    }

    internal static void LowerKeyMods(in global::CuoModSdk.Types.KeyMods v, byte* p)
    {
        *(p + 0) = (byte)(v.Ctrl ? 1 : 0);
        *(p + 1) = (byte)(v.Shift ? 1 : 0);
        *(p + 2) = (byte)(v.Alt ? 1 : 0);
    }

    internal static bool EqKeyMods(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0)
        && (*(a + 1) != 0) == (*(b + 1) != 0)
        && (*(a + 2) != 0) == (*(b + 2) != 0);

    // key: 16 bytes, align 4
    internal static global::CuoModSdk.Types.Key LiftKey(byte* p)
    {
        var v = new global::CuoModSdk.Types.Key
        {
            Code = (global::CuoModSdk.KeyCode)(*(byte*)(p + 0)),
            Name = TypedCodecs.ReadString(p + 4),
            Mods = LiftKeyMods(p + 12),
        };
        return v;
    }

    internal static void LowerKey(in global::CuoModSdk.Types.Key v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Code;
        TypedCodecs.WriteString(v.Name, p + 4);
        LowerKeyMods(v.Mods, p + 12);
    }

    internal static void FreeKey(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
    }

    internal static bool EqKey(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4)
        && EqKeyMods(a + 12, b + 12);

    // keyboard-input: 20 bytes, align 4
    internal static global::CuoModSdk.Types.KeyboardInput LiftKeyboardInput(byte* p)
    {
        var v = new global::CuoModSdk.Types.KeyboardInput
        {
            Pressed = LiftList0(p + 0),
            PressedOnce = LiftList1(p + 8),
            Mods = LiftKeyMods(p + 16),
        };
        return v;
    }

    internal static void LowerKeyboardInput(in global::CuoModSdk.Types.KeyboardInput v, byte* p)
    {
        LowerList0(v.Pressed, p + 0);
        LowerList1(v.PressedOnce, p + 8);
        LowerKeyMods(v.Mods, p + 16);
    }

    internal static void FreeKeyboardInput(byte* p)
    {
        FreeList0(p + 0);
        FreeList1(p + 8);
    }

    internal static bool EqKeyboardInput(byte* a, byte* b) =>
        EqList0(a + 0, b + 0)
        && EqList1(a + 8, b + 8)
        && EqKeyMods(a + 16, b + 16);

    // chat-message: 36 bytes, align 4
    internal static global::CuoModSdk.Types.ModChatMessage LiftChatMessage(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModChatMessage
        {
            Serial = *(uint*)(p + 0),
            Text = TypedCodecs.ReadString(p + 4),
            Name = TypedCodecs.ReadString(p + 12),
            Hue = *(ushort*)(p + 20),
            Font = *(p + 22),
            IsUnicode = *(p + 23) != 0,
            MessageType = (global::CuoModSdk.Types.MessageType)(*(byte*)(p + 24)),
            Time = *(float*)(p + 28),
            Kind = (global::CuoModSdk.Types.ChatKind)(*(byte*)(p + 32)),
        };
        return v;
    }

    internal static void LowerChatMessage(in global::CuoModSdk.Types.ModChatMessage v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        TypedCodecs.WriteString(v.Text, p + 4);
        TypedCodecs.WriteString(v.Name, p + 12);
        *(ushort*)(p + 20) = v.Hue;
        *(p + 22) = v.Font;
        *(p + 23) = (byte)(v.IsUnicode ? 1 : 0);
        *(byte*)(p + 24) = (byte)v.MessageType;
        *(float*)(p + 28) = v.Time;
        *(byte*)(p + 32) = (byte)v.Kind;
    }

    internal static void FreeChatMessage(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
        TypedCodecs.FreeString(p + 12);
    }

    internal static bool EqChatMessage(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4)
        && TypedStrings.SameRecord(a + 12, b + 12)
        && *(ushort*)(a + 20) == *(ushort*)(b + 20)
        && *(a + 22) == *(b + 22)
        && (*(a + 23) != 0) == (*(b + 23) != 0)
        && *(a + 24) == *(b + 24)
        && *(uint*)(a + 28) == *(uint*)(b + 28)
        && *(a + 32) == *(b + 32);

    // prompt-opened-event: 20 bytes, align 4
    internal static global::CuoModSdk.Types.PromptOpenedEvent LiftPromptOpenedEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.PromptOpenedEvent
        {
            Serial = *(uint*)(p + 0),
            PromptId = *(uint*)(p + 4),
            Unicode = *(p + 8) != 0,
            Text = TypedCodecs.ReadString(p + 12),
        };
        return v;
    }

    internal static void LowerPromptOpenedEvent(in global::CuoModSdk.Types.PromptOpenedEvent v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(uint*)(p + 4) = v.PromptId;
        *(p + 8) = (byte)(v.Unicode ? 1 : 0);
        TypedCodecs.WriteString(v.Text, p + 12);
    }

    internal static void FreePromptOpenedEvent(byte* p)
    {
        TypedCodecs.FreeString(p + 12);
    }

    internal static bool EqPromptOpenedEvent(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && (*(a + 8) != 0) == (*(b + 8) != 0)
        && TypedStrings.SameRecord(a + 12, b + 12);

    // time: 8 bytes, align 4
    internal static global::CuoModSdk.Types.Time LiftTime(byte* p)
    {
        var v = new global::CuoModSdk.Types.Time
        {
            Total = *(float*)(p + 0),
            Frame = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerTime(in global::CuoModSdk.Types.Time v, byte* p)
    {
        *(float*)(p + 0) = v.Total;
        *(float*)(p + 4) = v.Frame;
    }

    internal static bool EqTime(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // equipment-slots: 8 bytes, align 4
    internal static global::CuoModSdk.Types.EquipmentSlots LiftEquipmentSlots(byte* p)
    {
        var v = new global::CuoModSdk.Types.EquipmentSlots
        {
            Serials = LiftList2(p + 0),
        };
        return v;
    }

    internal static void LowerEquipmentSlots(in global::CuoModSdk.Types.EquipmentSlots v, byte* p)
    {
        LowerList2(v.Serials, p + 0);
    }

    internal static void FreeEquipmentSlots(byte* p)
    {
        FreeList2(p + 0);
    }

    internal static bool EqEquipmentSlots(byte* a, byte* b) =>
        EqList2(a + 0, b + 0);

    // facing: 1 bytes, align 1
    internal static global::CuoModSdk.Types.Facing LiftFacing(byte* p)
    {
        var v = new global::CuoModSdk.Types.Facing
        {
            Value = (global::CuoModSdk.Types.Direction)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerFacing(in global::CuoModSdk.Types.Facing v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Value;
    }

    internal static bool EqFacing(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // opl-line: 20 bytes, align 4
    internal static global::CuoModSdk.Types.OplLine LiftOplLine(byte* p)
    {
        var v = new global::CuoModSdk.Types.OplLine
        {
            Cliloc = *(int*)(p + 0),
            Args = TypedCodecs.ReadString(p + 4),
            Text = TypedCodecs.ReadString(p + 12),
        };
        return v;
    }

    internal static void LowerOplLine(in global::CuoModSdk.Types.OplLine v, byte* p)
    {
        *(int*)(p + 0) = v.Cliloc;
        TypedCodecs.WriteString(v.Args, p + 4);
        TypedCodecs.WriteString(v.Text, p + 12);
    }

    internal static void FreeOplLine(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
        TypedCodecs.FreeString(p + 12);
    }

    internal static bool EqOplLine(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4)
        && TypedStrings.SameRecord(a + 12, b + 12);

    // entity-properties: 24 bytes, align 4
    internal static global::CuoModSdk.Types.EntityProperties LiftEntityProperties(byte* p)
    {
        var v = new global::CuoModSdk.Types.EntityProperties
        {
            Serial = *(uint*)(p + 0),
            Revision = *(uint*)(p + 4),
            Name = TypedCodecs.ReadString(p + 8),
            Lines = LiftList3(p + 16),
        };
        return v;
    }

    internal static void LowerEntityProperties(in global::CuoModSdk.Types.EntityProperties v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(uint*)(p + 4) = v.Revision;
        TypedCodecs.WriteString(v.Name, p + 8);
        LowerList3(v.Lines, p + 16);
    }

    internal static void FreeEntityProperties(byte* p)
    {
        TypedCodecs.FreeString(p + 8);
        FreeList3(p + 16);
    }

    internal static bool EqEntityProperties(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && TypedStrings.SameRecord(a + 8, b + 8)
        && EqList3(a + 16, b + 16);

    // server-flags: 1 bytes, align 1
    internal static global::CuoModSdk.Types.ServerFlags LiftServerFlags(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerFlags
        {
            Value = (global::CuoModSdk.Types.Flags)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerServerFlags(in global::CuoModSdk.Types.ServerFlags v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Value;
    }

    internal static bool EqServerFlags(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // container-slot-position: 6 bytes, align 2
    internal static global::CuoModSdk.Types.ContainerSlotPosition LiftContainerSlotPosition(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerSlotPosition
        {
            X = *(ushort*)(p + 0),
            Y = *(ushort*)(p + 2),
            GridIndex = *(p + 4),
        };
        return v;
    }

    internal static void LowerContainerSlotPosition(in global::CuoModSdk.Types.ContainerSlotPosition v, byte* p)
    {
        *(ushort*)(p + 0) = v.X;
        *(ushort*)(p + 2) = v.Y;
        *(p + 4) = v.GridIndex;
    }

    internal static bool EqContainerSlotPosition(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(a + 4) == *(b + 4);

    // game-context: 48 bytes, align 4
    internal static global::CuoModSdk.Types.GameContext LiftGameContext(byte* p)
    {
        var v = new global::CuoModSdk.Types.GameContext
        {
            PlayerSerial = *(uint*)(p + 0),
            PlayerName = TypedCodecs.ReadString(p + 4),
            Map = *(int*)(p + 12),
            Season = *(p + 16),
            ClientVersion = *(uint*)(p + 20),
            UseOldStatusGump = *(p + 24) != 0,
            ShardId = *(int*)(p + 28),
            ShardName = TypedCodecs.ReadString(p + 32),
            ShardRules = TypedCodecs.ReadString(p + 40),
        };
        return v;
    }

    internal static void LowerGameContext(in global::CuoModSdk.Types.GameContext v, byte* p)
    {
        *(uint*)(p + 0) = v.PlayerSerial;
        TypedCodecs.WriteString(v.PlayerName, p + 4);
        *(int*)(p + 12) = v.Map;
        *(p + 16) = v.Season;
        *(uint*)(p + 20) = v.ClientVersion;
        *(p + 24) = (byte)(v.UseOldStatusGump ? 1 : 0);
        *(int*)(p + 28) = v.ShardId;
        TypedCodecs.WriteString(v.ShardName, p + 32);
        TypedCodecs.WriteString(v.ShardRules, p + 40);
    }

    internal static void FreeGameContext(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
        TypedCodecs.FreeString(p + 32);
        TypedCodecs.FreeString(p + 40);
    }

    internal static bool EqGameContext(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(a + 16) == *(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && (*(a + 24) != 0) == (*(b + 24) != 0)
        && *(uint*)(a + 28) == *(uint*)(b + 28)
        && TypedStrings.SameRecord(a + 32, b + 32)
        && TypedStrings.SameRecord(a + 40, b + 40);

    // game-settings: 24 bytes, align 4
    internal static global::CuoModSdk.Types.GameSettings LiftGameSettings(byte* p)
    {
        var v = new global::CuoModSdk.Types.GameSettings
        {
            GridLootType = *(int*)(p + 0),
            SkipEmptyCorpse = *(p + 4) != 0,
            AutoOpenCorpses = *(p + 5) != 0,
            AutoOpenCorpseRange = *(int*)(p + 8),
            CorpseOpenOptions = *(int*)(p + 12),
            DoubleClickToLootInsideContainers = *(p + 16) != 0,
            HoldShiftToSplitStack = *(p + 17) != 0,
            RelativeDragAndDropItems = *(p + 18) != 0,
            SpeechHue = *(ushort*)(p + 20),
            AlwaysRun = *(p + 22) != 0,
            HighlightGameObjects = *(p + 23) != 0,
        };
        return v;
    }

    internal static void LowerGameSettings(in global::CuoModSdk.Types.GameSettings v, byte* p)
    {
        *(int*)(p + 0) = v.GridLootType;
        *(p + 4) = (byte)(v.SkipEmptyCorpse ? 1 : 0);
        *(p + 5) = (byte)(v.AutoOpenCorpses ? 1 : 0);
        *(int*)(p + 8) = v.AutoOpenCorpseRange;
        *(int*)(p + 12) = v.CorpseOpenOptions;
        *(p + 16) = (byte)(v.DoubleClickToLootInsideContainers ? 1 : 0);
        *(p + 17) = (byte)(v.HoldShiftToSplitStack ? 1 : 0);
        *(p + 18) = (byte)(v.RelativeDragAndDropItems ? 1 : 0);
        *(ushort*)(p + 20) = v.SpeechHue;
        *(p + 22) = (byte)(v.AlwaysRun ? 1 : 0);
        *(p + 23) = (byte)(v.HighlightGameObjects ? 1 : 0);
    }

    internal static bool EqGameSettings(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && (*(a + 5) != 0) == (*(b + 5) != 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && (*(a + 16) != 0) == (*(b + 16) != 0)
        && (*(a + 17) != 0) == (*(b + 17) != 0)
        && (*(a + 18) != 0) == (*(b + 18) != 0)
        && *(ushort*)(a + 20) == *(ushort*)(b + 20)
        && (*(a + 22) != 0) == (*(b + 22) != 0)
        && (*(a + 23) != 0) == (*(b + 23) != 0);

    // game-state: 1 bytes, align 1
    internal static global::CuoModSdk.Types.GameState LiftGameState(byte* p)
    {
        var v = new global::CuoModSdk.Types.GameState
        {
            Current = (global::CuoModSdk.Types.GameStateKind)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerGameState(in global::CuoModSdk.Types.GameState v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Current;
    }

    internal static bool EqGameState(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // container-window: 4 bytes, align 4
    internal static global::CuoModSdk.Types.ContainerWindow LiftContainerWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerWindow
        {
            Serial = *(uint*)(p + 0),
        };
        return v;
    }

    internal static void LowerContainerWindow(in global::CuoModSdk.Types.ContainerWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
    }

    internal static bool EqContainerWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // container-event: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ContainerEvent LiftContainerEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerEvent
        {
            Serial = *(uint*)(p + 0),
            Opened = *(p + 4) != 0,
            Graphic = *(ushort*)(p + 6),
            UserInitiated = *(p + 8) != 0,
        };
        return v;
    }

    internal static void LowerContainerEvent(in global::CuoModSdk.Types.ContainerEvent v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(p + 4) = (byte)(v.Opened ? 1 : 0);
        *(ushort*)(p + 6) = v.Graphic;
        *(p + 8) = (byte)(v.UserInitiated ? 1 : 0);
    }

    internal static bool EqContainerEvent(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && *(ushort*)(a + 6) == *(ushort*)(b + 6)
        && (*(a + 8) != 0) == (*(b + 8) != 0);

    // container-position: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ContainerPosition LiftContainerPosition(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerPosition
        {
            Serial = *(uint*)(p + 0),
            X = *(int*)(p + 4),
            Y = *(int*)(p + 8),
        };
        return v;
    }

    internal static void LowerContainerPosition(in global::CuoModSdk.Types.ContainerPosition v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(int*)(p + 4) = v.X;
        *(int*)(p + 8) = v.Y;
    }

    internal static bool EqContainerPosition(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8);

    // container-positions: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ContainerPositions LiftContainerPositions(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerPositions
        {
            Saved = LiftList4(p + 0),
        };
        return v;
    }

    internal static void LowerContainerPositions(in global::CuoModSdk.Types.ContainerPositions v, byte* p)
    {
        LowerList4(v.Saved, p + 0);
    }

    internal static void FreeContainerPositions(byte* p)
    {
        FreeList4(p + 0);
    }

    internal static bool EqContainerPositions(byte* a, byte* b) =>
        EqList4(a + 0, b + 0);

    // container-slot-event: 24 bytes, align 4
    internal static global::CuoModSdk.Types.ContainerSlotEvent LiftContainerSlotEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerSlotEvent
        {
            Action = (global::CuoModSdk.Types.ContainerSlotAction)(*(byte*)(p + 0)),
            ContainerSerial = *(uint*)(p + 4),
            ItemSerial = *(uint*)(p + 8),
            Graphic = *(ushort*)(p + 12),
            Hue = *(ushort*)(p + 14),
            X = *(ushort*)(p + 16),
            Y = *(ushort*)(p + 18),
            Amount = *(ushort*)(p + 20),
        };
        return v;
    }

    internal static void LowerContainerSlotEvent(in global::CuoModSdk.Types.ContainerSlotEvent v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Action;
        *(uint*)(p + 4) = v.ContainerSerial;
        *(uint*)(p + 8) = v.ItemSerial;
        *(ushort*)(p + 12) = v.Graphic;
        *(ushort*)(p + 14) = v.Hue;
        *(ushort*)(p + 16) = v.X;
        *(ushort*)(p + 18) = v.Y;
        *(ushort*)(p + 20) = v.Amount;
    }

    internal static bool EqContainerSlotEvent(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(ushort*)(a + 12) == *(ushort*)(b + 12)
        && *(ushort*)(a + 14) == *(ushort*)(b + 14)
        && *(ushort*)(a + 16) == *(ushort*)(b + 16)
        && *(ushort*)(a + 18) == *(ushort*)(b + 18)
        && *(ushort*)(a + 20) == *(ushort*)(b + 20);

    // container-gump-tag: 24 bytes, align 4
    internal static global::CuoModSdk.Types.ContainerGumpTag LiftContainerGumpTag(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerGumpTag
        {
            Graphic = *(ushort*)(p + 0),
            OriginalGraphic = *(ushort*)(p + 2),
            Scale = *(float*)(p + 4),
            BoundsX = *(int*)(p + 8),
            BoundsY = *(int*)(p + 12),
            BoundsW = *(int*)(p + 16),
            BoundsH = *(int*)(p + 20),
        };
        return v;
    }

    internal static void LowerContainerGumpTag(in global::CuoModSdk.Types.ContainerGumpTag v, byte* p)
    {
        *(ushort*)(p + 0) = v.Graphic;
        *(ushort*)(p + 2) = v.OriginalGraphic;
        *(float*)(p + 4) = v.Scale;
        *(int*)(p + 8) = v.BoundsX;
        *(int*)(p + 12) = v.BoundsY;
        *(int*)(p + 16) = v.BoundsW;
        *(int*)(p + 20) = v.BoundsH;
    }

    internal static bool EqContainerGumpTag(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20);

    // context-menu-entry: 20 bytes, align 4
    internal static global::CuoModSdk.Types.ContextMenuEntry LiftContextMenuEntry(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContextMenuEntry
        {
            Index = *(ushort*)(p + 0),
            Cliloc = *(int*)(p + 4),
            Text = TypedCodecs.ReadString(p + 8),
            Flags = (global::CuoModSdk.Types.ContextMenuFlags)(*(ushort*)(p + 16)),
            Hue = *(ushort*)(p + 18),
        };
        return v;
    }

    internal static void LowerContextMenuEntry(in global::CuoModSdk.Types.ContextMenuEntry v, byte* p)
    {
        *(ushort*)(p + 0) = v.Index;
        *(int*)(p + 4) = v.Cliloc;
        TypedCodecs.WriteString(v.Text, p + 8);
        *(ushort*)(p + 16) = (ushort)v.Flags;
        *(ushort*)(p + 18) = v.Hue;
    }

    internal static void FreeContextMenuEntry(byte* p)
    {
        TypedCodecs.FreeString(p + 8);
    }

    internal static bool EqContextMenuEntry(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && TypedStrings.SameRecord(a + 8, b + 8)
        && *(ushort*)(a + 16) == *(ushort*)(b + 16)
        && *(ushort*)(a + 18) == *(ushort*)(b + 18);

    // context-menu-event: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ContextMenuEvent LiftContextMenuEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContextMenuEvent
        {
            Serial = *(uint*)(p + 0),
            Entries = LiftList5(p + 4),
        };
        return v;
    }

    internal static void LowerContextMenuEvent(in global::CuoModSdk.Types.ContextMenuEvent v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        LowerList5(v.Entries, p + 4);
    }

    internal static void FreeContextMenuEvent(byte* p)
    {
        FreeList5(p + 4);
    }

    internal static bool EqContextMenuEvent(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && EqList5(a + 4, b + 4);

    // grid-container-window: 4 bytes, align 4
    internal static global::CuoModSdk.Types.GridContainerWindow LiftGridContainerWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridContainerWindow
        {
            Serial = *(uint*)(p + 0),
        };
        return v;
    }

    internal static void LowerGridContainerWindow(in global::CuoModSdk.Types.GridContainerWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
    }

    internal static bool EqGridContainerWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // grid-loot-window: 24 bytes, align 8
    internal static global::CuoModSdk.Types.GridLootWindow LiftGridLootWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridLootWindow
        {
            CorpseSerial = *(uint*)(p + 0),
            CorpseEntity = *(ulong*)(p + 8),
            ContentSig = *(int*)(p + 16),
        };
        return v;
    }

    internal static void LowerGridLootWindow(in global::CuoModSdk.Types.GridLootWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.CorpseSerial;
        *(ulong*)(p + 8) = v.CorpseEntity;
        *(int*)(p + 16) = v.ContentSig;
    }

    internal static bool EqGridLootWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(ulong*)(a + 8) == *(ulong*)(b + 8)
        && *(uint*)(a + 16) == *(uint*)(b + 16);

    // health-bar-window: 12 bytes, align 4
    internal static global::CuoModSdk.Types.HealthBarWindow LiftHealthBarWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.HealthBarWindow
        {
            Serial = *(uint*)(p + 0),
            IsPlayer = *(p + 4) != 0,
            OutOfRange = *(p + 5) != 0,
            HpRequested = *(p + 6) != 0,
            WasDead = *(p + 7) != 0,
            InParty = *(p + 8) != 0,
            NameEditable = *(p + 9) != 0,
        };
        return v;
    }

    internal static void LowerHealthBarWindow(in global::CuoModSdk.Types.HealthBarWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(p + 4) = (byte)(v.IsPlayer ? 1 : 0);
        *(p + 5) = (byte)(v.OutOfRange ? 1 : 0);
        *(p + 6) = (byte)(v.HpRequested ? 1 : 0);
        *(p + 7) = (byte)(v.WasDead ? 1 : 0);
        *(p + 8) = (byte)(v.InParty ? 1 : 0);
        *(p + 9) = (byte)(v.NameEditable ? 1 : 0);
    }

    internal static bool EqHealthBarWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && (*(a + 5) != 0) == (*(b + 5) != 0)
        && (*(a + 6) != 0) == (*(b + 6) != 0)
        && (*(a + 7) != 0) == (*(b + 7) != 0)
        && (*(a + 8) != 0) == (*(b + 8) != 0)
        && (*(a + 9) != 0) == (*(b + 9) != 0);

    // server-gump-button: 20 bytes, align 4
    internal static global::CuoModSdk.Types.ServerGumpButton LiftServerGumpButton(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerGumpButton
        {
            Id = *(int*)(p + 0),
            X = *(float*)(p + 4),
            Y = *(float*)(p + 8),
            W = *(float*)(p + 12),
            H = *(float*)(p + 16),
        };
        return v;
    }

    internal static void LowerServerGumpButton(in global::CuoModSdk.Types.ServerGumpButton v, byte* p)
    {
        *(int*)(p + 0) = v.Id;
        *(float*)(p + 4) = v.X;
        *(float*)(p + 8) = v.Y;
        *(float*)(p + 12) = v.W;
        *(float*)(p + 16) = v.H;
    }

    internal static bool EqServerGumpButton(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16);

    // server-gump-text-entry: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ServerGumpTextEntry LiftServerGumpTextEntry(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerGumpTextEntry
        {
            Id = *(ushort*)(p + 0),
            Text = TypedCodecs.ReadString(p + 4),
        };
        return v;
    }

    internal static void LowerServerGumpTextEntry(in global::CuoModSdk.Types.ServerGumpTextEntry v, byte* p)
    {
        *(ushort*)(p + 0) = v.Id;
        TypedCodecs.WriteString(v.Text, p + 4);
    }

    internal static void FreeServerGumpTextEntry(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
    }

    internal static bool EqServerGumpTextEntry(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4);

    // server-gump-switch: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ServerGumpSwitch LiftServerGumpSwitch(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerGumpSwitch
        {
            Id = *(uint*)(p + 0),
            Checked = *(p + 4) != 0,
            IsRadio = *(p + 5) != 0,
            Group = *(int*)(p + 8),
        };
        return v;
    }

    internal static void LowerServerGumpSwitch(in global::CuoModSdk.Types.ServerGumpSwitch v, byte* p)
    {
        *(uint*)(p + 0) = v.Id;
        *(p + 4) = (byte)(v.Checked ? 1 : 0);
        *(p + 5) = (byte)(v.IsRadio ? 1 : 0);
        *(int*)(p + 8) = v.Group;
    }

    internal static bool EqServerGumpSwitch(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && (*(a + 5) != 0) == (*(b + 5) != 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8);

    // server-gump: 60 bytes, align 4
    internal static global::CuoModSdk.Types.ServerGump LiftServerGump(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerGump
        {
            Serial = *(uint*)(p + 0),
            GumpId = *(uint*)(p + 4),
            Page = *(int*)(p + 8),
            X = *(int*)(p + 12),
            Y = *(int*)(p + 16),
            Layout = LiftList6(p + 20),
            Texts = LiftList7(p + 28),
            Buttons = LiftList8(p + 36),
            TextEntries = LiftList9(p + 44),
            Switches = LiftList10(p + 52),
        };
        return v;
    }

    internal static void LowerServerGump(in global::CuoModSdk.Types.ServerGump v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(uint*)(p + 4) = v.GumpId;
        *(int*)(p + 8) = v.Page;
        *(int*)(p + 12) = v.X;
        *(int*)(p + 16) = v.Y;
        LowerList6(v.Layout, p + 20);
        LowerList7(v.Texts, p + 28);
        LowerList8(v.Buttons, p + 36);
        LowerList9(v.TextEntries, p + 44);
        LowerList10(v.Switches, p + 52);
    }

    internal static void FreeServerGump(byte* p)
    {
        FreeList6(p + 20);
        FreeList7(p + 28);
        FreeList8(p + 36);
        FreeList9(p + 44);
        FreeList10(p + 52);
    }

    internal static bool EqServerGump(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && EqList6(a + 20, b + 20)
        && EqList7(a + 28, b + 28)
        && EqList8(a + 36, b + 36)
        && EqList9(a + 44, b + 44)
        && EqList10(a + 52, b + 52);

    // input-consume: 2 bytes, align 1
    internal static global::CuoModSdk.Types.ModInputConsume LiftInputConsume(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModInputConsume
        {
            Mouse = *(p + 0),
            Key = (global::CuoModSdk.KeyCode)(*(byte*)(p + 1)),
        };
        return v;
    }

    internal static void LowerInputConsume(in global::CuoModSdk.Types.ModInputConsume v, byte* p)
    {
        *(p + 0) = v.Mouse;
        *(byte*)(p + 1) = (byte)v.Key;
    }

    internal static bool EqInputConsume(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(a + 1) == *(b + 1);

    // host-hotkey: 24 bytes, align 4
    internal static global::CuoModSdk.Types.HostHotkey LiftHostHotkey(byte* p)
    {
        var v = new global::CuoModSdk.Types.HostHotkey
        {
            Key = LiftKey(p + 0),
            Action = TypedCodecs.ReadString(p + 16),
        };
        return v;
    }

    internal static void LowerHostHotkey(in global::CuoModSdk.Types.HostHotkey v, byte* p)
    {
        LowerKey(v.Key, p + 0);
        TypedCodecs.WriteString(v.Action, p + 16);
    }

    internal static void FreeHostHotkey(byte* p)
    {
        FreeKey(p + 0);
        TypedCodecs.FreeString(p + 16);
    }

    internal static bool EqHostHotkey(byte* a, byte* b) =>
        EqKey(a + 0, b + 0)
        && TypedStrings.SameRecord(a + 16, b + 16);

    // host-hotkeys: 8 bytes, align 4
    internal static global::CuoModSdk.Types.HostHotkeys LiftHostHotkeys(byte* p)
    {
        var v = new global::CuoModSdk.Types.HostHotkeys
        {
            Hotkeys = LiftList11(p + 0),
        };
        return v;
    }

    internal static void LowerHostHotkeys(in global::CuoModSdk.Types.HostHotkeys v, byte* p)
    {
        LowerList11(v.Hotkeys, p + 0);
    }

    internal static void FreeHostHotkeys(byte* p)
    {
        FreeList11(p + 0);
    }

    internal static bool EqHostHotkeys(byte* a, byte* b) =>
        EqList11(a + 0, b + 0);

    // mod-hotkey-fired: 32 bytes, align 4
    internal static global::CuoModSdk.Types.ModHotkeyFired LiftModHotkeyFired(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModHotkeyFired
        {
            Name = TypedCodecs.ReadString(p + 0),
            Key = LiftKey(p + 8),
            Mouse = *(int*)(p + 24),
            FromMod = *(p + 28) != 0,
        };
        return v;
    }

    internal static void LowerModHotkeyFired(in global::CuoModSdk.Types.ModHotkeyFired v, byte* p)
    {
        TypedCodecs.WriteString(v.Name, p + 0);
        LowerKey(v.Key, p + 8);
        *(int*)(p + 24) = v.Mouse;
        *(p + 28) = (byte)(v.FromMod ? 1 : 0);
    }

    internal static void FreeModHotkeyFired(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
        FreeKey(p + 8);
    }

    internal static bool EqModHotkeyFired(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && EqKey(a + 8, b + 8)
        && *(uint*)(a + 24) == *(uint*)(b + 24)
        && (*(a + 28) != 0) == (*(b + 28) != 0);

    // mod-hotkey-binding: 32 bytes, align 4
    internal static global::CuoModSdk.Types.ModHotkeyBinding LiftModHotkeyBinding(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModHotkeyBinding
        {
            Name = TypedCodecs.ReadString(p + 0),
            Key = LiftKey(p + 8),
            Mouse = *(int*)(p + 24),
            Consume = *(p + 28) != 0,
        };
        return v;
    }

    internal static void LowerModHotkeyBinding(in global::CuoModSdk.Types.ModHotkeyBinding v, byte* p)
    {
        TypedCodecs.WriteString(v.Name, p + 0);
        LowerKey(v.Key, p + 8);
        *(int*)(p + 24) = v.Mouse;
        *(p + 28) = (byte)(v.Consume ? 1 : 0);
    }

    internal static void FreeModHotkeyBinding(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
        FreeKey(p + 8);
    }

    internal static bool EqModHotkeyBinding(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && EqKey(a + 8, b + 8)
        && *(uint*)(a + 24) == *(uint*)(b + 24)
        && (*(a + 28) != 0) == (*(b + 28) != 0);

    // mod-hotkey-bindings: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ModHotkeyBindings LiftModHotkeyBindings(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModHotkeyBindings
        {
            Bindings = LiftList12(p + 0),
            ConsumeKeys = *(p + 8) != 0,
        };
        return v;
    }

    internal static void LowerModHotkeyBindings(in global::CuoModSdk.Types.ModHotkeyBindings v, byte* p)
    {
        LowerList12(v.Bindings, p + 0);
        *(p + 8) = (byte)(v.ConsumeKeys ? 1 : 0);
    }

    internal static void FreeModHotkeyBindings(byte* p)
    {
        FreeList12(p + 0);
    }

    internal static bool EqModHotkeyBindings(byte* a, byte* b) =>
        EqList12(a + 0, b + 0)
        && (*(a + 8) != 0) == (*(b + 8) != 0);

    // world-single-click: 16 bytes, align 8
    internal static global::CuoModSdk.Types.WorldSingleClick LiftWorldSingleClick(byte* p)
    {
        var v = new global::CuoModSdk.Types.WorldSingleClick
        {
            Serial = *(uint*)(p + 0),
            AtMs = *(ulong*)(p + 8),
        };
        return v;
    }

    internal static void LowerWorldSingleClick(in global::CuoModSdk.Types.WorldSingleClick v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(ulong*)(p + 8) = v.AtMs;
    }

    internal static bool EqWorldSingleClick(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(ulong*)(a + 8) == *(ulong*)(b + 8);

    // item-drop-sent: 16 bytes, align 4
    internal static global::CuoModSdk.Types.ItemDropSent LiftItemDropSent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ItemDropSent
        {
            Serial = *(uint*)(p + 0),
            X = *(ushort*)(p + 4),
            Y = *(ushort*)(p + 6),
            Z = *(sbyte*)(p + 8),
            Container = *(uint*)(p + 12),
        };
        return v;
    }

    internal static void LowerItemDropSent(in global::CuoModSdk.Types.ItemDropSent v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(ushort*)(p + 4) = v.X;
        *(ushort*)(p + 6) = v.Y;
        *(sbyte*)(p + 8) = v.Z;
        *(uint*)(p + 12) = v.Container;
    }

    internal static bool EqItemDropSent(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && *(ushort*)(a + 6) == *(ushort*)(b + 6)
        && *(a + 8) == *(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12);

    // item-move-result: 2 bytes, align 1
    internal static global::CuoModSdk.Types.ItemMoveResult LiftItemMoveResult(byte* p)
    {
        var v = new global::CuoModSdk.Types.ItemMoveResult
        {
            Result = (global::CuoModSdk.Types.ItemMoveOutcome)(*(byte*)(p + 0)),
            Code = *(p + 1),
        };
        return v;
    }

    internal static void LowerItemMoveResult(in global::CuoModSdk.Types.ItemMoveResult v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Result;
        *(p + 1) = v.Code;
    }

    internal static bool EqItemMoveResult(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(a + 1) == *(b + 1);

    // mod-option: 60 bytes, align 4
    internal static global::CuoModSdk.Types.ModOption LiftModOption(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModOption
        {
            Key = TypedCodecs.ReadString(p + 0),
            Label = TypedCodecs.ReadString(p + 8),
            Group = TypedCodecs.ReadString(p + 16),
            Keywords = TypedCodecs.ReadString(p + 24),
            Kind = (global::CuoModSdk.Types.ModOptionKind)(*(byte*)(p + 32)),
            Min = *(int*)(p + 36),
            Max = *(int*)(p + 40),
            Step = *(int*)(p + 44),
            Default = *(int*)(p + 48),
            Choices = LiftList13(p + 52),
        };
        return v;
    }

    internal static void LowerModOption(in global::CuoModSdk.Types.ModOption v, byte* p)
    {
        TypedCodecs.WriteString(v.Key, p + 0);
        TypedCodecs.WriteString(v.Label, p + 8);
        TypedCodecs.WriteString(v.Group, p + 16);
        TypedCodecs.WriteString(v.Keywords, p + 24);
        *(byte*)(p + 32) = (byte)v.Kind;
        *(int*)(p + 36) = v.Min;
        *(int*)(p + 40) = v.Max;
        *(int*)(p + 44) = v.Step;
        *(int*)(p + 48) = v.Default;
        LowerList13(v.Choices, p + 52);
    }

    internal static void FreeModOption(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
        TypedCodecs.FreeString(p + 8);
        TypedCodecs.FreeString(p + 16);
        TypedCodecs.FreeString(p + 24);
        FreeList13(p + 52);
    }

    internal static bool EqModOption(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && TypedStrings.SameRecord(a + 8, b + 8)
        && TypedStrings.SameRecord(a + 16, b + 16)
        && TypedStrings.SameRecord(a + 24, b + 24)
        && *(a + 32) == *(b + 32)
        && *(uint*)(a + 36) == *(uint*)(b + 36)
        && *(uint*)(a + 40) == *(uint*)(b + 40)
        && *(uint*)(a + 44) == *(uint*)(b + 44)
        && *(uint*)(a + 48) == *(uint*)(b + 48)
        && EqList13(a + 52, b + 52);

    // mod-options-schema: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ModOptionsSchema LiftModOptionsSchema(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModOptionsSchema
        {
            Options = LiftList14(p + 0),
        };
        return v;
    }

    internal static void LowerModOptionsSchema(in global::CuoModSdk.Types.ModOptionsSchema v, byte* p)
    {
        LowerList14(v.Options, p + 0);
    }

    internal static void FreeModOptionsSchema(byte* p)
    {
        FreeList14(p + 0);
    }

    internal static bool EqModOptionsSchema(byte* a, byte* b) =>
        EqList14(a + 0, b + 0);

    // mod-option-value: 12 bytes, align 4
    internal static global::CuoModSdk.Types.ModOptionValue LiftModOptionValue(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModOptionValue
        {
            Key = TypedCodecs.ReadString(p + 0),
            Value = *(int*)(p + 8),
        };
        return v;
    }

    internal static void LowerModOptionValue(in global::CuoModSdk.Types.ModOptionValue v, byte* p)
    {
        TypedCodecs.WriteString(v.Key, p + 0);
        *(int*)(p + 8) = v.Value;
    }

    internal static void FreeModOptionValue(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqModOptionValue(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8);

    // mod-options-values: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ModOptionsValues LiftModOptionsValues(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModOptionsValues
        {
            Values = LiftList15(p + 0),
        };
        return v;
    }

    internal static void LowerModOptionsValues(in global::CuoModSdk.Types.ModOptionsValues v, byte* p)
    {
        LowerList15(v.Values, p + 0);
    }

    internal static void FreeModOptionsValues(byte* p)
    {
        FreeList15(p + 0);
    }

    internal static bool EqModOptionsValues(byte* a, byte* b) =>
        EqList15(a + 0, b + 0);

    // player-buff: 20 bytes, align 4
    internal static global::CuoModSdk.Types.PlayerBuff LiftPlayerBuff(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerBuff
        {
            Type = *(int*)(p + 0),
            Graphic = *(ushort*)(p + 4),
            ExpiresAt = *(float*)(p + 8),
            Text = TypedCodecs.ReadString(p + 12),
        };
        return v;
    }

    internal static void LowerPlayerBuff(in global::CuoModSdk.Types.PlayerBuff v, byte* p)
    {
        *(int*)(p + 0) = v.Type;
        *(ushort*)(p + 4) = v.Graphic;
        *(float*)(p + 8) = v.ExpiresAt;
        TypedCodecs.WriteString(v.Text, p + 12);
    }

    internal static void FreePlayerBuff(byte* p)
    {
        TypedCodecs.FreeString(p + 12);
    }

    internal static bool EqPlayerBuff(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && TypedStrings.SameRecord(a + 12, b + 12);

    // player-buffs: 8 bytes, align 4
    internal static global::CuoModSdk.Types.PlayerBuffs LiftPlayerBuffs(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerBuffs
        {
            Buffs = LiftList16(p + 0),
        };
        return v;
    }

    internal static void LowerPlayerBuffs(in global::CuoModSdk.Types.PlayerBuffs v, byte* p)
    {
        LowerList16(v.Buffs, p + 0);
    }

    internal static void FreePlayerBuffs(byte* p)
    {
        FreeList16(p + 0);
    }

    internal static bool EqPlayerBuffs(byte* a, byte* b) =>
        EqList16(a + 0, b + 0);

    // vector2: 8 bytes, align 4
    internal static global::CuoModSdk.Types.Vector2 LiftVector2(byte* p)
    {
        var v = new global::CuoModSdk.Types.Vector2
        {
            X = *(float*)(p + 0),
            Y = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerVector2(in global::CuoModSdk.Types.Vector2 v, byte* p)
    {
        *(float*)(p + 0) = v.X;
        *(float*)(p + 4) = v.Y;
    }

    internal static bool EqVector2(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // grabbed-item: 64 bytes, align 8
    internal static global::CuoModSdk.Types.GrabbedItem LiftGrabbedItem(byte* p)
    {
        var v = new global::CuoModSdk.Types.GrabbedItem
        {
            IsActive = *(p + 0) != 0,
            Serial = *(uint*)(p + 4),
            Graphic = *(ushort*)(p + 8),
            Hue = *(ushort*)(p + 10),
            Amount = *(int*)(p + 12),
            SourceUiEntity = *(ulong*)(p + 16),
            OriginalGraphic = *(ushort*)(p + 24),
            OriginalHue = *(ushort*)(p + 26),
            OriginalAmount = *(ushort*)(p + 28),
            OriginalX = *(ushort*)(p + 30),
            OriginalY = *(ushort*)(p + 32),
            OriginalZ = *(sbyte*)(p + 34),
            OriginalContainer = *(uint*)(p + 36),
            OriginalGridIndex = *(p + 40),
            OriginalFromSlot = *(p + 41) != 0,
            OriginalLayer = (global::CuoModSdk.Types.Layer)(*(byte*)(p + 42)),
            PendingDrop = *(p + 43) != 0,
            DropTargetSerial = *(uint*)(p + 44),
            FailedDrop = *(p + 48) != 0,
            MouseOffset = LiftVector2(p + 52),
        };
        return v;
    }

    internal static void LowerGrabbedItem(in global::CuoModSdk.Types.GrabbedItem v, byte* p)
    {
        *(p + 0) = (byte)(v.IsActive ? 1 : 0);
        *(uint*)(p + 4) = v.Serial;
        *(ushort*)(p + 8) = v.Graphic;
        *(ushort*)(p + 10) = v.Hue;
        *(int*)(p + 12) = v.Amount;
        *(ulong*)(p + 16) = v.SourceUiEntity;
        *(ushort*)(p + 24) = v.OriginalGraphic;
        *(ushort*)(p + 26) = v.OriginalHue;
        *(ushort*)(p + 28) = v.OriginalAmount;
        *(ushort*)(p + 30) = v.OriginalX;
        *(ushort*)(p + 32) = v.OriginalY;
        *(sbyte*)(p + 34) = v.OriginalZ;
        *(uint*)(p + 36) = v.OriginalContainer;
        *(p + 40) = v.OriginalGridIndex;
        *(p + 41) = (byte)(v.OriginalFromSlot ? 1 : 0);
        *(byte*)(p + 42) = (byte)v.OriginalLayer;
        *(p + 43) = (byte)(v.PendingDrop ? 1 : 0);
        *(uint*)(p + 44) = v.DropTargetSerial;
        *(p + 48) = (byte)(v.FailedDrop ? 1 : 0);
        LowerVector2(v.MouseOffset, p + 52);
    }

    internal static bool EqGrabbedItem(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(ushort*)(a + 8) == *(ushort*)(b + 8)
        && *(ushort*)(a + 10) == *(ushort*)(b + 10)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(ulong*)(a + 16) == *(ulong*)(b + 16)
        && *(ushort*)(a + 24) == *(ushort*)(b + 24)
        && *(ushort*)(a + 26) == *(ushort*)(b + 26)
        && *(ushort*)(a + 28) == *(ushort*)(b + 28)
        && *(ushort*)(a + 30) == *(ushort*)(b + 30)
        && *(ushort*)(a + 32) == *(ushort*)(b + 32)
        && *(a + 34) == *(b + 34)
        && *(uint*)(a + 36) == *(uint*)(b + 36)
        && *(a + 40) == *(b + 40)
        && (*(a + 41) != 0) == (*(b + 41) != 0)
        && *(a + 42) == *(b + 42)
        && (*(a + 43) != 0) == (*(b + 43) != 0)
        && *(uint*)(a + 44) == *(uint*)(b + 44)
        && (*(a + 48) != 0) == (*(b + 48) != 0)
        && EqVector2(a + 52, b + 52);

    // player-skill: 12 bytes, align 4
    internal static global::CuoModSdk.Types.PlayerSkill LiftPlayerSkill(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerSkill
        {
            Index = *(int*)(p + 0),
            Value = *(ushort*)(p + 4),
            Base = *(ushort*)(p + 6),
            Cap = *(ushort*)(p + 8),
            Lock = (global::CuoModSdk.Types.Lock)(*(byte*)(p + 10)),
        };
        return v;
    }

    internal static void LowerPlayerSkill(in global::CuoModSdk.Types.PlayerSkill v, byte* p)
    {
        *(int*)(p + 0) = v.Index;
        *(ushort*)(p + 4) = v.Value;
        *(ushort*)(p + 6) = v.Base;
        *(ushort*)(p + 8) = v.Cap;
        *(byte*)(p + 10) = (byte)v.Lock;
    }

    internal static bool EqPlayerSkill(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && *(ushort*)(a + 6) == *(ushort*)(b + 6)
        && *(ushort*)(a + 8) == *(ushort*)(b + 8)
        && *(a + 10) == *(b + 10);

    // player-skills: 12 bytes, align 4
    internal static global::CuoModSdk.Types.PlayerSkills LiftPlayerSkills(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerSkills
        {
            HasData = *(p + 0) != 0,
            Skills = LiftList17(p + 4),
        };
        return v;
    }

    internal static void LowerPlayerSkills(in global::CuoModSdk.Types.PlayerSkills v, byte* p)
    {
        *(p + 0) = (byte)(v.HasData ? 1 : 0);
        LowerList17(v.Skills, p + 4);
    }

    internal static void FreePlayerSkills(byte* p)
    {
        FreeList17(p + 4);
    }

    internal static bool EqPlayerSkills(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0)
        && EqList17(a + 4, b + 4);

    // stat-locks: 3 bytes, align 1
    internal static global::CuoModSdk.Types.StatLocks LiftStatLocks(byte* p)
    {
        var v = new global::CuoModSdk.Types.StatLocks
        {
            Str = (global::CuoModSdk.Types.Lock)(*(byte*)(p + 0)),
            Dex = (global::CuoModSdk.Types.Lock)(*(byte*)(p + 1)),
            Int = (global::CuoModSdk.Types.Lock)(*(byte*)(p + 2)),
        };
        return v;
    }

    internal static void LowerStatLocks(in global::CuoModSdk.Types.StatLocks v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Str;
        *(byte*)(p + 1) = (byte)v.Dex;
        *(byte*)(p + 2) = (byte)v.Int;
    }

    internal static bool EqStatLocks(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(a + 1) == *(b + 1)
        && *(a + 2) == *(b + 2);

    // local-target-result-event: 24 bytes, align 8
    internal static global::CuoModSdk.Types.LocalTargetResultEvent LiftLocalTargetResultEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.LocalTargetResultEvent
        {
            Entity = *(ulong*)(p + 0),
            Serial = *(uint*)(p + 8),
            Graphic = *(ushort*)(p + 12),
            X = *(ushort*)(p + 14),
            Y = *(ushort*)(p + 16),
            Z = *(sbyte*)(p + 18),
            Cancelled = *(p + 19) != 0,
        };
        return v;
    }

    internal static void LowerLocalTargetResultEvent(in global::CuoModSdk.Types.LocalTargetResultEvent v, byte* p)
    {
        *(ulong*)(p + 0) = v.Entity;
        *(uint*)(p + 8) = v.Serial;
        *(ushort*)(p + 12) = v.Graphic;
        *(ushort*)(p + 14) = v.X;
        *(ushort*)(p + 16) = v.Y;
        *(sbyte*)(p + 18) = v.Z;
        *(p + 19) = (byte)(v.Cancelled ? 1 : 0);
    }

    internal static bool EqLocalTargetResultEvent(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(ushort*)(a + 12) == *(ushort*)(b + 12)
        && *(ushort*)(a + 14) == *(ushort*)(b + 14)
        && *(ushort*)(a + 16) == *(ushort*)(b + 16)
        && *(a + 18) == *(b + 18)
        && (*(a + 19) != 0) == (*(b + 19) != 0);

    // targeting-state: 36 bytes, align 4
    internal static global::CuoModSdk.Types.TargetingState LiftTargetingState(byte* p)
    {
        var v = new global::CuoModSdk.Types.TargetingState
        {
            IsTargeting = *(p + 0) != 0,
            Mode = (global::CuoModSdk.Types.TargetMode)(*(byte*)(p + 1)),
            Local = *(p + 2) != 0,
            CursorId = *(uint*)(p + 4),
            CursorType = (global::CuoModSdk.Types.TargetType)(*(byte*)(p + 8)),
            JustTargeted = *(p + 9) != 0,
            MultiId = *(ushort*)(p + 10),
            MultiOffsetX = *(short*)(p + 12),
            MultiOffsetY = *(short*)(p + 14),
            MultiOffsetZ = *(short*)(p + 16),
            MultiHue = *(ushort*)(p + 18),
            PreviewBuiltId = *(ushort*)(p + 20),
            HasLocalResult = *(p + 22) != 0,
            LocalSerial = *(uint*)(p + 24),
            LocalGraphic = *(ushort*)(p + 28),
            LocalX = *(ushort*)(p + 30),
            LocalY = *(ushort*)(p + 32),
            LocalZ = *(sbyte*)(p + 34),
            LocalCancelled = *(p + 35) != 0,
        };
        return v;
    }

    internal static void LowerTargetingState(in global::CuoModSdk.Types.TargetingState v, byte* p)
    {
        *(p + 0) = (byte)(v.IsTargeting ? 1 : 0);
        *(byte*)(p + 1) = (byte)v.Mode;
        *(p + 2) = (byte)(v.Local ? 1 : 0);
        *(uint*)(p + 4) = v.CursorId;
        *(byte*)(p + 8) = (byte)v.CursorType;
        *(p + 9) = (byte)(v.JustTargeted ? 1 : 0);
        *(ushort*)(p + 10) = v.MultiId;
        *(short*)(p + 12) = v.MultiOffsetX;
        *(short*)(p + 14) = v.MultiOffsetY;
        *(short*)(p + 16) = v.MultiOffsetZ;
        *(ushort*)(p + 18) = v.MultiHue;
        *(ushort*)(p + 20) = v.PreviewBuiltId;
        *(p + 22) = (byte)(v.HasLocalResult ? 1 : 0);
        *(uint*)(p + 24) = v.LocalSerial;
        *(ushort*)(p + 28) = v.LocalGraphic;
        *(ushort*)(p + 30) = v.LocalX;
        *(ushort*)(p + 32) = v.LocalY;
        *(sbyte*)(p + 34) = v.LocalZ;
        *(p + 35) = (byte)(v.LocalCancelled ? 1 : 0);
    }

    internal static bool EqTargetingState(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0)
        && *(a + 1) == *(b + 1)
        && (*(a + 2) != 0) == (*(b + 2) != 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(a + 8) == *(b + 8)
        && (*(a + 9) != 0) == (*(b + 9) != 0)
        && *(ushort*)(a + 10) == *(ushort*)(b + 10)
        && *(ushort*)(a + 12) == *(ushort*)(b + 12)
        && *(ushort*)(a + 14) == *(ushort*)(b + 14)
        && *(ushort*)(a + 16) == *(ushort*)(b + 16)
        && *(ushort*)(a + 18) == *(ushort*)(b + 18)
        && *(ushort*)(a + 20) == *(ushort*)(b + 20)
        && (*(a + 22) != 0) == (*(b + 22) != 0)
        && *(uint*)(a + 24) == *(uint*)(b + 24)
        && *(ushort*)(a + 28) == *(ushort*)(b + 28)
        && *(ushort*)(a + 30) == *(ushort*)(b + 30)
        && *(ushort*)(a + 32) == *(ushort*)(b + 32)
        && *(a + 34) == *(b + 34)
        && (*(a + 35) != 0) == (*(b + 35) != 0);

    // ui-anchorable: 4 bytes, align 4
    internal static global::CuoModSdk.Types.UiAnchorable LiftUiAnchorable(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiAnchorable
        {
            Kind = *(int*)(p + 0),
        };
        return v;
    }

    internal static void LowerUiAnchorable(in global::CuoModSdk.Types.UiAnchorable v, byte* p)
    {
        *(int*)(p + 0) = v.Kind;
    }

    internal static bool EqUiAnchorable(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // border-color: 16 bytes, align 4
    internal static global::CuoModSdk.Types.BorderColor LiftBorderColor(byte* p)
    {
        var v = new global::CuoModSdk.Types.BorderColor
        {
            R = *(float*)(p + 0),
            G = *(float*)(p + 4),
            B = *(float*)(p + 8),
            A = *(float*)(p + 12),
        };
        return v;
    }

    internal static void LowerBorderColor(in global::CuoModSdk.Types.BorderColor v, byte* p)
    {
        *(float*)(p + 0) = v.R;
        *(float*)(p + 4) = v.G;
        *(float*)(p + 8) = v.B;
        *(float*)(p + 12) = v.A;
    }

    internal static bool EqBorderColor(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12);

    // uo-button: 6 bytes, align 2
    internal static global::CuoModSdk.Types.UOButton LiftUoButton(byte* p)
    {
        var v = new global::CuoModSdk.Types.UOButton
        {
            Normal = *(ushort*)(p + 0),
            Pressed = *(ushort*)(p + 2),
            Over = *(ushort*)(p + 4),
        };
        return v;
    }

    internal static void LowerUoButton(in global::CuoModSdk.Types.UOButton v, byte* p)
    {
        *(ushort*)(p + 0) = v.Normal;
        *(ushort*)(p + 2) = v.Pressed;
        *(ushort*)(p + 4) = v.Over;
    }

    internal static bool EqUoButton(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4);

    // computed-node: 24 bytes, align 4
    internal static global::CuoModSdk.Types.ComputedNode LiftComputedNode(byte* p)
    {
        var v = new global::CuoModSdk.Types.ComputedNode
        {
            Size = LiftVector2(p + 0),
            Position = LiftVector2(p + 8),
            LayoutId = *(uint*)(p + 16),
            PaintOrder = *(int*)(p + 20),
        };
        return v;
    }

    internal static void LowerComputedNode(in global::CuoModSdk.Types.ComputedNode v, byte* p)
    {
        LowerVector2(v.Size, p + 0);
        LowerVector2(v.Position, p + 8);
        *(uint*)(p + 16) = v.LayoutId;
        *(int*)(p + 20) = v.PaintOrder;
    }

    internal static bool EqComputedNode(byte* a, byte* b) =>
        EqVector2(a + 0, b + 0)
        && EqVector2(a + 8, b + 8)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20);

    // vector3: 12 bytes, align 4
    internal static global::CuoModSdk.Types.Vector3 LiftVector3(byte* p)
    {
        var v = new global::CuoModSdk.Types.Vector3
        {
            X = *(float*)(p + 0),
            Y = *(float*)(p + 4),
            Z = *(float*)(p + 8),
        };
        return v;
    }

    internal static void LowerVector3(in global::CuoModSdk.Types.Vector3 v, byte* p)
    {
        *(float*)(p + 0) = v.X;
        *(float*)(p + 4) = v.Y;
        *(float*)(p + 8) = v.Z;
    }

    internal static bool EqVector3(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8);

    // container-item-ui: 40 bytes, align 8
    internal static global::CuoModSdk.Types.ContainerItemUI LiftContainerItemUi(byte* p)
    {
        var v = new global::CuoModSdk.Types.ContainerItemUI
        {
            Container = *(ulong*)(p + 0),
            Serial = *(uint*)(p + 8),
            OriginalHue = LiftVector3(p + 12),
            HoverHue = LiftVector3(p + 24),
        };
        return v;
    }

    internal static void LowerContainerItemUi(in global::CuoModSdk.Types.ContainerItemUI v, byte* p)
    {
        *(ulong*)(p + 0) = v.Container;
        *(uint*)(p + 8) = v.Serial;
        LowerVector3(v.OriginalHue, p + 12);
        LowerVector3(v.HoverHue, p + 24);
    }

    internal static bool EqContainerItemUi(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && EqVector3(a + 12, b + 12)
        && EqVector3(a + 24, b + 24);

    // ui-custom: 24 bytes, align 4
    internal static global::CuoModSdk.Types.UiCustom LiftUiCustom(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiCustom
        {
            Kind = (global::CuoModSdk.Types.UOCustomKind)(*(byte*)(p + 0)),
            AssetId = *(uint*)(p + 4),
            HueX = *(float*)(p + 8),
            HueY = *(float*)(p + 12),
            HueZ = *(float*)(p + 16),
            Stacked = *(p + 20) != 0,
        };
        return v;
    }

    internal static void LowerUiCustom(in global::CuoModSdk.Types.UiCustom v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Kind;
        *(uint*)(p + 4) = v.AssetId;
        *(float*)(p + 8) = v.HueX;
        *(float*)(p + 12) = v.HueY;
        *(float*)(p + 16) = v.HueZ;
        *(p + 20) = (byte)(v.Stacked ? 1 : 0);
    }

    internal static bool EqUiCustom(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && (*(a + 20) != 0) == (*(b + 20) != 0);

    // editable-text: 1 bytes, align 1
    internal static global::CuoModSdk.Types.EditableText LiftEditableText(byte* p)
    {
        var v = new global::CuoModSdk.Types.EditableText
        {
            Multiline = *(p + 0) != 0,
        };
        return v;
    }

    internal static void LowerEditableText(in global::CuoModSdk.Types.EditableText v, byte* p)
    {
        *(p + 0) = (byte)(v.Multiline ? 1 : 0);
    }

    internal static bool EqEditableText(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0);

    // ui-hover: 1 bytes, align 1
    internal static global::CuoModSdk.Types.ModHover LiftUiHover(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModHover
        {
            Over = *(p + 0) != 0,
        };
        return v;
    }

    internal static void LowerUiHover(in global::CuoModSdk.Types.ModHover v, byte* p)
    {
        *(p + 0) = (byte)(v.Over ? 1 : 0);
    }

    internal static bool EqUiHover(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0);

    // ui-hover-tint: 32 bytes, align 4
    internal static global::CuoModSdk.Types.UiHoverTint LiftUiHoverTint(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiHoverTint
        {
            Normal = LiftColor(p + 0),
            Hover = LiftColor(p + 16),
        };
        return v;
    }

    internal static void LowerUiHoverTint(in global::CuoModSdk.Types.UiHoverTint v, byte* p)
    {
        LowerColor(v.Normal, p + 0);
        LowerColor(v.Hover, p + 16);
    }

    internal static bool EqUiHoverTint(byte* a, byte* b) =>
        EqColor(a + 0, b + 0)
        && EqColor(a + 16, b + 16);

    // ui-name: 8 bytes, align 4
    internal static global::CuoModSdk.Types.UiName LiftUiName(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiName
        {
            Value = TypedCodecs.ReadString(p + 0),
        };
        return v;
    }

    internal static void LowerUiName(in global::CuoModSdk.Types.UiName v, byte* p)
    {
        TypedCodecs.WriteString(v.Value, p + 0);
    }

    internal static void FreeUiName(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqUiName(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0);

    // ui-pick: 32 bytes, align 8
    internal static global::CuoModSdk.Types.UiPick LiftUiPick(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiPick
        {
            Entity = *(ulong*)(p + 0),
            Root = *(ulong*)(p + 8),
            PaintOrder = *(int*)(p + 16),
            X = *(float*)(p + 20),
            Y = *(float*)(p + 24),
        };
        return v;
    }

    internal static void LowerUiPick(in global::CuoModSdk.Types.UiPick v, byte* p)
    {
        *(ulong*)(p + 0) = v.Entity;
        *(ulong*)(p + 8) = v.Root;
        *(int*)(p + 16) = v.PaintOrder;
        *(float*)(p + 20) = v.X;
        *(float*)(p + 24) = v.Y;
    }

    internal static bool EqUiPick(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && *(ulong*)(a + 8) == *(ulong*)(b + 8)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && *(uint*)(a + 24) == *(uint*)(b + 24);

    // ui-resizable: 28 bytes, align 4
    internal static global::CuoModSdk.Types.UiResizable LiftUiResizable(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiResizable
        {
            MinW = *(float*)(p + 0),
            MinH = *(float*)(p + 4),
            MaxW = *(float*)(p + 8),
            MaxH = *(float*)(p + 12),
            Grip = *(float*)(p + 16),
            GripInset = *(float*)(p + 20),
            WholePixels = *(p + 24) != 0,
        };
        return v;
    }

    internal static void LowerUiResizable(in global::CuoModSdk.Types.UiResizable v, byte* p)
    {
        *(float*)(p + 0) = v.MinW;
        *(float*)(p + 4) = v.MinH;
        *(float*)(p + 8) = v.MaxW;
        *(float*)(p + 12) = v.MaxH;
        *(float*)(p + 16) = v.Grip;
        *(float*)(p + 20) = v.GripInset;
        *(p + 24) = (byte)(v.WholePixels ? 1 : 0);
    }

    internal static bool EqUiResizable(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && (*(a + 24) != 0) == (*(b + 24) != 0);

    // ui-right-click: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ModRightClick LiftUiRightClick(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModRightClick
        {
            X = *(float*)(p + 0),
            Y = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerUiRightClick(in global::CuoModSdk.Types.ModRightClick v, byte* p)
    {
        *(float*)(p + 0) = v.X;
        *(float*)(p + 4) = v.Y;
    }

    internal static bool EqUiRightClick(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // scroll-position: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ScrollPosition LiftScrollPosition(byte* p)
    {
        var v = new global::CuoModSdk.Types.ScrollPosition
        {
            OffsetX = *(float*)(p + 0),
            OffsetY = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerScrollPosition(in global::CuoModSdk.Types.ScrollPosition v, byte* p)
    {
        *(float*)(p + 0) = v.OffsetX;
        *(float*)(p + 4) = v.OffsetY;
    }

    internal static bool EqScrollPosition(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // ui-scrollbar: 8 bytes, align 4
    internal static global::CuoModSdk.Types.UiScrollbar LiftUiScrollbar(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiScrollbar
        {
            Width = *(float*)(p + 0),
            Style = (global::CuoModSdk.Types.UiScrollbarStyle)(*(byte*)(p + 4)),
        };
        return v;
    }

    internal static void LowerUiScrollbar(in global::CuoModSdk.Types.UiScrollbar v, byte* p)
    {
        *(float*)(p + 0) = v.Width;
        *(byte*)(p + 4) = (byte)v.Style;
    }

    internal static bool EqUiScrollbar(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(a + 4) == *(b + 4);

    // stat-lock-button: 1 bytes, align 1
    internal static global::CuoModSdk.Types.StatLockButton LiftStatLockButton(byte* p)
    {
        var v = new global::CuoModSdk.Types.StatLockButton
        {
            Stat = (global::CuoModSdk.Types.Stat)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerStatLockButton(in global::CuoModSdk.Types.StatLockButton v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Stat;
    }

    internal static bool EqStatLockButton(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // status-bar-window: 8 bytes, align 4
    internal static global::CuoModSdk.Types.StatusBarWindow LiftStatusBarWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.StatusBarWindow
        {
            MinimizeX = *(float*)(p + 0),
            MinimizeY = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerStatusBarWindow(in global::CuoModSdk.Types.StatusBarWindow v, byte* p)
    {
        *(float*)(p + 0) = v.MinimizeX;
        *(float*)(p + 4) = v.MinimizeY;
    }

    internal static bool EqStatusBarWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // mod-supersedes: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ModSupersedes LiftModSupersedes(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModSupersedes
        {
            Feature = TypedCodecs.ReadString(p + 0),
        };
        return v;
    }

    internal static void LowerModSupersedes(in global::CuoModSdk.Types.ModSupersedes v, byte* p)
    {
        TypedCodecs.WriteString(v.Feature, p + 0);
    }

    internal static void FreeModSupersedes(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqModSupersedes(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0);

    // ui-surface: 8 bytes, align 4
    internal static global::CuoModSdk.Types.UiSurface LiftUiSurface(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiSurface
        {
            W = *(float*)(p + 0),
            H = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerUiSurface(in global::CuoModSdk.Types.UiSurface v, byte* p)
    {
        *(float*)(p + 0) = v.W;
        *(float*)(p + 4) = v.H;
    }

    internal static bool EqUiSurface(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // text-caret: 40 bytes, align 8
    internal static global::CuoModSdk.Types.TextCaret LiftTextCaret(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextCaret
        {
            Entity = *(ulong*)(p + 0),
            Cursor = *(int*)(p + 8),
            SelectStart = *(int*)(p + 12),
            SelectEnd = *(int*)(p + 16),
            Line = *(int*)(p + 20),
            Column = *(int*)(p + 24),
            ScreenX = *(float*)(p + 28),
            ScreenY = *(float*)(p + 32),
            RowHeight = *(float*)(p + 36),
        };
        return v;
    }

    internal static void LowerTextCaret(in global::CuoModSdk.Types.TextCaret v, byte* p)
    {
        *(ulong*)(p + 0) = v.Entity;
        *(int*)(p + 8) = v.Cursor;
        *(int*)(p + 12) = v.SelectStart;
        *(int*)(p + 16) = v.SelectEnd;
        *(int*)(p + 20) = v.Line;
        *(int*)(p + 24) = v.Column;
        *(float*)(p + 28) = v.ScreenX;
        *(float*)(p + 32) = v.ScreenY;
        *(float*)(p + 36) = v.RowHeight;
    }

    internal static bool EqTextCaret(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && *(uint*)(a + 24) == *(uint*)(b + 24)
        && *(uint*)(a + 28) == *(uint*)(b + 28)
        && *(uint*)(a + 32) == *(uint*)(b + 32)
        && *(uint*)(a + 36) == *(uint*)(b + 36);

    // text-hue: 2 bytes, align 2
    internal static global::CuoModSdk.Types.TextHue LiftTextHue(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextHue
        {
            Value = *(ushort*)(p + 0),
        };
        return v;
    }

    internal static void LowerTextHue(in global::CuoModSdk.Types.TextHue v, byte* p)
    {
        *(ushort*)(p + 0) = v.Value;
    }

    internal static bool EqTextHue(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0);

    // text-span: 24 bytes, align 4
    internal static global::CuoModSdk.Types.TextSpan LiftTextSpan(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextSpan
        {
            Start = *(int*)(p + 0),
            Length = *(int*)(p + 4),
            Color = LiftColor(p + 8),
        };
        return v;
    }

    internal static void LowerTextSpan(in global::CuoModSdk.Types.TextSpan v, byte* p)
    {
        *(int*)(p + 0) = v.Start;
        *(int*)(p + 4) = v.Length;
        LowerColor(v.Color, p + 8);
    }

    internal static bool EqTextSpan(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && EqColor(a + 8, b + 8);

    // text-spans: 8 bytes, align 4
    internal static global::CuoModSdk.Types.TextSpans LiftTextSpans(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextSpans
        {
            Spans = LiftList18(p + 0),
        };
        return v;
    }

    internal static void LowerTextSpans(in global::CuoModSdk.Types.TextSpans v, byte* p)
    {
        LowerList18(v.Spans, p + 0);
    }

    internal static void FreeTextSpans(byte* p)
    {
        FreeList18(p + 0);
    }

    internal static bool EqTextSpans(byte* a, byte* b) =>
        EqList18(a + 0, b + 0);

    // text-wrap: 1 bytes, align 1
    internal static global::CuoModSdk.Types.TextWrap LiftTextWrap(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextWrap
        {
            Kind = (global::CuoModSdk.Types.TextWrapKind)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerTextWrap(in global::CuoModSdk.Types.TextWrap v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Kind;
    }

    internal static bool EqTextWrap(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // top-bar: 1 bytes, align 1
    internal static global::CuoModSdk.Types.TopBar LiftTopBar(byte* p)
    {
        var v = new global::CuoModSdk.Types.TopBar
        {
            Part = (global::CuoModSdk.Types.TopBarPart)(*(byte*)(p + 0)),
        };
        return v;
    }

    internal static void LowerTopBar(in global::CuoModSdk.Types.TopBar v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Part;
    }

    internal static bool EqTopBar(byte* a, byte* b) =>
        *(a + 0) == *(b + 0);

    // ui-tooltip: 16 bytes, align 4
    internal static global::CuoModSdk.Types.UiTooltip LiftUiTooltip(byte* p)
    {
        var v = new global::CuoModSdk.Types.UiTooltip
        {
            Text = TypedCodecs.ReadString(p + 0),
            MaxWidth = *(int*)(p + 8),
            Serial = *(uint*)(p + 12),
        };
        return v;
    }

    internal static void LowerUiTooltip(in global::CuoModSdk.Types.UiTooltip v, byte* p)
    {
        TypedCodecs.WriteString(v.Text, p + 0);
        *(int*)(p + 8) = v.MaxWidth;
        *(uint*)(p + 12) = v.Serial;
    }

    internal static void FreeUiTooltip(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqUiTooltip(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12);

    // mob-animation: 36 bytes, align 4
    internal static global::CuoModSdk.Types.MobAnimation LiftMobAnimation(byte* p)
    {
        var v = new global::CuoModSdk.Types.MobAnimation
        {
            Index = *(int*)(p + 0),
            FramesCount = *(int*)(p + 4),
            Interval = *(int*)(p + 8),
            RepeatMode = *(int*)(p + 12),
            RepeatModeCount = *(int*)(p + 16),
            Repeat = *(p + 20) != 0,
            IsFromServer = *(p + 21) != 0,
            ForwardDirection = *(p + 22) != 0,
            Action = *(p + 23),
            MountAction = *(p + 24),
            Direction = (global::CuoModSdk.Types.Direction)(*(byte*)(p + 25)),
            Time = *(float*)(p + 28),
            Run = *(p + 32) != 0,
        };
        return v;
    }

    internal static void LowerMobAnimation(in global::CuoModSdk.Types.MobAnimation v, byte* p)
    {
        *(int*)(p + 0) = v.Index;
        *(int*)(p + 4) = v.FramesCount;
        *(int*)(p + 8) = v.Interval;
        *(int*)(p + 12) = v.RepeatMode;
        *(int*)(p + 16) = v.RepeatModeCount;
        *(p + 20) = (byte)(v.Repeat ? 1 : 0);
        *(p + 21) = (byte)(v.IsFromServer ? 1 : 0);
        *(p + 22) = (byte)(v.ForwardDirection ? 1 : 0);
        *(p + 23) = v.Action;
        *(p + 24) = v.MountAction;
        *(byte*)(p + 25) = (byte)v.Direction;
        *(float*)(p + 28) = v.Time;
        *(p + 32) = (byte)(v.Run ? 1 : 0);
    }

    internal static bool EqMobAnimation(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && (*(a + 20) != 0) == (*(b + 20) != 0)
        && (*(a + 21) != 0) == (*(b + 21) != 0)
        && (*(a + 22) != 0) == (*(b + 22) != 0)
        && *(a + 23) == *(b + 23)
        && *(a + 24) == *(b + 24)
        && *(a + 25) == *(b + 25)
        && *(uint*)(a + 28) == *(uint*)(b + 28)
        && (*(a + 32) != 0) == (*(b + 32) != 0);

    // mob-step: 12 bytes, align 4
    internal static global::CuoModSdk.Types.MobStep LiftMobStep(byte* p)
    {
        var v = new global::CuoModSdk.Types.MobStep
        {
            X = *(int*)(p + 0),
            Y = *(int*)(p + 4),
            Z = *(sbyte*)(p + 8),
            Direction = (global::CuoModSdk.Types.Direction)(*(byte*)(p + 9)),
            Run = *(p + 10) != 0,
        };
        return v;
    }

    internal static void LowerMobStep(in global::CuoModSdk.Types.MobStep v, byte* p)
    {
        *(int*)(p + 0) = v.X;
        *(int*)(p + 4) = v.Y;
        *(sbyte*)(p + 8) = v.Z;
        *(byte*)(p + 9) = (byte)v.Direction;
        *(p + 10) = (byte)(v.Run ? 1 : 0);
    }

    internal static bool EqMobStep(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(a + 8) == *(b + 8)
        && *(a + 9) == *(b + 9)
        && (*(a + 10) != 0) == (*(b + 10) != 0);

    // mobile-steps: 16 bytes, align 4
    internal static global::CuoModSdk.Types.MobileSteps LiftMobileSteps(byte* p)
    {
        var v = new global::CuoModSdk.Types.MobileSteps
        {
            Index = *(int*)(p + 0),
            Time = *(float*)(p + 4),
            Steps = LiftList19(p + 8),
        };
        return v;
    }

    internal static void LowerMobileSteps(in global::CuoModSdk.Types.MobileSteps v, byte* p)
    {
        *(int*)(p + 0) = v.Index;
        *(float*)(p + 4) = v.Time;
        LowerList19(v.Steps, p + 8);
    }

    internal static void FreeMobileSteps(byte* p)
    {
        FreeList19(p + 8);
    }

    internal static bool EqMobileSteps(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && EqList19(a + 8, b + 8);

    // combat-book-window: 48 bytes, align 8
    internal static global::CuoModSdk.Types.CombatBookWindow LiftCombatBookWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.CombatBookWindow
        {
            Page = *(int*)(p + 0),
            SoundedPage = *(int*)(p + 4),
            PageCount = *(int*)(p + 8),
            DictPages = *(int*)(p + 12),
            AbilityCount = *(int*)(p + 16),
            Dirty = *(p + 20) != 0,
            Content = *(ulong*)(p + 24),
            Left = *(ulong*)(p + 32),
            Right = *(ulong*)(p + 40),
        };
        return v;
    }

    internal static void LowerCombatBookWindow(in global::CuoModSdk.Types.CombatBookWindow v, byte* p)
    {
        *(int*)(p + 0) = v.Page;
        *(int*)(p + 4) = v.SoundedPage;
        *(int*)(p + 8) = v.PageCount;
        *(int*)(p + 12) = v.DictPages;
        *(int*)(p + 16) = v.AbilityCount;
        *(p + 20) = (byte)(v.Dirty ? 1 : 0);
        *(ulong*)(p + 24) = v.Content;
        *(ulong*)(p + 32) = v.Left;
        *(ulong*)(p + 40) = v.Right;
    }

    internal static bool EqCombatBookWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && (*(a + 20) != 0) == (*(b + 20) != 0)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40);

    // house-design-window: 16 bytes, align 8
    internal static global::CuoModSdk.Types.HouseDesignWindow LiftHouseDesignWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.HouseDesignWindow
        {
            Content = *(ulong*)(p + 0),
            Serial = *(uint*)(p + 8),
        };
        return v;
    }

    internal static void LowerHouseDesignWindow(in global::CuoModSdk.Types.HouseDesignWindow v, byte* p)
    {
        *(ulong*)(p + 0) = v.Content;
        *(uint*)(p + 8) = v.Serial;
    }

    internal static bool EqHouseDesignWindow(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8);

    // journal-window: 112 bytes, align 8
    internal static global::CuoModSdk.Types.JournalWindow LiftJournalWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.JournalWindow
        {
            SpecialHeight = *(int*)(p + 0),
            Minimized = *(p + 4) != 0,
            DarkMode = *(p + 5) != 0,
            ShowSystem = *(p + 6) != 0,
            ShowObjects = *(p + 7) != 0,
            ShowClient = *(p + 8) != 0,
            ShowGuild = *(p + 9) != 0,
            BuiltRevision = *(int*)(p + 12),
            StyleEpoch = *(int*)(p + 16),
            BuiltStyleEpoch = *(int*)(p + 20),
            ListEntity = *(ulong*)(p + 24),
            FlagEntity = *(ulong*)(p + 32),
            TopEntity = *(ulong*)(p + 40),
            MidEntity = *(ulong*)(p + 48),
            BottomEntity = *(ulong*)(p + 56),
            TitleEntity = *(ulong*)(p + 64),
            MinimizeEntity = *(ulong*)(p + 72),
            DarkCheckEntity = *(ulong*)(p + 80),
            ExpanderEntity = *(ulong*)(p + 88),
            Width = *(float*)(p + 96),
            ListWidth = *(float*)(p + 100),
            ContentHeight = *(float*)(p + 104),
        };
        return v;
    }

    internal static void LowerJournalWindow(in global::CuoModSdk.Types.JournalWindow v, byte* p)
    {
        *(int*)(p + 0) = v.SpecialHeight;
        *(p + 4) = (byte)(v.Minimized ? 1 : 0);
        *(p + 5) = (byte)(v.DarkMode ? 1 : 0);
        *(p + 6) = (byte)(v.ShowSystem ? 1 : 0);
        *(p + 7) = (byte)(v.ShowObjects ? 1 : 0);
        *(p + 8) = (byte)(v.ShowClient ? 1 : 0);
        *(p + 9) = (byte)(v.ShowGuild ? 1 : 0);
        *(int*)(p + 12) = v.BuiltRevision;
        *(int*)(p + 16) = v.StyleEpoch;
        *(int*)(p + 20) = v.BuiltStyleEpoch;
        *(ulong*)(p + 24) = v.ListEntity;
        *(ulong*)(p + 32) = v.FlagEntity;
        *(ulong*)(p + 40) = v.TopEntity;
        *(ulong*)(p + 48) = v.MidEntity;
        *(ulong*)(p + 56) = v.BottomEntity;
        *(ulong*)(p + 64) = v.TitleEntity;
        *(ulong*)(p + 72) = v.MinimizeEntity;
        *(ulong*)(p + 80) = v.DarkCheckEntity;
        *(ulong*)(p + 88) = v.ExpanderEntity;
        *(float*)(p + 96) = v.Width;
        *(float*)(p + 100) = v.ListWidth;
        *(float*)(p + 104) = v.ContentHeight;
    }

    internal static bool EqJournalWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && (*(a + 5) != 0) == (*(b + 5) != 0)
        && (*(a + 6) != 0) == (*(b + 6) != 0)
        && (*(a + 7) != 0) == (*(b + 7) != 0)
        && (*(a + 8) != 0) == (*(b + 8) != 0)
        && (*(a + 9) != 0) == (*(b + 9) != 0)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40)
        && *(ulong*)(a + 48) == *(ulong*)(b + 48)
        && *(ulong*)(a + 56) == *(ulong*)(b + 56)
        && *(ulong*)(a + 64) == *(ulong*)(b + 64)
        && *(ulong*)(a + 72) == *(ulong*)(b + 72)
        && *(ulong*)(a + 80) == *(ulong*)(b + 80)
        && *(ulong*)(a + 88) == *(ulong*)(b + 88)
        && *(uint*)(a + 96) == *(uint*)(b + 96)
        && *(uint*)(a + 100) == *(uint*)(b + 100)
        && *(uint*)(a + 104) == *(uint*)(b + 104);

    // menu-gump-window: 8 bytes, align 4
    internal static global::CuoModSdk.Types.MenuGumpWindow LiftMenuGumpWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.MenuGumpWindow
        {
            Serial = *(uint*)(p + 0),
            ServerMenuId = *(ushort*)(p + 4),
            IsGray = *(p + 6) != 0,
            Responded = *(p + 7) != 0,
        };
        return v;
    }

    internal static void LowerMenuGumpWindow(in global::CuoModSdk.Types.MenuGumpWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(ushort*)(p + 4) = v.ServerMenuId;
        *(p + 6) = (byte)(v.IsGray ? 1 : 0);
        *(p + 7) = (byte)(v.Responded ? 1 : 0);
    }

    internal static bool EqMenuGumpWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && (*(a + 6) != 0) == (*(b + 6) != 0)
        && (*(a + 7) != 0) == (*(b + 7) != 0);

    // mini-map-window: 1 bytes, align 1
    internal static global::CuoModSdk.Types.MiniMapWindow LiftMiniMapWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.MiniMapWindow
        {
            UseLargeMap = *(p + 0) != 0,
        };
        return v;
    }

    internal static void LowerMiniMapWindow(in global::CuoModSdk.Types.MiniMapWindow v, byte* p)
    {
        *(p + 0) = (byte)(v.UseLargeMap ? 1 : 0);
    }

    internal static bool EqMiniMapWindow(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0);

    // paperdoll-window: 8 bytes, align 4
    internal static global::CuoModSdk.Types.PaperdollWindow LiftPaperdollWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.PaperdollWindow
        {
            Serial = *(uint*)(p + 0),
            IsPlayer = *(p + 4) != 0,
            CanLift = *(p + 5) != 0,
            Minimized = *(p + 6) != 0,
        };
        return v;
    }

    internal static void LowerPaperdollWindow(in global::CuoModSdk.Types.PaperdollWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(p + 4) = (byte)(v.IsPlayer ? 1 : 0);
        *(p + 5) = (byte)(v.CanLift ? 1 : 0);
        *(p + 6) = (byte)(v.Minimized ? 1 : 0);
    }

    internal static bool EqPaperdollWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && (*(a + 5) != 0) == (*(b + 5) != 0)
        && (*(a + 6) != 0) == (*(b + 6) != 0);

    // party-invite-window: 4 bytes, align 4
    internal static global::CuoModSdk.Types.PartyInviteWindow LiftPartyInviteWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.PartyInviteWindow
        {
            Inviter = *(uint*)(p + 0),
        };
        return v;
    }

    internal static void LowerPartyInviteWindow(in global::CuoModSdk.Types.PartyInviteWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Inviter;
    }

    internal static bool EqPartyInviteWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0);

    // party-manifest-window: 1 bytes, align 1
    internal static global::CuoModSdk.Types.PartyManifestWindow LiftPartyManifestWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.PartyManifestWindow
        {
            CanLoot = *(p + 0) != 0,
        };
        return v;
    }

    internal static void LowerPartyManifestWindow(in global::CuoModSdk.Types.PartyManifestWindow v, byte* p)
    {
        *(p + 0) = (byte)(v.CanLoot ? 1 : 0);
    }

    internal static bool EqPartyManifestWindow(byte* a, byte* b) =>
        (*(a + 0) != 0) == (*(b + 0) != 0);

    // profile-window: 64 bytes, align 8
    internal static global::CuoModSdk.Types.ProfileWindow LiftProfileWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.ProfileWindow
        {
            Serial = *(uint*)(p + 0),
            SpecialHeight = *(int*)(p + 4),
            Width = *(float*)(p + 8),
            MidEntity = *(ulong*)(p + 16),
            BottomEntity = *(ulong*)(p + 24),
            ExpanderEntity = *(ulong*)(p + 32),
            FooterEntity = *(ulong*)(p + 40),
            FooterOffsetFromBottom = *(int*)(p + 48),
            Minimized = *(p + 52) != 0,
            KnobEntity = *(ulong*)(p + 56),
        };
        return v;
    }

    internal static void LowerProfileWindow(in global::CuoModSdk.Types.ProfileWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(int*)(p + 4) = v.SpecialHeight;
        *(float*)(p + 8) = v.Width;
        *(ulong*)(p + 16) = v.MidEntity;
        *(ulong*)(p + 24) = v.BottomEntity;
        *(ulong*)(p + 32) = v.ExpanderEntity;
        *(ulong*)(p + 40) = v.FooterEntity;
        *(int*)(p + 48) = v.FooterOffsetFromBottom;
        *(p + 52) = (byte)(v.Minimized ? 1 : 0);
        *(ulong*)(p + 56) = v.KnobEntity;
    }

    internal static bool EqProfileWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(ulong*)(a + 16) == *(ulong*)(b + 16)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40)
        && *(uint*)(a + 48) == *(uint*)(b + 48)
        && (*(a + 52) != 0) == (*(b + 52) != 0)
        && *(ulong*)(a + 56) == *(ulong*)(b + 56);

    // racial-book-window: 48 bytes, align 8
    internal static global::CuoModSdk.Types.RacialBookWindow LiftRacialBookWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.RacialBookWindow
        {
            Page = *(int*)(p + 0),
            SoundedPage = *(int*)(p + 4),
            PageCount = *(int*)(p + 8),
            DictPages = *(int*)(p + 12),
            AbilityCount = *(int*)(p + 16),
            Race = (global::CuoModSdk.Types.RaceType)(*(byte*)(p + 20)),
            Dirty = *(p + 21) != 0,
            Content = *(ulong*)(p + 24),
            Left = *(ulong*)(p + 32),
            Right = *(ulong*)(p + 40),
        };
        return v;
    }

    internal static void LowerRacialBookWindow(in global::CuoModSdk.Types.RacialBookWindow v, byte* p)
    {
        *(int*)(p + 0) = v.Page;
        *(int*)(p + 4) = v.SoundedPage;
        *(int*)(p + 8) = v.PageCount;
        *(int*)(p + 12) = v.DictPages;
        *(int*)(p + 16) = v.AbilityCount;
        *(byte*)(p + 20) = (byte)v.Race;
        *(p + 21) = (byte)(v.Dirty ? 1 : 0);
        *(ulong*)(p + 24) = v.Content;
        *(ulong*)(p + 32) = v.Left;
        *(ulong*)(p + 40) = v.Right;
    }

    internal static bool EqRacialBookWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(a + 20) == *(b + 20)
        && (*(a + 21) != 0) == (*(b + 21) != 0)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40);

    // server-gump-closed-event: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ServerGumpClosedEvent LiftServerGumpClosedEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerGumpClosedEvent
        {
            Serial = *(uint*)(p + 0),
            GumpId = *(uint*)(p + 4),
        };
        return v;
    }

    internal static void LowerServerGumpClosedEvent(in global::CuoModSdk.Types.ServerGumpClosedEvent v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(uint*)(p + 4) = v.GumpId;
    }

    internal static bool EqServerGumpClosedEvent(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // server-gump-opened-event: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ServerGumpOpenedEvent LiftServerGumpOpenedEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerGumpOpenedEvent
        {
            Serial = *(uint*)(p + 0),
            GumpId = *(uint*)(p + 4),
        };
        return v;
    }

    internal static void LowerServerGumpOpenedEvent(in global::CuoModSdk.Types.ServerGumpOpenedEvent v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(uint*)(p + 4) = v.GumpId;
    }

    internal static bool EqServerGumpOpenedEvent(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // skills-window: 104 bytes, align 8
    internal static global::CuoModSdk.Types.SkillsWindow LiftSkillsWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.SkillsWindow
        {
            SpecialHeight = *(int*)(p + 0),
            Minimized = *(p + 4) != 0,
            ShowReal = *(p + 5) != 0,
            ShowCaps = *(p + 6) != 0,
            Dirty = *(p + 7) != 0,
            Width = *(int*)(p + 8),
            ListWidth = *(float*)(p + 12),
            ContentHeight = *(float*)(p + 16),
            ListEntity = *(ulong*)(p + 24),
            TopEntity = *(ulong*)(p + 32),
            MidEntity = *(ulong*)(p + 40),
            BottomEntity = *(ulong*)(p + 48),
            TitleEntity = *(ulong*)(p + 56),
            MinimizeEntity = *(ulong*)(p + 64),
            ExpanderEntity = *(ulong*)(p + 72),
            SumLabelEntity = *(ulong*)(p + 80),
            FlagEntity = *(ulong*)(p + 88),
            LastSum = *(float*)(p + 96),
        };
        return v;
    }

    internal static void LowerSkillsWindow(in global::CuoModSdk.Types.SkillsWindow v, byte* p)
    {
        *(int*)(p + 0) = v.SpecialHeight;
        *(p + 4) = (byte)(v.Minimized ? 1 : 0);
        *(p + 5) = (byte)(v.ShowReal ? 1 : 0);
        *(p + 6) = (byte)(v.ShowCaps ? 1 : 0);
        *(p + 7) = (byte)(v.Dirty ? 1 : 0);
        *(int*)(p + 8) = v.Width;
        *(float*)(p + 12) = v.ListWidth;
        *(float*)(p + 16) = v.ContentHeight;
        *(ulong*)(p + 24) = v.ListEntity;
        *(ulong*)(p + 32) = v.TopEntity;
        *(ulong*)(p + 40) = v.MidEntity;
        *(ulong*)(p + 48) = v.BottomEntity;
        *(ulong*)(p + 56) = v.TitleEntity;
        *(ulong*)(p + 64) = v.MinimizeEntity;
        *(ulong*)(p + 72) = v.ExpanderEntity;
        *(ulong*)(p + 80) = v.SumLabelEntity;
        *(ulong*)(p + 88) = v.FlagEntity;
        *(float*)(p + 96) = v.LastSum;
    }

    internal static bool EqSkillsWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && (*(a + 4) != 0) == (*(b + 4) != 0)
        && (*(a + 5) != 0) == (*(b + 5) != 0)
        && (*(a + 6) != 0) == (*(b + 6) != 0)
        && (*(a + 7) != 0) == (*(b + 7) != 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40)
        && *(ulong*)(a + 48) == *(ulong*)(b + 48)
        && *(ulong*)(a + 56) == *(ulong*)(b + 56)
        && *(ulong*)(a + 64) == *(ulong*)(b + 64)
        && *(ulong*)(a + 72) == *(ulong*)(b + 72)
        && *(ulong*)(a + 80) == *(ulong*)(b + 80)
        && *(ulong*)(a + 88) == *(ulong*)(b + 88)
        && *(uint*)(a + 96) == *(uint*)(b + 96);

    // spellbook-window: 64 bytes, align 8
    internal static global::CuoModSdk.Types.SpellbookWindow LiftSpellbookWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.SpellbookWindow
        {
            Serial = *(uint*)(p + 0),
            School = (global::CuoModSdk.Types.SpellBookType)(*(byte*)(p + 4)),
            Page = *(int*)(p + 8),
            SoundedPage = *(int*)(p + 12),
            PageCount = *(int*)(p + 16),
            BuiltRevision = *(int*)(p + 20),
            Dirty = *(p + 24) != 0,
            ContentEntity = *(ulong*)(p + 32),
            LeftCorner = *(ulong*)(p + 40),
            RightCorner = *(ulong*)(p + 48),
            Minimized = *(p + 56) != 0,
        };
        return v;
    }

    internal static void LowerSpellbookWindow(in global::CuoModSdk.Types.SpellbookWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(byte*)(p + 4) = (byte)v.School;
        *(int*)(p + 8) = v.Page;
        *(int*)(p + 12) = v.SoundedPage;
        *(int*)(p + 16) = v.PageCount;
        *(int*)(p + 20) = v.BuiltRevision;
        *(p + 24) = (byte)(v.Dirty ? 1 : 0);
        *(ulong*)(p + 32) = v.ContentEntity;
        *(ulong*)(p + 40) = v.LeftCorner;
        *(ulong*)(p + 48) = v.RightCorner;
        *(p + 56) = (byte)(v.Minimized ? 1 : 0);
    }

    internal static bool EqSpellbookWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(a + 4) == *(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && *(uint*)(a + 20) == *(uint*)(b + 20)
        && (*(a + 24) != 0) == (*(b + 24) != 0)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40)
        && *(ulong*)(a + 48) == *(ulong*)(b + 48)
        && (*(a + 56) != 0) == (*(b + 56) != 0);

    // split-menu-window: 80 bytes, align 8
    internal static global::CuoModSdk.Types.SplitMenuWindow LiftSplitMenuWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.SplitMenuWindow
        {
            Serial = *(uint*)(p + 0),
            MaxAmount = *(int*)(p + 4),
            Slider = *(ulong*)(p + 8),
            Text = *(ulong*)(p + 16),
            Ok = *(ulong*)(p + 24),
            LastSlider = *(int*)(p + 32),
            LastText = TypedCodecs.ReadString(p + 36),
            Graphic = *(ushort*)(p + 44),
            Hue = *(ushort*)(p + 46),
            SourceUiEntity = *(ulong*)(p + 48),
            SourceContainer = *(uint*)(p + 56),
            OriginalGraphic = *(ushort*)(p + 60),
            OriginalHue = *(ushort*)(p + 62),
            OriginalAmount = *(ushort*)(p + 64),
            OriginalX = *(ushort*)(p + 66),
            OriginalY = *(ushort*)(p + 68),
            OriginalZ = *(sbyte*)(p + 70),
            OriginalContainer = *(uint*)(p + 72),
            OriginalGridIndex = *(p + 76),
            OriginalFromSlot = *(p + 77) != 0,
        };
        return v;
    }

    internal static void LowerSplitMenuWindow(in global::CuoModSdk.Types.SplitMenuWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(int*)(p + 4) = v.MaxAmount;
        *(ulong*)(p + 8) = v.Slider;
        *(ulong*)(p + 16) = v.Text;
        *(ulong*)(p + 24) = v.Ok;
        *(int*)(p + 32) = v.LastSlider;
        TypedCodecs.WriteString(v.LastText, p + 36);
        *(ushort*)(p + 44) = v.Graphic;
        *(ushort*)(p + 46) = v.Hue;
        *(ulong*)(p + 48) = v.SourceUiEntity;
        *(uint*)(p + 56) = v.SourceContainer;
        *(ushort*)(p + 60) = v.OriginalGraphic;
        *(ushort*)(p + 62) = v.OriginalHue;
        *(ushort*)(p + 64) = v.OriginalAmount;
        *(ushort*)(p + 66) = v.OriginalX;
        *(ushort*)(p + 68) = v.OriginalY;
        *(sbyte*)(p + 70) = v.OriginalZ;
        *(uint*)(p + 72) = v.OriginalContainer;
        *(p + 76) = v.OriginalGridIndex;
        *(p + 77) = (byte)(v.OriginalFromSlot ? 1 : 0);
    }

    internal static void FreeSplitMenuWindow(byte* p)
    {
        TypedCodecs.FreeString(p + 36);
    }

    internal static bool EqSplitMenuWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(ulong*)(a + 8) == *(ulong*)(b + 8)
        && *(ulong*)(a + 16) == *(ulong*)(b + 16)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(uint*)(a + 32) == *(uint*)(b + 32)
        && TypedStrings.SameRecord(a + 36, b + 36)
        && *(ushort*)(a + 44) == *(ushort*)(b + 44)
        && *(ushort*)(a + 46) == *(ushort*)(b + 46)
        && *(ulong*)(a + 48) == *(ulong*)(b + 48)
        && *(uint*)(a + 56) == *(uint*)(b + 56)
        && *(ushort*)(a + 60) == *(ushort*)(b + 60)
        && *(ushort*)(a + 62) == *(ushort*)(b + 62)
        && *(ushort*)(a + 64) == *(ushort*)(b + 64)
        && *(ushort*)(a + 66) == *(ushort*)(b + 66)
        && *(ushort*)(a + 68) == *(ushort*)(b + 68)
        && *(a + 70) == *(b + 70)
        && *(uint*)(a + 72) == *(uint*)(b + 72)
        && *(a + 76) == *(b + 76)
        && (*(a + 77) != 0) == (*(b + 77) != 0);

    // tip-notice-window: 56 bytes, align 8
    internal static global::CuoModSdk.Types.TipNoticeWindow LiftTipNoticeWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.TipNoticeWindow
        {
            TipSerial = *(ushort*)(p + 0),
            SpecialHeight = *(int*)(p + 4),
            Width = *(float*)(p + 8),
            MidEntity = *(ulong*)(p + 16),
            BottomEntity = *(ulong*)(p + 24),
            ExpanderEntity = *(ulong*)(p + 32),
            PrevEntity = *(ulong*)(p + 40),
            NextEntity = *(ulong*)(p + 48),
        };
        return v;
    }

    internal static void LowerTipNoticeWindow(in global::CuoModSdk.Types.TipNoticeWindow v, byte* p)
    {
        *(ushort*)(p + 0) = v.TipSerial;
        *(int*)(p + 4) = v.SpecialHeight;
        *(float*)(p + 8) = v.Width;
        *(ulong*)(p + 16) = v.MidEntity;
        *(ulong*)(p + 24) = v.BottomEntity;
        *(ulong*)(p + 32) = v.ExpanderEntity;
        *(ulong*)(p + 40) = v.PrevEntity;
        *(ulong*)(p + 48) = v.NextEntity;
    }

    internal static bool EqTipNoticeWindow(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(ulong*)(a + 16) == *(ulong*)(b + 16)
        && *(ulong*)(a + 24) == *(ulong*)(b + 24)
        && *(ulong*)(a + 32) == *(ulong*)(b + 32)
        && *(ulong*)(a + 40) == *(ulong*)(b + 40)
        && *(ulong*)(a + 48) == *(ulong*)(b + 48);

    // trade-window: 16 bytes, align 4
    internal static global::CuoModSdk.Types.TradeWindow LiftTradeWindow(byte* p)
    {
        var v = new global::CuoModSdk.Types.TradeWindow
        {
            Serial = *(uint*)(p + 0),
            Id1 = *(uint*)(p + 4),
            Id2 = *(uint*)(p + 8),
            ImAccepting = *(p + 12) != 0,
            HeIsAccepting = *(p + 13) != 0,
            IsNew = *(p + 14) != 0,
        };
        return v;
    }

    internal static void LowerTradeWindow(in global::CuoModSdk.Types.TradeWindow v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(uint*)(p + 4) = v.Id1;
        *(uint*)(p + 8) = v.Id2;
        *(p + 12) = (byte)(v.ImAccepting ? 1 : 0);
        *(p + 13) = (byte)(v.HeIsAccepting ? 1 : 0);
        *(p + 14) = (byte)(v.IsNew ? 1 : 0);
    }

    internal static bool EqTradeWindow(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && (*(a + 12) != 0) == (*(b + 12) != 0)
        && (*(a + 13) != 0) == (*(b + 13) != 0)
        && (*(a + 14) != 0) == (*(b + 14) != 0);

    // mod-move-request: 3 bytes, align 1
    internal static global::CuoModSdk.Types.ModMoveRequest LiftModMoveRequest(byte* p)
    {
        var v = new global::CuoModSdk.Types.ModMoveRequest
        {
            Direction = (global::CuoModSdk.Types.Direction)(*(byte*)(p + 0)),
            Run = *(p + 1) != 0,
            Sequence = *(p + 2),
        };
        return v;
    }

    internal static void LowerModMoveRequest(in global::CuoModSdk.Types.ModMoveRequest v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Direction;
        *(p + 1) = (byte)(v.Run ? 1 : 0);
        *(p + 2) = v.Sequence;
    }

    internal static bool EqModMoveRequest(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && (*(a + 1) != 0) == (*(b + 1) != 0)
        && *(a + 2) == *(b + 2);

    // party-member: 12 bytes, align 4
    internal static global::CuoModSdk.Types.PartyMember LiftPartyMember(byte* p)
    {
        var v = new global::CuoModSdk.Types.PartyMember
        {
            Serial = *(uint*)(p + 0),
            Name = TypedCodecs.ReadString(p + 4),
        };
        return v;
    }

    internal static void LowerPartyMember(in global::CuoModSdk.Types.PartyMember v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        TypedCodecs.WriteString(v.Name, p + 4);
    }

    internal static void FreePartyMember(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
    }

    internal static bool EqPartyMember(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4);

    // party: 16 bytes, align 4
    internal static global::CuoModSdk.Types.Party LiftParty(byte* p)
    {
        var v = new global::CuoModSdk.Types.Party
        {
            Leader = *(uint*)(p + 0),
            Members = LiftList20(p + 4),
            InParty = *(p + 12) != 0,
            CanLoot = *(p + 13) != 0,
        };
        return v;
    }

    internal static void LowerParty(in global::CuoModSdk.Types.Party v, byte* p)
    {
        *(uint*)(p + 0) = v.Leader;
        LowerList20(v.Members, p + 4);
        *(p + 12) = (byte)(v.InParty ? 1 : 0);
        *(p + 13) = (byte)(v.CanLoot ? 1 : 0);
    }

    internal static void FreeParty(byte* p)
    {
        FreeList20(p + 4);
    }

    internal static bool EqParty(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && EqList20(a + 4, b + 4)
        && (*(a + 12) != 0) == (*(b + 12) != 0)
        && (*(a + 13) != 0) == (*(b + 13) != 0);

    // spellbook: 16 bytes, align 4
    internal static global::CuoModSdk.Types.Spellbook LiftSpellbook(byte* p)
    {
        var v = new global::CuoModSdk.Types.Spellbook
        {
            Serial = *(uint*)(p + 0),
            BookType = (global::CuoModSdk.Types.SpellBookType)(*(byte*)(p + 4)),
            Spells = LiftList21(p + 8),
        };
        return v;
    }

    internal static void LowerSpellbook(in global::CuoModSdk.Types.Spellbook v, byte* p)
    {
        *(uint*)(p + 0) = v.Serial;
        *(byte*)(p + 4) = (byte)v.BookType;
        LowerList21(v.Spells, p + 8);
    }

    internal static void FreeSpellbook(byte* p)
    {
        FreeList21(p + 8);
    }

    internal static bool EqSpellbook(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(a + 4) == *(b + 4)
        && EqList21(a + 8, b + 8);

    // spellbooks: 12 bytes, align 4
    internal static global::CuoModSdk.Types.Spellbooks LiftSpellbooks(byte* p)
    {
        var v = new global::CuoModSdk.Types.Spellbooks
        {
            Revision = *(int*)(p + 0),
            Books = LiftList22(p + 4),
        };
        return v;
    }

    internal static void LowerSpellbooks(in global::CuoModSdk.Types.Spellbooks v, byte* p)
    {
        *(int*)(p + 0) = v.Revision;
        LowerList22(v.Books, p + 4);
    }

    internal static void FreeSpellbooks(byte* p)
    {
        FreeList22(p + 4);
    }

    internal static bool EqSpellbooks(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && EqList22(a + 4, b + 4);

    // player-step: 8 bytes, align 2
    internal static global::CuoModSdk.Types.PlayerStep LiftPlayerStep(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerStep
        {
            Sequence = *(p + 0),
            Direction = (global::CuoModSdk.Types.Direction)(*(byte*)(p + 1)),
            X = *(ushort*)(p + 2),
            Y = *(ushort*)(p + 4),
            Z = *(sbyte*)(p + 6),
        };
        return v;
    }

    internal static void LowerPlayerStep(in global::CuoModSdk.Types.PlayerStep v, byte* p)
    {
        *(p + 0) = v.Sequence;
        *(byte*)(p + 1) = (byte)v.Direction;
        *(ushort*)(p + 2) = v.X;
        *(ushort*)(p + 4) = v.Y;
        *(sbyte*)(p + 6) = v.Z;
    }

    internal static bool EqPlayerStep(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(a + 1) == *(b + 1)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && *(a + 6) == *(b + 6);

    // player-steps: 20 bytes, align 4
    internal static global::CuoModSdk.Types.PlayerSteps LiftPlayerSteps(byte* p)
    {
        var v = new global::CuoModSdk.Types.PlayerSteps
        {
            LastStep = *(float*)(p + 0),
            Count = *(int*)(p + 4),
            Sequence = *(p + 8),
            ResyncSent = *(p + 9) != 0,
            Steps = LiftList23(p + 12),
        };
        return v;
    }

    internal static void LowerPlayerSteps(in global::CuoModSdk.Types.PlayerSteps v, byte* p)
    {
        *(float*)(p + 0) = v.LastStep;
        *(int*)(p + 4) = v.Count;
        *(p + 8) = v.Sequence;
        *(p + 9) = (byte)(v.ResyncSent ? 1 : 0);
        LowerList23(v.Steps, p + 12);
    }

    internal static void FreePlayerSteps(byte* p)
    {
        FreeList23(p + 12);
    }

    internal static bool EqPlayerSteps(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && *(a + 8) == *(b + 8)
        && (*(a + 9) != 0) == (*(b + 9) != 0)
        && EqList23(a + 12, b + 12);

    // char-info: 12 bytes, align 4
    internal static global::CuoModSdk.Types.CharInfo LiftCharInfo(byte* p)
    {
        var v = new global::CuoModSdk.Types.CharInfo
        {
            Name = TypedCodecs.ReadString(p + 0),
            Index = *(uint*)(p + 8),
        };
        return v;
    }

    internal static void LowerCharInfo(in global::CuoModSdk.Types.CharInfo v, byte* p)
    {
        TypedCodecs.WriteString(v.Name, p + 0);
        *(uint*)(p + 8) = v.Index;
    }

    internal static void FreeCharInfo(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqCharInfo(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8);

    // town-info: 36 bytes, align 4
    internal static global::CuoModSdk.Types.TownInfo LiftTownInfo(byte* p)
    {
        var v = new global::CuoModSdk.Types.TownInfo
        {
            Index = *(p + 0),
            Name = TypedCodecs.ReadString(p + 4),
            Building = TypedCodecs.ReadString(p + 12),
            X = *(ushort*)(p + 20),
            Y = *(ushort*)(p + 22),
            Z = *(sbyte*)(p + 24),
            Map = *(uint*)(p + 28),
            ClilocDescription = *(uint*)(p + 32),
        };
        return v;
    }

    internal static void LowerTownInfo(in global::CuoModSdk.Types.TownInfo v, byte* p)
    {
        *(p + 0) = v.Index;
        TypedCodecs.WriteString(v.Name, p + 4);
        TypedCodecs.WriteString(v.Building, p + 12);
        *(ushort*)(p + 20) = v.X;
        *(ushort*)(p + 22) = v.Y;
        *(sbyte*)(p + 24) = v.Z;
        *(uint*)(p + 28) = v.Map;
        *(uint*)(p + 32) = v.ClilocDescription;
    }

    internal static void FreeTownInfo(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
        TypedCodecs.FreeString(p + 12);
    }

    internal static bool EqTownInfo(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4)
        && TypedStrings.SameRecord(a + 12, b + 12)
        && *(ushort*)(a + 20) == *(ushort*)(b + 20)
        && *(ushort*)(a + 22) == *(ushort*)(b + 22)
        && *(a + 24) == *(b + 24)
        && *(uint*)(a + 28) == *(uint*)(b + 28)
        && *(uint*)(a + 32) == *(uint*)(b + 32);

    // character-selection: 16 bytes, align 4
    internal static global::CuoModSdk.Types.CharacterSelection LiftCharacterSelection(byte* p)
    {
        var v = new global::CuoModSdk.Types.CharacterSelection
        {
            Characters = LiftList24(p + 0),
            Towns = LiftList25(p + 8),
        };
        return v;
    }

    internal static void LowerCharacterSelection(in global::CuoModSdk.Types.CharacterSelection v, byte* p)
    {
        LowerList24(v.Characters, p + 0);
        LowerList25(v.Towns, p + 8);
    }

    internal static void FreeCharacterSelection(byte* p)
    {
        FreeList24(p + 0);
        FreeList25(p + 8);
    }

    internal static bool EqCharacterSelection(byte* a, byte* b) =>
        EqList24(a + 0, b + 0)
        && EqList25(a + 8, b + 8);

    // login-error-info: 8 bytes, align 4
    internal static global::CuoModSdk.Types.LoginErrorInfo LiftLoginErrorInfo(byte* p)
    {
        var v = new global::CuoModSdk.Types.LoginErrorInfo
        {
            ErrorMessage = TypedCodecs.ReadString(p + 0),
        };
        return v;
    }

    internal static void LowerLoginErrorInfo(in global::CuoModSdk.Types.LoginErrorInfo v, byte* p)
    {
        TypedCodecs.WriteString(v.ErrorMessage, p + 0);
    }

    internal static void FreeLoginErrorInfo(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqLoginErrorInfo(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0);

    // login-errors-info-event: 8 bytes, align 4
    internal static global::CuoModSdk.Types.LoginErrorsInfoEvent LiftLoginErrorsInfoEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.LoginErrorsInfoEvent
        {
            Error = LiftLoginErrorInfo(p + 0),
        };
        return v;
    }

    internal static void LowerLoginErrorsInfoEvent(in global::CuoModSdk.Types.LoginErrorsInfoEvent v, byte* p)
    {
        LowerLoginErrorInfo(v.Error, p + 0);
    }

    internal static void FreeLoginErrorsInfoEvent(byte* p)
    {
        FreeLoginErrorInfo(p + 0);
    }

    internal static bool EqLoginErrorsInfoEvent(byte* a, byte* b) =>
        EqLoginErrorInfo(a + 0, b + 0);

    // server-info: 20 bytes, align 4
    internal static global::CuoModSdk.Types.ServerInfo LiftServerInfo(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerInfo
        {
            Index = *(int*)(p + 0),
            Name = TypedCodecs.ReadString(p + 4),
            PercentFull = *(p + 12),
            TimeZone = *(p + 13),
            Ip = *(uint*)(p + 16),
        };
        return v;
    }

    internal static void LowerServerInfo(in global::CuoModSdk.Types.ServerInfo v, byte* p)
    {
        *(int*)(p + 0) = v.Index;
        TypedCodecs.WriteString(v.Name, p + 4);
        *(p + 12) = v.PercentFull;
        *(p + 13) = v.TimeZone;
        *(uint*)(p + 16) = v.Ip;
    }

    internal static void FreeServerInfo(byte* p)
    {
        TypedCodecs.FreeString(p + 4);
    }

    internal static bool EqServerInfo(byte* a, byte* b) =>
        *(uint*)(a + 0) == *(uint*)(b + 0)
        && TypedStrings.SameRecord(a + 4, b + 4)
        && *(a + 12) == *(b + 12)
        && *(a + 13) == *(b + 13)
        && *(uint*)(a + 16) == *(uint*)(b + 16);

    // server-selection-info-event: 8 bytes, align 4
    internal static global::CuoModSdk.Types.ServerSelectionInfoEvent LiftServerSelectionInfoEvent(byte* p)
    {
        var v = new global::CuoModSdk.Types.ServerSelectionInfoEvent
        {
            Servers = LiftList26(p + 0),
        };
        return v;
    }

    internal static void LowerServerSelectionInfoEvent(in global::CuoModSdk.Types.ServerSelectionInfoEvent v, byte* p)
    {
        LowerList26(v.Servers, p + 0);
    }

    internal static void FreeServerSelectionInfoEvent(byte* p)
    {
        FreeList26(p + 0);
    }

    internal static bool EqServerSelectionInfoEvent(byte* a, byte* b) =>
        EqList26(a + 0, b + 0);

    // clipboard: 24 bytes, align 8
    internal static global::CuoModSdk.Types.Clipboard LiftClipboard(byte* p)
    {
        var v = new global::CuoModSdk.Types.Clipboard
        {
            Entity = *(ulong*)(p + 0),
            Action = *(int*)(p + 8),
            Text = TypedCodecs.ReadString(p + 12),
        };
        return v;
    }

    internal static void LowerClipboard(in global::CuoModSdk.Types.Clipboard v, byte* p)
    {
        *(ulong*)(p + 0) = v.Entity;
        *(int*)(p + 8) = v.Action;
        TypedCodecs.WriteString(v.Text, p + 12);
    }

    internal static void FreeClipboard(byte* p)
    {
        TypedCodecs.FreeString(p + 12);
    }

    internal static bool EqClipboard(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && TypedStrings.SameRecord(a + 12, b + 12);

    // input-focus: 8 bytes, align 8
    internal static global::CuoModSdk.Types.InputFocus LiftInputFocus(byte* p)
    {
        var v = new global::CuoModSdk.Types.InputFocus
        {
            Entity = *(ulong*)(p + 0),
        };
        return v;
    }

    internal static void LowerInputFocus(in global::CuoModSdk.Types.InputFocus v, byte* p)
    {
        *(ulong*)(p + 0) = v.Entity;
    }

    internal static bool EqInputFocus(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0);

    // grid-placement: 12 bytes, align 2
    internal static global::CuoModSdk.Types.GridPlacement LiftGridPlacement(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridPlacement
        {
            ColumnStart = *(short*)(p + 0),
            ColumnSpan = *(ushort*)(p + 2),
            RowStart = *(short*)(p + 4),
            RowSpan = *(ushort*)(p + 6),
            ColumnEnd = *(short*)(p + 8),
            RowEnd = *(short*)(p + 10),
        };
        return v;
    }

    internal static void LowerGridPlacement(in global::CuoModSdk.Types.GridPlacement v, byte* p)
    {
        *(short*)(p + 0) = v.ColumnStart;
        *(ushort*)(p + 2) = v.ColumnSpan;
        *(short*)(p + 4) = v.RowStart;
        *(ushort*)(p + 6) = v.RowSpan;
        *(short*)(p + 8) = v.ColumnEnd;
        *(short*)(p + 10) = v.RowEnd;
    }

    internal static bool EqGridPlacement(byte* a, byte* b) =>
        *(ushort*)(a + 0) == *(ushort*)(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && *(ushort*)(a + 4) == *(ushort*)(b + 4)
        && *(ushort*)(a + 6) == *(ushort*)(b + 6)
        && *(ushort*)(a + 8) == *(ushort*)(b + 8)
        && *(ushort*)(a + 10) == *(ushort*)(b + 10);

    // grid-placement-names: 32 bytes, align 4
    internal static global::CuoModSdk.Types.GridPlacementNames LiftGridPlacementNames(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridPlacementNames
        {
            ColumnStart = TypedCodecs.ReadString(p + 0),
            ColumnEnd = TypedCodecs.ReadString(p + 8),
            RowStart = TypedCodecs.ReadString(p + 16),
            RowEnd = TypedCodecs.ReadString(p + 24),
        };
        return v;
    }

    internal static void LowerGridPlacementNames(in global::CuoModSdk.Types.GridPlacementNames v, byte* p)
    {
        TypedCodecs.WriteString(v.ColumnStart, p + 0);
        TypedCodecs.WriteString(v.ColumnEnd, p + 8);
        TypedCodecs.WriteString(v.RowStart, p + 16);
        TypedCodecs.WriteString(v.RowEnd, p + 24);
    }

    internal static void FreeGridPlacementNames(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
        TypedCodecs.FreeString(p + 8);
        TypedCodecs.FreeString(p + 16);
        TypedCodecs.FreeString(p + 24);
    }

    internal static bool EqGridPlacementNames(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && TypedStrings.SameRecord(a + 8, b + 8)
        && TypedStrings.SameRecord(a + 16, b + 16)
        && TypedStrings.SameRecord(a + 24, b + 24);

    // grid-breadth: 8 bytes, align 4
    internal static global::CuoModSdk.Types.GridBreadth LiftGridBreadth(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridBreadth
        {
            Kind = (global::CuoModSdk.Types.GridBreadthKind)(*(byte*)(p + 0)),
            Value = *(float*)(p + 4),
        };
        return v;
    }

    internal static void LowerGridBreadth(in global::CuoModSdk.Types.GridBreadth v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Kind;
        *(float*)(p + 4) = v.Value;
    }

    internal static bool EqGridBreadth(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4);

    // grid-track: 32 bytes, align 4
    internal static global::CuoModSdk.Types.GridTrack LiftGridTrack(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridTrack
        {
            Kind = (global::CuoModSdk.Types.GridTrackKind)(*(byte*)(p + 0)),
            Value = *(float*)(p + 4),
            Min = LiftGridBreadth(p + 8),
            Max = LiftGridBreadth(p + 16),
            FitLimit = LiftVal(p + 24),
        };
        return v;
    }

    internal static void LowerGridTrack(in global::CuoModSdk.Types.GridTrack v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Kind;
        *(float*)(p + 4) = v.Value;
        LowerGridBreadth(v.Min, p + 8);
        LowerGridBreadth(v.Max, p + 16);
        LowerVal(v.FitLimit, p + 24);
    }

    internal static bool EqGridTrack(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(uint*)(a + 4) == *(uint*)(b + 4)
        && EqGridBreadth(a + 8, b + 8)
        && EqGridBreadth(a + 16, b + 16)
        && EqVal(a + 24, b + 24);

    // grid-line-names: 8 bytes, align 4
    internal static global::CuoModSdk.Types.GridLineNames LiftGridLineNames(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridLineNames
        {
            Names = LiftList28(p + 0),
        };
        return v;
    }

    internal static void LowerGridLineNames(in global::CuoModSdk.Types.GridLineNames v, byte* p)
    {
        LowerList28(v.Names, p + 0);
    }

    internal static void FreeGridLineNames(byte* p)
    {
        FreeList28(p + 0);
    }

    internal static bool EqGridLineNames(byte* a, byte* b) =>
        EqList28(a + 0, b + 0);

    // grid-repeat: 20 bytes, align 4
    internal static global::CuoModSdk.Types.GridRepeat LiftGridRepeat(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridRepeat
        {
            Kind = (global::CuoModSdk.Types.GridRepeatKind)(*(byte*)(p + 0)),
            Count = *(ushort*)(p + 2),
            Tracks = LiftList27(p + 4),
            LineNames = LiftList29(p + 12),
        };
        return v;
    }

    internal static void LowerGridRepeat(in global::CuoModSdk.Types.GridRepeat v, byte* p)
    {
        *(byte*)(p + 0) = (byte)v.Kind;
        *(ushort*)(p + 2) = v.Count;
        LowerList27(v.Tracks, p + 4);
        LowerList29(v.LineNames, p + 12);
    }

    internal static void FreeGridRepeat(byte* p)
    {
        FreeList27(p + 4);
        FreeList29(p + 12);
    }

    internal static bool EqGridRepeat(byte* a, byte* b) =>
        *(a + 0) == *(b + 0)
        && *(ushort*)(a + 2) == *(ushort*)(b + 2)
        && EqList27(a + 4, b + 4)
        && EqList29(a + 12, b + 12);

    // grid-template-track: 56 bytes, align 4
    internal static global::CuoModSdk.Types.GridTemplateTrack LiftGridTemplateTrack(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridTemplateTrack
        {
            Track = LiftGridTrack(p + 0),
            Repeat = LiftOption8(p + 32),
        };
        return v;
    }

    internal static void LowerGridTemplateTrack(in global::CuoModSdk.Types.GridTemplateTrack v, byte* p)
    {
        LowerGridTrack(v.Track, p + 0);
        LowerOption8(v.Repeat, p + 32);
    }

    internal static void FreeGridTemplateTrack(byte* p)
    {
        FreeOption8(p + 32);
    }

    internal static bool EqGridTemplateTrack(byte* a, byte* b) =>
        EqGridTrack(a + 0, b + 0)
        && EqOption8(a + 32, b + 32);

    // grid-area: 16 bytes, align 4
    internal static global::CuoModSdk.Types.GridArea LiftGridArea(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridArea
        {
            Name = TypedCodecs.ReadString(p + 0),
            RowStart = *(ushort*)(p + 8),
            RowEnd = *(ushort*)(p + 10),
            ColumnStart = *(ushort*)(p + 12),
            ColumnEnd = *(ushort*)(p + 14),
        };
        return v;
    }

    internal static void LowerGridArea(in global::CuoModSdk.Types.GridArea v, byte* p)
    {
        TypedCodecs.WriteString(v.Name, p + 0);
        *(ushort*)(p + 8) = v.RowStart;
        *(ushort*)(p + 10) = v.RowEnd;
        *(ushort*)(p + 12) = v.ColumnStart;
        *(ushort*)(p + 14) = v.ColumnEnd;
    }

    internal static void FreeGridArea(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqGridArea(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && *(ushort*)(a + 8) == *(ushort*)(b + 8)
        && *(ushort*)(a + 10) == *(ushort*)(b + 10)
        && *(ushort*)(a + 12) == *(ushort*)(b + 12)
        && *(ushort*)(a + 14) == *(ushort*)(b + 14);

    // grid-template: 60 bytes, align 4
    internal static global::CuoModSdk.Types.GridTemplate LiftGridTemplate(byte* p)
    {
        var v = new global::CuoModSdk.Types.GridTemplate
        {
            Columns = LiftList30(p + 0),
            Rows = LiftList31(p + 8),
            AutoRows = LiftList32(p + 16),
            AutoColumns = LiftList33(p + 24),
            AutoFlow = (global::CuoModSdk.Types.GridAutoFlow)(*(byte*)(p + 32)),
            Areas = LiftList34(p + 36),
            ColumnNames = LiftList35(p + 44),
            RowNames = LiftList36(p + 52),
        };
        return v;
    }

    internal static void LowerGridTemplate(in global::CuoModSdk.Types.GridTemplate v, byte* p)
    {
        LowerList30(v.Columns, p + 0);
        LowerList31(v.Rows, p + 8);
        LowerList32(v.AutoRows, p + 16);
        LowerList33(v.AutoColumns, p + 24);
        *(byte*)(p + 32) = (byte)v.AutoFlow;
        LowerList34(v.Areas, p + 36);
        LowerList35(v.ColumnNames, p + 44);
        LowerList36(v.RowNames, p + 52);
    }

    internal static void FreeGridTemplate(byte* p)
    {
        FreeList30(p + 0);
        FreeList31(p + 8);
        FreeList32(p + 16);
        FreeList33(p + 24);
        FreeList34(p + 36);
        FreeList35(p + 44);
        FreeList36(p + 52);
    }

    internal static bool EqGridTemplate(byte* a, byte* b) =>
        EqList30(a + 0, b + 0)
        && EqList31(a + 8, b + 8)
        && EqList32(a + 16, b + 16)
        && EqList33(a + 24, b + 24)
        && *(a + 32) == *(b + 32)
        && EqList34(a + 36, b + 36)
        && EqList35(a + 44, b + 44)
        && EqList36(a + 52, b + 52);

    // text-completion: 40 bytes, align 8
    internal static global::CuoModSdk.Types.TextCompletion LiftTextCompletion(byte* p)
    {
        var v = new global::CuoModSdk.Types.TextCompletion
        {
            Entity = *(ulong*)(p + 0),
            Prefix = TypedCodecs.ReadString(p + 8),
            Items = LiftList37(p + 16),
            Selected = *(int*)(p + 24),
            Pick = p[28] != 0 ? *(uint*)(p + 32) : null,
        };
        return v;
    }

    internal static void LowerTextCompletion(in global::CuoModSdk.Types.TextCompletion v, byte* p)
    {
        *(ulong*)(p + 0) = v.Entity;
        TypedCodecs.WriteString(v.Prefix, p + 8);
        LowerList37(v.Items, p + 16);
        *(int*)(p + 24) = v.Selected;
        p[28] = (byte)(v.Pick.HasValue ? 1 : 0);
        *(uint*)(p + 32) = v.Pick ?? 0;
    }

    internal static void FreeTextCompletion(byte* p)
    {
        TypedCodecs.FreeString(p + 8);
        FreeList37(p + 16);
    }

    internal static bool EqTextCompletion(byte* a, byte* b) =>
        *(ulong*)(a + 0) == *(ulong*)(b + 0)
        && TypedStrings.SameRecord(a + 8, b + 8)
        && EqList37(a + 16, b + 16)
        && *(uint*)(a + 24) == *(uint*)(b + 24)
        && (a[28] != 0) == (b[28] != 0) && (a[28] == 0 || *(uint*)(a + 32) == *(uint*)(b + 32));

    // world-map-marker: 40 bytes, align 4
    internal static global::CuoModSdk.Types.WorldMapMarker LiftWorldMapMarker(byte* p)
    {
        var v = new global::CuoModSdk.Types.WorldMapMarker
        {
            Name = TypedCodecs.ReadString(p + 0),
            X = *(int*)(p + 8),
            Y = *(int*)(p + 12),
            Map = *(int*)(p + 16),
            Color = LiftColor(p + 20),
            NameHue = *(ushort*)(p + 36),
        };
        return v;
    }

    internal static void LowerWorldMapMarker(in global::CuoModSdk.Types.WorldMapMarker v, byte* p)
    {
        TypedCodecs.WriteString(v.Name, p + 0);
        *(int*)(p + 8) = v.X;
        *(int*)(p + 12) = v.Y;
        *(int*)(p + 16) = v.Map;
        LowerColor(v.Color, p + 20);
        *(ushort*)(p + 36) = v.NameHue;
    }

    internal static void FreeWorldMapMarker(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqWorldMapMarker(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0)
        && *(uint*)(a + 8) == *(uint*)(b + 8)
        && *(uint*)(a + 12) == *(uint*)(b + 12)
        && *(uint*)(a + 16) == *(uint*)(b + 16)
        && EqColor(a + 20, b + 20)
        && *(ushort*)(a + 36) == *(ushort*)(b + 36);

    // world-map-self-label: 8 bytes, align 4
    internal static global::CuoModSdk.Types.WorldMapSelfLabel LiftWorldMapSelfLabel(byte* p)
    {
        var v = new global::CuoModSdk.Types.WorldMapSelfLabel
        {
            Name = TypedCodecs.ReadString(p + 0),
        };
        return v;
    }

    internal static void LowerWorldMapSelfLabel(in global::CuoModSdk.Types.WorldMapSelfLabel v, byte* p)
    {
        TypedCodecs.WriteString(v.Name, p + 0);
    }

    internal static void FreeWorldMapSelfLabel(byte* p)
    {
        TypedCodecs.FreeString(p + 0);
    }

    internal static bool EqWorldMapSelfLabel(byte* a, byte* b) =>
        TypedStrings.SameRecord(a + 0, b + 0);

    internal static global::CuoModSdk.Types.Key[] LiftList0(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.Key[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftKey(items + i * 16);
        return v;
    }

    internal static void LowerList0(global::CuoModSdk.Types.Key[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 16, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerKey(e, items + i * 16);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList0(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeKey(items + i * 16);
        NativeMemory.Free(items);
    }

    internal static bool EqList0(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqKey(x + i * 16, y + i * 16)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.Key[] LiftList1(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.Key[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftKey(items + i * 16);
        return v;
    }

    internal static void LowerList1(global::CuoModSdk.Types.Key[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 16, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerKey(e, items + i * 16);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList1(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeKey(items + i * 16);
        NativeMemory.Free(items);
    }

    internal static bool EqList1(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqKey(x + i * 16, y + i * 16)))
                return false;
        return true;
    }

    internal static uint[] LiftList2(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new uint[len];
        for (var i = 0; i < len; i++)
            v[i] = *(uint*)(items + i * 4);
        return v;
    }

    internal static void LowerList2(uint[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 4, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            *(uint*)(items + i * 4) = e;
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList2(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList2(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(*(uint*)(x + i * 4) == *(uint*)(y + i * 4)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.OplLine[] LiftList3(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.OplLine[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftOplLine(items + i * 20);
        return v;
    }

    internal static void LowerList3(global::CuoModSdk.Types.OplLine[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 20, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerOplLine(e, items + i * 20);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList3(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeOplLine(items + i * 20);
        NativeMemory.Free(items);
    }

    internal static bool EqList3(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqOplLine(x + i * 20, y + i * 20)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ContainerPosition[] LiftList4(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ContainerPosition[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftContainerPosition(items + i * 12);
        return v;
    }

    internal static void LowerList4(global::CuoModSdk.Types.ContainerPosition[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerContainerPosition(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList4(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList4(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqContainerPosition(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ContextMenuEntry[] LiftList5(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ContextMenuEntry[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftContextMenuEntry(items + i * 20);
        return v;
    }

    internal static void LowerList5(global::CuoModSdk.Types.ContextMenuEntry[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 20, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerContextMenuEntry(e, items + i * 20);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList5(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeContextMenuEntry(items + i * 20);
        NativeMemory.Free(items);
    }

    internal static bool EqList5(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqContextMenuEntry(x + i * 20, y + i * 20)))
                return false;
        return true;
    }

    internal static string[] LiftList6(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new string[len];
        for (var i = 0; i < len; i++)
            v[i] = TypedCodecs.ReadString(items + i * 8);
        return v;
    }

    internal static void LowerList6(string[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            TypedCodecs.WriteString(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList6(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            TypedCodecs.FreeString(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList6(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(TypedStrings.SameRecord(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static string[] LiftList7(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new string[len];
        for (var i = 0; i < len; i++)
            v[i] = TypedCodecs.ReadString(items + i * 8);
        return v;
    }

    internal static void LowerList7(string[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            TypedCodecs.WriteString(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList7(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            TypedCodecs.FreeString(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList7(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(TypedStrings.SameRecord(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ServerGumpButton[] LiftList8(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ServerGumpButton[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftServerGumpButton(items + i * 20);
        return v;
    }

    internal static void LowerList8(global::CuoModSdk.Types.ServerGumpButton[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 20, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerServerGumpButton(e, items + i * 20);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList8(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList8(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqServerGumpButton(x + i * 20, y + i * 20)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ServerGumpTextEntry[] LiftList9(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ServerGumpTextEntry[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftServerGumpTextEntry(items + i * 12);
        return v;
    }

    internal static void LowerList9(global::CuoModSdk.Types.ServerGumpTextEntry[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerServerGumpTextEntry(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList9(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeServerGumpTextEntry(items + i * 12);
        NativeMemory.Free(items);
    }

    internal static bool EqList9(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqServerGumpTextEntry(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ServerGumpSwitch[] LiftList10(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ServerGumpSwitch[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftServerGumpSwitch(items + i * 12);
        return v;
    }

    internal static void LowerList10(global::CuoModSdk.Types.ServerGumpSwitch[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerServerGumpSwitch(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList10(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList10(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqServerGumpSwitch(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.HostHotkey[] LiftList11(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.HostHotkey[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftHostHotkey(items + i * 24);
        return v;
    }

    internal static void LowerList11(global::CuoModSdk.Types.HostHotkey[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 24, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerHostHotkey(e, items + i * 24);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList11(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeHostHotkey(items + i * 24);
        NativeMemory.Free(items);
    }

    internal static bool EqList11(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqHostHotkey(x + i * 24, y + i * 24)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ModHotkeyBinding[] LiftList12(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ModHotkeyBinding[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftModHotkeyBinding(items + i * 32);
        return v;
    }

    internal static void LowerList12(global::CuoModSdk.Types.ModHotkeyBinding[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 32, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerModHotkeyBinding(e, items + i * 32);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList12(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeModHotkeyBinding(items + i * 32);
        NativeMemory.Free(items);
    }

    internal static bool EqList12(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqModHotkeyBinding(x + i * 32, y + i * 32)))
                return false;
        return true;
    }

    internal static string[] LiftList13(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new string[len];
        for (var i = 0; i < len; i++)
            v[i] = TypedCodecs.ReadString(items + i * 8);
        return v;
    }

    internal static void LowerList13(string[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            TypedCodecs.WriteString(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList13(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            TypedCodecs.FreeString(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList13(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(TypedStrings.SameRecord(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ModOption[] LiftList14(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ModOption[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftModOption(items + i * 60);
        return v;
    }

    internal static void LowerList14(global::CuoModSdk.Types.ModOption[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 60, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerModOption(e, items + i * 60);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList14(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeModOption(items + i * 60);
        NativeMemory.Free(items);
    }

    internal static bool EqList14(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqModOption(x + i * 60, y + i * 60)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ModOptionValue[] LiftList15(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ModOptionValue[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftModOptionValue(items + i * 12);
        return v;
    }

    internal static void LowerList15(global::CuoModSdk.Types.ModOptionValue[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerModOptionValue(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList15(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeModOptionValue(items + i * 12);
        NativeMemory.Free(items);
    }

    internal static bool EqList15(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqModOptionValue(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.PlayerBuff[] LiftList16(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.PlayerBuff[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftPlayerBuff(items + i * 20);
        return v;
    }

    internal static void LowerList16(global::CuoModSdk.Types.PlayerBuff[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 20, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerPlayerBuff(e, items + i * 20);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList16(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreePlayerBuff(items + i * 20);
        NativeMemory.Free(items);
    }

    internal static bool EqList16(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqPlayerBuff(x + i * 20, y + i * 20)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.PlayerSkill[] LiftList17(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.PlayerSkill[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftPlayerSkill(items + i * 12);
        return v;
    }

    internal static void LowerList17(global::CuoModSdk.Types.PlayerSkill[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerPlayerSkill(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList17(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList17(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqPlayerSkill(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.TextSpan[] LiftList18(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.TextSpan[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftTextSpan(items + i * 24);
        return v;
    }

    internal static void LowerList18(global::CuoModSdk.Types.TextSpan[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 24, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerTextSpan(e, items + i * 24);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList18(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList18(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqTextSpan(x + i * 24, y + i * 24)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.MobStep[] LiftList19(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.MobStep[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftMobStep(items + i * 12);
        return v;
    }

    internal static void LowerList19(global::CuoModSdk.Types.MobStep[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerMobStep(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList19(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList19(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqMobStep(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.PartyMember[] LiftList20(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.PartyMember[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftPartyMember(items + i * 12);
        return v;
    }

    internal static void LowerList20(global::CuoModSdk.Types.PartyMember[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerPartyMember(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList20(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreePartyMember(items + i * 12);
        NativeMemory.Free(items);
    }

    internal static bool EqList20(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqPartyMember(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static int[] LiftList21(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new int[len];
        for (var i = 0; i < len; i++)
            v[i] = *(int*)(items + i * 4);
        return v;
    }

    internal static void LowerList21(int[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 4, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            *(int*)(items + i * 4) = e;
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList21(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList21(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(*(uint*)(x + i * 4) == *(uint*)(y + i * 4)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.Spellbook[] LiftList22(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.Spellbook[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftSpellbook(items + i * 16);
        return v;
    }

    internal static void LowerList22(global::CuoModSdk.Types.Spellbook[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 16, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerSpellbook(e, items + i * 16);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList22(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeSpellbook(items + i * 16);
        NativeMemory.Free(items);
    }

    internal static bool EqList22(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqSpellbook(x + i * 16, y + i * 16)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.PlayerStep[] LiftList23(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.PlayerStep[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftPlayerStep(items + i * 8);
        return v;
    }

    internal static void LowerList23(global::CuoModSdk.Types.PlayerStep[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 2);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerPlayerStep(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList23(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList23(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqPlayerStep(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.CharInfo[] LiftList24(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.CharInfo[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftCharInfo(items + i * 12);
        return v;
    }

    internal static void LowerList24(global::CuoModSdk.Types.CharInfo[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 12, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerCharInfo(e, items + i * 12);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList24(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeCharInfo(items + i * 12);
        NativeMemory.Free(items);
    }

    internal static bool EqList24(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqCharInfo(x + i * 12, y + i * 12)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.TownInfo[] LiftList25(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.TownInfo[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftTownInfo(items + i * 36);
        return v;
    }

    internal static void LowerList25(global::CuoModSdk.Types.TownInfo[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 36, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerTownInfo(e, items + i * 36);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList25(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeTownInfo(items + i * 36);
        NativeMemory.Free(items);
    }

    internal static bool EqList25(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqTownInfo(x + i * 36, y + i * 36)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.ServerInfo[] LiftList26(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.ServerInfo[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftServerInfo(items + i * 20);
        return v;
    }

    internal static void LowerList26(global::CuoModSdk.Types.ServerInfo[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 20, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerServerInfo(e, items + i * 20);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList26(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeServerInfo(items + i * 20);
        NativeMemory.Free(items);
    }

    internal static bool EqList26(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqServerInfo(x + i * 20, y + i * 20)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridTrack[] LiftList27(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridTrack[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridTrack(items + i * 32);
        return v;
    }

    internal static void LowerList27(global::CuoModSdk.Types.GridTrack[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 32, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridTrack(e, items + i * 32);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList27(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList27(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridTrack(x + i * 32, y + i * 32)))
                return false;
        return true;
    }

    internal static string[] LiftList28(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new string[len];
        for (var i = 0; i < len; i++)
            v[i] = TypedCodecs.ReadString(items + i * 8);
        return v;
    }

    internal static void LowerList28(string[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            TypedCodecs.WriteString(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList28(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            TypedCodecs.FreeString(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList28(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(TypedStrings.SameRecord(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridLineNames[] LiftList29(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridLineNames[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridLineNames(items + i * 8);
        return v;
    }

    internal static void LowerList29(global::CuoModSdk.Types.GridLineNames[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridLineNames(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList29(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeGridLineNames(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList29(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridLineNames(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridTemplateTrack[] LiftList30(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridTemplateTrack[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridTemplateTrack(items + i * 56);
        return v;
    }

    internal static void LowerList30(global::CuoModSdk.Types.GridTemplateTrack[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 56, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridTemplateTrack(e, items + i * 56);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList30(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeGridTemplateTrack(items + i * 56);
        NativeMemory.Free(items);
    }

    internal static bool EqList30(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridTemplateTrack(x + i * 56, y + i * 56)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridTemplateTrack[] LiftList31(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridTemplateTrack[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridTemplateTrack(items + i * 56);
        return v;
    }

    internal static void LowerList31(global::CuoModSdk.Types.GridTemplateTrack[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 56, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridTemplateTrack(e, items + i * 56);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList31(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeGridTemplateTrack(items + i * 56);
        NativeMemory.Free(items);
    }

    internal static bool EqList31(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridTemplateTrack(x + i * 56, y + i * 56)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridTrack[] LiftList32(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridTrack[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridTrack(items + i * 32);
        return v;
    }

    internal static void LowerList32(global::CuoModSdk.Types.GridTrack[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 32, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridTrack(e, items + i * 32);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList32(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList32(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridTrack(x + i * 32, y + i * 32)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridTrack[] LiftList33(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridTrack[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridTrack(items + i * 32);
        return v;
    }

    internal static void LowerList33(global::CuoModSdk.Types.GridTrack[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 32, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridTrack(e, items + i * 32);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList33(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        NativeMemory.Free(items);
    }

    internal static bool EqList33(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridTrack(x + i * 32, y + i * 32)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridArea[] LiftList34(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridArea[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridArea(items + i * 16);
        return v;
    }

    internal static void LowerList34(global::CuoModSdk.Types.GridArea[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 16, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridArea(e, items + i * 16);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList34(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeGridArea(items + i * 16);
        NativeMemory.Free(items);
    }

    internal static bool EqList34(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridArea(x + i * 16, y + i * 16)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridLineNames[] LiftList35(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridLineNames[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridLineNames(items + i * 8);
        return v;
    }

    internal static void LowerList35(global::CuoModSdk.Types.GridLineNames[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridLineNames(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList35(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeGridLineNames(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList35(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridLineNames(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static global::CuoModSdk.Types.GridLineNames[] LiftList36(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new global::CuoModSdk.Types.GridLineNames[len];
        for (var i = 0; i < len; i++)
            v[i] = LiftGridLineNames(items + i * 8);
        return v;
    }

    internal static void LowerList36(global::CuoModSdk.Types.GridLineNames[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            LowerGridLineNames(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList36(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            FreeGridLineNames(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList36(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(EqGridLineNames(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static string[] LiftList37(byte* p)
    {
        var len = *(int*)(p + 4);
        var items = (byte*)(nint)(*(int*)p);
        var v = new string[len];
        for (var i = 0; i < len; i++)
            v[i] = TypedCodecs.ReadString(items + i * 8);
        return v;
    }

    internal static void LowerList37(string[]? v, byte* p)
    {
        var len = v?.Length ?? 0;
        var items = TypedArena.Alloc(len * 8, 4);
        for (var i = 0; i < len; i++)
        {
            var e = v![i];
            TypedCodecs.WriteString(e, items + i * 8);
        }
        *(int*)p = (int)(nint)items;
        *(int*)(p + 4) = len;
    }

    internal static void FreeList37(byte* p)
    {
        var len = *(int*)(p + 4);
        if (len <= 0)
            return;
        var items = (byte*)(nint)(*(int*)p);
        for (var i = 0; i < len; i++)
            TypedCodecs.FreeString(items + i * 8);
        NativeMemory.Free(items);
    }

    internal static bool EqList37(byte* a, byte* b)
    {
        var len = *(int*)(a + 4);
        if (len != *(int*)(b + 4))
            return false;
        byte* x = (byte*)(nint)(*(int*)a), y = (byte*)(nint)(*(int*)b);
        for (var i = 0; i < len; i++)
            if (!(TypedStrings.SameRecord(x + i * 8, y + i * 8)))
                return false;
        return true;
    }

    internal static float? LiftOption0(byte* p) => p[0] != 0 ? (float?)*(float*)(p + 4) : null;

    internal static void LowerOption0(float? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        *(float*)(p + 4) = x;
    }

    internal static bool EqOption0(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (*(uint*)(a + 4) == *(uint*)(b + 4)));

    internal static float? LiftOption1(byte* p) => p[0] != 0 ? (float?)*(float*)(p + 4) : null;

    internal static void LowerOption1(float? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        *(float*)(p + 4) = x;
    }

    internal static bool EqOption1(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (*(uint*)(a + 4) == *(uint*)(b + 4)));

    internal static global::CuoModSdk.Types.Val? LiftOption2(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.Val?)LiftVal(p + 4) : null;

    internal static void LowerOption2(global::CuoModSdk.Types.Val? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        LowerVal(x, p + 4);
    }

    internal static bool EqOption2(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (EqVal(a + 4, b + 4)));

    internal static global::CuoModSdk.Types.Val? LiftOption3(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.Val?)LiftVal(p + 4) : null;

    internal static void LowerOption3(global::CuoModSdk.Types.Val? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        LowerVal(x, p + 4);
    }

    internal static bool EqOption3(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (EqVal(a + 4, b + 4)));

    internal static global::CuoModSdk.Types.AlignContent? LiftOption4(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.AlignContent?)(global::CuoModSdk.Types.AlignContent)(*(byte*)(p + 1)) : null;

    internal static void LowerOption4(global::CuoModSdk.Types.AlignContent? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        *(byte*)(p + 1) = (byte)x;
    }

    internal static bool EqOption4(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (*(a + 1) == *(b + 1)));

    internal static global::CuoModSdk.Types.AlignItems? LiftOption5(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.AlignItems?)(global::CuoModSdk.Types.AlignItems)(*(byte*)(p + 1)) : null;

    internal static void LowerOption5(global::CuoModSdk.Types.AlignItems? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        *(byte*)(p + 1) = (byte)x;
    }

    internal static bool EqOption5(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (*(a + 1) == *(b + 1)));

    internal static global::CuoModSdk.Types.Overflow? LiftOption6(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.Overflow?)(global::CuoModSdk.Types.Overflow)(*(byte*)(p + 1)) : null;

    internal static void LowerOption6(global::CuoModSdk.Types.Overflow? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        *(byte*)(p + 1) = (byte)x;
    }

    internal static bool EqOption6(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (*(a + 1) == *(b + 1)));

    internal static global::CuoModSdk.Types.Overflow? LiftOption7(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.Overflow?)(global::CuoModSdk.Types.Overflow)(*(byte*)(p + 1)) : null;

    internal static void LowerOption7(global::CuoModSdk.Types.Overflow? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        *(byte*)(p + 1) = (byte)x;
    }

    internal static bool EqOption7(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (*(a + 1) == *(b + 1)));

    internal static global::CuoModSdk.Types.GridRepeat? LiftOption8(byte* p) => p[0] != 0 ? (global::CuoModSdk.Types.GridRepeat?)LiftGridRepeat(p + 4) : null;

    internal static void LowerOption8(global::CuoModSdk.Types.GridRepeat? v, byte* p)
    {
        if (v is not { } x)
            return;
        p[0] = 1;
        LowerGridRepeat(x, p + 4);
    }

    internal static void FreeOption8(byte* p)
    {
        if (p[0] != 0)
            FreeGridRepeat(p + 4);
    }

    internal static bool EqOption8(byte* a, byte* b) => (a[0] != 0) == (b[0] != 0) && (a[0] == 0 || (EqGridRepeat(a + 4, b + 4)));

}

internal static unsafe class TypedImports
{
    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-hits"), WasmImportLinkage]
    internal static extern void Col_Hits(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-mana"), WasmImportLinkage]
    internal static extern void Col_Mana(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-stamina"), WasmImportLinkage]
    internal static extern void Col_Stamina(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-data"), WasmImportLinkage]
    internal static extern void Col_Data(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-serial"), WasmImportLinkage]
    internal static extern void Col_Serial(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.graphic"), WasmImportLinkage]
    internal static extern int B_Graphic(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-graphic"), WasmImportLinkage]
    internal static extern void Col_Graphic(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-graphic"), WasmImportLinkage]
    internal static extern void Set_Graphic(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.hue"), WasmImportLinkage]
    internal static extern int B_Hue(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-hue"), WasmImportLinkage]
    internal static extern void Col_Hue(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-hue"), WasmImportLinkage]
    internal static extern void Set_Hue(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.world-position"), WasmImportLinkage]
    internal static extern int B_WorldPosition(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-world-position"), WasmImportLinkage]
    internal static extern void Col_WorldPosition(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-world-position"), WasmImportLinkage]
    internal static extern void Set_WorldPosition(int a0, long a1, int a2, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.notoriety"), WasmImportLinkage]
    internal static extern int B_Notoriety(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-notoriety"), WasmImportLinkage]
    internal static extern void Col_Notoriety(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-notoriety"), WasmImportLinkage]
    internal static extern void Set_Notoriety(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.name"), WasmImportLinkage]
    internal static extern int B_Name(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-name"), WasmImportLinkage]
    internal static extern void Col_Name(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-name"), WasmImportLinkage]
    internal static extern void Set_Name(int a0, long a1, int a2, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.amount"), WasmImportLinkage]
    internal static extern int B_Amount(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-amount"), WasmImportLinkage]
    internal static extern void Col_Amount(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-amount"), WasmImportLinkage]
    internal static extern void Set_Amount(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.node"), WasmImportLinkage]
    internal static extern int B_Node(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-node"), WasmImportLinkage]
    internal static extern void Col_Node(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-node"), WasmImportLinkage]
    internal static extern void Set_Node(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text"), WasmImportLinkage]
    internal static extern int B_Text(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-text"), WasmImportLinkage]
    internal static extern void Col_Text(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-text"), WasmImportLinkage]
    internal static extern void Set_Text(int a0, long a1, int a2, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text-font"), WasmImportLinkage]
    internal static extern int B_TextFont(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-text-font"), WasmImportLinkage]
    internal static extern void Col_TextFont(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-text-font"), WasmImportLinkage]
    internal static extern void Set_TextFont(int a0, long a1, int a2, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text-color"), WasmImportLinkage]
    internal static extern int B_TextColor(int a0, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-text-color"), WasmImportLinkage]
    internal static extern void Col_TextColor(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-text-color"), WasmImportLinkage]
    internal static extern void Set_TextColor(int a0, long a1, int a2, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.bg-color"), WasmImportLinkage]
    internal static extern int B_BgColor(int a0, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-bg-color"), WasmImportLinkage]
    internal static extern void Col_BgColor(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-bg-color"), WasmImportLinkage]
    internal static extern void Set_BgColor(int a0, long a1, int a2, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.border-radius"), WasmImportLinkage]
    internal static extern int B_BorderRadius(int a0, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-border-radius"), WasmImportLinkage]
    internal static extern void Col_BorderRadius(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-border-radius"), WasmImportLinkage]
    internal static extern void Set_BorderRadius(int a0, long a1, int a2, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.child-of"), WasmImportLinkage]
    internal static extern int B_ChildOf(int a0, long f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-child-of"), WasmImportLinkage]
    internal static extern void Col_ChildOf(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-child-of"), WasmImportLinkage]
    internal static extern void Set_ChildOf(int a0, long a1, int a2, long f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.movable"), WasmImportLinkage]
    internal static extern int B_Movable(int self);

    internal static int Tag_Movable(int b) => B_Movable(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.no-window-drag"), WasmImportLinkage]
    internal static extern int B_NoWindowDrag(int self);

    internal static int Tag_NoWindowDrag(int b) => B_NoWindowDrag(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.global-z"), WasmImportLinkage]
    internal static extern int B_GlobalZ(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-global-z"), WasmImportLinkage]
    internal static extern void Col_GlobalZ(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-global-z"), WasmImportLinkage]
    internal static extern void Set_GlobalZ(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.interaction"), WasmImportLinkage]
    internal static extern int B_Interaction(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-interaction"), WasmImportLinkage]
    internal static extern void Col_Interaction(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-interaction"), WasmImportLinkage]
    internal static extern void Set_Interaction(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-mouse"), WasmImportLinkage]
    internal static extern void Get_Mouse(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-keyboard"), WasmImportLinkage]
    internal static extern void Get_Keyboard(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-message"), WasmImportLinkage]
    internal static extern void Send_Message(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7, int f8, float f9, int f10);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-message"), WasmImportLinkage]
    internal static extern void Read_Message(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-prompt"), WasmImportLinkage]
    internal static extern void Send_Prompt(int a0, int f0, int f1, int f2, int f3, int f4);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-prompt"), WasmImportLinkage]
    internal static extern void Read_Prompt(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-time"), WasmImportLinkage]
    internal static extern void Get_Time(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-equipment"), WasmImportLinkage]
    internal static extern void Col_Equipment(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.facing"), WasmImportLinkage]
    internal static extern int B_Facing(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-facing"), WasmImportLinkage]
    internal static extern void Col_Facing(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-facing"), WasmImportLinkage]
    internal static extern void Set_Facing(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-properties"), WasmImportLinkage]
    internal static extern void Col_Properties(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-server-flags"), WasmImportLinkage]
    internal static extern void Col_ServerFlags(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.slot-position"), WasmImportLinkage]
    internal static extern int B_SlotPosition(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-slot-position"), WasmImportLinkage]
    internal static extern void Col_SlotPosition(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-slot-position"), WasmImportLinkage]
    internal static extern void Set_SlotPosition(int a0, long a1, int a2, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-context"), WasmImportLinkage]
    internal static extern void Get_Context(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-context"), WasmImportLinkage]
    internal static extern void Put_Context(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7, int f8, int f9, int f10, int f11);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-context"), WasmImportLinkage]
    internal static extern void SetRes_Context(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7, int f8, int f9, int f10, int f11);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-settings"), WasmImportLinkage]
    internal static extern void Get_Settings(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-state"), WasmImportLinkage]
    internal static extern void Get_State(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-state"), WasmImportLinkage]
    internal static extern void Put_State(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-state"), WasmImportLinkage]
    internal static extern void SetRes_State(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.container"), WasmImportLinkage]
    internal static extern int B_Container(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-container"), WasmImportLinkage]
    internal static extern void Col_Container(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-container"), WasmImportLinkage]
    internal static extern void Set_Container(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-container-event"), WasmImportLinkage]
    internal static extern void Send_ContainerEvent(int a0, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-container-event"), WasmImportLinkage]
    internal static extern void Read_ContainerEvent(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-container-positions"), WasmImportLinkage]
    internal static extern void Get_ContainerPositions(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-container-positions"), WasmImportLinkage]
    internal static extern void Put_ContainerPositions(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-container-positions"), WasmImportLinkage]
    internal static extern void SetRes_ContainerPositions(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-container-slot"), WasmImportLinkage]
    internal static extern void Send_ContainerSlot(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-container-slot"), WasmImportLinkage]
    internal static extern void Read_ContainerSlot(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.container-tag"), WasmImportLinkage]
    internal static extern int B_ContainerTag(int a0, int f0, int f1, float f2, int f3, int f4, int f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-container-tag"), WasmImportLinkage]
    internal static extern void Col_ContainerTag(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-container-tag"), WasmImportLinkage]
    internal static extern void Set_ContainerTag(int a0, long a1, int a2, int f0, int f1, float f2, int f3, int f4, int f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-context-menu"), WasmImportLinkage]
    internal static extern void Send_ContextMenu(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-context-menu"), WasmImportLinkage]
    internal static extern void Read_ContextMenu(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.grid-container"), WasmImportLinkage]
    internal static extern int B_GridContainer(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-grid-container"), WasmImportLinkage]
    internal static extern void Col_GridContainer(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-grid-container"), WasmImportLinkage]
    internal static extern void Set_GridContainer(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.grid-loot"), WasmImportLinkage]
    internal static extern int B_GridLoot(int a0, int f0, long f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-grid-loot"), WasmImportLinkage]
    internal static extern void Col_GridLoot(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-grid-loot"), WasmImportLinkage]
    internal static extern void Set_GridLoot(int a0, long a1, int a2, int f0, long f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.health-bar"), WasmImportLinkage]
    internal static extern int B_HealthBar(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-health-bar"), WasmImportLinkage]
    internal static extern void Col_HealthBar(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-health-bar"), WasmImportLinkage]
    internal static extern void Set_HealthBar(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-server"), WasmImportLinkage]
    internal static extern void Col_Server(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-consume"), WasmImportLinkage]
    internal static extern void Send_Consume(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-consume"), WasmImportLinkage]
    internal static extern void Read_Consume(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-host-hotkeys"), WasmImportLinkage]
    internal static extern void Get_HostHotkeys(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-hotkey"), WasmImportLinkage]
    internal static extern void Send_Hotkey(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7, int f8, int f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-hotkey"), WasmImportLinkage]
    internal static extern void Read_Hotkey(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-mod-hotkeys"), WasmImportLinkage]
    internal static extern void Get_ModHotkeys(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-mod-hotkeys"), WasmImportLinkage]
    internal static extern void Put_ModHotkeys(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-mod-hotkeys"), WasmImportLinkage]
    internal static extern void SetRes_ModHotkeys(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-world-single-click"), WasmImportLinkage]
    internal static extern void Get_WorldSingleClick(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-drop-sent"), WasmImportLinkage]
    internal static extern void Send_DropSent(int a0, int f0, int f1, int f2, int f3, int f4);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-drop-sent"), WasmImportLinkage]
    internal static extern void Read_DropSent(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-move-result"), WasmImportLinkage]
    internal static extern void Send_MoveResult(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-move-result"), WasmImportLinkage]
    internal static extern void Read_MoveResult(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-schema"), WasmImportLinkage]
    internal static extern void Get_Schema(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-schema"), WasmImportLinkage]
    internal static extern void Put_Schema(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-schema"), WasmImportLinkage]
    internal static extern void SetRes_Schema(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-values"), WasmImportLinkage]
    internal static extern void Get_Values(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-buffs"), WasmImportLinkage]
    internal static extern void Get_Buffs(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-grabbed-item"), WasmImportLinkage]
    internal static extern void Get_GrabbedItem(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.player"), WasmImportLinkage]
    internal static extern int B_Player(int self);

    internal static int Tag_Player(int b) => B_Player(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-skills"), WasmImportLinkage]
    internal static extern void Get_Skills(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-stat-locks"), WasmImportLinkage]
    internal static extern void Col_StatLocks(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-local-result"), WasmImportLinkage]
    internal static extern void Send_LocalResult(int a0, long f0, int f1, int f2, int f3, int f4, int f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-local-result"), WasmImportLinkage]
    internal static extern void Read_LocalResult(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-target-state"), WasmImportLinkage]
    internal static extern void Get_TargetState(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.anchorable"), WasmImportLinkage]
    internal static extern int B_Anchorable(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-anchorable"), WasmImportLinkage]
    internal static extern void Col_Anchorable(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-anchorable"), WasmImportLinkage]
    internal static extern void Set_Anchorable(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.border-color"), WasmImportLinkage]
    internal static extern int B_BorderColor(int a0, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-border-color"), WasmImportLinkage]
    internal static extern void Col_BorderColor(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-border-color"), WasmImportLinkage]
    internal static extern void Set_BorderColor(int a0, long a1, int a2, float f0, float f1, float f2, float f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.button"), WasmImportLinkage]
    internal static extern int B_Button(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-button"), WasmImportLinkage]
    internal static extern void Col_Button(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-button"), WasmImportLinkage]
    internal static extern void Set_Button(int a0, long a1, int a2, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-click"), WasmImportLinkage]
    internal static extern void Send_Click(int c);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-click"), WasmImportLinkage]
    internal static extern int Read_Click(int e);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-computed"), WasmImportLinkage]
    internal static extern void Col_Computed(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.container-item"), WasmImportLinkage]
    internal static extern int B_ContainerItem(int a0, long f0, int f1, float f2, float f3, float f4, float f5, float f6, float f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-container-item"), WasmImportLinkage]
    internal static extern void Col_ContainerItem(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-container-item"), WasmImportLinkage]
    internal static extern void Set_ContainerItem(int a0, long a1, int a2, long f0, int f1, float f2, float f3, float f4, float f5, float f6, float f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.contains-by-bounds"), WasmImportLinkage]
    internal static extern int B_ContainsByBounds(int self);

    internal static int Tag_ContainsByBounds(int b) => B_ContainsByBounds(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.custom"), WasmImportLinkage]
    internal static extern int B_Custom(int a0, int f0, int f1, float f2, float f3, float f4, int f5);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-custom"), WasmImportLinkage]
    internal static extern void Col_Custom(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-custom"), WasmImportLinkage]
    internal static extern void Set_Custom(int a0, long a1, int a2, int f0, int f1, float f2, float f3, float f4, int f5);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.editable-text"), WasmImportLinkage]
    internal static extern int B_EditableText(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-editable-text"), WasmImportLinkage]
    internal static extern void Col_EditableText(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-editable-text"), WasmImportLinkage]
    internal static extern void Set_EditableText(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-hover"), WasmImportLinkage]
    internal static extern void Send_Hover(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-hover"), WasmImportLinkage]
    internal static extern void Read_Hover(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.hover-tint"), WasmImportLinkage]
    internal static extern int B_HoverTint(int a0, float f0, float f1, float f2, float f3, float f4, float f5, float f6, float f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-hover-tint"), WasmImportLinkage]
    internal static extern void Col_HoverTint(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-hover-tint"), WasmImportLinkage]
    internal static extern void Set_HoverTint(int a0, long a1, int a2, float f0, float f1, float f2, float f3, float f4, float f5, float f6, float f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.movable-no-drag"), WasmImportLinkage]
    internal static extern int B_MovableNoDrag(int self);

    internal static int Tag_MovableNoDrag(int b) => B_MovableNoDrag(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.ui-name"), WasmImportLinkage]
    internal static extern int B_UiName(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-ui-name"), WasmImportLinkage]
    internal static extern void Col_UiName(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-ui-name"), WasmImportLinkage]
    internal static extern void Set_UiName(int a0, long a1, int a2, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.no-blur"), WasmImportLinkage]
    internal static extern int B_NoBlur(int self);

    internal static int Tag_NoBlur(int b) => B_NoBlur(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.no-pickup"), WasmImportLinkage]
    internal static extern int B_NoPickup(int self);

    internal static int Tag_NoPickup(int b) => B_NoPickup(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.no-right-click-close"), WasmImportLinkage]
    internal static extern int B_NoRightClickClose(int self);

    internal static int Tag_NoRightClickClose(int b) => B_NoRightClickClose(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.options-window"), WasmImportLinkage]
    internal static extern int B_OptionsWindow(int self);

    internal static int Tag_OptionsWindow(int b) => B_OptionsWindow(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-pick"), WasmImportLinkage]
    internal static extern void Get_Pick(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.popup"), WasmImportLinkage]
    internal static extern int B_Popup(int self);

    internal static int Tag_Popup(int b) => B_Popup(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.resizable"), WasmImportLinkage]
    internal static extern int B_Resizable(int a0, float f0, float f1, float f2, float f3, float f4, float f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-resizable"), WasmImportLinkage]
    internal static extern void Col_Resizable(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resizable"), WasmImportLinkage]
    internal static extern void Set_Resizable(int a0, long a1, int a2, float f0, float f1, float f2, float f3, float f4, float f5, int f6);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-right-click"), WasmImportLinkage]
    internal static extern void Send_RightClick(int a0, float f0, float f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-right-click"), WasmImportLinkage]
    internal static extern void Read_RightClick(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.scroll"), WasmImportLinkage]
    internal static extern int B_Scroll(int a0, float f0, float f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-scroll"), WasmImportLinkage]
    internal static extern void Col_Scroll(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-scroll"), WasmImportLinkage]
    internal static extern void Set_Scroll(int a0, long a1, int a2, float f0, float f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.scrollbar"), WasmImportLinkage]
    internal static extern int B_Scrollbar(int a0, float f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-scrollbar"), WasmImportLinkage]
    internal static extern void Col_Scrollbar(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-scrollbar"), WasmImportLinkage]
    internal static extern void Set_Scrollbar(int a0, long a1, int a2, float f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.stat-lock-button"), WasmImportLinkage]
    internal static extern int B_StatLockButton(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-stat-lock-button"), WasmImportLinkage]
    internal static extern void Col_StatLockButton(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-stat-lock-button"), WasmImportLinkage]
    internal static extern void Set_StatLockButton(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.statusbar-window"), WasmImportLinkage]
    internal static extern int B_StatusbarWindow(int a0, float f0, float f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-statusbar-window"), WasmImportLinkage]
    internal static extern void Col_StatusbarWindow(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-statusbar-window"), WasmImportLinkage]
    internal static extern void Set_StatusbarWindow(int a0, long a1, int a2, float f0, float f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.supersedes"), WasmImportLinkage]
    internal static extern int B_Supersedes(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-supersedes"), WasmImportLinkage]
    internal static extern void Col_Supersedes(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-supersedes"), WasmImportLinkage]
    internal static extern void Set_Supersedes(int a0, long a1, int a2, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-surface"), WasmImportLinkage]
    internal static extern void Get_Surface(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-text-caret"), WasmImportLinkage]
    internal static extern void Get_TextCaret(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text-hue"), WasmImportLinkage]
    internal static extern int B_TextHue(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-text-hue"), WasmImportLinkage]
    internal static extern void Col_TextHue(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-text-hue"), WasmImportLinkage]
    internal static extern void Set_TextHue(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text-input"), WasmImportLinkage]
    internal static extern int B_TextInput(int self);

    internal static int Tag_TextInput(int b) => B_TextInput(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text-spans"), WasmImportLinkage]
    internal static extern int B_TextSpans(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-text-spans"), WasmImportLinkage]
    internal static extern void Col_TextSpans(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-text-spans"), WasmImportLinkage]
    internal static extern void Set_TextSpans(int a0, long a1, int a2, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.text-wrap"), WasmImportLinkage]
    internal static extern int B_TextWrap(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-text-wrap"), WasmImportLinkage]
    internal static extern void Col_TextWrap(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-text-wrap"), WasmImportLinkage]
    internal static extern void Set_TextWrap(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.tooltip"), WasmImportLinkage]
    internal static extern int B_Tooltip(int a0, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-tooltip"), WasmImportLinkage]
    internal static extern void Col_Tooltip(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-tooltip"), WasmImportLinkage]
    internal static extern void Set_Tooltip(int a0, long a1, int a2, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.topbar"), WasmImportLinkage]
    internal static extern int B_Topbar(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-topbar"), WasmImportLinkage]
    internal static extern void Col_Topbar(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-topbar"), WasmImportLinkage]
    internal static extern void Set_Topbar(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-animation"), WasmImportLinkage]
    internal static extern void Col_Animation(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-mob-steps"), WasmImportLinkage]
    internal static extern void Col_MobSteps(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.buff"), WasmImportLinkage]
    internal static extern int B_Buff(int self);

    internal static int Tag_Buff(int b) => B_Buff(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.combat-book"), WasmImportLinkage]
    internal static extern int B_CombatBook(int a0, int f0, int f1, int f2, int f3, int f4, int f5, long f6, long f7, long f8);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-combat-book"), WasmImportLinkage]
    internal static extern void Col_CombatBook(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-combat-book"), WasmImportLinkage]
    internal static extern void Set_CombatBook(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5, long f6, long f7, long f8);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.house-design"), WasmImportLinkage]
    internal static extern int B_HouseDesign(int a0, long f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-house-design"), WasmImportLinkage]
    internal static extern void Col_HouseDesign(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-house-design"), WasmImportLinkage]
    internal static extern void Set_HouseDesign(int a0, long a1, int a2, long f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.journal"), WasmImportLinkage]
    internal static extern int B_Journal(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-journal"), WasmImportLinkage]
    internal static extern void Col_Journal(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-journal"), WasmImportLinkage]
    internal static extern void Set_Journal(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.logout"), WasmImportLinkage]
    internal static extern int B_Logout(int self);

    internal static int Tag_Logout(int b) => B_Logout(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.menu"), WasmImportLinkage]
    internal static extern int B_Menu(int a0, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-menu"), WasmImportLinkage]
    internal static extern void Col_Menu(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-menu"), WasmImportLinkage]
    internal static extern void Set_Menu(int a0, long a1, int a2, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.message-box"), WasmImportLinkage]
    internal static extern int B_MessageBox(int self);

    internal static int Tag_MessageBox(int b) => B_MessageBox(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.minimap"), WasmImportLinkage]
    internal static extern int B_Minimap(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-minimap"), WasmImportLinkage]
    internal static extern void Col_Minimap(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-minimap"), WasmImportLinkage]
    internal static extern void Set_Minimap(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.paperdoll"), WasmImportLinkage]
    internal static extern int B_Paperdoll(int a0, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-paperdoll"), WasmImportLinkage]
    internal static extern void Col_Paperdoll(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-paperdoll"), WasmImportLinkage]
    internal static extern void Set_Paperdoll(int a0, long a1, int a2, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.party-invite"), WasmImportLinkage]
    internal static extern int B_PartyInvite(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-party-invite"), WasmImportLinkage]
    internal static extern void Col_PartyInvite(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-party-invite"), WasmImportLinkage]
    internal static extern void Set_PartyInvite(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.party-manifest"), WasmImportLinkage]
    internal static extern int B_PartyManifest(int a0, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-party-manifest"), WasmImportLinkage]
    internal static extern void Col_PartyManifest(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-party-manifest"), WasmImportLinkage]
    internal static extern void Set_PartyManifest(int a0, long a1, int a2, int f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.profile"), WasmImportLinkage]
    internal static extern int B_Profile(int a0, int f0, int f1, float f2, long f3, long f4, long f5, long f6, int f7, int f8, long f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-profile"), WasmImportLinkage]
    internal static extern void Col_Profile(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-profile"), WasmImportLinkage]
    internal static extern void Set_Profile(int a0, long a1, int a2, int f0, int f1, float f2, long f3, long f4, long f5, long f6, int f7, int f8, long f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.racial-book"), WasmImportLinkage]
    internal static extern int B_RacialBook(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, long f7, long f8, long f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-racial-book"), WasmImportLinkage]
    internal static extern void Col_RacialBook(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-racial-book"), WasmImportLinkage]
    internal static extern void Set_RacialBook(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5, int f6, long f7, long f8, long f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-server-closed"), WasmImportLinkage]
    internal static extern void Send_ServerClosed(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-server-closed"), WasmImportLinkage]
    internal static extern void Read_ServerClosed(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-server-opened"), WasmImportLinkage]
    internal static extern void Send_ServerOpened(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-server-opened"), WasmImportLinkage]
    internal static extern void Read_ServerOpened(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.gump-skills"), WasmImportLinkage]
    internal static extern int B_GumpSkills(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-gump-skills"), WasmImportLinkage]
    internal static extern void Col_GumpSkills(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-gump-skills"), WasmImportLinkage]
    internal static extern void Set_GumpSkills(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.spellbook"), WasmImportLinkage]
    internal static extern int B_Spellbook(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, long f7, long f8, long f9, int f10);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-spellbook"), WasmImportLinkage]
    internal static extern void Col_Spellbook(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-spellbook"), WasmImportLinkage]
    internal static extern void Set_Spellbook(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5, int f6, long f7, long f8, long f9, int f10);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.split-menu"), WasmImportLinkage]
    internal static extern int B_SplitMenu(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-split-menu"), WasmImportLinkage]
    internal static extern void Col_SplitMenu(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-split-menu"), WasmImportLinkage]
    internal static extern void Set_SplitMenu(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.tip-notice"), WasmImportLinkage]
    internal static extern int B_TipNotice(int a0, int f0, int f1, float f2, long f3, long f4, long f5, long f6, long f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-tip-notice"), WasmImportLinkage]
    internal static extern void Col_TipNotice(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-tip-notice"), WasmImportLinkage]
    internal static extern void Set_TipNotice(int a0, long a1, int a2, int f0, int f1, float f2, long f3, long f4, long f5, long f6, long f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.trade"), WasmImportLinkage]
    internal static extern int B_Trade(int a0, int f0, int f1, int f2, int f3, int f4, int f5);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-trade"), WasmImportLinkage]
    internal static extern void Col_Trade(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-trade"), WasmImportLinkage]
    internal static extern void Set_Trade(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.worldmap"), WasmImportLinkage]
    internal static extern int B_Worldmap(int self);

    internal static int Tag_Worldmap(int b) => B_Worldmap(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-move-request"), WasmImportLinkage]
    internal static extern void Send_MoveRequest(int a0, int f0, int f1, int f2);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-move-request"), WasmImportLinkage]
    internal static extern void Read_MoveRequest(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-party"), WasmImportLinkage]
    internal static extern void Get_Party(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-player-spellbook"), WasmImportLinkage]
    internal static extern void Get_PlayerSpellbook(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-steps"), WasmImportLinkage]
    internal static extern void Get_Steps(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.character-creation"), WasmImportLinkage]
    internal static extern int B_CharacterCreation(int self);

    internal static int Tag_CharacterCreation(int b) => B_CharacterCreation(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-character-list"), WasmImportLinkage]
    internal static extern void Send_CharacterList(int a0, int f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-character-list"), WasmImportLinkage]
    internal static extern void Read_CharacterList(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.character-selection"), WasmImportLinkage]
    internal static extern int B_CharacterSelection(int self);

    internal static int Tag_CharacterSelection(int b) => B_CharacterSelection(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.game"), WasmImportLinkage]
    internal static extern int B_Game(int self);

    internal static int Tag_Game(int b) => B_Game(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.login"), WasmImportLinkage]
    internal static extern int B_Login(int self);

    internal static int Tag_Login(int b) => B_Login(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.login-error"), WasmImportLinkage]
    internal static extern int B_LoginError(int self);

    internal static int Tag_LoginError(int b) => B_LoginError(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-login-error-info"), WasmImportLinkage]
    internal static extern void Send_LoginErrorInfo(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-login-error-info"), WasmImportLinkage]
    internal static extern void Read_LoginErrorInfo(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-server-list"), WasmImportLinkage]
    internal static extern void Send_ServerList(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-server-list"), WasmImportLinkage]
    internal static extern void Read_ServerList(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.server-selection"), WasmImportLinkage]
    internal static extern int B_ServerSelection(int self);

    internal static int Tag_ServerSelection(int b) => B_ServerSelection(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "send-clipboard"), WasmImportLinkage]
    internal static extern void Send_Clipboard(int a0, long f0, int f1, int f2, int f3);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "read-clipboard"), WasmImportLinkage]
    internal static extern void Read_Clipboard(int e, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-focused-input"), WasmImportLinkage]
    internal static extern void Get_FocusedInput(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-focused-input"), WasmImportLinkage]
    internal static extern void Put_FocusedInput(int a0, long f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-focused-input"), WasmImportLinkage]
    internal static extern void SetRes_FocusedInput(int a0, long f0);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.grid-placement"), WasmImportLinkage]
    internal static extern int B_GridPlacement(int a0, int f0, int f1, int f2, int f3, int f4, int f5);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-grid-placement"), WasmImportLinkage]
    internal static extern void Col_GridPlacement(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-grid-placement"), WasmImportLinkage]
    internal static extern void Set_GridPlacement(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.grid-placement-names"), WasmImportLinkage]
    internal static extern int B_GridPlacementNames(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-grid-placement-names"), WasmImportLinkage]
    internal static extern void Col_GridPlacementNames(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-grid-placement-names"), WasmImportLinkage]
    internal static extern void Set_GridPlacementNames(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.grid-template"), WasmImportLinkage]
    internal static extern int B_GridTemplate(int a0, int f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7, int f8, int f9, int f10, int f11, int f12, int f13, int f14);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-grid-template"), WasmImportLinkage]
    internal static extern void Col_GridTemplate(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-grid-template"), WasmImportLinkage]
    internal static extern void Set_GridTemplate(nint args);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.read-only-text"), WasmImportLinkage]
    internal static extern int B_ReadOnlyText(int self);

    internal static int Tag_ReadOnlyText(int b) => B_ReadOnlyText(b);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-text-completion"), WasmImportLinkage]
    internal static extern void Get_TextCompletion(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-text-completion"), WasmImportLinkage]
    internal static extern void Put_TextCompletion(int a0, long f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-text-completion"), WasmImportLinkage]
    internal static extern void SetRes_TextCompletion(int a0, long f0, int f1, int f2, int f3, int f4, int f5, int f6, int f7);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "[method]entity-builder.marker"), WasmImportLinkage]
    internal static extern int B_Marker(int a0, int f0, int f1, int f2, int f3, int f4, float f5, float f6, float f7, float f8, int f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "column-marker"), WasmImportLinkage]
    internal static extern void Col_Marker(int q, int term, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-marker"), WasmImportLinkage]
    internal static extern void Set_Marker(int a0, long a1, int a2, int f0, int f1, int f2, int f3, int f4, float f5, float f6, float f7, float f8, int f9);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "get-self-label"), WasmImportLinkage]
    internal static extern void Get_SelfLabel(int r, nint ret);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "put-self-label"), WasmImportLinkage]
    internal static extern void Put_SelfLabel(int a0, int f0, int f1);

    [DllImport("cuo:modding/components@0.3.0", EntryPoint = "set-resource-self-label"), WasmImportLinkage]
    internal static extern void SetRes_SelfLabel(int a0, int f0, int f1);

}

/// <summary><c>cuo:player/hits</c> (hits).</summary>
internal sealed unsafe class CodecHits : TypedCodec<global::CuoModSdk.Types.Hits>
{
    internal override int Size => 4;
    internal override string Path => "cuo:player/hits";
    internal override global::CuoModSdk.Types.Hits Lift(byte* p) => TypedGen.LiftHits(p);
    protected override void Lower(in global::CuoModSdk.Types.Hits v, byte* p) => TypedGen.LowerHits(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Hits now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqHits((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Hits(q, t, ret);
}

/// <summary><c>cuo:player/mana</c> (mana).</summary>
internal sealed unsafe class CodecMana : TypedCodec<global::CuoModSdk.Types.Mana>
{
    internal override int Size => 4;
    internal override string Path => "cuo:player/mana";
    internal override global::CuoModSdk.Types.Mana Lift(byte* p) => TypedGen.LiftMana(p);
    protected override void Lower(in global::CuoModSdk.Types.Mana v, byte* p) => TypedGen.LowerMana(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Mana now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqMana((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Mana(q, t, ret);
}

/// <summary><c>cuo:player/stamina</c> (stamina).</summary>
internal sealed unsafe class CodecStamina : TypedCodec<global::CuoModSdk.Types.Stamina>
{
    internal override int Size => 4;
    internal override string Path => "cuo:player/stamina";
    internal override global::CuoModSdk.Types.Stamina Lift(byte* p) => TypedGen.LiftStamina(p);
    protected override void Lower(in global::CuoModSdk.Types.Stamina v, byte* p) => TypedGen.LowerStamina(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Stamina now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqStamina((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Stamina(q, t, ret);
}

/// <summary><c>cuo:player/data</c> (player-data).</summary>
internal sealed unsafe class CodecData : TypedCodec<global::CuoModSdk.Types.PlayerData>
{
    internal override int Size => 76;
    internal override string Path => "cuo:player/data";
    internal override global::CuoModSdk.Types.PlayerData Lift(byte* p) => TypedGen.LiftPlayerData(p);
    protected override void Lower(in global::CuoModSdk.Types.PlayerData v, byte* p) => TypedGen.LowerPlayerData(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PlayerData now, byte* original)
    {
        var mine = stackalloc ulong[10];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPlayerData((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Data(q, t, ret);
}

/// <summary><c>cuo:ent/serial</c> (serial).</summary>
internal sealed unsafe class CodecSerial : TypedCodec<global::CuoModSdk.Types.NetworkSerial>
{
    internal override int Size => 4;
    internal override string Path => "cuo:ent/serial";
    internal override global::CuoModSdk.Types.NetworkSerial Lift(byte* p) => TypedGen.LiftSerial(p);
    protected override void Lower(in global::CuoModSdk.Types.NetworkSerial v, byte* p) => TypedGen.LowerSerial(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.NetworkSerial now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqSerial((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Serial(q, t, ret);
}

/// <summary><c>cuo:ent/graphic</c> (graphic).</summary>
internal sealed unsafe class CodecGraphic : TypedCodec<global::CuoModSdk.Types.Graphic>
{
    internal override int Size => 2;
    internal override string Path => "cuo:ent/graphic";
    internal override global::CuoModSdk.Types.Graphic Lift(byte* p) => TypedGen.LiftGraphic(p);
    protected override void Lower(in global::CuoModSdk.Types.Graphic v, byte* p) => TypedGen.LowerGraphic(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Graphic now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGraphic((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Graphic(b, *(ushort*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Graphic(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Graphic(q, (long)e, t, *(ushort*)(rec + 0));
    }
}

/// <summary><c>cuo:ent/hue</c> (hue).</summary>
internal sealed unsafe class CodecHue : TypedCodec<global::CuoModSdk.Types.Hue>
{
    internal override int Size => 2;
    internal override string Path => "cuo:ent/hue";
    internal override global::CuoModSdk.Types.Hue Lift(byte* p) => TypedGen.LiftHue(p);
    protected override void Lower(in global::CuoModSdk.Types.Hue v, byte* p) => TypedGen.LowerHue(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Hue now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqHue((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Hue(b, *(ushort*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Hue(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Hue(q, (long)e, t, *(ushort*)(rec + 0));
    }
}

/// <summary><c>cuo:ent/world-position</c> (world-position).</summary>
internal sealed unsafe class CodecWorldPosition : TypedCodec<global::CuoModSdk.Types.WorldPosition>
{
    internal override int Size => 6;
    internal override string Path => "cuo:ent/world-position";
    internal override global::CuoModSdk.Types.WorldPosition Lift(byte* p) => TypedGen.LiftWorldPosition(p);
    protected override void Lower(in global::CuoModSdk.Types.WorldPosition v, byte* p) => TypedGen.LowerWorldPosition(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.WorldPosition now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqWorldPosition((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_WorldPosition(b, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(sbyte*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_WorldPosition(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_WorldPosition(q, (long)e, t, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(sbyte*)(rec + 4));
    }
}

/// <summary><c>cuo:ent/notoriety</c> (notoriety).</summary>
internal sealed unsafe class CodecNotoriety : TypedCodec<global::CuoModSdk.Types.Notoriety>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ent/notoriety";
    internal override global::CuoModSdk.Types.Notoriety Lift(byte* p) => TypedGen.LiftNotoriety(p);
    protected override void Lower(in global::CuoModSdk.Types.Notoriety v, byte* p) => TypedGen.LowerNotoriety(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Notoriety now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqNotoriety((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Notoriety(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Notoriety(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Notoriety(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:ent/name</c> (entity-name).</summary>
internal sealed unsafe class CodecName : TypedCodec<global::CuoModSdk.Types.EntityName>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ent/name";
    internal override global::CuoModSdk.Types.EntityName Lift(byte* p) => TypedGen.LiftEntityName(p);
    protected override void Lower(in global::CuoModSdk.Types.EntityName v, byte* p) => TypedGen.LowerEntityName(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.EntityName now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqEntityName((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeEntityName(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Name(b, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Name(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Name(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary><c>cuo:ent/amount</c> (amount).</summary>
internal sealed unsafe class CodecAmount : TypedCodec<global::CuoModSdk.Types.Amount>
{
    internal override int Size => 4;
    internal override string Path => "cuo:ent/amount";
    internal override global::CuoModSdk.Types.Amount Lift(byte* p) => TypedGen.LiftAmount(p);
    protected override void Lower(in global::CuoModSdk.Types.Amount v, byte* p) => TypedGen.LowerAmount(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Amount now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqAmount((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Amount(b, *(int*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Amount(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Amount(q, (long)e, t, *(int*)(rec + 0));
    }
}

/// <summary><c>cuo:ui/node</c> (node).</summary>
internal sealed unsafe class CodecNode : TypedCodec<global::CuoModSdk.Types.Node>
{
    internal override int Size => 272;
    internal override string Path => "cuo:ui/node";
    internal override global::CuoModSdk.Types.Node Lift(byte* p) => TypedGen.LiftNode(p);
    protected override void Lower(in global::CuoModSdk.Types.Node v, byte* p) => TypedGen.LowerNode(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Node now, byte* original)
    {
        var mine = stackalloc ulong[34];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqNode((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        var area = stackalloc ulong[35];
        var a = (byte*)area;
        *(int*)(a + 0) = b;
        new ReadOnlySpan<byte>(rec, 272).CopyTo(new Span<byte>(a + 4, 272));
        return TypedImports.B_Node((nint)a);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Node(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        var area = stackalloc ulong[37];
        var a = (byte*)area;
        *(int*)(a + 0) = q;
        *(long*)(a + 8) = (long)e;
        a[16] = t;
        new ReadOnlySpan<byte>(rec, 272).CopyTo(new Span<byte>(a + 20, 272));
        TypedImports.Set_Node((nint)a);
    }
}

/// <summary><c>cuo:ui/text</c> (text).</summary>
internal sealed unsafe class CodecText : TypedCodec<global::CuoModSdk.Types.Text>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/text";
    internal override global::CuoModSdk.Types.Text Lift(byte* p) => TypedGen.LiftText(p);
    protected override void Lower(in global::CuoModSdk.Types.Text v, byte* p) => TypedGen.LowerText(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Text now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqText((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeText(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Text(b, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Text(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Text(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary><c>cuo:ui/text-font</c> (text-font).</summary>
internal sealed unsafe class CodecTextFont : TypedCodec<global::CuoModSdk.Types.TextFont>
{
    internal override int Size => 4;
    internal override string Path => "cuo:ui/text-font";
    internal override global::CuoModSdk.Types.TextFont Lift(byte* p) => TypedGen.LiftTextFont(p);
    protected override void Lower(in global::CuoModSdk.Types.TextFont v, byte* p) => TypedGen.LowerTextFont(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextFont now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextFont((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_TextFont(b, *(ushort*)(rec + 0), *(ushort*)(rec + 2));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_TextFont(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_TextFont(q, (long)e, t, *(ushort*)(rec + 0), *(ushort*)(rec + 2));
    }
}

/// <summary><c>cuo:ui/text-color</c> (text-color).</summary>
internal sealed unsafe class CodecTextColor : TypedCodec<global::CuoModSdk.Types.TextColor>
{
    internal override int Size => 16;
    internal override string Path => "cuo:ui/text-color";
    internal override global::CuoModSdk.Types.TextColor Lift(byte* p) => TypedGen.LiftTextColor(p);
    protected override void Lower(in global::CuoModSdk.Types.TextColor v, byte* p) => TypedGen.LowerTextColor(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextColor now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextColor((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_TextColor(b, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_TextColor(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_TextColor(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
}

/// <summary><c>cuo:ui/bg-color</c> (background-color).</summary>
internal sealed unsafe class CodecBgColor : TypedCodec<global::CuoModSdk.Types.BackgroundColor>
{
    internal override int Size => 16;
    internal override string Path => "cuo:ui/bg-color";
    internal override global::CuoModSdk.Types.BackgroundColor Lift(byte* p) => TypedGen.LiftBackgroundColor(p);
    protected override void Lower(in global::CuoModSdk.Types.BackgroundColor v, byte* p) => TypedGen.LowerBackgroundColor(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.BackgroundColor now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqBackgroundColor((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_BgColor(b, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_BgColor(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_BgColor(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
}

/// <summary><c>cuo:ui/border-radius</c> (border-radius).</summary>
internal sealed unsafe class CodecBorderRadius : TypedCodec<global::CuoModSdk.Types.BorderRadius>
{
    internal override int Size => 16;
    internal override string Path => "cuo:ui/border-radius";
    internal override global::CuoModSdk.Types.BorderRadius Lift(byte* p) => TypedGen.LiftBorderRadius(p);
    protected override void Lower(in global::CuoModSdk.Types.BorderRadius v, byte* p) => TypedGen.LowerBorderRadius(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.BorderRadius now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqBorderRadius((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_BorderRadius(b, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_BorderRadius(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_BorderRadius(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
}

/// <summary><c>cuo:ecs/child-of</c> (child-of).</summary>
internal sealed unsafe class CodecChildOf : TypedCodec<global::CuoModSdk.Types.ChildOf>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ecs/child-of";
    internal override global::CuoModSdk.Types.ChildOf Lift(byte* p) => TypedGen.LiftChildOf(p);
    protected override void Lower(in global::CuoModSdk.Types.ChildOf v, byte* p) => TypedGen.LowerChildOf(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ChildOf now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqChildOf((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_ChildOf(b, *(long*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_ChildOf(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_ChildOf(q, (long)e, t, *(long*)(rec + 0));
    }
}

/// <summary><c>cuo:ui/global-z</c> (global-z-index).</summary>
internal sealed unsafe class CodecGlobalZ : TypedCodec<global::CuoModSdk.Types.GlobalZIndex>
{
    internal override int Size => 4;
    internal override string Path => "cuo:ui/global-z";
    internal override global::CuoModSdk.Types.GlobalZIndex Lift(byte* p) => TypedGen.LiftGlobalZIndex(p);
    protected override void Lower(in global::CuoModSdk.Types.GlobalZIndex v, byte* p) => TypedGen.LowerGlobalZIndex(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GlobalZIndex now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGlobalZIndex((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_GlobalZ(b, *(int*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GlobalZ(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_GlobalZ(q, (long)e, t, *(int*)(rec + 0));
    }
}

/// <summary><c>cuo:ui/interaction</c> (interaction).</summary>
internal sealed unsafe class CodecInteraction : TypedCodec<global::CuoModSdk.Types.Interaction>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ui/interaction";
    internal override global::CuoModSdk.Types.Interaction Lift(byte* p) => TypedGen.LiftInteraction(p);
    protected override void Lower(in global::CuoModSdk.Types.Interaction v, byte* p) => TypedGen.LowerInteraction(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Interaction now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqInteraction((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Interaction(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Interaction(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Interaction(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:input/mouse</c> (mouse-input).</summary>
internal sealed unsafe class CodecMouse : TypedCodec<global::CuoModSdk.Types.MouseInput>
{
    internal override int Size => 32;
    internal override string Path => "cuo:input/mouse";
    internal override global::CuoModSdk.Types.MouseInput Lift(byte* p) => TypedGen.LiftMouseInput(p);
    protected override void Lower(in global::CuoModSdk.Types.MouseInput v, byte* p) => TypedGen.LowerMouseInput(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.MouseInput now, byte* original)
    {
        var mine = stackalloc ulong[4];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqMouseInput((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[5];
        var p = (byte*)ret;
        TypedImports.Get_Mouse(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 32).CopyTo(new Span<byte>(rec, 32));
        return true;
    }
}

/// <summary><c>cuo:input/keyboard</c> (keyboard-input).</summary>
internal sealed unsafe class CodecKeyboard : TypedCodec<global::CuoModSdk.Types.KeyboardInput>
{
    internal override int Size => 20;
    internal override string Path => "cuo:input/keyboard";
    internal override global::CuoModSdk.Types.KeyboardInput Lift(byte* p) => TypedGen.LiftKeyboardInput(p);
    protected override void Lower(in global::CuoModSdk.Types.KeyboardInput v, byte* p) => TypedGen.LowerKeyboardInput(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.KeyboardInput now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqKeyboardInput((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeKeyboardInput(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[3];
        var p = (byte*)ret;
        TypedImports.Get_Keyboard(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 20).CopyTo(new Span<byte>(rec, 20));
        return true;
    }
}

/// <summary>The <c>cuo:chat/message</c> event, typed.</summary>
internal sealed unsafe class EventMessage : TypedEvent<global::CuoModSdk.Types.ModChatMessage>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModChatMessage v)
    {
        var buf = stackalloc ulong[5];
        var rec = (byte*)buf;
        TypedGen.LowerChatMessage(v, rec);
        TypedImports.Send_Message(c, (int)*(uint*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(ushort*)(rec + 20), *(rec + 22), *(rec + 23), *(rec + 24), *(float*)(rec + 28), *(rec + 32));
    }
    internal override global::CuoModSdk.Types.ModChatMessage[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_Message(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ModChatMessage[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftChatMessage(list + i * 36);
            TypedGen.FreeChatMessage(list + i * 36);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:chat/message</c> (chat-message).</summary>
internal sealed unsafe class CodecMessage : TypedCodec<global::CuoModSdk.Types.ModChatMessage>
{
    internal override int Size => 36;
    internal override string Path => "cuo:chat/message";
    internal override global::CuoModSdk.Types.ModChatMessage Lift(byte* p) => TypedGen.LiftChatMessage(p);
    protected override void Lower(in global::CuoModSdk.Types.ModChatMessage v, byte* p) => TypedGen.LowerChatMessage(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModChatMessage now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqChatMessage((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeChatMessage(p);
}

/// <summary>The <c>cuo:chat/prompt</c> event, typed.</summary>
internal sealed unsafe class EventPrompt : TypedEvent<global::CuoModSdk.Types.PromptOpenedEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.PromptOpenedEvent v)
    {
        var buf = stackalloc ulong[3];
        var rec = (byte*)buf;
        TypedGen.LowerPromptOpenedEvent(v, rec);
        TypedImports.Send_Prompt(c, (int)*(uint*)(rec + 0), (int)*(uint*)(rec + 4), *(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16));
    }
    internal override global::CuoModSdk.Types.PromptOpenedEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_Prompt(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.PromptOpenedEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftPromptOpenedEvent(list + i * 20);
            TypedGen.FreePromptOpenedEvent(list + i * 20);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:chat/prompt</c> (prompt-opened-event).</summary>
internal sealed unsafe class CodecPrompt : TypedCodec<global::CuoModSdk.Types.PromptOpenedEvent>
{
    internal override int Size => 20;
    internal override string Path => "cuo:chat/prompt";
    internal override global::CuoModSdk.Types.PromptOpenedEvent Lift(byte* p) => TypedGen.LiftPromptOpenedEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.PromptOpenedEvent v, byte* p) => TypedGen.LowerPromptOpenedEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PromptOpenedEvent now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPromptOpenedEvent((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreePromptOpenedEvent(p);
}

/// <summary><c>cuo:engine/time</c> (time).</summary>
internal sealed unsafe class CodecTime : TypedCodec<global::CuoModSdk.Types.Time>
{
    internal override int Size => 8;
    internal override string Path => "cuo:engine/time";
    internal override global::CuoModSdk.Types.Time Lift(byte* p) => TypedGen.LiftTime(p);
    protected override void Lower(in global::CuoModSdk.Types.Time v, byte* p) => TypedGen.LowerTime(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Time now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTime((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_Time(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
}

/// <summary><c>cuo:ent/equipment</c> (equipment-slots).</summary>
internal sealed unsafe class CodecEquipment : TypedCodec<global::CuoModSdk.Types.EquipmentSlots>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ent/equipment";
    internal override global::CuoModSdk.Types.EquipmentSlots Lift(byte* p) => TypedGen.LiftEquipmentSlots(p);
    protected override void Lower(in global::CuoModSdk.Types.EquipmentSlots v, byte* p) => TypedGen.LowerEquipmentSlots(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.EquipmentSlots now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqEquipmentSlots((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeEquipmentSlots(p);
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Equipment(q, t, ret);
}

/// <summary><c>cuo:ent/facing</c> (facing).</summary>
internal sealed unsafe class CodecFacing : TypedCodec<global::CuoModSdk.Types.Facing>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ent/facing";
    internal override global::CuoModSdk.Types.Facing Lift(byte* p) => TypedGen.LiftFacing(p);
    protected override void Lower(in global::CuoModSdk.Types.Facing v, byte* p) => TypedGen.LowerFacing(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Facing now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqFacing((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Facing(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Facing(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Facing(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:ent/properties</c> (entity-properties).</summary>
internal sealed unsafe class CodecProperties : TypedCodec<global::CuoModSdk.Types.EntityProperties>
{
    internal override int Size => 24;
    internal override string Path => "cuo:ent/properties";
    internal override global::CuoModSdk.Types.EntityProperties Lift(byte* p) => TypedGen.LiftEntityProperties(p);
    protected override void Lower(in global::CuoModSdk.Types.EntityProperties v, byte* p) => TypedGen.LowerEntityProperties(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.EntityProperties now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqEntityProperties((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeEntityProperties(p);
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Properties(q, t, ret);
}

/// <summary><c>cuo:ent/server-flags</c> (server-flags).</summary>
internal sealed unsafe class CodecServerFlags : TypedCodec<global::CuoModSdk.Types.ServerFlags>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ent/server-flags";
    internal override global::CuoModSdk.Types.ServerFlags Lift(byte* p) => TypedGen.LiftServerFlags(p);
    protected override void Lower(in global::CuoModSdk.Types.ServerFlags v, byte* p) => TypedGen.LowerServerFlags(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ServerFlags now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqServerFlags((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_ServerFlags(q, t, ret);
}

/// <summary><c>cuo:ent/slot-position</c> (container-slot-position).</summary>
internal sealed unsafe class CodecSlotPosition : TypedCodec<global::CuoModSdk.Types.ContainerSlotPosition>
{
    internal override int Size => 6;
    internal override string Path => "cuo:ent/slot-position";
    internal override global::CuoModSdk.Types.ContainerSlotPosition Lift(byte* p) => TypedGen.LiftContainerSlotPosition(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerSlotPosition v, byte* p) => TypedGen.LowerContainerSlotPosition(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerSlotPosition now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerSlotPosition((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_SlotPosition(b, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_SlotPosition(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_SlotPosition(q, (long)e, t, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(rec + 4));
    }
}

/// <summary><c>cuo:game/context</c> (game-context).</summary>
internal sealed unsafe class CodecContext : TypedCodec<global::CuoModSdk.Types.GameContext>
{
    internal override int Size => 48;
    internal override string Path => "cuo:game/context";
    internal override global::CuoModSdk.Types.GameContext Lift(byte* p) => TypedGen.LiftGameContext(p);
    protected override void Lower(in global::CuoModSdk.Types.GameContext v, byte* p) => TypedGen.LowerGameContext(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GameContext now, byte* original)
    {
        var mine = stackalloc ulong[6];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGameContext((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeGameContext(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[7];
        var p = (byte*)ret;
        TypedImports.Get_Context(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 48).CopyTo(new Span<byte>(rec, 48));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_Context(r, (int)*(uint*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(rec + 16), (int)*(uint*)(rec + 20), *(rec + 24), *(int*)(rec + 28), *(int*)(rec + 32), *(int*)(rec + 36), *(int*)(rec + 40), *(int*)(rec + 44));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_Context(c, (int)*(uint*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(rec + 16), (int)*(uint*)(rec + 20), *(rec + 24), *(int*)(rec + 28), *(int*)(rec + 32), *(int*)(rec + 36), *(int*)(rec + 40), *(int*)(rec + 44));
    }
}

/// <summary><c>cuo:game/settings</c> (game-settings).</summary>
internal sealed unsafe class CodecSettings : TypedCodec<global::CuoModSdk.Types.GameSettings>
{
    internal override int Size => 24;
    internal override string Path => "cuo:game/settings";
    internal override global::CuoModSdk.Types.GameSettings Lift(byte* p) => TypedGen.LiftGameSettings(p);
    protected override void Lower(in global::CuoModSdk.Types.GameSettings v, byte* p) => TypedGen.LowerGameSettings(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GameSettings now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGameSettings((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[4];
        var p = (byte*)ret;
        TypedImports.Get_Settings(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 24).CopyTo(new Span<byte>(rec, 24));
        return true;
    }
}

/// <summary><c>cuo:game/state</c> (game-state).</summary>
internal sealed unsafe class CodecState : TypedCodec<global::CuoModSdk.Types.GameState>
{
    internal override int Size => 1;
    internal override string Path => "cuo:game/state";
    internal override global::CuoModSdk.Types.GameState Lift(byte* p) => TypedGen.LiftGameState(p);
    protected override void Lower(in global::CuoModSdk.Types.GameState v, byte* p) => TypedGen.LowerGameState(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GameState now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGameState((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[1];
        var p = (byte*)ret;
        TypedImports.Get_State(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 1, 1).CopyTo(new Span<byte>(rec, 1));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_State(r, *(rec + 0));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_State(c, *(rec + 0));
    }
}

/// <summary><c>cuo:gump/container</c> (container-window).</summary>
internal sealed unsafe class CodecContainer : TypedCodec<global::CuoModSdk.Types.ContainerWindow>
{
    internal override int Size => 4;
    internal override string Path => "cuo:gump/container";
    internal override global::CuoModSdk.Types.ContainerWindow Lift(byte* p) => TypedGen.LiftContainerWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerWindow v, byte* p) => TypedGen.LowerContainerWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Container(b, (int)*(uint*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Container(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Container(q, (long)e, t, (int)*(uint*)(rec + 0));
    }
}

/// <summary>The <c>cuo:gump/container-event</c> event, typed.</summary>
internal sealed unsafe class EventContainerEvent : TypedEvent<global::CuoModSdk.Types.ContainerEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ContainerEvent v)
    {
        var buf = stackalloc ulong[2];
        var rec = (byte*)buf;
        TypedGen.LowerContainerEvent(v, rec);
        TypedImports.Send_ContainerEvent(c, (int)*(uint*)(rec + 0), *(rec + 4), *(ushort*)(rec + 6), *(rec + 8));
    }
    internal override global::CuoModSdk.Types.ContainerEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_ContainerEvent(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ContainerEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftContainerEvent(list + i * 12);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:gump/container-event</c> (container-event).</summary>
internal sealed unsafe class CodecContainerEvent : TypedCodec<global::CuoModSdk.Types.ContainerEvent>
{
    internal override int Size => 12;
    internal override string Path => "cuo:gump/container-event";
    internal override global::CuoModSdk.Types.ContainerEvent Lift(byte* p) => TypedGen.LiftContainerEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerEvent v, byte* p) => TypedGen.LowerContainerEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerEvent now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerEvent((byte*)mine, original);
    }
}

/// <summary><c>cuo:gump/container-positions</c> (container-positions).</summary>
internal sealed unsafe class CodecContainerPositions : TypedCodec<global::CuoModSdk.Types.ContainerPositions>
{
    internal override int Size => 8;
    internal override string Path => "cuo:gump/container-positions";
    internal override global::CuoModSdk.Types.ContainerPositions Lift(byte* p) => TypedGen.LiftContainerPositions(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerPositions v, byte* p) => TypedGen.LowerContainerPositions(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerPositions now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerPositions((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeContainerPositions(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_ContainerPositions(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_ContainerPositions(r, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_ContainerPositions(c, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary>The <c>cuo:gump/container-slot</c> event, typed.</summary>
internal sealed unsafe class EventContainerSlot : TypedEvent<global::CuoModSdk.Types.ContainerSlotEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ContainerSlotEvent v)
    {
        var buf = stackalloc ulong[3];
        var rec = (byte*)buf;
        TypedGen.LowerContainerSlotEvent(v, rec);
        TypedImports.Send_ContainerSlot(c, *(rec + 0), (int)*(uint*)(rec + 4), (int)*(uint*)(rec + 8), *(ushort*)(rec + 12), *(ushort*)(rec + 14), *(ushort*)(rec + 16), *(ushort*)(rec + 18), *(ushort*)(rec + 20));
    }
    internal override global::CuoModSdk.Types.ContainerSlotEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_ContainerSlot(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ContainerSlotEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftContainerSlotEvent(list + i * 24);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:gump/container-slot</c> (container-slot-event).</summary>
internal sealed unsafe class CodecContainerSlot : TypedCodec<global::CuoModSdk.Types.ContainerSlotEvent>
{
    internal override int Size => 24;
    internal override string Path => "cuo:gump/container-slot";
    internal override global::CuoModSdk.Types.ContainerSlotEvent Lift(byte* p) => TypedGen.LiftContainerSlotEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerSlotEvent v, byte* p) => TypedGen.LowerContainerSlotEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerSlotEvent now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerSlotEvent((byte*)mine, original);
    }
}

/// <summary><c>cuo:gump/container-tag</c> (container-gump-tag).</summary>
internal sealed unsafe class CodecContainerTag : TypedCodec<global::CuoModSdk.Types.ContainerGumpTag>
{
    internal override int Size => 24;
    internal override string Path => "cuo:gump/container-tag";
    internal override global::CuoModSdk.Types.ContainerGumpTag Lift(byte* p) => TypedGen.LiftContainerGumpTag(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerGumpTag v, byte* p) => TypedGen.LowerContainerGumpTag(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerGumpTag now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerGumpTag((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_ContainerTag(b, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(float*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_ContainerTag(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_ContainerTag(q, (long)e, t, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(float*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20));
    }
}

/// <summary>The <c>cuo:gump/context-menu</c> event, typed.</summary>
internal sealed unsafe class EventContextMenu : TypedEvent<global::CuoModSdk.Types.ContextMenuEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ContextMenuEvent v)
    {
        var buf = stackalloc ulong[2];
        var rec = (byte*)buf;
        TypedGen.LowerContextMenuEvent(v, rec);
        TypedImports.Send_ContextMenu(c, (int)*(uint*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8));
    }
    internal override global::CuoModSdk.Types.ContextMenuEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_ContextMenu(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ContextMenuEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftContextMenuEvent(list + i * 12);
            TypedGen.FreeContextMenuEvent(list + i * 12);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:gump/context-menu</c> (context-menu-event).</summary>
internal sealed unsafe class CodecContextMenu : TypedCodec<global::CuoModSdk.Types.ContextMenuEvent>
{
    internal override int Size => 12;
    internal override string Path => "cuo:gump/context-menu";
    internal override global::CuoModSdk.Types.ContextMenuEvent Lift(byte* p) => TypedGen.LiftContextMenuEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.ContextMenuEvent v, byte* p) => TypedGen.LowerContextMenuEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContextMenuEvent now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContextMenuEvent((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeContextMenuEvent(p);
}

/// <summary><c>cuo:gump/grid-container</c> (grid-container-window).</summary>
internal sealed unsafe class CodecGridContainer : TypedCodec<global::CuoModSdk.Types.GridContainerWindow>
{
    internal override int Size => 4;
    internal override string Path => "cuo:gump/grid-container";
    internal override global::CuoModSdk.Types.GridContainerWindow Lift(byte* p) => TypedGen.LiftGridContainerWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.GridContainerWindow v, byte* p) => TypedGen.LowerGridContainerWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GridContainerWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGridContainerWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_GridContainer(b, (int)*(uint*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GridContainer(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_GridContainer(q, (long)e, t, (int)*(uint*)(rec + 0));
    }
}

/// <summary><c>cuo:gump/grid-loot</c> (grid-loot-window).</summary>
internal sealed unsafe class CodecGridLoot : TypedCodec<global::CuoModSdk.Types.GridLootWindow>
{
    internal override int Size => 24;
    internal override string Path => "cuo:gump/grid-loot";
    internal override global::CuoModSdk.Types.GridLootWindow Lift(byte* p) => TypedGen.LiftGridLootWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.GridLootWindow v, byte* p) => TypedGen.LowerGridLootWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GridLootWindow now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGridLootWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_GridLoot(b, (int)*(uint*)(rec + 0), *(long*)(rec + 8), *(int*)(rec + 16));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GridLoot(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_GridLoot(q, (long)e, t, (int)*(uint*)(rec + 0), *(long*)(rec + 8), *(int*)(rec + 16));
    }
}

/// <summary><c>cuo:gump/health-bar</c> (health-bar-window).</summary>
internal sealed unsafe class CodecHealthBar : TypedCodec<global::CuoModSdk.Types.HealthBarWindow>
{
    internal override int Size => 12;
    internal override string Path => "cuo:gump/health-bar";
    internal override global::CuoModSdk.Types.HealthBarWindow Lift(byte* p) => TypedGen.LiftHealthBarWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.HealthBarWindow v, byte* p) => TypedGen.LowerHealthBarWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.HealthBarWindow now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqHealthBarWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_HealthBar(b, (int)*(uint*)(rec + 0), *(rec + 4), *(rec + 5), *(rec + 6), *(rec + 7), *(rec + 8), *(rec + 9));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_HealthBar(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_HealthBar(q, (long)e, t, (int)*(uint*)(rec + 0), *(rec + 4), *(rec + 5), *(rec + 6), *(rec + 7), *(rec + 8), *(rec + 9));
    }
}

/// <summary><c>cuo:gump/server</c> (server-gump).</summary>
internal sealed unsafe class CodecServer : TypedCodec<global::CuoModSdk.Types.ServerGump>
{
    internal override int Size => 60;
    internal override string Path => "cuo:gump/server";
    internal override global::CuoModSdk.Types.ServerGump Lift(byte* p) => TypedGen.LiftServerGump(p);
    protected override void Lower(in global::CuoModSdk.Types.ServerGump v, byte* p) => TypedGen.LowerServerGump(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ServerGump now, byte* original)
    {
        var mine = stackalloc ulong[8];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqServerGump((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeServerGump(p);
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Server(q, t, ret);
}

/// <summary>The <c>cuo:input/consume</c> event, typed.</summary>
internal sealed unsafe class EventConsume : TypedEvent<global::CuoModSdk.Types.ModInputConsume>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModInputConsume v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerInputConsume(v, rec);
        TypedImports.Send_Consume(c, *(rec + 0), *(rec + 1));
    }
    internal override global::CuoModSdk.Types.ModInputConsume[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_Consume(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ModInputConsume[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftInputConsume(list + i * 2);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:input/consume</c> (input-consume).</summary>
internal sealed unsafe class CodecConsume : TypedCodec<global::CuoModSdk.Types.ModInputConsume>
{
    internal override int Size => 2;
    internal override string Path => "cuo:input/consume";
    internal override global::CuoModSdk.Types.ModInputConsume Lift(byte* p) => TypedGen.LiftInputConsume(p);
    protected override void Lower(in global::CuoModSdk.Types.ModInputConsume v, byte* p) => TypedGen.LowerInputConsume(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModInputConsume now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqInputConsume((byte*)mine, original);
    }
}

/// <summary><c>cuo:input/host-hotkeys</c> (host-hotkeys).</summary>
internal sealed unsafe class CodecHostHotkeys : TypedCodec<global::CuoModSdk.Types.HostHotkeys>
{
    internal override int Size => 8;
    internal override string Path => "cuo:input/host-hotkeys";
    internal override global::CuoModSdk.Types.HostHotkeys Lift(byte* p) => TypedGen.LiftHostHotkeys(p);
    protected override void Lower(in global::CuoModSdk.Types.HostHotkeys v, byte* p) => TypedGen.LowerHostHotkeys(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.HostHotkeys now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqHostHotkeys((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeHostHotkeys(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_HostHotkeys(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
}

/// <summary>The <c>cuo:input/hotkey</c> event, typed.</summary>
internal sealed unsafe class EventHotkey : TypedEvent<global::CuoModSdk.Types.ModHotkeyFired>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModHotkeyFired v)
    {
        var buf = stackalloc ulong[4];
        var rec = (byte*)buf;
        TypedGen.LowerModHotkeyFired(v, rec);
        TypedImports.Send_Hotkey(c, *(int*)(rec + 0), *(int*)(rec + 4), *(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(rec + 20), *(rec + 21), *(rec + 22), *(int*)(rec + 24), *(rec + 28));
    }
    internal override global::CuoModSdk.Types.ModHotkeyFired[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_Hotkey(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ModHotkeyFired[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftModHotkeyFired(list + i * 32);
            TypedGen.FreeModHotkeyFired(list + i * 32);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:input/hotkey</c> (mod-hotkey-fired).</summary>
internal sealed unsafe class CodecHotkey : TypedCodec<global::CuoModSdk.Types.ModHotkeyFired>
{
    internal override int Size => 32;
    internal override string Path => "cuo:input/hotkey";
    internal override global::CuoModSdk.Types.ModHotkeyFired Lift(byte* p) => TypedGen.LiftModHotkeyFired(p);
    protected override void Lower(in global::CuoModSdk.Types.ModHotkeyFired v, byte* p) => TypedGen.LowerModHotkeyFired(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModHotkeyFired now, byte* original)
    {
        var mine = stackalloc ulong[4];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqModHotkeyFired((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeModHotkeyFired(p);
}

/// <summary><c>cuo:input/mod-hotkeys</c> (mod-hotkey-bindings).</summary>
internal sealed unsafe class CodecModHotkeys : TypedCodec<global::CuoModSdk.Types.ModHotkeyBindings>
{
    internal override int Size => 12;
    internal override string Path => "cuo:input/mod-hotkeys";
    internal override global::CuoModSdk.Types.ModHotkeyBindings Lift(byte* p) => TypedGen.LiftModHotkeyBindings(p);
    protected override void Lower(in global::CuoModSdk.Types.ModHotkeyBindings v, byte* p) => TypedGen.LowerModHotkeyBindings(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModHotkeyBindings now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqModHotkeyBindings((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeModHotkeyBindings(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_ModHotkeys(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 12).CopyTo(new Span<byte>(rec, 12));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_ModHotkeys(r, *(int*)(rec + 0), *(int*)(rec + 4), *(rec + 8));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_ModHotkeys(c, *(int*)(rec + 0), *(int*)(rec + 4), *(rec + 8));
    }
}

/// <summary><c>cuo:input/world-single-click</c> (world-single-click).</summary>
internal sealed unsafe class CodecWorldSingleClick : TypedCodec<global::CuoModSdk.Types.WorldSingleClick>
{
    internal override int Size => 16;
    internal override string Path => "cuo:input/world-single-click";
    internal override global::CuoModSdk.Types.WorldSingleClick Lift(byte* p) => TypedGen.LiftWorldSingleClick(p);
    protected override void Lower(in global::CuoModSdk.Types.WorldSingleClick v, byte* p) => TypedGen.LowerWorldSingleClick(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.WorldSingleClick now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqWorldSingleClick((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[3];
        var p = (byte*)ret;
        TypedImports.Get_WorldSingleClick(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 8, 16).CopyTo(new Span<byte>(rec, 16));
        return true;
    }
}

/// <summary>The <c>cuo:item/drop-sent</c> event, typed.</summary>
internal sealed unsafe class EventDropSent : TypedEvent<global::CuoModSdk.Types.ItemDropSent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ItemDropSent v)
    {
        var buf = stackalloc ulong[2];
        var rec = (byte*)buf;
        TypedGen.LowerItemDropSent(v, rec);
        TypedImports.Send_DropSent(c, (int)*(uint*)(rec + 0), *(ushort*)(rec + 4), *(ushort*)(rec + 6), *(sbyte*)(rec + 8), (int)*(uint*)(rec + 12));
    }
    internal override global::CuoModSdk.Types.ItemDropSent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_DropSent(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ItemDropSent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftItemDropSent(list + i * 16);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:item/drop-sent</c> (item-drop-sent).</summary>
internal sealed unsafe class CodecDropSent : TypedCodec<global::CuoModSdk.Types.ItemDropSent>
{
    internal override int Size => 16;
    internal override string Path => "cuo:item/drop-sent";
    internal override global::CuoModSdk.Types.ItemDropSent Lift(byte* p) => TypedGen.LiftItemDropSent(p);
    protected override void Lower(in global::CuoModSdk.Types.ItemDropSent v, byte* p) => TypedGen.LowerItemDropSent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ItemDropSent now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqItemDropSent((byte*)mine, original);
    }
}

/// <summary>The <c>cuo:item/move-result</c> event, typed.</summary>
internal sealed unsafe class EventMoveResult : TypedEvent<global::CuoModSdk.Types.ItemMoveResult>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ItemMoveResult v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerItemMoveResult(v, rec);
        TypedImports.Send_MoveResult(c, *(rec + 0), *(rec + 1));
    }
    internal override global::CuoModSdk.Types.ItemMoveResult[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_MoveResult(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ItemMoveResult[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftItemMoveResult(list + i * 2);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:item/move-result</c> (item-move-result).</summary>
internal sealed unsafe class CodecMoveResult : TypedCodec<global::CuoModSdk.Types.ItemMoveResult>
{
    internal override int Size => 2;
    internal override string Path => "cuo:item/move-result";
    internal override global::CuoModSdk.Types.ItemMoveResult Lift(byte* p) => TypedGen.LiftItemMoveResult(p);
    protected override void Lower(in global::CuoModSdk.Types.ItemMoveResult v, byte* p) => TypedGen.LowerItemMoveResult(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ItemMoveResult now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqItemMoveResult((byte*)mine, original);
    }
}

/// <summary><c>cuo:options/schema</c> (mod-options-schema).</summary>
internal sealed unsafe class CodecSchema : TypedCodec<global::CuoModSdk.Types.ModOptionsSchema>
{
    internal override int Size => 8;
    internal override string Path => "cuo:options/schema";
    internal override global::CuoModSdk.Types.ModOptionsSchema Lift(byte* p) => TypedGen.LiftModOptionsSchema(p);
    protected override void Lower(in global::CuoModSdk.Types.ModOptionsSchema v, byte* p) => TypedGen.LowerModOptionsSchema(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModOptionsSchema now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqModOptionsSchema((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeModOptionsSchema(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_Schema(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_Schema(r, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_Schema(c, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary><c>cuo:options/values</c> (mod-options-values).</summary>
internal sealed unsafe class CodecValues : TypedCodec<global::CuoModSdk.Types.ModOptionsValues>
{
    internal override int Size => 8;
    internal override string Path => "cuo:options/values";
    internal override global::CuoModSdk.Types.ModOptionsValues Lift(byte* p) => TypedGen.LiftModOptionsValues(p);
    protected override void Lower(in global::CuoModSdk.Types.ModOptionsValues v, byte* p) => TypedGen.LowerModOptionsValues(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModOptionsValues now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqModOptionsValues((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeModOptionsValues(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_Values(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
}

/// <summary><c>cuo:player/buffs</c> (player-buffs).</summary>
internal sealed unsafe class CodecBuffs : TypedCodec<global::CuoModSdk.Types.PlayerBuffs>
{
    internal override int Size => 8;
    internal override string Path => "cuo:player/buffs";
    internal override global::CuoModSdk.Types.PlayerBuffs Lift(byte* p) => TypedGen.LiftPlayerBuffs(p);
    protected override void Lower(in global::CuoModSdk.Types.PlayerBuffs v, byte* p) => TypedGen.LowerPlayerBuffs(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PlayerBuffs now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPlayerBuffs((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreePlayerBuffs(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_Buffs(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
}

/// <summary><c>cuo:player/grabbed-item</c> (grabbed-item).</summary>
internal sealed unsafe class CodecGrabbedItem : TypedCodec<global::CuoModSdk.Types.GrabbedItem>
{
    internal override int Size => 64;
    internal override string Path => "cuo:player/grabbed-item";
    internal override global::CuoModSdk.Types.GrabbedItem Lift(byte* p) => TypedGen.LiftGrabbedItem(p);
    protected override void Lower(in global::CuoModSdk.Types.GrabbedItem v, byte* p) => TypedGen.LowerGrabbedItem(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GrabbedItem now, byte* original)
    {
        var mine = stackalloc ulong[8];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGrabbedItem((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[9];
        var p = (byte*)ret;
        TypedImports.Get_GrabbedItem(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 8, 64).CopyTo(new Span<byte>(rec, 64));
        return true;
    }
}

/// <summary><c>cuo:player/skills</c> (player-skills).</summary>
internal sealed unsafe class CodecSkills : TypedCodec<global::CuoModSdk.Types.PlayerSkills>
{
    internal override int Size => 12;
    internal override string Path => "cuo:player/skills";
    internal override global::CuoModSdk.Types.PlayerSkills Lift(byte* p) => TypedGen.LiftPlayerSkills(p);
    protected override void Lower(in global::CuoModSdk.Types.PlayerSkills v, byte* p) => TypedGen.LowerPlayerSkills(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PlayerSkills now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPlayerSkills((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreePlayerSkills(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_Skills(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 12).CopyTo(new Span<byte>(rec, 12));
        return true;
    }
}

/// <summary><c>cuo:player/stat-locks</c> (stat-locks).</summary>
internal sealed unsafe class CodecStatLocks : TypedCodec<global::CuoModSdk.Types.StatLocks>
{
    internal override int Size => 3;
    internal override string Path => "cuo:player/stat-locks";
    internal override global::CuoModSdk.Types.StatLocks Lift(byte* p) => TypedGen.LiftStatLocks(p);
    protected override void Lower(in global::CuoModSdk.Types.StatLocks v, byte* p) => TypedGen.LowerStatLocks(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.StatLocks now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqStatLocks((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_StatLocks(q, t, ret);
}

/// <summary>The <c>cuo:target/local-result</c> event, typed.</summary>
internal sealed unsafe class EventLocalResult : TypedEvent<global::CuoModSdk.Types.LocalTargetResultEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.LocalTargetResultEvent v)
    {
        var buf = stackalloc ulong[3];
        var rec = (byte*)buf;
        TypedGen.LowerLocalTargetResultEvent(v, rec);
        TypedImports.Send_LocalResult(c, *(long*)(rec + 0), (int)*(uint*)(rec + 8), *(ushort*)(rec + 12), *(ushort*)(rec + 14), *(ushort*)(rec + 16), *(sbyte*)(rec + 18), *(rec + 19));
    }
    internal override global::CuoModSdk.Types.LocalTargetResultEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_LocalResult(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.LocalTargetResultEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftLocalTargetResultEvent(list + i * 24);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:target/local-result</c> (local-target-result-event).</summary>
internal sealed unsafe class CodecLocalResult : TypedCodec<global::CuoModSdk.Types.LocalTargetResultEvent>
{
    internal override int Size => 24;
    internal override string Path => "cuo:target/local-result";
    internal override global::CuoModSdk.Types.LocalTargetResultEvent Lift(byte* p) => TypedGen.LiftLocalTargetResultEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.LocalTargetResultEvent v, byte* p) => TypedGen.LowerLocalTargetResultEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.LocalTargetResultEvent now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqLocalTargetResultEvent((byte*)mine, original);
    }
}

/// <summary><c>cuo:target/state</c> (targeting-state).</summary>
internal sealed unsafe class CodecTargetState : TypedCodec<global::CuoModSdk.Types.TargetingState>
{
    internal override int Size => 36;
    internal override string Path => "cuo:target/state";
    internal override global::CuoModSdk.Types.TargetingState Lift(byte* p) => TypedGen.LiftTargetingState(p);
    protected override void Lower(in global::CuoModSdk.Types.TargetingState v, byte* p) => TypedGen.LowerTargetingState(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TargetingState now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTargetingState((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[5];
        var p = (byte*)ret;
        TypedImports.Get_TargetState(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 36).CopyTo(new Span<byte>(rec, 36));
        return true;
    }
}

/// <summary><c>cuo:ui/anchorable</c> (ui-anchorable).</summary>
internal sealed unsafe class CodecAnchorable : TypedCodec<global::CuoModSdk.Types.UiAnchorable>
{
    internal override int Size => 4;
    internal override string Path => "cuo:ui/anchorable";
    internal override global::CuoModSdk.Types.UiAnchorable Lift(byte* p) => TypedGen.LiftUiAnchorable(p);
    protected override void Lower(in global::CuoModSdk.Types.UiAnchorable v, byte* p) => TypedGen.LowerUiAnchorable(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiAnchorable now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiAnchorable((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Anchorable(b, *(int*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Anchorable(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Anchorable(q, (long)e, t, *(int*)(rec + 0));
    }
}

/// <summary><c>cuo:ui/border-color</c> (border-color).</summary>
internal sealed unsafe class CodecBorderColor : TypedCodec<global::CuoModSdk.Types.BorderColor>
{
    internal override int Size => 16;
    internal override string Path => "cuo:ui/border-color";
    internal override global::CuoModSdk.Types.BorderColor Lift(byte* p) => TypedGen.LiftBorderColor(p);
    protected override void Lower(in global::CuoModSdk.Types.BorderColor v, byte* p) => TypedGen.LowerBorderColor(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.BorderColor now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqBorderColor((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_BorderColor(b, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_BorderColor(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_BorderColor(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12));
    }
}

/// <summary><c>cuo:ui/button</c> (uo-button).</summary>
internal sealed unsafe class CodecButton : TypedCodec<global::CuoModSdk.Types.UOButton>
{
    internal override int Size => 6;
    internal override string Path => "cuo:ui/button";
    internal override global::CuoModSdk.Types.UOButton Lift(byte* p) => TypedGen.LiftUoButton(p);
    protected override void Lower(in global::CuoModSdk.Types.UOButton v, byte* p) => TypedGen.LowerUoButton(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UOButton now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUoButton((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Button(b, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(ushort*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Button(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Button(q, (long)e, t, *(ushort*)(rec + 0), *(ushort*)(rec + 2), *(ushort*)(rec + 4));
    }
}

/// <summary>The <c>cuo:ui/click</c> event, typed.</summary>
internal sealed unsafe class EventClick : TypedEvent<global::CuoModSdk.Types.ModClick>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModClick v) => TypedImports.Send_Click(c);
    internal override global::CuoModSdk.Types.ModClick[] Read(int e)
    {
        var n = TypedImports.Read_Click(e);
        return n <= 0 ? [] : new global::CuoModSdk.Types.ModClick[n];
    }
}

/// <summary><c>cuo:ui/computed</c> (computed-node).</summary>
internal sealed unsafe class CodecComputed : TypedCodec<global::CuoModSdk.Types.ComputedNode>
{
    internal override int Size => 24;
    internal override string Path => "cuo:ui/computed";
    internal override global::CuoModSdk.Types.ComputedNode Lift(byte* p) => TypedGen.LiftComputedNode(p);
    protected override void Lower(in global::CuoModSdk.Types.ComputedNode v, byte* p) => TypedGen.LowerComputedNode(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ComputedNode now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqComputedNode((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Computed(q, t, ret);
}

/// <summary><c>cuo:ui/container-item</c> (container-item-ui).</summary>
internal sealed unsafe class CodecContainerItem : TypedCodec<global::CuoModSdk.Types.ContainerItemUI>
{
    internal override int Size => 40;
    internal override string Path => "cuo:ui/container-item";
    internal override global::CuoModSdk.Types.ContainerItemUI Lift(byte* p) => TypedGen.LiftContainerItemUi(p);
    protected override void Lower(in global::CuoModSdk.Types.ContainerItemUI v, byte* p) => TypedGen.LowerContainerItemUi(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ContainerItemUI now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqContainerItemUi((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_ContainerItem(b, *(long*)(rec + 0), (int)*(uint*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(float*)(rec + 20), *(float*)(rec + 24), *(float*)(rec + 28), *(float*)(rec + 32));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_ContainerItem(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_ContainerItem(q, (long)e, t, *(long*)(rec + 0), (int)*(uint*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(float*)(rec + 20), *(float*)(rec + 24), *(float*)(rec + 28), *(float*)(rec + 32));
    }
}

/// <summary><c>cuo:ui/custom</c> (ui-custom).</summary>
internal sealed unsafe class CodecCustom : TypedCodec<global::CuoModSdk.Types.UiCustom>
{
    internal override int Size => 24;
    internal override string Path => "cuo:ui/custom";
    internal override global::CuoModSdk.Types.UiCustom Lift(byte* p) => TypedGen.LiftUiCustom(p);
    protected override void Lower(in global::CuoModSdk.Types.UiCustom v, byte* p) => TypedGen.LowerUiCustom(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiCustom now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiCustom((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Custom(b, *(rec + 0), (int)*(uint*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(rec + 20));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Custom(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Custom(q, (long)e, t, *(rec + 0), (int)*(uint*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(rec + 20));
    }
}

/// <summary><c>cuo:ui/editable-text</c> (editable-text).</summary>
internal sealed unsafe class CodecEditableText : TypedCodec<global::CuoModSdk.Types.EditableText>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ui/editable-text";
    internal override global::CuoModSdk.Types.EditableText Lift(byte* p) => TypedGen.LiftEditableText(p);
    protected override void Lower(in global::CuoModSdk.Types.EditableText v, byte* p) => TypedGen.LowerEditableText(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.EditableText now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqEditableText((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_EditableText(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_EditableText(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_EditableText(q, (long)e, t, *(rec + 0));
    }
}

/// <summary>The <c>cuo:ui/hover</c> event, typed.</summary>
internal sealed unsafe class EventHover : TypedEvent<global::CuoModSdk.Types.ModHover>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModHover v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerUiHover(v, rec);
        TypedImports.Send_Hover(c, *(rec + 0));
    }
    internal override global::CuoModSdk.Types.ModHover[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_Hover(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ModHover[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftUiHover(list + i * 1);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:ui/hover</c> (ui-hover).</summary>
internal sealed unsafe class CodecHover : TypedCodec<global::CuoModSdk.Types.ModHover>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ui/hover";
    internal override global::CuoModSdk.Types.ModHover Lift(byte* p) => TypedGen.LiftUiHover(p);
    protected override void Lower(in global::CuoModSdk.Types.ModHover v, byte* p) => TypedGen.LowerUiHover(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModHover now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiHover((byte*)mine, original);
    }
}

/// <summary><c>cuo:ui/hover-tint</c> (ui-hover-tint).</summary>
internal sealed unsafe class CodecHoverTint : TypedCodec<global::CuoModSdk.Types.UiHoverTint>
{
    internal override int Size => 32;
    internal override string Path => "cuo:ui/hover-tint";
    internal override global::CuoModSdk.Types.UiHoverTint Lift(byte* p) => TypedGen.LiftUiHoverTint(p);
    protected override void Lower(in global::CuoModSdk.Types.UiHoverTint v, byte* p) => TypedGen.LowerUiHoverTint(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiHoverTint now, byte* original)
    {
        var mine = stackalloc ulong[4];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiHoverTint((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_HoverTint(b, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(float*)(rec + 20), *(float*)(rec + 24), *(float*)(rec + 28));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_HoverTint(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_HoverTint(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(float*)(rec + 20), *(float*)(rec + 24), *(float*)(rec + 28));
    }
}

/// <summary><c>cuo:ui/name</c> (ui-name).</summary>
internal sealed unsafe class CodecUiName : TypedCodec<global::CuoModSdk.Types.UiName>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/name";
    internal override global::CuoModSdk.Types.UiName Lift(byte* p) => TypedGen.LiftUiName(p);
    protected override void Lower(in global::CuoModSdk.Types.UiName v, byte* p) => TypedGen.LowerUiName(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiName now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiName((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeUiName(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_UiName(b, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_UiName(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_UiName(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary><c>cuo:ui/pick</c> (ui-pick).</summary>
internal sealed unsafe class CodecPick : TypedCodec<global::CuoModSdk.Types.UiPick>
{
    internal override int Size => 32;
    internal override string Path => "cuo:ui/pick";
    internal override global::CuoModSdk.Types.UiPick Lift(byte* p) => TypedGen.LiftUiPick(p);
    protected override void Lower(in global::CuoModSdk.Types.UiPick v, byte* p) => TypedGen.LowerUiPick(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiPick now, byte* original)
    {
        var mine = stackalloc ulong[4];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiPick((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[5];
        var p = (byte*)ret;
        TypedImports.Get_Pick(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 8, 32).CopyTo(new Span<byte>(rec, 32));
        return true;
    }
}

/// <summary><c>cuo:ui/resizable</c> (ui-resizable).</summary>
internal sealed unsafe class CodecResizable : TypedCodec<global::CuoModSdk.Types.UiResizable>
{
    internal override int Size => 28;
    internal override string Path => "cuo:ui/resizable";
    internal override global::CuoModSdk.Types.UiResizable Lift(byte* p) => TypedGen.LiftUiResizable(p);
    protected override void Lower(in global::CuoModSdk.Types.UiResizable v, byte* p) => TypedGen.LowerUiResizable(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiResizable now, byte* original)
    {
        var mine = stackalloc ulong[4];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiResizable((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Resizable(b, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(float*)(rec + 20), *(rec + 24));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Resizable(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Resizable(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4), *(float*)(rec + 8), *(float*)(rec + 12), *(float*)(rec + 16), *(float*)(rec + 20), *(rec + 24));
    }
}

/// <summary>The <c>cuo:ui/right-click</c> event, typed.</summary>
internal sealed unsafe class EventRightClick : TypedEvent<global::CuoModSdk.Types.ModRightClick>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModRightClick v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerUiRightClick(v, rec);
        TypedImports.Send_RightClick(c, *(float*)(rec + 0), *(float*)(rec + 4));
    }
    internal override global::CuoModSdk.Types.ModRightClick[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_RightClick(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ModRightClick[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftUiRightClick(list + i * 8);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:ui/right-click</c> (ui-right-click).</summary>
internal sealed unsafe class CodecRightClick : TypedCodec<global::CuoModSdk.Types.ModRightClick>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/right-click";
    internal override global::CuoModSdk.Types.ModRightClick Lift(byte* p) => TypedGen.LiftUiRightClick(p);
    protected override void Lower(in global::CuoModSdk.Types.ModRightClick v, byte* p) => TypedGen.LowerUiRightClick(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModRightClick now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiRightClick((byte*)mine, original);
    }
}

/// <summary><c>cuo:ui/scroll</c> (scroll-position).</summary>
internal sealed unsafe class CodecScroll : TypedCodec<global::CuoModSdk.Types.ScrollPosition>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/scroll";
    internal override global::CuoModSdk.Types.ScrollPosition Lift(byte* p) => TypedGen.LiftScrollPosition(p);
    protected override void Lower(in global::CuoModSdk.Types.ScrollPosition v, byte* p) => TypedGen.LowerScrollPosition(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ScrollPosition now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqScrollPosition((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Scroll(b, *(float*)(rec + 0), *(float*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Scroll(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Scroll(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4));
    }
}

/// <summary><c>cuo:ui/scrollbar</c> (ui-scrollbar).</summary>
internal sealed unsafe class CodecScrollbar : TypedCodec<global::CuoModSdk.Types.UiScrollbar>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/scrollbar";
    internal override global::CuoModSdk.Types.UiScrollbar Lift(byte* p) => TypedGen.LiftUiScrollbar(p);
    protected override void Lower(in global::CuoModSdk.Types.UiScrollbar v, byte* p) => TypedGen.LowerUiScrollbar(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiScrollbar now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiScrollbar((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Scrollbar(b, *(float*)(rec + 0), *(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Scrollbar(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Scrollbar(q, (long)e, t, *(float*)(rec + 0), *(rec + 4));
    }
}

/// <summary><c>cuo:ui/stat-lock-button</c> (stat-lock-button).</summary>
internal sealed unsafe class CodecStatLockButton : TypedCodec<global::CuoModSdk.Types.StatLockButton>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ui/stat-lock-button";
    internal override global::CuoModSdk.Types.StatLockButton Lift(byte* p) => TypedGen.LiftStatLockButton(p);
    protected override void Lower(in global::CuoModSdk.Types.StatLockButton v, byte* p) => TypedGen.LowerStatLockButton(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.StatLockButton now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqStatLockButton((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_StatLockButton(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_StatLockButton(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_StatLockButton(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:ui/statusbar-window</c> (status-bar-window).</summary>
internal sealed unsafe class CodecStatusbarWindow : TypedCodec<global::CuoModSdk.Types.StatusBarWindow>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/statusbar-window";
    internal override global::CuoModSdk.Types.StatusBarWindow Lift(byte* p) => TypedGen.LiftStatusBarWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.StatusBarWindow v, byte* p) => TypedGen.LowerStatusBarWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.StatusBarWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqStatusBarWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_StatusbarWindow(b, *(float*)(rec + 0), *(float*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_StatusbarWindow(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_StatusbarWindow(q, (long)e, t, *(float*)(rec + 0), *(float*)(rec + 4));
    }
}

/// <summary><c>cuo:ui/supersedes</c> (mod-supersedes).</summary>
internal sealed unsafe class CodecSupersedes : TypedCodec<global::CuoModSdk.Types.ModSupersedes>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/supersedes";
    internal override global::CuoModSdk.Types.ModSupersedes Lift(byte* p) => TypedGen.LiftModSupersedes(p);
    protected override void Lower(in global::CuoModSdk.Types.ModSupersedes v, byte* p) => TypedGen.LowerModSupersedes(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModSupersedes now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqModSupersedes((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeModSupersedes(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Supersedes(b, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Supersedes(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Supersedes(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary><c>cuo:ui/surface</c> (ui-surface).</summary>
internal sealed unsafe class CodecSurface : TypedCodec<global::CuoModSdk.Types.UiSurface>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/surface";
    internal override global::CuoModSdk.Types.UiSurface Lift(byte* p) => TypedGen.LiftUiSurface(p);
    protected override void Lower(in global::CuoModSdk.Types.UiSurface v, byte* p) => TypedGen.LowerUiSurface(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiSurface now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiSurface((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_Surface(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
}

/// <summary><c>cuo:ui/text-caret</c> (text-caret).</summary>
internal sealed unsafe class CodecTextCaret : TypedCodec<global::CuoModSdk.Types.TextCaret>
{
    internal override int Size => 40;
    internal override string Path => "cuo:ui/text-caret";
    internal override global::CuoModSdk.Types.TextCaret Lift(byte* p) => TypedGen.LiftTextCaret(p);
    protected override void Lower(in global::CuoModSdk.Types.TextCaret v, byte* p) => TypedGen.LowerTextCaret(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextCaret now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextCaret((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[6];
        var p = (byte*)ret;
        TypedImports.Get_TextCaret(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 8, 40).CopyTo(new Span<byte>(rec, 40));
        return true;
    }
}

/// <summary><c>cuo:ui/text-hue</c> (text-hue).</summary>
internal sealed unsafe class CodecTextHue : TypedCodec<global::CuoModSdk.Types.TextHue>
{
    internal override int Size => 2;
    internal override string Path => "cuo:ui/text-hue";
    internal override global::CuoModSdk.Types.TextHue Lift(byte* p) => TypedGen.LiftTextHue(p);
    protected override void Lower(in global::CuoModSdk.Types.TextHue v, byte* p) => TypedGen.LowerTextHue(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextHue now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextHue((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_TextHue(b, *(ushort*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_TextHue(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_TextHue(q, (long)e, t, *(ushort*)(rec + 0));
    }
}

/// <summary><c>cuo:ui/text-spans</c> (text-spans).</summary>
internal sealed unsafe class CodecTextSpans : TypedCodec<global::CuoModSdk.Types.TextSpans>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/text-spans";
    internal override global::CuoModSdk.Types.TextSpans Lift(byte* p) => TypedGen.LiftTextSpans(p);
    protected override void Lower(in global::CuoModSdk.Types.TextSpans v, byte* p) => TypedGen.LowerTextSpans(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextSpans now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextSpans((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeTextSpans(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_TextSpans(b, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_TextSpans(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_TextSpans(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}

/// <summary><c>cuo:ui/text-wrap</c> (text-wrap).</summary>
internal sealed unsafe class CodecTextWrap : TypedCodec<global::CuoModSdk.Types.TextWrap>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ui/text-wrap";
    internal override global::CuoModSdk.Types.TextWrap Lift(byte* p) => TypedGen.LiftTextWrap(p);
    protected override void Lower(in global::CuoModSdk.Types.TextWrap v, byte* p) => TypedGen.LowerTextWrap(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextWrap now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextWrap((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_TextWrap(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_TextWrap(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_TextWrap(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:ui/topbar</c> (top-bar).</summary>
internal sealed unsafe class CodecTopBar : TypedCodec<global::CuoModSdk.Types.TopBar>
{
    internal override int Size => 1;
    internal override string Path => "cuo:ui/topbar";
    internal override global::CuoModSdk.Types.TopBar Lift(byte* p) => TypedGen.LiftTopBar(p);
    protected override void Lower(in global::CuoModSdk.Types.TopBar v, byte* p) => TypedGen.LowerTopBar(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TopBar now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTopBar((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Topbar(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Topbar(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Topbar(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:ui/tooltip</c> (ui-tooltip).</summary>
internal sealed unsafe class CodecTooltip : TypedCodec<global::CuoModSdk.Types.UiTooltip>
{
    internal override int Size => 16;
    internal override string Path => "cuo:ui/tooltip";
    internal override global::CuoModSdk.Types.UiTooltip Lift(byte* p) => TypedGen.LiftUiTooltip(p);
    protected override void Lower(in global::CuoModSdk.Types.UiTooltip v, byte* p) => TypedGen.LowerUiTooltip(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.UiTooltip now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqUiTooltip((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeUiTooltip(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Tooltip(b, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), (int)*(uint*)(rec + 12));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Tooltip(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Tooltip(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), (int)*(uint*)(rec + 12));
    }
}

/// <summary><c>cuo:ent/animation</c> (mob-animation).</summary>
internal sealed unsafe class CodecAnimation : TypedCodec<global::CuoModSdk.Types.MobAnimation>
{
    internal override int Size => 36;
    internal override string Path => "cuo:ent/animation";
    internal override global::CuoModSdk.Types.MobAnimation Lift(byte* p) => TypedGen.LiftMobAnimation(p);
    protected override void Lower(in global::CuoModSdk.Types.MobAnimation v, byte* p) => TypedGen.LowerMobAnimation(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.MobAnimation now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqMobAnimation((byte*)mine, original);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Animation(q, t, ret);
}

/// <summary><c>cuo:ent/mob-steps</c> (mobile-steps).</summary>
internal sealed unsafe class CodecMobSteps : TypedCodec<global::CuoModSdk.Types.MobileSteps>
{
    internal override int Size => 16;
    internal override string Path => "cuo:ent/mob-steps";
    internal override global::CuoModSdk.Types.MobileSteps Lift(byte* p) => TypedGen.LiftMobileSteps(p);
    protected override void Lower(in global::CuoModSdk.Types.MobileSteps v, byte* p) => TypedGen.LowerMobileSteps(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.MobileSteps now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqMobileSteps((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeMobileSteps(p);
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_MobSteps(q, t, ret);
}

/// <summary><c>cuo:gump/combat-book</c> (combat-book-window).</summary>
internal sealed unsafe class CodecCombatBook : TypedCodec<global::CuoModSdk.Types.CombatBookWindow>
{
    internal override int Size => 48;
    internal override string Path => "cuo:gump/combat-book";
    internal override global::CuoModSdk.Types.CombatBookWindow Lift(byte* p) => TypedGen.LiftCombatBookWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.CombatBookWindow v, byte* p) => TypedGen.LowerCombatBookWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.CombatBookWindow now, byte* original)
    {
        var mine = stackalloc ulong[6];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqCombatBookWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_CombatBook(b, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(rec + 20), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_CombatBook(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_CombatBook(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(rec + 20), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40));
    }
}

/// <summary><c>cuo:gump/house-design</c> (house-design-window).</summary>
internal sealed unsafe class CodecHouseDesign : TypedCodec<global::CuoModSdk.Types.HouseDesignWindow>
{
    internal override int Size => 16;
    internal override string Path => "cuo:gump/house-design";
    internal override global::CuoModSdk.Types.HouseDesignWindow Lift(byte* p) => TypedGen.LiftHouseDesignWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.HouseDesignWindow v, byte* p) => TypedGen.LowerHouseDesignWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.HouseDesignWindow now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqHouseDesignWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_HouseDesign(b, *(long*)(rec + 0), (int)*(uint*)(rec + 8));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_HouseDesign(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_HouseDesign(q, (long)e, t, *(long*)(rec + 0), (int)*(uint*)(rec + 8));
    }
}

/// <summary><c>cuo:gump/journal</c> (journal-window).</summary>
internal sealed unsafe class CodecJournal : TypedCodec<global::CuoModSdk.Types.JournalWindow>
{
    internal override int Size => 112;
    internal override string Path => "cuo:gump/journal";
    internal override global::CuoModSdk.Types.JournalWindow Lift(byte* p) => TypedGen.LiftJournalWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.JournalWindow v, byte* p) => TypedGen.LowerJournalWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.JournalWindow now, byte* original)
    {
        var mine = stackalloc ulong[14];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqJournalWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        var area = stackalloc ulong[15];
        var a = (byte*)area;
        *(int*)(a + 0) = b;
        new ReadOnlySpan<byte>(rec, 112).CopyTo(new Span<byte>(a + 8, 112));
        return TypedImports.B_Journal((nint)a);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Journal(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        var area = stackalloc ulong[17];
        var a = (byte*)area;
        *(int*)(a + 0) = q;
        *(long*)(a + 8) = (long)e;
        a[16] = t;
        new ReadOnlySpan<byte>(rec, 112).CopyTo(new Span<byte>(a + 24, 112));
        TypedImports.Set_Journal((nint)a);
    }
}

/// <summary><c>cuo:gump/menu</c> (menu-gump-window).</summary>
internal sealed unsafe class CodecMenu : TypedCodec<global::CuoModSdk.Types.MenuGumpWindow>
{
    internal override int Size => 8;
    internal override string Path => "cuo:gump/menu";
    internal override global::CuoModSdk.Types.MenuGumpWindow Lift(byte* p) => TypedGen.LiftMenuGumpWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.MenuGumpWindow v, byte* p) => TypedGen.LowerMenuGumpWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.MenuGumpWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqMenuGumpWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Menu(b, (int)*(uint*)(rec + 0), *(ushort*)(rec + 4), *(rec + 6), *(rec + 7));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Menu(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Menu(q, (long)e, t, (int)*(uint*)(rec + 0), *(ushort*)(rec + 4), *(rec + 6), *(rec + 7));
    }
}

/// <summary><c>cuo:gump/minimap</c> (mini-map-window).</summary>
internal sealed unsafe class CodecMinimap : TypedCodec<global::CuoModSdk.Types.MiniMapWindow>
{
    internal override int Size => 1;
    internal override string Path => "cuo:gump/minimap";
    internal override global::CuoModSdk.Types.MiniMapWindow Lift(byte* p) => TypedGen.LiftMiniMapWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.MiniMapWindow v, byte* p) => TypedGen.LowerMiniMapWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.MiniMapWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqMiniMapWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Minimap(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Minimap(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Minimap(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:gump/paperdoll</c> (paperdoll-window).</summary>
internal sealed unsafe class CodecPaperdoll : TypedCodec<global::CuoModSdk.Types.PaperdollWindow>
{
    internal override int Size => 8;
    internal override string Path => "cuo:gump/paperdoll";
    internal override global::CuoModSdk.Types.PaperdollWindow Lift(byte* p) => TypedGen.LiftPaperdollWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.PaperdollWindow v, byte* p) => TypedGen.LowerPaperdollWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PaperdollWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPaperdollWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Paperdoll(b, (int)*(uint*)(rec + 0), *(rec + 4), *(rec + 5), *(rec + 6));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Paperdoll(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Paperdoll(q, (long)e, t, (int)*(uint*)(rec + 0), *(rec + 4), *(rec + 5), *(rec + 6));
    }
}

/// <summary><c>cuo:gump/party-invite</c> (party-invite-window).</summary>
internal sealed unsafe class CodecPartyInvite : TypedCodec<global::CuoModSdk.Types.PartyInviteWindow>
{
    internal override int Size => 4;
    internal override string Path => "cuo:gump/party-invite";
    internal override global::CuoModSdk.Types.PartyInviteWindow Lift(byte* p) => TypedGen.LiftPartyInviteWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.PartyInviteWindow v, byte* p) => TypedGen.LowerPartyInviteWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PartyInviteWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPartyInviteWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_PartyInvite(b, (int)*(uint*)(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_PartyInvite(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_PartyInvite(q, (long)e, t, (int)*(uint*)(rec + 0));
    }
}

/// <summary><c>cuo:gump/party-manifest</c> (party-manifest-window).</summary>
internal sealed unsafe class CodecPartyManifest : TypedCodec<global::CuoModSdk.Types.PartyManifestWindow>
{
    internal override int Size => 1;
    internal override string Path => "cuo:gump/party-manifest";
    internal override global::CuoModSdk.Types.PartyManifestWindow Lift(byte* p) => TypedGen.LiftPartyManifestWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.PartyManifestWindow v, byte* p) => TypedGen.LowerPartyManifestWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PartyManifestWindow now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPartyManifestWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_PartyManifest(b, *(rec + 0));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_PartyManifest(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_PartyManifest(q, (long)e, t, *(rec + 0));
    }
}

/// <summary><c>cuo:gump/profile</c> (profile-window).</summary>
internal sealed unsafe class CodecProfile : TypedCodec<global::CuoModSdk.Types.ProfileWindow>
{
    internal override int Size => 64;
    internal override string Path => "cuo:gump/profile";
    internal override global::CuoModSdk.Types.ProfileWindow Lift(byte* p) => TypedGen.LiftProfileWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.ProfileWindow v, byte* p) => TypedGen.LowerProfileWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ProfileWindow now, byte* original)
    {
        var mine = stackalloc ulong[8];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqProfileWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Profile(b, (int)*(uint*)(rec + 0), *(int*)(rec + 4), *(float*)(rec + 8), *(long*)(rec + 16), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40), *(int*)(rec + 48), *(rec + 52), *(long*)(rec + 56));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Profile(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Profile(q, (long)e, t, (int)*(uint*)(rec + 0), *(int*)(rec + 4), *(float*)(rec + 8), *(long*)(rec + 16), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40), *(int*)(rec + 48), *(rec + 52), *(long*)(rec + 56));
    }
}

/// <summary><c>cuo:gump/racial-book</c> (racial-book-window).</summary>
internal sealed unsafe class CodecRacialBook : TypedCodec<global::CuoModSdk.Types.RacialBookWindow>
{
    internal override int Size => 48;
    internal override string Path => "cuo:gump/racial-book";
    internal override global::CuoModSdk.Types.RacialBookWindow Lift(byte* p) => TypedGen.LiftRacialBookWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.RacialBookWindow v, byte* p) => TypedGen.LowerRacialBookWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.RacialBookWindow now, byte* original)
    {
        var mine = stackalloc ulong[6];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqRacialBookWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_RacialBook(b, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(rec + 20), *(rec + 21), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_RacialBook(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_RacialBook(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(rec + 20), *(rec + 21), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40));
    }
}

/// <summary>The <c>cuo:gump/server-closed</c> event, typed.</summary>
internal sealed unsafe class EventServerClosed : TypedEvent<global::CuoModSdk.Types.ServerGumpClosedEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ServerGumpClosedEvent v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerServerGumpClosedEvent(v, rec);
        TypedImports.Send_ServerClosed(c, (int)*(uint*)(rec + 0), (int)*(uint*)(rec + 4));
    }
    internal override global::CuoModSdk.Types.ServerGumpClosedEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_ServerClosed(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ServerGumpClosedEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftServerGumpClosedEvent(list + i * 8);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:gump/server-closed</c> (server-gump-closed-event).</summary>
internal sealed unsafe class CodecServerClosed : TypedCodec<global::CuoModSdk.Types.ServerGumpClosedEvent>
{
    internal override int Size => 8;
    internal override string Path => "cuo:gump/server-closed";
    internal override global::CuoModSdk.Types.ServerGumpClosedEvent Lift(byte* p) => TypedGen.LiftServerGumpClosedEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.ServerGumpClosedEvent v, byte* p) => TypedGen.LowerServerGumpClosedEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ServerGumpClosedEvent now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqServerGumpClosedEvent((byte*)mine, original);
    }
}

/// <summary>The <c>cuo:gump/server-opened</c> event, typed.</summary>
internal sealed unsafe class EventServerOpened : TypedEvent<global::CuoModSdk.Types.ServerGumpOpenedEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ServerGumpOpenedEvent v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerServerGumpOpenedEvent(v, rec);
        TypedImports.Send_ServerOpened(c, (int)*(uint*)(rec + 0), (int)*(uint*)(rec + 4));
    }
    internal override global::CuoModSdk.Types.ServerGumpOpenedEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_ServerOpened(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ServerGumpOpenedEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftServerGumpOpenedEvent(list + i * 8);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:gump/server-opened</c> (server-gump-opened-event).</summary>
internal sealed unsafe class CodecServerOpened : TypedCodec<global::CuoModSdk.Types.ServerGumpOpenedEvent>
{
    internal override int Size => 8;
    internal override string Path => "cuo:gump/server-opened";
    internal override global::CuoModSdk.Types.ServerGumpOpenedEvent Lift(byte* p) => TypedGen.LiftServerGumpOpenedEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.ServerGumpOpenedEvent v, byte* p) => TypedGen.LowerServerGumpOpenedEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ServerGumpOpenedEvent now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqServerGumpOpenedEvent((byte*)mine, original);
    }
}

/// <summary><c>cuo:gump/skills</c> (skills-window).</summary>
internal sealed unsafe class CodecGumpSkills : TypedCodec<global::CuoModSdk.Types.SkillsWindow>
{
    internal override int Size => 104;
    internal override string Path => "cuo:gump/skills";
    internal override global::CuoModSdk.Types.SkillsWindow Lift(byte* p) => TypedGen.LiftSkillsWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.SkillsWindow v, byte* p) => TypedGen.LowerSkillsWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.SkillsWindow now, byte* original)
    {
        var mine = stackalloc ulong[13];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqSkillsWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        var area = stackalloc ulong[14];
        var a = (byte*)area;
        *(int*)(a + 0) = b;
        new ReadOnlySpan<byte>(rec, 104).CopyTo(new Span<byte>(a + 8, 104));
        return TypedImports.B_GumpSkills((nint)a);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GumpSkills(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        var area = stackalloc ulong[16];
        var a = (byte*)area;
        *(int*)(a + 0) = q;
        *(long*)(a + 8) = (long)e;
        a[16] = t;
        new ReadOnlySpan<byte>(rec, 104).CopyTo(new Span<byte>(a + 24, 104));
        TypedImports.Set_GumpSkills((nint)a);
    }
}

/// <summary><c>cuo:gump/spellbook</c> (spellbook-window).</summary>
internal sealed unsafe class CodecSpellbook : TypedCodec<global::CuoModSdk.Types.SpellbookWindow>
{
    internal override int Size => 64;
    internal override string Path => "cuo:gump/spellbook";
    internal override global::CuoModSdk.Types.SpellbookWindow Lift(byte* p) => TypedGen.LiftSpellbookWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.SpellbookWindow v, byte* p) => TypedGen.LowerSpellbookWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.SpellbookWindow now, byte* original)
    {
        var mine = stackalloc ulong[8];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqSpellbookWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Spellbook(b, (int)*(uint*)(rec + 0), *(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40), *(long*)(rec + 48), *(rec + 56));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Spellbook(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Spellbook(q, (long)e, t, (int)*(uint*)(rec + 0), *(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40), *(long*)(rec + 48), *(rec + 56));
    }
}

/// <summary><c>cuo:gump/split-menu</c> (split-menu-window).</summary>
internal sealed unsafe class CodecSplitMenu : TypedCodec<global::CuoModSdk.Types.SplitMenuWindow>
{
    internal override int Size => 80;
    internal override string Path => "cuo:gump/split-menu";
    internal override global::CuoModSdk.Types.SplitMenuWindow Lift(byte* p) => TypedGen.LiftSplitMenuWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.SplitMenuWindow v, byte* p) => TypedGen.LowerSplitMenuWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.SplitMenuWindow now, byte* original)
    {
        var mine = stackalloc ulong[10];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqSplitMenuWindow((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeSplitMenuWindow(p);
    internal override int Build(int b, byte* rec)
    {
        var area = stackalloc ulong[11];
        var a = (byte*)area;
        *(int*)(a + 0) = b;
        new ReadOnlySpan<byte>(rec, 80).CopyTo(new Span<byte>(a + 8, 80));
        return TypedImports.B_SplitMenu((nint)a);
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_SplitMenu(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        var area = stackalloc ulong[13];
        var a = (byte*)area;
        *(int*)(a + 0) = q;
        *(long*)(a + 8) = (long)e;
        a[16] = t;
        new ReadOnlySpan<byte>(rec, 80).CopyTo(new Span<byte>(a + 24, 80));
        TypedImports.Set_SplitMenu((nint)a);
    }
}

/// <summary><c>cuo:gump/tip-notice</c> (tip-notice-window).</summary>
internal sealed unsafe class CodecTipNotice : TypedCodec<global::CuoModSdk.Types.TipNoticeWindow>
{
    internal override int Size => 56;
    internal override string Path => "cuo:gump/tip-notice";
    internal override global::CuoModSdk.Types.TipNoticeWindow Lift(byte* p) => TypedGen.LiftTipNoticeWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.TipNoticeWindow v, byte* p) => TypedGen.LowerTipNoticeWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TipNoticeWindow now, byte* original)
    {
        var mine = stackalloc ulong[7];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTipNoticeWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_TipNotice(b, *(ushort*)(rec + 0), *(int*)(rec + 4), *(float*)(rec + 8), *(long*)(rec + 16), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40), *(long*)(rec + 48));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_TipNotice(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_TipNotice(q, (long)e, t, *(ushort*)(rec + 0), *(int*)(rec + 4), *(float*)(rec + 8), *(long*)(rec + 16), *(long*)(rec + 24), *(long*)(rec + 32), *(long*)(rec + 40), *(long*)(rec + 48));
    }
}

/// <summary><c>cuo:gump/trade</c> (trade-window).</summary>
internal sealed unsafe class CodecTrade : TypedCodec<global::CuoModSdk.Types.TradeWindow>
{
    internal override int Size => 16;
    internal override string Path => "cuo:gump/trade";
    internal override global::CuoModSdk.Types.TradeWindow Lift(byte* p) => TypedGen.LiftTradeWindow(p);
    protected override void Lower(in global::CuoModSdk.Types.TradeWindow v, byte* p) => TypedGen.LowerTradeWindow(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TradeWindow now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTradeWindow((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Trade(b, (int)*(uint*)(rec + 0), (int)*(uint*)(rec + 4), (int)*(uint*)(rec + 8), *(rec + 12), *(rec + 13), *(rec + 14));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Trade(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Trade(q, (long)e, t, (int)*(uint*)(rec + 0), (int)*(uint*)(rec + 4), (int)*(uint*)(rec + 8), *(rec + 12), *(rec + 13), *(rec + 14));
    }
}

/// <summary>The <c>cuo:player/move-request</c> event, typed.</summary>
internal sealed unsafe class EventMoveRequest : TypedEvent<global::CuoModSdk.Types.ModMoveRequest>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ModMoveRequest v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerModMoveRequest(v, rec);
        TypedImports.Send_MoveRequest(c, *(rec + 0), *(rec + 1), *(rec + 2));
    }
    internal override global::CuoModSdk.Types.ModMoveRequest[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_MoveRequest(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ModMoveRequest[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftModMoveRequest(list + i * 3);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:player/move-request</c> (mod-move-request).</summary>
internal sealed unsafe class CodecMoveRequest : TypedCodec<global::CuoModSdk.Types.ModMoveRequest>
{
    internal override int Size => 3;
    internal override string Path => "cuo:player/move-request";
    internal override global::CuoModSdk.Types.ModMoveRequest Lift(byte* p) => TypedGen.LiftModMoveRequest(p);
    protected override void Lower(in global::CuoModSdk.Types.ModMoveRequest v, byte* p) => TypedGen.LowerModMoveRequest(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ModMoveRequest now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqModMoveRequest((byte*)mine, original);
    }
}

/// <summary><c>cuo:player/party</c> (party).</summary>
internal sealed unsafe class CodecParty : TypedCodec<global::CuoModSdk.Types.Party>
{
    internal override int Size => 16;
    internal override string Path => "cuo:player/party";
    internal override global::CuoModSdk.Types.Party Lift(byte* p) => TypedGen.LiftParty(p);
    protected override void Lower(in global::CuoModSdk.Types.Party v, byte* p) => TypedGen.LowerParty(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Party now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqParty((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeParty(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[3];
        var p = (byte*)ret;
        TypedImports.Get_Party(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 16).CopyTo(new Span<byte>(rec, 16));
        return true;
    }
}

/// <summary><c>cuo:player/spellbook</c> (spellbooks).</summary>
internal sealed unsafe class CodecPlayerSpellbook : TypedCodec<global::CuoModSdk.Types.Spellbooks>
{
    internal override int Size => 12;
    internal override string Path => "cuo:player/spellbook";
    internal override global::CuoModSdk.Types.Spellbooks Lift(byte* p) => TypedGen.LiftSpellbooks(p);
    protected override void Lower(in global::CuoModSdk.Types.Spellbooks v, byte* p) => TypedGen.LowerSpellbooks(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Spellbooks now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqSpellbooks((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeSpellbooks(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_PlayerSpellbook(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 12).CopyTo(new Span<byte>(rec, 12));
        return true;
    }
}

/// <summary><c>cuo:player/steps</c> (player-steps).</summary>
internal sealed unsafe class CodecSteps : TypedCodec<global::CuoModSdk.Types.PlayerSteps>
{
    internal override int Size => 20;
    internal override string Path => "cuo:player/steps";
    internal override global::CuoModSdk.Types.PlayerSteps Lift(byte* p) => TypedGen.LiftPlayerSteps(p);
    protected override void Lower(in global::CuoModSdk.Types.PlayerSteps v, byte* p) => TypedGen.LowerPlayerSteps(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.PlayerSteps now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqPlayerSteps((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreePlayerSteps(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[3];
        var p = (byte*)ret;
        TypedImports.Get_Steps(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 20).CopyTo(new Span<byte>(rec, 20));
        return true;
    }
}

/// <summary>The <c>cuo:scene/character-list</c> event, typed.</summary>
internal sealed unsafe class EventCharacterList : TypedEvent<global::CuoModSdk.Types.CharacterSelection>
{
    internal override void Send(int c, in global::CuoModSdk.Types.CharacterSelection v)
    {
        var buf = stackalloc ulong[2];
        var rec = (byte*)buf;
        TypedGen.LowerCharacterSelection(v, rec);
        TypedImports.Send_CharacterList(c, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12));
    }
    internal override global::CuoModSdk.Types.CharacterSelection[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_CharacterList(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.CharacterSelection[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftCharacterSelection(list + i * 16);
            TypedGen.FreeCharacterSelection(list + i * 16);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:scene/character-list</c> (character-selection).</summary>
internal sealed unsafe class CodecCharacterList : TypedCodec<global::CuoModSdk.Types.CharacterSelection>
{
    internal override int Size => 16;
    internal override string Path => "cuo:scene/character-list";
    internal override global::CuoModSdk.Types.CharacterSelection Lift(byte* p) => TypedGen.LiftCharacterSelection(p);
    protected override void Lower(in global::CuoModSdk.Types.CharacterSelection v, byte* p) => TypedGen.LowerCharacterSelection(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.CharacterSelection now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqCharacterSelection((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeCharacterSelection(p);
}

/// <summary>The <c>cuo:scene/login-error-info</c> event, typed.</summary>
internal sealed unsafe class EventLoginErrorInfo : TypedEvent<global::CuoModSdk.Types.LoginErrorsInfoEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.LoginErrorsInfoEvent v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerLoginErrorsInfoEvent(v, rec);
        TypedImports.Send_LoginErrorInfo(c, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override global::CuoModSdk.Types.LoginErrorsInfoEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_LoginErrorInfo(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.LoginErrorsInfoEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftLoginErrorsInfoEvent(list + i * 8);
            TypedGen.FreeLoginErrorsInfoEvent(list + i * 8);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:scene/login-error-info</c> (login-errors-info-event).</summary>
internal sealed unsafe class CodecLoginErrorInfo : TypedCodec<global::CuoModSdk.Types.LoginErrorsInfoEvent>
{
    internal override int Size => 8;
    internal override string Path => "cuo:scene/login-error-info";
    internal override global::CuoModSdk.Types.LoginErrorsInfoEvent Lift(byte* p) => TypedGen.LiftLoginErrorsInfoEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.LoginErrorsInfoEvent v, byte* p) => TypedGen.LowerLoginErrorsInfoEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.LoginErrorsInfoEvent now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqLoginErrorsInfoEvent((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeLoginErrorsInfoEvent(p);
}

/// <summary>The <c>cuo:scene/server-list</c> event, typed.</summary>
internal sealed unsafe class EventServerList : TypedEvent<global::CuoModSdk.Types.ServerSelectionInfoEvent>
{
    internal override void Send(int c, in global::CuoModSdk.Types.ServerSelectionInfoEvent v)
    {
        var buf = stackalloc ulong[1];
        var rec = (byte*)buf;
        TypedGen.LowerServerSelectionInfoEvent(v, rec);
        TypedImports.Send_ServerList(c, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override global::CuoModSdk.Types.ServerSelectionInfoEvent[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_ServerList(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.ServerSelectionInfoEvent[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftServerSelectionInfoEvent(list + i * 8);
            TypedGen.FreeServerSelectionInfoEvent(list + i * 8);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:scene/server-list</c> (server-selection-info-event).</summary>
internal sealed unsafe class CodecServerList : TypedCodec<global::CuoModSdk.Types.ServerSelectionInfoEvent>
{
    internal override int Size => 8;
    internal override string Path => "cuo:scene/server-list";
    internal override global::CuoModSdk.Types.ServerSelectionInfoEvent Lift(byte* p) => TypedGen.LiftServerSelectionInfoEvent(p);
    protected override void Lower(in global::CuoModSdk.Types.ServerSelectionInfoEvent v, byte* p) => TypedGen.LowerServerSelectionInfoEvent(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.ServerSelectionInfoEvent now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqServerSelectionInfoEvent((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeServerSelectionInfoEvent(p);
}

/// <summary>The <c>cuo:ui/clipboard</c> event, typed.</summary>
internal sealed unsafe class EventClipboard : TypedEvent<global::CuoModSdk.Types.Clipboard>
{
    internal override void Send(int c, in global::CuoModSdk.Types.Clipboard v)
    {
        var buf = stackalloc ulong[3];
        var rec = (byte*)buf;
        TypedGen.LowerClipboard(v, rec);
        TypedImports.Send_Clipboard(c, *(long*)(rec + 0), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16));
    }
    internal override global::CuoModSdk.Types.Clipboard[] Read(int e)
    {
        var ret = stackalloc int[2];
        TypedImports.Read_Clipboard(e, (nint)ret);
        var list = (byte*)(nint)ret[0];
        var n = ret[1];
        if (n <= 0)
            return [];
        var v = new global::CuoModSdk.Types.Clipboard[n];
        for (var i = 0; i < n; i++)
        {
            v[i] = TypedGen.LiftClipboard(list + i * 24);
            TypedGen.FreeClipboard(list + i * 24);
        }
        NativeMemory.Free(list);
        return v;
    }
}

/// <summary><c>cuo:ui/clipboard</c> (clipboard).</summary>
internal sealed unsafe class CodecClipboard : TypedCodec<global::CuoModSdk.Types.Clipboard>
{
    internal override int Size => 24;
    internal override string Path => "cuo:ui/clipboard";
    internal override global::CuoModSdk.Types.Clipboard Lift(byte* p) => TypedGen.LiftClipboard(p);
    protected override void Lower(in global::CuoModSdk.Types.Clipboard v, byte* p) => TypedGen.LowerClipboard(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.Clipboard now, byte* original)
    {
        var mine = stackalloc ulong[3];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqClipboard((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeClipboard(p);
}

/// <summary><c>cuo:ui/focused-input</c> (input-focus).</summary>
internal sealed unsafe class CodecFocusedInput : TypedCodec<global::CuoModSdk.Types.InputFocus>
{
    internal override int Size => 8;
    internal override string Path => "cuo:ui/focused-input";
    internal override global::CuoModSdk.Types.InputFocus Lift(byte* p) => TypedGen.LiftInputFocus(p);
    protected override void Lower(in global::CuoModSdk.Types.InputFocus v, byte* p) => TypedGen.LowerInputFocus(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.InputFocus now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqInputFocus((byte*)mine, original);
    }
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_FocusedInput(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 8, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_FocusedInput(r, *(long*)(rec + 0));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_FocusedInput(c, *(long*)(rec + 0));
    }
}

/// <summary><c>cuo:ui/grid-placement</c> (grid-placement).</summary>
internal sealed unsafe class CodecGridPlacement : TypedCodec<global::CuoModSdk.Types.GridPlacement>
{
    internal override int Size => 12;
    internal override string Path => "cuo:ui/grid-placement";
    internal override global::CuoModSdk.Types.GridPlacement Lift(byte* p) => TypedGen.LiftGridPlacement(p);
    protected override void Lower(in global::CuoModSdk.Types.GridPlacement v, byte* p) => TypedGen.LowerGridPlacement(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GridPlacement now, byte* original)
    {
        var mine = stackalloc ulong[2];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGridPlacement((byte*)mine, original);
    }
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_GridPlacement(b, *(short*)(rec + 0), *(ushort*)(rec + 2), *(short*)(rec + 4), *(ushort*)(rec + 6), *(short*)(rec + 8), *(short*)(rec + 10));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GridPlacement(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_GridPlacement(q, (long)e, t, *(short*)(rec + 0), *(ushort*)(rec + 2), *(short*)(rec + 4), *(ushort*)(rec + 6), *(short*)(rec + 8), *(short*)(rec + 10));
    }
}

/// <summary><c>cuo:ui/grid-placement-names</c> (grid-placement-names).</summary>
internal sealed unsafe class CodecGridPlacementNames : TypedCodec<global::CuoModSdk.Types.GridPlacementNames>
{
    internal override int Size => 32;
    internal override string Path => "cuo:ui/grid-placement-names";
    internal override global::CuoModSdk.Types.GridPlacementNames Lift(byte* p) => TypedGen.LiftGridPlacementNames(p);
    protected override void Lower(in global::CuoModSdk.Types.GridPlacementNames v, byte* p) => TypedGen.LowerGridPlacementNames(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GridPlacementNames now, byte* original)
    {
        var mine = stackalloc ulong[4];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGridPlacementNames((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeGridPlacementNames(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_GridPlacementNames(b, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(int*)(rec + 24), *(int*)(rec + 28));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GridPlacementNames(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_GridPlacementNames(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(int*)(rec + 24), *(int*)(rec + 28));
    }
}

/// <summary><c>cuo:ui/grid-template</c> (grid-template).</summary>
internal sealed unsafe class CodecGridTemplate : TypedCodec<global::CuoModSdk.Types.GridTemplate>
{
    internal override int Size => 60;
    internal override string Path => "cuo:ui/grid-template";
    internal override global::CuoModSdk.Types.GridTemplate Lift(byte* p) => TypedGen.LiftGridTemplate(p);
    protected override void Lower(in global::CuoModSdk.Types.GridTemplate v, byte* p) => TypedGen.LowerGridTemplate(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.GridTemplate now, byte* original)
    {
        var mine = stackalloc ulong[8];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqGridTemplate((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeGridTemplate(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_GridTemplate(b, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(int*)(rec + 24), *(int*)(rec + 28), *(rec + 32), *(int*)(rec + 36), *(int*)(rec + 40), *(int*)(rec + 44), *(int*)(rec + 48), *(int*)(rec + 52), *(int*)(rec + 56));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_GridTemplate(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        var area = stackalloc ulong[10];
        var a = (byte*)area;
        *(int*)(a + 0) = q;
        *(long*)(a + 8) = (long)e;
        a[16] = t;
        new ReadOnlySpan<byte>(rec, 60).CopyTo(new Span<byte>(a + 20, 60));
        TypedImports.Set_GridTemplate((nint)a);
    }
}

/// <summary><c>cuo:ui/text-completion</c> (text-completion).</summary>
internal sealed unsafe class CodecTextCompletion : TypedCodec<global::CuoModSdk.Types.TextCompletion>
{
    internal override int Size => 40;
    internal override string Path => "cuo:ui/text-completion";
    internal override global::CuoModSdk.Types.TextCompletion Lift(byte* p) => TypedGen.LiftTextCompletion(p);
    protected override void Lower(in global::CuoModSdk.Types.TextCompletion v, byte* p) => TypedGen.LowerTextCompletion(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.TextCompletion now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqTextCompletion((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeTextCompletion(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[6];
        var p = (byte*)ret;
        TypedImports.Get_TextCompletion(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 8, 40).CopyTo(new Span<byte>(rec, 40));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_TextCompletion(r, *(long*)(rec + 0), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(int*)(rec + 24), *(rec + 28), (int)*(uint*)(rec + 32));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_TextCompletion(c, *(long*)(rec + 0), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(int*)(rec + 20), *(int*)(rec + 24), *(rec + 28), (int)*(uint*)(rec + 32));
    }
}

/// <summary><c>cuo:worldmap/marker</c> (world-map-marker).</summary>
internal sealed unsafe class CodecMarker : TypedCodec<global::CuoModSdk.Types.WorldMapMarker>
{
    internal override int Size => 40;
    internal override string Path => "cuo:worldmap/marker";
    internal override global::CuoModSdk.Types.WorldMapMarker Lift(byte* p) => TypedGen.LiftWorldMapMarker(p);
    protected override void Lower(in global::CuoModSdk.Types.WorldMapMarker v, byte* p) => TypedGen.LowerWorldMapMarker(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.WorldMapMarker now, byte* original)
    {
        var mine = stackalloc ulong[5];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqWorldMapMarker((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeWorldMapMarker(p);
    internal override int Build(int b, byte* rec)
    {
        return TypedImports.B_Marker(b, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(float*)(rec + 20), *(float*)(rec + 24), *(float*)(rec + 28), *(float*)(rec + 32), *(ushort*)(rec + 36));
    }
    internal override void Column(int q, byte t, nint ret) => TypedImports.Col_Marker(q, t, ret);
    internal override void Set(int q, ulong e, byte t, byte* rec)
    {
        TypedImports.Set_Marker(q, (long)e, t, *(int*)(rec + 0), *(int*)(rec + 4), *(int*)(rec + 8), *(int*)(rec + 12), *(int*)(rec + 16), *(float*)(rec + 20), *(float*)(rec + 24), *(float*)(rec + 28), *(float*)(rec + 32), *(ushort*)(rec + 36));
    }
}

/// <summary><c>cuo:worldmap/self-label</c> (world-map-self-label).</summary>
internal sealed unsafe class CodecSelfLabel : TypedCodec<global::CuoModSdk.Types.WorldMapSelfLabel>
{
    internal override int Size => 8;
    internal override string Path => "cuo:worldmap/self-label";
    internal override global::CuoModSdk.Types.WorldMapSelfLabel Lift(byte* p) => TypedGen.LiftWorldMapSelfLabel(p);
    protected override void Lower(in global::CuoModSdk.Types.WorldMapSelfLabel v, byte* p) => TypedGen.LowerWorldMapSelfLabel(v, p);
    internal override bool Differs(in global::CuoModSdk.Types.WorldMapSelfLabel now, byte* original)
    {
        var mine = stackalloc ulong[1];
        LowerInto(now, (byte*)mine);
        return !TypedGen.EqWorldMapSelfLabel((byte*)mine, original);
    }
    internal override void FreeElement(byte* p) => TypedGen.FreeWorldMapSelfLabel(p);
    internal override bool GetRecord(int res, byte* rec)
    {
        var ret = stackalloc ulong[2];
        var p = (byte*)ret;
        TypedImports.Get_SelfLabel(res, (nint)p);
        if (p[0] == 0)
            return false;
        new ReadOnlySpan<byte>(p + 4, 8).CopyTo(new Span<byte>(rec, 8));
        return true;
    }
    internal override void Put(int r, byte* rec)
    {
        TypedImports.Put_SelfLabel(r, *(int*)(rec + 0), *(int*)(rec + 4));
    }
    internal override void SetResource(int c, byte* rec)
    {
        TypedImports.SetRes_SelfLabel(c, *(int*)(rec + 0), *(int*)(rec + 4));
    }
}
