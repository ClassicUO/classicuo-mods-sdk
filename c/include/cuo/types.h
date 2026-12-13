/* Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0. */
/* Payload types for every registered type-path: the structs the typed API (cuo/typed.h)
 * reads and writes, field for field the host's records. Per struct cuo_X that is a
 * registered payload: cuo_X_PATH (its type path) and cuo_X_id() (its interned type id).
 * Enums cross as their underlying integer: cuo_X typedef + CUO_X_MEMBER constants.
 * Read-side strings and arrays point into the call-scoped scratch arena (strings are never
 * NULL). Write-side NULL strings are sent as "". */
#ifndef CUO_TYPES_H
#define CUO_TYPES_H

#ifdef __cplusplus
extern "C" {
#endif

typedef struct cuo_Amount cuo_Amount;
typedef struct cuo_AutoOpenedCorpse cuo_AutoOpenedCorpse;
typedef struct cuo_BackgroundColor cuo_BackgroundColor;
typedef struct cuo_BookWindow cuo_BookWindow;
typedef struct cuo_BorderColor cuo_BorderColor;
typedef struct cuo_BorderRadius cuo_BorderRadius;
typedef struct cuo_BuffGumpUI cuo_BuffGumpUI;
typedef struct cuo_BulletinBoardWindow cuo_BulletinBoardWindow;
typedef struct cuo_CharCreationScene cuo_CharCreationScene;
typedef struct cuo_CharInfo cuo_CharInfo;
typedef struct cuo_CharacterSelection cuo_CharacterSelection;
typedef struct cuo_CharacterSelectionScene cuo_CharacterSelectionScene;
typedef struct cuo_ChildOf cuo_ChildOf;
typedef struct cuo_Clipboard cuo_Clipboard;
typedef struct cuo_Color cuo_Color;
typedef struct cuo_CombatBookWindow cuo_CombatBookWindow;
typedef struct cuo_ComputedNode cuo_ComputedNode;
typedef struct cuo_ContainedInto cuo_ContainedInto;
typedef struct cuo_ContainerEvent cuo_ContainerEvent;
typedef struct cuo_ContainerGumpTag cuo_ContainerGumpTag;
typedef struct cuo_ContainerItemUI cuo_ContainerItemUI;
typedef struct cuo_ContainerPosition cuo_ContainerPosition;
typedef struct cuo_ContainerPositions cuo_ContainerPositions;
typedef struct cuo_ContainerSlotEvent cuo_ContainerSlotEvent;
typedef struct cuo_ContainerSlotPosition cuo_ContainerSlotPosition;
typedef struct cuo_ContainerWindow cuo_ContainerWindow;
typedef struct cuo_ContextMenuEntry cuo_ContextMenuEntry;
typedef struct cuo_ContextMenuEvent cuo_ContextMenuEvent;
typedef struct cuo_EditableText cuo_EditableText;
typedef struct cuo_EntityName cuo_EntityName;
typedef struct cuo_EntityProperties cuo_EntityProperties;
typedef struct cuo_EquipmentSlots cuo_EquipmentSlots;
typedef struct cuo_Facing cuo_Facing;
typedef struct cuo_GameContext cuo_GameContext;
typedef struct cuo_GameScene cuo_GameScene;
typedef struct cuo_GameSettings cuo_GameSettings;
typedef struct cuo_GameState cuo_GameState;
typedef struct cuo_GlobalZIndex cuo_GlobalZIndex;
typedef struct cuo_GrabbedItem cuo_GrabbedItem;
typedef struct cuo_Graphic cuo_Graphic;
typedef struct cuo_GridArea cuo_GridArea;
typedef struct cuo_GridBreadth cuo_GridBreadth;
typedef struct cuo_GridContainerWindow cuo_GridContainerWindow;
typedef struct cuo_GridLineNames cuo_GridLineNames;
typedef struct cuo_GridLootWindow cuo_GridLootWindow;
typedef struct cuo_NoPickup cuo_NoPickup;
typedef struct cuo_GridPlacement cuo_GridPlacement;
typedef struct cuo_GridPlacementNames cuo_GridPlacementNames;
typedef struct cuo_GridRepeat cuo_GridRepeat;
typedef struct cuo_GridTemplate cuo_GridTemplate;
typedef struct cuo_GridTemplateTrack cuo_GridTemplateTrack;
typedef struct cuo_GridTrack cuo_GridTrack;
typedef struct cuo_HealthBarWindow cuo_HealthBarWindow;
typedef struct cuo_Hits cuo_Hits;
typedef struct cuo_HostHotkey cuo_HostHotkey;
typedef struct cuo_HostHotkeys cuo_HostHotkeys;
typedef struct cuo_HouseDesignWindow cuo_HouseDesignWindow;
typedef struct cuo_Hue cuo_Hue;
typedef struct cuo_InputFocus cuo_InputFocus;
typedef struct cuo_Interaction cuo_Interaction;
typedef struct cuo_IsContainer cuo_IsContainer;
typedef struct cuo_IsMulti cuo_IsMulti;
typedef struct cuo_ItemDropSent cuo_ItemDropSent;
typedef struct cuo_ItemMoveResult cuo_ItemMoveResult;
typedef struct cuo_Items cuo_Items;
typedef struct cuo_JournalWindow cuo_JournalWindow;
typedef struct cuo_Key cuo_Key;
typedef struct cuo_KeyMods cuo_KeyMods;
typedef struct cuo_KeyboardInput cuo_KeyboardInput;
typedef struct cuo_LocalTargetResultEvent cuo_LocalTargetResultEvent;
typedef struct cuo_LoginErrorInfo cuo_LoginErrorInfo;
typedef struct cuo_LoginErrorScene cuo_LoginErrorScene;
typedef struct cuo_LoginErrorsInfoEvent cuo_LoginErrorsInfoEvent;
typedef struct cuo_LoginScene cuo_LoginScene;
typedef struct cuo_LogoutGumpWindow cuo_LogoutGumpWindow;
typedef struct cuo_Mana cuo_Mana;
typedef struct cuo_ManualOpenedCorpse cuo_ManualOpenedCorpse;
typedef struct cuo_MapWindow cuo_MapWindow;
typedef struct cuo_MenuGumpWindow cuo_MenuGumpWindow;
typedef struct cuo_MessageBoxWindow cuo_MessageBoxWindow;
typedef struct cuo_MiniMapWindow cuo_MiniMapWindow;
typedef struct cuo_MobAnimation cuo_MobAnimation;
typedef struct cuo_MobStep cuo_MobStep;
typedef struct cuo_MobileSteps cuo_MobileSteps;
typedef struct cuo_Mobiles cuo_Mobiles;
typedef struct cuo_ModChatMessage cuo_ModChatMessage;
typedef struct cuo_ModClick cuo_ModClick;
typedef struct cuo_ModHotkeyBinding cuo_ModHotkeyBinding;
typedef struct cuo_ModHotkeyBindings cuo_ModHotkeyBindings;
typedef struct cuo_ModHotkeyFired cuo_ModHotkeyFired;
typedef struct cuo_ModHover cuo_ModHover;
typedef struct cuo_ModInputConsume cuo_ModInputConsume;
typedef struct cuo_ModMoveRequest cuo_ModMoveRequest;
typedef struct cuo_ModOption cuo_ModOption;
typedef struct cuo_ModOptionValue cuo_ModOptionValue;
typedef struct cuo_ModOptionsSchema cuo_ModOptionsSchema;
typedef struct cuo_ModOptionsValues cuo_ModOptionsValues;
typedef struct cuo_ModRightClick cuo_ModRightClick;
typedef struct cuo_ModSupersedes cuo_ModSupersedes;
typedef struct cuo_MouseInput cuo_MouseInput;
typedef struct cuo_NetworkSerial cuo_NetworkSerial;
typedef struct cuo_Node cuo_Node;
typedef struct cuo_Notoriety cuo_Notoriety;
typedef struct cuo_OplLine cuo_OplLine;
typedef struct cuo_OptionsWindow cuo_OptionsWindow;
typedef struct cuo_PaperdollWindow cuo_PaperdollWindow;
typedef struct cuo_Party cuo_Party;
typedef struct cuo_PartyInviteWindow cuo_PartyInviteWindow;
typedef struct cuo_PartyManifestWindow cuo_PartyManifestWindow;
typedef struct cuo_PartyMember cuo_PartyMember;
typedef struct cuo_Player cuo_Player;
typedef struct cuo_PlayerBuff cuo_PlayerBuff;
typedef struct cuo_PlayerBuffs cuo_PlayerBuffs;
typedef struct cuo_PlayerData cuo_PlayerData;
typedef struct cuo_PlayerSkill cuo_PlayerSkill;
typedef struct cuo_PlayerSkills cuo_PlayerSkills;
typedef struct cuo_PlayerStep cuo_PlayerStep;
typedef struct cuo_PlayerSteps cuo_PlayerSteps;
typedef struct cuo_ProfileWindow cuo_ProfileWindow;
typedef struct cuo_PromptOpenedEvent cuo_PromptOpenedEvent;
typedef struct cuo_RacialBookWindow cuo_RacialBookWindow;
typedef struct cuo_ReadOnlyText cuo_ReadOnlyText;
typedef struct cuo_ScrollPosition cuo_ScrollPosition;
typedef struct cuo_ServerFlags cuo_ServerFlags;
typedef struct cuo_ServerGump cuo_ServerGump;
typedef struct cuo_ServerGumpButton cuo_ServerGumpButton;
typedef struct cuo_ServerGumpClosedEvent cuo_ServerGumpClosedEvent;
typedef struct cuo_ServerGumpOpenedEvent cuo_ServerGumpOpenedEvent;
typedef struct cuo_ServerGumpSwitch cuo_ServerGumpSwitch;
typedef struct cuo_ServerGumpTextEntry cuo_ServerGumpTextEntry;
typedef struct cuo_ServerInfo cuo_ServerInfo;
typedef struct cuo_ServerSelectionInfoEvent cuo_ServerSelectionInfoEvent;
typedef struct cuo_ServerSelectionScene cuo_ServerSelectionScene;
typedef struct cuo_SkillsWindow cuo_SkillsWindow;
typedef struct cuo_Spellbook cuo_Spellbook;
typedef struct cuo_SpellbookWindow cuo_SpellbookWindow;
typedef struct cuo_Spellbooks cuo_Spellbooks;
typedef struct cuo_SplitMenuWindow cuo_SplitMenuWindow;
typedef struct cuo_Stamina cuo_Stamina;
typedef struct cuo_StatLockButton cuo_StatLockButton;
typedef struct cuo_StatLocks cuo_StatLocks;
typedef struct cuo_StatusBarWindow cuo_StatusBarWindow;
typedef struct cuo_TargetingState cuo_TargetingState;
typedef struct cuo_Text cuo_Text;
typedef struct cuo_TextCaret cuo_TextCaret;
typedef struct cuo_TextColor cuo_TextColor;
typedef struct cuo_TextCompletion cuo_TextCompletion;
typedef struct cuo_TextFont cuo_TextFont;
typedef struct cuo_TextHue cuo_TextHue;
typedef struct cuo_TextInput cuo_TextInput;
typedef struct cuo_TextSpan cuo_TextSpan;
typedef struct cuo_TextSpans cuo_TextSpans;
typedef struct cuo_TextWrap cuo_TextWrap;
typedef struct cuo_Time cuo_Time;
typedef struct cuo_TipNoticeWindow cuo_TipNoticeWindow;
typedef struct cuo_TopBar cuo_TopBar;
typedef struct cuo_TownInfo cuo_TownInfo;
typedef struct cuo_TradeWindow cuo_TradeWindow;
typedef struct cuo_UOButton cuo_UOButton;
typedef struct cuo_UiAnchorable cuo_UiAnchorable;
typedef struct cuo_UiContainsByBounds cuo_UiContainsByBounds;
typedef struct cuo_UiCustom cuo_UiCustom;
typedef struct cuo_UiHoverTint cuo_UiHoverTint;
typedef struct cuo_UiMovable cuo_UiMovable;
typedef struct cuo_UiMovableNoDrag cuo_UiMovableNoDrag;
typedef struct cuo_UiName cuo_UiName;
typedef struct cuo_UiNoBlur cuo_UiNoBlur;
typedef struct cuo_UiNoRightClickClose cuo_UiNoRightClickClose;
typedef struct cuo_UiNoWindowDrag cuo_UiNoWindowDrag;
typedef struct cuo_UiPick cuo_UiPick;
typedef struct cuo_UiPopup cuo_UiPopup;
typedef struct cuo_UiRect cuo_UiRect;
typedef struct cuo_UiResizable cuo_UiResizable;
typedef struct cuo_UiScrollbar cuo_UiScrollbar;
typedef struct cuo_UiSurface cuo_UiSurface;
typedef struct cuo_UiTooltip cuo_UiTooltip;
typedef struct cuo_Val cuo_Val;
typedef struct cuo_Vector2 cuo_Vector2;
typedef struct cuo_Vector3 cuo_Vector3;
typedef struct cuo_VendorWindow cuo_VendorWindow;
typedef struct cuo_WorldMapMarker cuo_WorldMapMarker;
typedef struct cuo_WorldMapSelfLabel cuo_WorldMapSelfLabel;
typedef struct cuo_WorldMapWindow cuo_WorldMapWindow;
typedef struct cuo_WorldPosition cuo_WorldPosition;
typedef struct cuo_WorldSingleClick cuo_WorldSingleClick;

/* `TinyEcs.Bevy.UI.AlignContent` */
typedef uint8_t cuo_AlignContent;
#define CUO_ALIGN_CONTENT_START ((cuo_AlignContent)0)
#define CUO_ALIGN_CONTENT_CENTER ((cuo_AlignContent)1)
#define CUO_ALIGN_CONTENT_END ((cuo_AlignContent)2)
#define CUO_ALIGN_CONTENT_STRETCH ((cuo_AlignContent)3)
#define CUO_ALIGN_CONTENT_SPACE_BETWEEN ((cuo_AlignContent)4)
#define CUO_ALIGN_CONTENT_SPACE_AROUND ((cuo_AlignContent)5)
#define CUO_ALIGN_CONTENT_SPACE_EVENLY ((cuo_AlignContent)6)
#define CUO_ALIGN_CONTENT_LOGICAL_START ((cuo_AlignContent)7)
#define CUO_ALIGN_CONTENT_LOGICAL_END ((cuo_AlignContent)8)

/* `TinyEcs.Bevy.UI.AlignItems` */
typedef uint8_t cuo_AlignItems;
#define CUO_ALIGN_ITEMS_START ((cuo_AlignItems)0)
#define CUO_ALIGN_ITEMS_CENTER ((cuo_AlignItems)1)
#define CUO_ALIGN_ITEMS_END ((cuo_AlignItems)2)
#define CUO_ALIGN_ITEMS_STRETCH ((cuo_AlignItems)3)
#define CUO_ALIGN_ITEMS_BASELINE ((cuo_AlignItems)4)
#define CUO_ALIGN_ITEMS_LOGICAL_START ((cuo_AlignItems)5)
#define CUO_ALIGN_ITEMS_LOGICAL_END ((cuo_AlignItems)6)

/* `TinyEcs.Bevy.UI.AlignSelf` */
typedef uint8_t cuo_AlignSelf;
#define CUO_ALIGN_SELF_AUTO ((cuo_AlignSelf)0)
#define CUO_ALIGN_SELF_START ((cuo_AlignSelf)1)
#define CUO_ALIGN_SELF_CENTER ((cuo_AlignSelf)2)
#define CUO_ALIGN_SELF_END ((cuo_AlignSelf)3)
#define CUO_ALIGN_SELF_STRETCH ((cuo_AlignSelf)4)
#define CUO_ALIGN_SELF_BASELINE ((cuo_AlignSelf)5)
#define CUO_ALIGN_SELF_LOGICAL_START ((cuo_AlignSelf)6)
#define CUO_ALIGN_SELF_LOGICAL_END ((cuo_AlignSelf)7)

/* `TinyEcs.Bevy.UI.BoxSizing` */
typedef uint8_t cuo_BoxSizing;
#define CUO_BOX_SIZING_BORDER_BOX ((cuo_BoxSizing)0)
#define CUO_BOX_SIZING_CONTENT_BOX ((cuo_BoxSizing)1)

/* `ClassicUO.Ecs.Modding.ChatKind` */
typedef uint8_t cuo_ChatKind;
#define CUO_CHAT_KIND_OVERHEAD ((cuo_ChatKind)0)
#define CUO_CHAT_KIND_SYSTEM ((cuo_ChatKind)1)

/* `TinyEcs.Bevy.UI.Clear` */
typedef uint8_t cuo_Clear;
#define CUO_CLEAR_NONE ((cuo_Clear)0)
#define CUO_CLEAR_LEFT ((cuo_Clear)1)
#define CUO_CLEAR_RIGHT ((cuo_Clear)2)
#define CUO_CLEAR_BOTH ((cuo_Clear)3)

/* `ClassicUO.Ecs.ContainerSlotAction` */
typedef uint8_t cuo_ContainerSlotAction;
#define CUO_CONTAINER_SLOT_ACTION_ADD ((cuo_ContainerSlotAction)0)
#define CUO_CONTAINER_SLOT_ACTION_REMOVE ((cuo_ContainerSlotAction)1)

/* `ClassicUO.Ecs.ContextMenuFlags` */
typedef uint16_t cuo_ContextMenuFlags;
#define CUO_CONTEXT_MENU_FLAGS_NONE ((cuo_ContextMenuFlags)0)
#define CUO_CONTEXT_MENU_FLAGS_DISABLED ((cuo_ContextMenuFlags)1)
#define CUO_CONTEXT_MENU_FLAGS_ARROW ((cuo_ContextMenuFlags)2)
#define CUO_CONTEXT_MENU_FLAGS_HUED ((cuo_ContextMenuFlags)32)

/* `ClassicUO.Game.Data.Direction` */
typedef uint8_t cuo_Direction;
#define CUO_DIRECTION_NORTH ((cuo_Direction)0)
#define CUO_DIRECTION_RIGHT ((cuo_Direction)1)
#define CUO_DIRECTION_EAST ((cuo_Direction)2)
#define CUO_DIRECTION_DOWN ((cuo_Direction)3)
#define CUO_DIRECTION_SOUTH ((cuo_Direction)4)
#define CUO_DIRECTION_LEFT ((cuo_Direction)5)
#define CUO_DIRECTION_WEST ((cuo_Direction)6)
#define CUO_DIRECTION_UP ((cuo_Direction)7)
#define CUO_DIRECTION_MASK ((cuo_Direction)7)
#define CUO_DIRECTION_RUNNING ((cuo_Direction)128)
#define CUO_DIRECTION_NONE ((cuo_Direction)237)

/* `TinyEcs.Bevy.UI.Display` */
typedef uint8_t cuo_Display;
#define CUO_DISPLAY_FLEX ((cuo_Display)0)
#define CUO_DISPLAY_NONE ((cuo_Display)1)
#define CUO_DISPLAY_BLOCK ((cuo_Display)2)
#define CUO_DISPLAY_GRID ((cuo_Display)3)

/* `ClassicUO.Game.Data.Flags` */
typedef uint8_t cuo_Flags;
#define CUO_FLAGS_NONE ((cuo_Flags)0)
#define CUO_FLAGS_FROZEN ((cuo_Flags)1)
#define CUO_FLAGS_FEMALE ((cuo_Flags)2)
#define CUO_FLAGS_POISONED ((cuo_Flags)4)
#define CUO_FLAGS_FLYING ((cuo_Flags)4)
#define CUO_FLAGS_YELLOW_BAR ((cuo_Flags)8)
#define CUO_FLAGS_IGNORE_MOBILES ((cuo_Flags)16)
#define CUO_FLAGS_MOVABLE ((cuo_Flags)32)
#define CUO_FLAGS_WAR_MODE ((cuo_Flags)64)
#define CUO_FLAGS_HIDDEN ((cuo_Flags)128)

/* `TinyEcs.Bevy.UI.FlexDirection` */
typedef uint8_t cuo_FlexDirection;
#define CUO_FLEX_DIRECTION_ROW ((cuo_FlexDirection)0)
#define CUO_FLEX_DIRECTION_COLUMN ((cuo_FlexDirection)1)
#define CUO_FLEX_DIRECTION_ROW_REVERSE ((cuo_FlexDirection)2)
#define CUO_FLEX_DIRECTION_COLUMN_REVERSE ((cuo_FlexDirection)3)

/* `TinyEcs.Bevy.UI.FlexWrap` */
typedef uint8_t cuo_FlexWrap;
#define CUO_FLEX_WRAP_NO_WRAP ((cuo_FlexWrap)0)
#define CUO_FLEX_WRAP_WRAP ((cuo_FlexWrap)1)
#define CUO_FLEX_WRAP_WRAP_REVERSE ((cuo_FlexWrap)2)

/* `TinyEcs.Bevy.UI.Float` */
typedef uint8_t cuo_Float;
#define CUO_FLOAT_NONE ((cuo_Float)0)
#define CUO_FLOAT_LEFT ((cuo_Float)1)
#define CUO_FLOAT_RIGHT ((cuo_Float)2)

/* `ClassicUO.Ecs.Modding.GameStateKind` */
typedef uint8_t cuo_GameStateKind;
#define CUO_GAME_STATE_KIND_LOADING ((cuo_GameStateKind)0)
#define CUO_GAME_STATE_KIND_LOGIN_SCREEN ((cuo_GameStateKind)1)
#define CUO_GAME_STATE_KIND_SERVER_SELECTION ((cuo_GameStateKind)2)
#define CUO_GAME_STATE_KIND_CHARACTER_SELECTION ((cuo_GameStateKind)3)
#define CUO_GAME_STATE_KIND_CHARACTER_CREATION ((cuo_GameStateKind)4)
#define CUO_GAME_STATE_KIND_LOGIN_ERROR ((cuo_GameStateKind)5)
#define CUO_GAME_STATE_KIND_GAME_SCREEN ((cuo_GameStateKind)6)

/* `TinyEcs.Bevy.UI.GridAutoFlow` */
typedef uint8_t cuo_GridAutoFlow;
#define CUO_GRID_AUTO_FLOW_ROW ((cuo_GridAutoFlow)0)
#define CUO_GRID_AUTO_FLOW_COLUMN ((cuo_GridAutoFlow)1)
#define CUO_GRID_AUTO_FLOW_ROW_DENSE ((cuo_GridAutoFlow)2)
#define CUO_GRID_AUTO_FLOW_COLUMN_DENSE ((cuo_GridAutoFlow)3)

/* `TinyEcs.Bevy.UI.GridBreadthKind` */
typedef uint8_t cuo_GridBreadthKind;
#define CUO_GRID_BREADTH_KIND_AUTO ((cuo_GridBreadthKind)0)
#define CUO_GRID_BREADTH_KIND_PX ((cuo_GridBreadthKind)1)
#define CUO_GRID_BREADTH_KIND_PERCENT ((cuo_GridBreadthKind)2)
#define CUO_GRID_BREADTH_KIND_FR ((cuo_GridBreadthKind)3)
#define CUO_GRID_BREADTH_KIND_MIN_CONTENT ((cuo_GridBreadthKind)4)
#define CUO_GRID_BREADTH_KIND_MAX_CONTENT ((cuo_GridBreadthKind)5)

/* `TinyEcs.Bevy.UI.GridRepeatKind` */
typedef uint8_t cuo_GridRepeatKind;
#define CUO_GRID_REPEAT_KIND_COUNT ((cuo_GridRepeatKind)0)
#define CUO_GRID_REPEAT_KIND_AUTO_FILL ((cuo_GridRepeatKind)1)
#define CUO_GRID_REPEAT_KIND_AUTO_FIT ((cuo_GridRepeatKind)2)

/* `TinyEcs.Bevy.UI.GridTrackKind` */
typedef uint8_t cuo_GridTrackKind;
#define CUO_GRID_TRACK_KIND_AUTO ((cuo_GridTrackKind)0)
#define CUO_GRID_TRACK_KIND_PX ((cuo_GridTrackKind)1)
#define CUO_GRID_TRACK_KIND_PERCENT ((cuo_GridTrackKind)2)
#define CUO_GRID_TRACK_KIND_FR ((cuo_GridTrackKind)3)
#define CUO_GRID_TRACK_KIND_MIN_CONTENT ((cuo_GridTrackKind)4)
#define CUO_GRID_TRACK_KIND_MAX_CONTENT ((cuo_GridTrackKind)5)
#define CUO_GRID_TRACK_KIND_MIN_MAX ((cuo_GridTrackKind)6)
#define CUO_GRID_TRACK_KIND_FIT_CONTENT ((cuo_GridTrackKind)7)

/* `ClassicUO.Ecs.Modding.InteractionState` */
typedef uint8_t cuo_InteractionState;
#define CUO_INTERACTION_STATE_NONE ((cuo_InteractionState)0)
#define CUO_INTERACTION_STATE_HOVERED ((cuo_InteractionState)1)
#define CUO_INTERACTION_STATE_PRESSED ((cuo_InteractionState)2)

/* `ClassicUO.Ecs.Modding.ItemMoveOutcome` */
typedef uint8_t cuo_ItemMoveOutcome;
#define CUO_ITEM_MOVE_OUTCOME_ACCEPTED ((cuo_ItemMoveOutcome)0)
#define CUO_ITEM_MOVE_OUTCOME_DENIED ((cuo_ItemMoveOutcome)1)
#define CUO_ITEM_MOVE_OUTCOME_END_DRAGGING ((cuo_ItemMoveOutcome)2)

/* `TinyEcs.Bevy.UI.JustifyContent` */
typedef uint8_t cuo_JustifyContent;
#define CUO_JUSTIFY_CONTENT_START ((cuo_JustifyContent)0)
#define CUO_JUSTIFY_CONTENT_CENTER ((cuo_JustifyContent)1)
#define CUO_JUSTIFY_CONTENT_END ((cuo_JustifyContent)2)
#define CUO_JUSTIFY_CONTENT_SPACE_BETWEEN ((cuo_JustifyContent)3)
#define CUO_JUSTIFY_CONTENT_SPACE_AROUND ((cuo_JustifyContent)4)
#define CUO_JUSTIFY_CONTENT_SPACE_EVENLY ((cuo_JustifyContent)5)
#define CUO_JUSTIFY_CONTENT_LOGICAL_START ((cuo_JustifyContent)6)
#define CUO_JUSTIFY_CONTENT_LOGICAL_END ((cuo_JustifyContent)7)
#define CUO_JUSTIFY_CONTENT_STRETCH ((cuo_JustifyContent)8)

/* `KeyCode`: a key's place on the keyboard; the CUO_KEY_* constants at the end. */
typedef uint8_t cuo_KeyCode;

/* `ClassicUO.Game.Data.Layer` */
typedef uint8_t cuo_Layer;
#define CUO_LAYER_INVALID ((cuo_Layer)0)
#define CUO_LAYER_ONE_HANDED ((cuo_Layer)1)
#define CUO_LAYER_TWO_HANDED ((cuo_Layer)2)
#define CUO_LAYER_SHOES ((cuo_Layer)3)
#define CUO_LAYER_PANTS ((cuo_Layer)4)
#define CUO_LAYER_SHIRT ((cuo_Layer)5)
#define CUO_LAYER_HELMET ((cuo_Layer)6)
#define CUO_LAYER_GLOVES ((cuo_Layer)7)
#define CUO_LAYER_RING ((cuo_Layer)8)
#define CUO_LAYER_TALISMAN ((cuo_Layer)9)
#define CUO_LAYER_NECKLACE ((cuo_Layer)10)
#define CUO_LAYER_HAIR ((cuo_Layer)11)
#define CUO_LAYER_WAIST ((cuo_Layer)12)
#define CUO_LAYER_TORSO ((cuo_Layer)13)
#define CUO_LAYER_BRACELET ((cuo_Layer)14)
#define CUO_LAYER_FACE ((cuo_Layer)15)
#define CUO_LAYER_BEARD ((cuo_Layer)16)
#define CUO_LAYER_TUNIC ((cuo_Layer)17)
#define CUO_LAYER_EARRINGS ((cuo_Layer)18)
#define CUO_LAYER_ARMS ((cuo_Layer)19)
#define CUO_LAYER_CLOAK ((cuo_Layer)20)
#define CUO_LAYER_BACKPACK ((cuo_Layer)21)
#define CUO_LAYER_ROBE ((cuo_Layer)22)
#define CUO_LAYER_SKIRT ((cuo_Layer)23)
#define CUO_LAYER_LEGS ((cuo_Layer)24)
#define CUO_LAYER_MOUNT ((cuo_Layer)25)
#define CUO_LAYER_SHOP_BUY_RESTOCK ((cuo_Layer)26)
#define CUO_LAYER_SHOP_BUY ((cuo_Layer)27)
#define CUO_LAYER_SHOP_SELL ((cuo_Layer)28)
#define CUO_LAYER_BANK ((cuo_Layer)29)

/* `ClassicUO.Game.Data.Lock` */
typedef uint8_t cuo_Lock;
#define CUO_LOCK_UP ((cuo_Lock)0)
#define CUO_LOCK_DOWN ((cuo_Lock)1)
#define CUO_LOCK_LOCKED ((cuo_Lock)2)

/* `ClassicUO.Game.Data.MessageType` */
typedef uint8_t cuo_MessageType;
#define CUO_MESSAGE_TYPE_REGULAR ((cuo_MessageType)0)
#define CUO_MESSAGE_TYPE_SYSTEM ((cuo_MessageType)1)
#define CUO_MESSAGE_TYPE_EMOTE ((cuo_MessageType)2)
#define CUO_MESSAGE_TYPE_LIMIT3_SPELL ((cuo_MessageType)3)
#define CUO_MESSAGE_TYPE_LABEL ((cuo_MessageType)6)
#define CUO_MESSAGE_TYPE_FOCUS ((cuo_MessageType)7)
#define CUO_MESSAGE_TYPE_WHISPER ((cuo_MessageType)8)
#define CUO_MESSAGE_TYPE_YELL ((cuo_MessageType)9)
#define CUO_MESSAGE_TYPE_SPELL ((cuo_MessageType)10)
#define CUO_MESSAGE_TYPE_GUILD ((cuo_MessageType)13)
#define CUO_MESSAGE_TYPE_ALLIANCE ((cuo_MessageType)14)
#define CUO_MESSAGE_TYPE_COMMAND ((cuo_MessageType)15)
#define CUO_MESSAGE_TYPE_GM_CHAT ((cuo_MessageType)16)
#define CUO_MESSAGE_TYPE_ENCODED ((cuo_MessageType)192)
#define CUO_MESSAGE_TYPE_PARTY ((cuo_MessageType)255)

/* `ClassicUO.Ecs.Modding.ModOptionKind` */
typedef uint8_t cuo_ModOptionKind;
#define CUO_MOD_OPTION_KIND_TOGGLE ((cuo_ModOptionKind)0)
#define CUO_MOD_OPTION_KIND_SLIDER ((cuo_ModOptionKind)1)
#define CUO_MOD_OPTION_KIND_STEPPER ((cuo_ModOptionKind)2)
#define CUO_MOD_OPTION_KIND_CYCLE ((cuo_ModOptionKind)3)

/* `ClassicUO.Game.Data.NotorietyFlag` */
typedef uint8_t cuo_NotorietyFlag;
#define CUO_NOTORIETY_FLAG_UNKNOWN ((cuo_NotorietyFlag)0)
#define CUO_NOTORIETY_FLAG_INNOCENT ((cuo_NotorietyFlag)1)
#define CUO_NOTORIETY_FLAG_ALLY ((cuo_NotorietyFlag)2)
#define CUO_NOTORIETY_FLAG_GRAY ((cuo_NotorietyFlag)3)
#define CUO_NOTORIETY_FLAG_CRIMINAL ((cuo_NotorietyFlag)4)
#define CUO_NOTORIETY_FLAG_ENEMY ((cuo_NotorietyFlag)5)
#define CUO_NOTORIETY_FLAG_MURDERER ((cuo_NotorietyFlag)6)
#define CUO_NOTORIETY_FLAG_INVULNERABLE ((cuo_NotorietyFlag)7)

/* `TinyEcs.Bevy.UI.Overflow` */
typedef uint8_t cuo_Overflow;
#define CUO_OVERFLOW_VISIBLE ((cuo_Overflow)0)
#define CUO_OVERFLOW_CLIP ((cuo_Overflow)1)
#define CUO_OVERFLOW_SCROLL ((cuo_Overflow)2)

/* `TinyEcs.Bevy.UI.PositionType` */
typedef uint8_t cuo_PositionType;
#define CUO_POSITION_TYPE_RELATIVE ((cuo_PositionType)0)
#define CUO_POSITION_TYPE_ABSOLUTE ((cuo_PositionType)1)

/* `ClassicUO.Game.Data.RaceType` */
typedef uint8_t cuo_RaceType;
#define CUO_RACE_TYPE_HUMAN ((cuo_RaceType)1)
#define CUO_RACE_TYPE_ELF ((cuo_RaceType)2)
#define CUO_RACE_TYPE_GARGOYLE ((cuo_RaceType)3)

/* `ClassicUO.Ecs.SpellBookType` */
typedef uint8_t cuo_SpellBookType;
#define CUO_SPELL_BOOK_TYPE_MAGERY ((cuo_SpellBookType)0)
#define CUO_SPELL_BOOK_TYPE_NECROMANCY ((cuo_SpellBookType)1)
#define CUO_SPELL_BOOK_TYPE_CHIVALRY ((cuo_SpellBookType)2)
#define CUO_SPELL_BOOK_TYPE_BUSHIDO ((cuo_SpellBookType)4)
#define CUO_SPELL_BOOK_TYPE_NINJITSU ((cuo_SpellBookType)5)
#define CUO_SPELL_BOOK_TYPE_SPELLWEAVING ((cuo_SpellBookType)6)
#define CUO_SPELL_BOOK_TYPE_MYSTICISM ((cuo_SpellBookType)7)
#define CUO_SPELL_BOOK_TYPE_MASTERY ((cuo_SpellBookType)8)
#define CUO_SPELL_BOOK_TYPE_UNKNOWN ((cuo_SpellBookType)255)

/* `ClassicUO.Ecs.Stat` */
typedef uint8_t cuo_Stat;
#define CUO_STAT_STR ((cuo_Stat)0)
#define CUO_STAT_DEX ((cuo_Stat)1)
#define CUO_STAT_INT ((cuo_Stat)2)

/* `ClassicUO.Ecs.TargetMode` */
typedef uint8_t cuo_TargetMode;
#define CUO_TARGET_MODE_OBJECT ((cuo_TargetMode)0)
#define CUO_TARGET_MODE_POSITION ((cuo_TargetMode)1)
#define CUO_TARGET_MODE_MULTI ((cuo_TargetMode)2)

/* `ClassicUO.Ecs.TargetType` */
typedef uint8_t cuo_TargetType;
#define CUO_TARGET_TYPE_NEUTRAL ((cuo_TargetType)0)
#define CUO_TARGET_TYPE_HARMFUL ((cuo_TargetType)1)
#define CUO_TARGET_TYPE_BENEFICIAL ((cuo_TargetType)2)
#define CUO_TARGET_TYPE_CANCEL ((cuo_TargetType)3)

/* `TinyEcs.Bevy.UI.TextWrapKind` */
typedef uint8_t cuo_TextWrapKind;
#define CUO_TEXT_WRAP_KIND_WORDS ((cuo_TextWrapKind)0)
#define CUO_TEXT_WRAP_KIND_NEWLINES ((cuo_TextWrapKind)1)
#define CUO_TEXT_WRAP_KIND_NONE ((cuo_TextWrapKind)2)

/* The part of the top bar an entity is: the bar itself, its drag handle (bg), the
 * full-width row or a button on it. */
typedef uint8_t cuo_TopBarPart;
#define CUO_TOP_BAR_PART_ROOT ((cuo_TopBarPart)0)
#define CUO_TOP_BAR_PART_BG ((cuo_TopBarPart)1)
#define CUO_TOP_BAR_PART_FULL ((cuo_TopBarPart)2)
#define CUO_TOP_BAR_PART_BUTTON ((cuo_TopBarPart)3)

/* `ClassicUO.Ecs.UOCustomKind` */
typedef uint8_t cuo_UOCustomKind;
#define CUO_UO_CUSTOM_KIND_GUMP ((cuo_UOCustomKind)0)
#define CUO_UO_CUSTOM_KIND_GUMP_NINE_PATCH ((cuo_UOCustomKind)1)
#define CUO_UO_CUSTOM_KIND_GUMP_TILED ((cuo_UOCustomKind)2)
#define CUO_UO_CUSTOM_KIND_ART ((cuo_UOCustomKind)3)
#define CUO_UO_CUSTOM_KIND_LAND ((cuo_UOCustomKind)4)
#define CUO_UO_CUSTOM_KIND_ANIMATION ((cuo_UOCustomKind)5)
#define CUO_UO_CUSTOM_KIND_MINI_MAP ((cuo_UOCustomKind)6)
#define CUO_UO_CUSTOM_KIND_NONE ((cuo_UOCustomKind)7)
#define CUO_UO_CUSTOM_KIND_WRAPPED_TEXT ((cuo_UOCustomKind)8)
#define CUO_UO_CUSTOM_KIND_GUMP_SLICE ((cuo_UOCustomKind)9)
#define CUO_UO_CUSTOM_KIND_HUE_GRID ((cuo_UOCustomKind)10)
#define CUO_UO_CUSTOM_KIND_DYN_TEXTURE ((cuo_UOCustomKind)11)
#define CUO_UO_CUSTOM_KIND_WORLD_MAP ((cuo_UOCustomKind)12)

/* `TinyEcs.Bevy.UI.UiDirection` */
typedef uint8_t cuo_UiDirection;
#define CUO_UI_DIRECTION_LTR ((cuo_UiDirection)0)
#define CUO_UI_DIRECTION_RTL ((cuo_UiDirection)1)

/* `TinyEcs.Bevy.UI.UiScrollbarStyle` */
typedef uint8_t cuo_UiScrollbarStyle;
#define CUO_UI_SCROLLBAR_STYLE_SKINNED ((cuo_UiScrollbarStyle)0)
#define CUO_UI_SCROLLBAR_STYLE_FLAT ((cuo_UiScrollbarStyle)1)

/* `TinyEcs.Bevy.UI.ValType` */
typedef uint8_t cuo_ValType;
#define CUO_VAL_TYPE_AUTO ((cuo_ValType)0)
#define CUO_VAL_TYPE_PX ((cuo_ValType)1)
#define CUO_VAL_TYPE_PERCENT ((cuo_ValType)2)
#define CUO_VAL_TYPE_GROW ((cuo_ValType)3)

typedef struct cuo_vec_CharInfo { cuo_CharInfo *items; size_t len; } cuo_vec_CharInfo;
typedef struct cuo_vec_ContainerPosition { cuo_ContainerPosition *items; size_t len; } cuo_vec_ContainerPosition;
typedef struct cuo_vec_ContextMenuEntry { cuo_ContextMenuEntry *items; size_t len; } cuo_vec_ContextMenuEntry;
typedef struct cuo_vec_GridArea { cuo_GridArea *items; size_t len; } cuo_vec_GridArea;
typedef struct cuo_vec_GridLineNames { cuo_GridLineNames *items; size_t len; } cuo_vec_GridLineNames;
typedef struct cuo_vec_GridTemplateTrack { cuo_GridTemplateTrack *items; size_t len; } cuo_vec_GridTemplateTrack;
typedef struct cuo_vec_GridTrack { cuo_GridTrack *items; size_t len; } cuo_vec_GridTrack;
typedef struct cuo_vec_HostHotkey { cuo_HostHotkey *items; size_t len; } cuo_vec_HostHotkey;
typedef struct cuo_vec_Key { cuo_Key *items; size_t len; } cuo_vec_Key;
typedef struct cuo_vec_MobStep { cuo_MobStep *items; size_t len; } cuo_vec_MobStep;
typedef struct cuo_vec_ModHotkeyBinding { cuo_ModHotkeyBinding *items; size_t len; } cuo_vec_ModHotkeyBinding;
typedef struct cuo_vec_ModOption { cuo_ModOption *items; size_t len; } cuo_vec_ModOption;
typedef struct cuo_vec_ModOptionValue { cuo_ModOptionValue *items; size_t len; } cuo_vec_ModOptionValue;
typedef struct cuo_vec_OplLine { cuo_OplLine *items; size_t len; } cuo_vec_OplLine;
typedef struct cuo_vec_PartyMember { cuo_PartyMember *items; size_t len; } cuo_vec_PartyMember;
typedef struct cuo_vec_PlayerBuff { cuo_PlayerBuff *items; size_t len; } cuo_vec_PlayerBuff;
typedef struct cuo_vec_PlayerSkill { cuo_PlayerSkill *items; size_t len; } cuo_vec_PlayerSkill;
typedef struct cuo_vec_PlayerStep { cuo_PlayerStep *items; size_t len; } cuo_vec_PlayerStep;
typedef struct cuo_vec_ServerGumpButton { cuo_ServerGumpButton *items; size_t len; } cuo_vec_ServerGumpButton;
typedef struct cuo_vec_ServerGumpSwitch { cuo_ServerGumpSwitch *items; size_t len; } cuo_vec_ServerGumpSwitch;
typedef struct cuo_vec_ServerGumpTextEntry { cuo_ServerGumpTextEntry *items; size_t len; } cuo_vec_ServerGumpTextEntry;
typedef struct cuo_vec_ServerInfo { cuo_ServerInfo *items; size_t len; } cuo_vec_ServerInfo;
typedef struct cuo_vec_Spellbook { cuo_Spellbook *items; size_t len; } cuo_vec_Spellbook;
typedef struct cuo_vec_TextSpan { cuo_TextSpan *items; size_t len; } cuo_vec_TextSpan;
typedef struct cuo_vec_TownInfo { cuo_TownInfo *items; size_t len; } cuo_vec_TownInfo;
typedef struct cuo_vec_i32 { int32_t *items; size_t len; } cuo_vec_i32;
typedef struct cuo_vec_str { const char **items; size_t len; } cuo_vec_str;
typedef struct cuo_vec_u32 { uint32_t *items; size_t len; } cuo_vec_u32;

/* `cuo:ent/amount` */
struct cuo_Amount {
    int32_t value;
};
#define cuo_Amount_PATH CUO_PATH_ENT_AMOUNT
uint16_t cuo_Amount_id(void);

/* `cuo:ent/auto-opened-corpse` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_AutoOpenedCorpse {
    uint8_t unused_; /* C needs one member */
};
#define cuo_AutoOpenedCorpse_PATH CUO_PATH_ENT_AUTO_OPENED_CORPSE
uint16_t cuo_AutoOpenedCorpse_id(void);

/* Nested payload type (`Clay.Color`). */
struct cuo_Color {
    float r;
    float g;
    float b;
    float a;
    bool is_visible; /* host-computed, ignored on write */
};

/* `cuo:ui/bg-color` */
struct cuo_BackgroundColor {
    cuo_Color value;
};
#define cuo_BackgroundColor_PATH CUO_PATH_UI_BG_COLOR
uint16_t cuo_BackgroundColor_id(void);

/* `cuo:gump/book` */
/* Presence-only marker: a tag a mod can filter on but not insert. */
struct cuo_BookWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_BookWindow_PATH CUO_PATH_GUMP_BOOK
uint16_t cuo_BookWindow_id(void);

/* `cuo:ui/border-color` */
struct cuo_BorderColor {
    float r;
    float g;
    float b;
    float a;
};
#define cuo_BorderColor_PATH CUO_PATH_UI_BORDER_COLOR
uint16_t cuo_BorderColor_id(void);

/* `cuo:ui/border-radius` */
struct cuo_BorderRadius {
    float top_left;
    float top_right;
    float bottom_left;
    float bottom_right;
};
#define cuo_BorderRadius_PATH CUO_PATH_UI_BORDER_RADIUS
uint16_t cuo_BorderRadius_id(void);

/* `cuo:gump/buff` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_BuffGumpUI {
    uint8_t unused_; /* C needs one member */
};
#define cuo_BuffGumpUI_PATH CUO_PATH_GUMP_BUFF
uint16_t cuo_BuffGumpUI_id(void);

/* `cuo:gump/bulletin-board` */
/* Presence-only marker: a tag a mod can filter on but not insert. */
struct cuo_BulletinBoardWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_BulletinBoardWindow_PATH CUO_PATH_GUMP_BULLETIN_BOARD
uint16_t cuo_BulletinBoardWindow_id(void);

/* `cuo:scene/character-creation` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_CharCreationScene {
    uint8_t unused_; /* C needs one member */
};
#define cuo_CharCreationScene_PATH CUO_PATH_SCENE_CHARACTER_CREATION
uint16_t cuo_CharCreationScene_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.CharInfoDto`). */
struct cuo_CharInfo {
    const char *name;
    uint32_t index;
};

/* `cuo:scene/character-list` */
struct cuo_CharacterSelection {
    cuo_vec_CharInfo characters;
    cuo_vec_TownInfo towns;
};
#define cuo_CharacterSelection_PATH CUO_PATH_SCENE_CHARACTER_LIST
uint16_t cuo_CharacterSelection_id(void);

/* `cuo:scene/character-selection` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_CharacterSelectionScene {
    uint8_t unused_; /* C needs one member */
};
#define cuo_CharacterSelectionScene_PATH CUO_PATH_SCENE_CHARACTER_SELECTION
uint16_t cuo_CharacterSelectionScene_id(void);

/* `cuo:ecs/child-of` */
struct cuo_ChildOf {
    uint64_t parent;
};
#define cuo_ChildOf_PATH CUO_PATH_ECS_CHILD_OF
uint16_t cuo_ChildOf_id(void);

/* `cuo:ui/clipboard`, sent by a mod (cuo_Clipboard_send). `entity` 0: puts `text` on the
 * system clipboard. Otherwise a copy (`action` 0), cut (1) or paste (2) in that text input,
 * as its context menu does; ignored once the input lost focus. */
struct cuo_Clipboard {
    uint64_t entity;
    int32_t action;
    const char *text;
};
#define cuo_Clipboard_PATH CUO_PATH_UI_CLIPBOARD
uint16_t cuo_Clipboard_id(void);

/* `cuo:gump/combat-book` */
struct cuo_CombatBookWindow {
    int32_t page;
    int32_t sounded_page;
    int32_t page_count;
    int32_t dict_pages;
    int32_t ability_count;
    bool dirty;
    uint64_t content;
    uint64_t left;
    uint64_t right;
};
#define cuo_CombatBookWindow_PATH CUO_PATH_GUMP_COMBAT_BOOK
uint16_t cuo_CombatBookWindow_id(void);

/* Nested payload type (`System.Numerics.Vector2`). */
struct cuo_Vector2 {
    float x;
    float y;
};

/* `cuo:ui/computed` */
struct cuo_ComputedNode {
    cuo_Vector2 size;
    cuo_Vector2 position;
    uint32_t layout_id;
    int32_t paint_order;
};
#define cuo_ComputedNode_PATH CUO_PATH_UI_COMPUTED
uint16_t cuo_ComputedNode_id(void);

/* `cuo:ent/contained-into` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_ContainedInto {
    uint8_t unused_; /* C needs one member */
};
#define cuo_ContainedInto_PATH CUO_PATH_ENT_CONTAINED_INTO
uint16_t cuo_ContainedInto_id(void);

/* `cuo:gump/container-event`: a container window opened (`opened`; `graphic` is its gump,
 * 0xFFFF when the agent opened it) or closed (`user_initiated`: by the player). */
struct cuo_ContainerEvent {
    uint32_t serial;
    bool opened;
    uint16_t graphic;
    bool user_initiated;
};
#define cuo_ContainerEvent_PATH CUO_PATH_GUMP_CONTAINER_EVENT
uint16_t cuo_ContainerEvent_id(void);

/* `cuo:gump/container-tag` */
struct cuo_ContainerGumpTag {
    uint16_t graphic;
    uint16_t original_graphic;
    float scale;
    int32_t bounds_x;
    int32_t bounds_y;
    int32_t bounds_w;
    int32_t bounds_h;
};
#define cuo_ContainerGumpTag_PATH CUO_PATH_GUMP_CONTAINER_TAG
uint16_t cuo_ContainerGumpTag_id(void);

/* Nested payload type (`System.Numerics.Vector3`). */
struct cuo_Vector3 {
    float x;
    float y;
    float z;
};

/* `cuo:ui/container-item` */
struct cuo_ContainerItemUI {
    uint64_t container;
    uint32_t serial;
    cuo_Vector3 original_hue;
    cuo_Vector3 hover_hue;
};
#define cuo_ContainerItemUI_PATH CUO_PATH_UI_CONTAINER_ITEM
uint16_t cuo_ContainerItemUI_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.ContainerPositionDto`). */
struct cuo_ContainerPosition {
    uint32_t serial;
    int32_t x;
    int32_t y;
};

/* `cuo:gump/container-positions` */
struct cuo_ContainerPositions {
    cuo_vec_ContainerPosition saved;
};
#define cuo_ContainerPositions_PATH CUO_PATH_GUMP_CONTAINER_POSITIONS
uint16_t cuo_ContainerPositions_id(void);

/* `cuo:gump/container-slot` */
struct cuo_ContainerSlotEvent {
    uint8_t action; /* enum ContainerSlotAction (0=Add, 1=Remove) */
    uint32_t container_serial;
    uint32_t item_serial;
    uint16_t graphic;
    uint16_t hue;
    uint16_t x;
    uint16_t y;
    uint16_t amount;
};
#define cuo_ContainerSlotEvent_PATH CUO_PATH_GUMP_CONTAINER_SLOT
uint16_t cuo_ContainerSlotEvent_id(void);

/* `cuo:ent/slot-position` */
struct cuo_ContainerSlotPosition {
    uint16_t x;
    uint16_t y;
    uint8_t grid_index;
};
#define cuo_ContainerSlotPosition_PATH CUO_PATH_ENT_SLOT_POSITION
uint16_t cuo_ContainerSlotPosition_id(void);

/* `cuo:gump/container` */
struct cuo_ContainerWindow {
    uint32_t serial;
};
#define cuo_ContainerWindow_PATH CUO_PATH_GUMP_CONTAINER
uint16_t cuo_ContainerWindow_id(void);

/* Nested payload type (`ClassicUO.Ecs.ContextMenuEntry`). */
struct cuo_ContextMenuEntry {
    uint16_t index;
    int32_t cliloc;
    const char *text;
    uint16_t flags; /* enum ContextMenuFlags (0=None, 1=Disabled, 2=Arrow, 32=Hued) */
    uint16_t hue;
};

/* `cuo:gump/context-menu` */
struct cuo_ContextMenuEvent {
    uint32_t serial;
    cuo_vec_ContextMenuEntry entries;
};
#define cuo_ContextMenuEvent_PATH CUO_PATH_GUMP_CONTEXT_MENU
uint16_t cuo_ContextMenuEvent_id(void);

/* `cuo:ui/editable-text` */
struct cuo_EditableText {
    bool multiline;
};
#define cuo_EditableText_PATH CUO_PATH_UI_EDITABLE_TEXT
uint16_t cuo_EditableText_id(void);

/* `cuo:ent/name` */
struct cuo_EntityName {
    const char *value;
};
#define cuo_EntityName_PATH CUO_PATH_ENT_NAME
uint16_t cuo_EntityName_id(void);

/* `cuo:ent/properties` */
struct cuo_EntityProperties {
    uint32_t serial;
    uint32_t revision;
    const char *name;
    cuo_vec_OplLine lines;
};
#define cuo_EntityProperties_PATH CUO_PATH_ENT_PROPERTIES
uint16_t cuo_EntityProperties_id(void);

/* `cuo:ent/equipment` */
struct cuo_EquipmentSlots {
    cuo_vec_u32 serials;
};
#define cuo_EquipmentSlots_PATH CUO_PATH_ENT_EQUIPMENT
uint16_t cuo_EquipmentSlots_id(void);

/* `cuo:ent/facing` */
struct cuo_Facing {
    uint8_t value; /* enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE) */
};
#define cuo_Facing_PATH CUO_PATH_ENT_FACING
uint16_t cuo_Facing_id(void);

/* `cuo:game/context` */
struct cuo_GameContext {
    uint32_t player_serial;
    const char *player_name;
    int32_t map;
    uint8_t season;
    uint32_t client_version;
    bool use_old_status_gump;
    /* The classicuo.org shard this session plays, set by the launcher (a write ignores the
     * shard fields): 0 = none. `shard_rules`: the shard list's rules JSON, "" when none. */
    int32_t shard_id;
    const char *shard_name;
    const char *shard_rules;
};
#define cuo_GameContext_PATH CUO_PATH_GAME_CONTEXT
uint16_t cuo_GameContext_id(void);

/* `cuo:scene/game` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_GameScene {
    uint8_t unused_; /* C needs one member */
};
#define cuo_GameScene_PATH CUO_PATH_SCENE_GAME
uint16_t cuo_GameScene_id(void);

/* `cuo:game/settings` */
struct cuo_GameSettings {
    int32_t grid_loot_type;
    bool skip_empty_corpse;
    bool auto_open_corpses;
    int32_t auto_open_corpse_range;
    int32_t corpse_open_options;
    bool double_click_to_loot_inside_containers;
    bool hold_shift_to_split_stack;
    bool relative_drag_and_drop_items;
    uint16_t speech_hue;
    bool always_run;
    bool highlight_game_objects;
};
#define cuo_GameSettings_PATH CUO_PATH_GAME_SETTINGS
uint16_t cuo_GameSettings_id(void);

/* `cuo:game/state` */
struct cuo_GameState {
    uint8_t current; /* enum GameStateKind (0=Loading, 1=LoginScreen, 2=ServerSelection, 3=CharacterSelection, 4=CharacterCreation, 5=LoginError, 6=GameScreen) */
};
#define cuo_GameState_PATH CUO_PATH_GAME_STATE
uint16_t cuo_GameState_id(void);

/* `cuo:ui/global-z` */
struct cuo_GlobalZIndex {
    int32_t value;
};
#define cuo_GlobalZIndex_PATH CUO_PATH_UI_GLOBAL_Z
uint16_t cuo_GlobalZIndex_id(void);

/* `cuo:player/grabbed-item` */
struct cuo_GrabbedItem {
    bool is_active;
    uint32_t serial;
    uint16_t graphic;
    uint16_t hue;
    int32_t amount;
    uint64_t source_ui_entity;
    uint16_t original_graphic;
    uint16_t original_hue;
    uint16_t original_amount;
    uint16_t original_x;
    uint16_t original_y;
    int8_t original_z;
    uint32_t original_container;
    uint8_t original_grid_index;
    bool original_from_slot;
    uint8_t original_layer; /* enum Layer (0=Invalid, 1=OneHanded, 2=TwoHanded, 3=Shoes, 4=Pants, 5=Shirt, 6=Helmet, 7=Gloves, 8=Ring, 9=Talisman, 10=Necklace, 11=Hair, 12=Waist, 13=Torso, 14=Bracelet, 15=Face, 16=Beard, 17=Tunic, 18=Earrings, 19=Arms, 20=Cloak, 21=Backpack, 22=Robe, 23=Skirt, 24=Legs, 25=Mount, 26=ShopBuyRestock, 27=ShopBuy, 28=ShopSell, 29=Bank) */
    bool pending_drop;
    uint32_t drop_target_serial;
    bool failed_drop;
    cuo_Vector2 mouse_offset;
};
#define cuo_GrabbedItem_PATH CUO_PATH_PLAYER_GRABBED_ITEM
uint16_t cuo_GrabbedItem_id(void);

/* `cuo:ent/graphic` */
struct cuo_Graphic {
    uint16_t value;
};
#define cuo_Graphic_PATH CUO_PATH_ENT_GRAPHIC
uint16_t cuo_Graphic_id(void);

/* Nested payload type (`TinyEcs.Bevy.UI.GridArea`). */
struct cuo_GridArea {
    const char *name;
    uint16_t row_start;
    uint16_t row_end;
    uint16_t column_start;
    uint16_t column_end;
};

/* Nested payload type (`TinyEcs.Bevy.UI.GridBreadth`). */
struct cuo_GridBreadth {
    uint8_t kind; /* enum GridBreadthKind (0=Auto, 1=Px, 2=Percent, 3=Fr, 4=MinContent, 5=MaxContent) */
    float value;
};

/* `cuo:gump/grid-container` */
struct cuo_GridContainerWindow {
    uint32_t serial;
};
#define cuo_GridContainerWindow_PATH CUO_PATH_GUMP_GRID_CONTAINER
uint16_t cuo_GridContainerWindow_id(void);

/* Nested payload type (`TinyEcs.Bevy.UI.GridLineNames`). */
struct cuo_GridLineNames {
    cuo_vec_str names;
};

/* `cuo:gump/grid-loot` */
struct cuo_GridLootWindow {
    uint32_t corpse_serial;
    uint64_t corpse_entity;
    int32_t content_sig;
};
#define cuo_GridLootWindow_PATH CUO_PATH_GUMP_GRID_LOOT
uint16_t cuo_GridLootWindow_id(void);

/* `cuo:ui/no-pickup` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_NoPickup {
    uint8_t unused_; /* C needs one member */
};
#define cuo_NoPickup_PATH CUO_PATH_UI_NO_PICKUP
uint16_t cuo_NoPickup_id(void);

/* `cuo:ui/grid-placement` */
struct cuo_GridPlacement {
    int16_t column_start;
    uint16_t column_span;
    int16_t row_start;
    uint16_t row_span;
    int16_t column_end;
    int16_t row_end;
};
#define cuo_GridPlacement_PATH CUO_PATH_UI_GRID_PLACEMENT
uint16_t cuo_GridPlacement_id(void);

/* `cuo:ui/grid-placement-names` */
struct cuo_GridPlacementNames {
    const char *column_start;
    const char *column_end;
    const char *row_start;
    const char *row_end;
};
#define cuo_GridPlacementNames_PATH CUO_PATH_UI_GRID_PLACEMENT_NAMES
uint16_t cuo_GridPlacementNames_id(void);

/* Nested payload type (`TinyEcs.Bevy.UI.GridRepeat`). */
struct cuo_GridRepeat {
    uint8_t kind; /* enum GridRepeatKind (0=Count, 1=AutoFill, 2=AutoFit) */
    uint16_t count;
    cuo_vec_GridTrack tracks;
    cuo_vec_GridLineNames line_names;
};

/* `cuo:ui/grid-template` */
struct cuo_GridTemplate {
    cuo_vec_GridTemplateTrack columns;
    cuo_vec_GridTemplateTrack rows;
    cuo_vec_GridTrack auto_rows;
    cuo_vec_GridTrack auto_columns;
    uint8_t auto_flow; /* enum GridAutoFlow (0=Row, 1=Column, 2=RowDense, 3=ColumnDense) */
    cuo_vec_GridArea areas;
    cuo_vec_GridLineNames column_names;
    cuo_vec_GridLineNames row_names;
};
#define cuo_GridTemplate_PATH CUO_PATH_UI_GRID_TEMPLATE
uint16_t cuo_GridTemplate_id(void);

/* Nested payload type (`TinyEcs.Bevy.UI.Val`). */
struct cuo_Val {
    uint8_t type; /* enum ValType (0=Auto, 1=Px, 2=Percent, 3=Grow) */
    float value;
    bool is_auto; /* host-computed, ignored on write */
};

/* Nested payload type (`TinyEcs.Bevy.UI.GridTrack`). */
struct cuo_GridTrack {
    uint8_t kind; /* enum GridTrackKind (0=Auto, 1=Px, 2=Percent, 3=Fr, 4=MinContent, 5=MaxContent, 6=MinMax, 7=FitContent) */
    float value;
    cuo_GridBreadth min;
    cuo_GridBreadth max;
    cuo_Val fit_limit;
};

/* Nested payload type (`TinyEcs.Bevy.UI.GridTemplateTrack`). */
struct cuo_GridTemplateTrack {
    cuo_GridTrack track;
    const cuo_GridRepeat *repeat;
};

/* `cuo:gump/health-bar` */
struct cuo_HealthBarWindow {
    uint32_t serial;
    bool is_player;
    bool out_of_range;
    bool hp_requested;
    bool was_dead;
    bool in_party;
    bool name_editable;
};
#define cuo_HealthBarWindow_PATH CUO_PATH_GUMP_HEALTH_BAR
uint16_t cuo_HealthBarWindow_id(void);

/* `cuo:player/hits` */
struct cuo_Hits {
    uint16_t value;
    uint16_t max_value;
};
#define cuo_Hits_PATH CUO_PATH_PLAYER_HITS
uint16_t cuo_Hits_id(void);

/* Nested payload type (`KeyMods`): the modifiers held with a key. */
struct cuo_KeyMods {
    bool ctrl;
    bool shift;
    bool alt;
};

/* Nested payload type (`Key`): a key with the modifiers held. `name` is what the key types
 * on the player's layout, unshifted ("ò", "+"), or its own name ("F1"); the host fills it
 * and ignores it in what a mod writes. */
struct cuo_Key {
    cuo_KeyCode code; /* enum KeyCode (CUO_KEY_*) */
    const char *name;
    cuo_KeyMods mods;
};

/* Nested payload type (`ClassicUO.Ecs.Modding.HostHotkeyDto`). */
struct cuo_HostHotkey {
    cuo_Key key;
    const char *action;
};

/* `cuo:input/host-hotkeys` */
struct cuo_HostHotkeys {
    cuo_vec_HostHotkey hotkeys;
};
#define cuo_HostHotkeys_PATH CUO_PATH_INPUT_HOST_HOTKEYS
uint16_t cuo_HostHotkeys_id(void);

/* `cuo:gump/house-design` */
struct cuo_HouseDesignWindow {
    uint64_t content;
    uint32_t serial;
};
#define cuo_HouseDesignWindow_PATH CUO_PATH_GUMP_HOUSE_DESIGN
uint16_t cuo_HouseDesignWindow_id(void);

/* `cuo:ent/hue` */
struct cuo_Hue {
    uint16_t value;
};
#define cuo_Hue_PATH CUO_PATH_ENT_HUE
uint16_t cuo_Hue_id(void);

/* `cuo:ui/focused-input` */
struct cuo_InputFocus {
    uint64_t entity;
};
#define cuo_InputFocus_PATH CUO_PATH_UI_FOCUSED_INPUT
uint16_t cuo_InputFocus_id(void);

/* `cuo:ui/interaction` */
struct cuo_Interaction {
    uint8_t state; /* enum InteractionState (0=None, 1=Hovered, 2=Pressed) */
};
#define cuo_Interaction_PATH CUO_PATH_UI_INTERACTION
uint16_t cuo_Interaction_id(void);

/* `cuo:ent/is-container` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_IsContainer {
    uint8_t unused_; /* C needs one member */
};
#define cuo_IsContainer_PATH CUO_PATH_ENT_IS_CONTAINER
uint16_t cuo_IsContainer_id(void);

/* `cuo:ent/is-multi` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_IsMulti {
    uint8_t unused_; /* C needs one member */
};
#define cuo_IsMulti_PATH CUO_PATH_ENT_IS_MULTI
uint16_t cuo_IsMulti_id(void);


/* `cuo:item/drop-sent` */
struct cuo_ItemDropSent {
    uint32_t serial;
    uint16_t x;
    uint16_t y;
    int8_t z;
    uint32_t container;
};
#define cuo_ItemDropSent_PATH CUO_PATH_ITEM_DROP_SENT
uint16_t cuo_ItemDropSent_id(void);

/* `cuo:item/move-result` */
struct cuo_ItemMoveResult {
    uint8_t result; /* enum ItemMoveOutcome (0=Accepted, 1=Denied, 2=EndDragging) */
    uint8_t code;
};
#define cuo_ItemMoveResult_PATH CUO_PATH_ITEM_MOVE_RESULT
uint16_t cuo_ItemMoveResult_id(void);

/* `cuo:ent/is-item` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_Items {
    uint8_t unused_; /* C needs one member */
};
#define cuo_Items_PATH CUO_PATH_ENT_IS_ITEM
uint16_t cuo_Items_id(void);

/* `cuo:gump/journal` */
struct cuo_JournalWindow {
    int32_t special_height;
    bool minimized;
    bool dark_mode;
    bool show_system;
    bool show_objects;
    bool show_client;
    bool show_guild;
    int32_t built_revision;
    int32_t style_epoch;
    int32_t built_style_epoch;
    uint64_t list_entity;
    uint64_t flag_entity;
    uint64_t top_entity;
    uint64_t mid_entity;
    uint64_t bottom_entity;
    uint64_t title_entity;
    uint64_t minimize_entity;
    uint64_t dark_check_entity;
    uint64_t expander_entity;
    float width;
    float list_width;
    float content_height;
};
#define cuo_JournalWindow_PATH CUO_PATH_GUMP_JOURNAL
uint16_t cuo_JournalWindow_id(void);

/* `cuo:input/keyboard`: the keys down now, those pressed this frame, and the modifiers held
 * (also with no other key down). */
struct cuo_KeyboardInput {
    cuo_vec_Key pressed;
    cuo_vec_Key pressed_once;
    cuo_KeyMods mods;
};
#define cuo_KeyboardInput_PATH CUO_PATH_INPUT_KEYBOARD
uint16_t cuo_KeyboardInput_id(void);

/* `cuo:target/local-result` */
struct cuo_LocalTargetResultEvent {
    uint64_t entity;
    uint32_t serial;
    uint16_t graphic;
    uint16_t x;
    uint16_t y;
    int8_t z;
    bool cancelled;
};
#define cuo_LocalTargetResultEvent_PATH CUO_PATH_TARGET_LOCAL_RESULT
uint16_t cuo_LocalTargetResultEvent_id(void);

/* Nested payload type (`ClassicUO.Ecs.LoginErrorInfo`). */
struct cuo_LoginErrorInfo {
    const char *error_message;
};

/* `cuo:scene/login-error` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_LoginErrorScene {
    uint8_t unused_; /* C needs one member */
};
#define cuo_LoginErrorScene_PATH CUO_PATH_SCENE_LOGIN_ERROR
uint16_t cuo_LoginErrorScene_id(void);

/* `cuo:scene/login-error-info` */
struct cuo_LoginErrorsInfoEvent {
    cuo_LoginErrorInfo error;
};
#define cuo_LoginErrorsInfoEvent_PATH CUO_PATH_SCENE_LOGIN_ERROR_INFO
uint16_t cuo_LoginErrorsInfoEvent_id(void);

/* `cuo:scene/login` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_LoginScene {
    uint8_t unused_; /* C needs one member */
};
#define cuo_LoginScene_PATH CUO_PATH_SCENE_LOGIN
uint16_t cuo_LoginScene_id(void);

/* `cuo:gump/logout` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_LogoutGumpWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_LogoutGumpWindow_PATH CUO_PATH_GUMP_LOGOUT
uint16_t cuo_LogoutGumpWindow_id(void);

/* `cuo:player/mana` */
struct cuo_Mana {
    uint16_t value;
    uint16_t max_value;
};
#define cuo_Mana_PATH CUO_PATH_PLAYER_MANA
uint16_t cuo_Mana_id(void);

/* `cuo:ent/manual-opened-corpse` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_ManualOpenedCorpse {
    uint8_t unused_; /* C needs one member */
};
#define cuo_ManualOpenedCorpse_PATH CUO_PATH_ENT_MANUAL_OPENED_CORPSE
uint16_t cuo_ManualOpenedCorpse_id(void);

/* `cuo:gump/map` */
/* Presence-only marker: a tag a mod can filter on but not insert. */
struct cuo_MapWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_MapWindow_PATH CUO_PATH_GUMP_MAP
uint16_t cuo_MapWindow_id(void);


/* `cuo:gump/menu` */
struct cuo_MenuGumpWindow {
    uint32_t serial;
    uint16_t server_menu_id;
    bool is_gray;
    bool responded;
};
#define cuo_MenuGumpWindow_PATH CUO_PATH_GUMP_MENU
uint16_t cuo_MenuGumpWindow_id(void);

/* `cuo:gump/message-box` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_MessageBoxWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_MessageBoxWindow_PATH CUO_PATH_GUMP_MESSAGE_BOX
uint16_t cuo_MessageBoxWindow_id(void);

/* `cuo:gump/minimap` */
struct cuo_MiniMapWindow {
    bool use_large_map;
};
#define cuo_MiniMapWindow_PATH CUO_PATH_GUMP_MINIMAP
uint16_t cuo_MiniMapWindow_id(void);

/* `cuo:ent/animation` */
struct cuo_MobAnimation {
    int32_t index;
    int32_t frames_count;
    int32_t interval;
    int32_t repeat_mode;
    int32_t repeat_mode_count;
    bool repeat;
    bool is_from_server;
    bool forward_direction;
    uint8_t action;
    uint8_t mount_action;
    uint8_t direction; /* enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE) */
    float time;
    bool run;
};
#define cuo_MobAnimation_PATH CUO_PATH_ENT_ANIMATION
uint16_t cuo_MobAnimation_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.MobStepDto`). */
struct cuo_MobStep {
    int32_t x;
    int32_t y;
    int8_t z;
    uint8_t direction; /* enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE) */
    bool run;
};

/* `cuo:ent/mob-steps` */
struct cuo_MobileSteps {
    int32_t index;
    float time;
    cuo_vec_MobStep steps;
};
#define cuo_MobileSteps_PATH CUO_PATH_ENT_MOB_STEPS
uint16_t cuo_MobileSteps_id(void);

/* `cuo:ent/is-mobile` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_Mobiles {
    uint8_t unused_; /* C needs one member */
};
#define cuo_Mobiles_PATH CUO_PATH_ENT_IS_MOBILE
uint16_t cuo_Mobiles_id(void);

/* `cuo:chat/message` */
struct cuo_ModChatMessage {
    uint32_t serial;
    const char *text;
    const char *name;
    uint16_t hue;
    uint8_t font;
    bool is_unicode;
    uint8_t message_type; /* enum MessageType (0=Regular, 1=System, 2=Emote, 3=Limit3Spell, 6=Label, 7=Focus, 8=Whisper, 9=Yell, 10=Spell, 13=Guild, 14=Alliance, 15=Command, 16=GmChat, 192=Encoded, 255=Party) */
    float time;
    uint8_t kind; /* enum ChatKind (0=Overhead, 1=System) */
};
#define cuo_ModChatMessage_PATH CUO_PATH_CHAT_MESSAGE
uint16_t cuo_ModChatMessage_id(void);

/* `cuo:ui/click` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_ModClick {
    uint8_t unused_; /* C needs one member */
};
#define cuo_ModClick_PATH CUO_PATH_UI_CLICK
uint16_t cuo_ModClick_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.ModHotkeyBinding`). */
struct cuo_ModHotkeyBinding {
    const char *name;
    /* A key binding (`key.code` set, `mouse` 0) or a mouse one (`key.code`
     * CUO_KEY_UNIDENTIFIED, the modifiers in `key.mods`); `key.name` is ignored. */
    cuo_Key key;
    int32_t mouse;
    bool consume;
};

/* `cuo:input/mod-hotkeys` */
struct cuo_ModHotkeyBindings {
    cuo_vec_ModHotkeyBinding bindings;
    bool consume_keys;
};
#define cuo_ModHotkeyBindings_PATH CUO_PATH_INPUT_MOD_HOTKEYS
uint16_t cuo_ModHotkeyBindings_id(void);

/* `cuo:input/hotkey` */
struct cuo_ModHotkeyFired {
    const char *name;
    cuo_Key key;
    int32_t mouse;
    bool from_mod;
};
#define cuo_ModHotkeyFired_PATH CUO_PATH_INPUT_HOTKEY
uint16_t cuo_ModHotkeyFired_id(void);

/* `cuo:ui/hover` */
struct cuo_ModHover {
    bool over;
};
#define cuo_ModHover_PATH CUO_PATH_UI_HOVER
uint16_t cuo_ModHover_id(void);

/* `cuo:input/consume` */
struct cuo_ModInputConsume {
    uint8_t mouse;
    cuo_KeyCode key; /* enum KeyCode (CUO_KEY_*) */
};
#define cuo_ModInputConsume_PATH CUO_PATH_INPUT_CONSUME
uint16_t cuo_ModInputConsume_id(void);

/* `cuo:player/move-request` */
struct cuo_ModMoveRequest {
    uint8_t direction; /* enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE) */
    bool run;
    uint8_t sequence;
};
#define cuo_ModMoveRequest_PATH CUO_PATH_PLAYER_MOVE_REQUEST
uint16_t cuo_ModMoveRequest_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.ModOptionDto`). */
struct cuo_ModOption {
    const char *key;
    const char *label;
    const char *group;
    const char *keywords;
    uint8_t kind; /* enum ModOptionKind (0=Toggle, 1=Slider, 2=Stepper, 3=Cycle) */
    int32_t min;
    int32_t max;
    int32_t step;
    int32_t default_;
    cuo_vec_str choices;
};

/* Nested payload type (`ClassicUO.Ecs.Modding.ModOptionValueDto`). */
struct cuo_ModOptionValue {
    const char *key;
    int32_t value;
};

/* `cuo:options/schema` */
struct cuo_ModOptionsSchema {
    cuo_vec_ModOption options;
};
#define cuo_ModOptionsSchema_PATH CUO_PATH_OPTIONS_SCHEMA
uint16_t cuo_ModOptionsSchema_id(void);

/* `cuo:options/values` */
struct cuo_ModOptionsValues {
    cuo_vec_ModOptionValue values;
};
#define cuo_ModOptionsValues_PATH CUO_PATH_OPTIONS_VALUES
uint16_t cuo_ModOptionsValues_id(void);

/* `cuo:ui/right-click` */
struct cuo_ModRightClick {
    float x;
    float y;
};
#define cuo_ModRightClick_PATH CUO_PATH_UI_RIGHT_CLICK
uint16_t cuo_ModRightClick_id(void);

/* `cuo:ui/supersedes` */
struct cuo_ModSupersedes {
    const char *feature;
};
#define cuo_ModSupersedes_PATH CUO_PATH_UI_SUPERSEDES
uint16_t cuo_ModSupersedes_id(void);

/* `cuo:input/mouse` */
struct cuo_MouseInput {
    float x;
    float y;
    bool left;
    bool right;
    bool middle;
    bool x1;
    bool x2;
    float wheel;
    bool left_pressed;
    bool left_released;
    bool left_double;
    bool right_pressed;
    bool right_released;
    bool middle_pressed;
    bool middle_released;
    bool x1_pressed;
    bool x2_pressed;
};
#define cuo_MouseInput_PATH CUO_PATH_INPUT_MOUSE
uint16_t cuo_MouseInput_id(void);

/* `cuo:ent/serial` */
struct cuo_NetworkSerial {
    uint32_t value;
};
#define cuo_NetworkSerial_PATH CUO_PATH_ENT_SERIAL
uint16_t cuo_NetworkSerial_id(void);

/* Nested payload type (`TinyEcs.Bevy.UI.UiRect`). */
struct cuo_UiRect {
    cuo_Val left;
    cuo_Val right;
    cuo_Val top;
    cuo_Val bottom;
};

/* `cuo:ui/node` */
struct cuo_Node {
    uint8_t display; /* enum Display (0=Flex, 1=None, 2=Block, 3=Grid) */
    uint8_t position_type; /* enum PositionType (0=Relative, 1=Absolute) */
    uint8_t overflow; /* enum Overflow (0=Visible, 1=Clip, 2=Scroll) */
    uint8_t flex_direction; /* enum FlexDirection (0=Row, 1=Column, 2=RowReverse, 3=ColumnReverse) */
    uint8_t justify_content; /* enum JustifyContent (0=Start, 1=Center, 2=End, 3=SpaceBetween, 4=SpaceAround, 5=SpaceEvenly, 6=LogicalStart, 7=LogicalEnd, 8=Stretch) */
    uint8_t align_items; /* enum AlignItems (0=Start, 1=Center, 2=End, 3=Stretch, 4=Baseline, 5=LogicalStart, 6=LogicalEnd) */
    cuo_Val width;
    cuo_Val height;
    cuo_Val min_width;
    cuo_Val min_height;
    cuo_Val max_width;
    cuo_Val max_height;
    cuo_Val left;
    cuo_Val top;
    cuo_Val right;
    cuo_Val bottom;
    cuo_UiRect padding;
    cuo_UiRect border;
    cuo_Val gap;
    float aspect_ratio;
    cuo_UiRect margin;
    const float *flex_grow;
    const float *flex_shrink;
    cuo_Val flex_basis;
    uint8_t flex_wrap; /* enum FlexWrap (0=NoWrap, 1=Wrap, 2=WrapReverse) */
    uint8_t align_self; /* enum AlignSelf (0=Auto, 1=Start, 2=Center, 3=End, 4=Stretch, 5=Baseline, 6=LogicalStart, 7=LogicalEnd) */
    uint8_t box_sizing; /* enum BoxSizing (0=BorderBox, 1=ContentBox) */
    const cuo_Val *row_gap;
    const cuo_Val *column_gap;
    const uint8_t *align_content; /* enum AlignContent (0=Start, 1=Center, 2=End, 3=Stretch, 4=SpaceBetween, 5=SpaceAround, 6=SpaceEvenly, 7=LogicalStart, 8=LogicalEnd) */
    const uint8_t *justify_items; /* enum AlignItems (0=Start, 1=Center, 2=End, 3=Stretch, 4=Baseline, 5=LogicalStart, 6=LogicalEnd) */
    uint8_t justify_self; /* enum AlignSelf (0=Auto, 1=Start, 2=Center, 3=End, 4=Stretch, 5=Baseline, 6=LogicalStart, 7=LogicalEnd) */
    const uint8_t *overflow_x; /* enum Overflow (0=Visible, 1=Clip, 2=Scroll) */
    const uint8_t *overflow_y; /* enum Overflow (0=Visible, 1=Clip, 2=Scroll) */
    float scrollbar_width;
    bool relative_insets;
    bool border_in_layout;
    uint8_t float_; /* enum Float (0=None, 1=Left, 2=Right) */
    uint8_t clear; /* enum Clear (0=None, 1=Left, 2=Right, 3=Both) */
    uint8_t direction; /* enum UiDirection (0=Ltr, 1=Rtl) */
};
#define cuo_Node_PATH CUO_PATH_UI_NODE
uint16_t cuo_Node_id(void);

/* `cuo:ent/notoriety` */
struct cuo_Notoriety {
    uint8_t value; /* enum NotorietyFlag (0=Unknown, 1=Innocent, 2=Ally, 3=Gray, 4=Criminal, 5=Enemy, 6=Murderer, 7=Invulnerable) */
};
#define cuo_Notoriety_PATH CUO_PATH_ENT_NOTORIETY
uint16_t cuo_Notoriety_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.OplLineDto`). */
struct cuo_OplLine {
    int32_t cliloc;
    const char *args;
    const char *text;
};

/* `cuo:ui/options-window` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_OptionsWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_OptionsWindow_PATH CUO_PATH_UI_OPTIONS_WINDOW
uint16_t cuo_OptionsWindow_id(void);

/* `cuo:gump/paperdoll` */
struct cuo_PaperdollWindow {
    uint32_t serial;
    bool is_player;
    bool can_lift;
    bool minimized;
};
#define cuo_PaperdollWindow_PATH CUO_PATH_GUMP_PAPERDOLL
uint16_t cuo_PaperdollWindow_id(void);

/* `cuo:player/party` */
struct cuo_Party {
    uint32_t leader;
    cuo_vec_PartyMember members;
    bool in_party;
    bool can_loot;
};
#define cuo_Party_PATH CUO_PATH_PLAYER_PARTY
uint16_t cuo_Party_id(void);

/* `cuo:gump/party-invite` */
struct cuo_PartyInviteWindow {
    uint32_t inviter;
};
#define cuo_PartyInviteWindow_PATH CUO_PATH_GUMP_PARTY_INVITE
uint16_t cuo_PartyInviteWindow_id(void);

/* `cuo:gump/party-manifest` */
struct cuo_PartyManifestWindow {
    bool can_loot;
};
#define cuo_PartyManifestWindow_PATH CUO_PATH_GUMP_PARTY_MANIFEST
uint16_t cuo_PartyManifestWindow_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.PartyMemberDto`). */
struct cuo_PartyMember {
    uint32_t serial;
    const char *name;
};

/* `cuo:player/player` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_Player {
    uint8_t unused_; /* C needs one member */
};
#define cuo_Player_PATH CUO_PATH_PLAYER_PLAYER
uint16_t cuo_Player_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.PlayerBuffDto`). */
struct cuo_PlayerBuff {
    int32_t type;
    uint16_t graphic;
    float expires_at;
    const char *text;
};

/* `cuo:player/buffs` */
struct cuo_PlayerBuffs {
    cuo_vec_PlayerBuff buffs;
};
#define cuo_PlayerBuffs_PATH CUO_PATH_PLAYER_BUFFS
uint16_t cuo_PlayerBuffs_id(void);

/* `cuo:player/data` */
struct cuo_PlayerData {
    uint16_t str;
    uint16_t str_max;
    uint16_t dex;
    uint16_t dex_max;
    uint16_t int_;
    uint16_t int_max;
    int16_t stats_cap;
    uint8_t followers;
    uint8_t followers_max;
    uint16_t weight;
    uint16_t weight_max;
    uint32_t gold;
    uint32_t thithing_points;
    uint16_t luck;
    int16_t damage_min;
    int16_t damage_max;
    int16_t physical_res;
    int16_t fire_res;
    int16_t cold_res;
    int16_t poison_res;
    int16_t energy_res;
    bool is_female;
    uint8_t race; /* enum RaceType (1=HUMAN, 2=ELF, 3=GARGOYLE) */
    int16_t max_physical_res;
    int16_t max_fire_res;
    int16_t max_cold_res;
    int16_t max_poison_res;
    int16_t max_energy_res;
    int16_t defense_chance_inc;
    int16_t max_defense_chance_inc;
    int16_t hit_chance_inc;
    int16_t swing_speed_inc;
    int16_t damage_inc;
    int16_t lower_reagent_cost;
    int16_t spell_damage_inc;
    int16_t faster_cast_recovery;
    int16_t faster_casting;
    int16_t lower_mana_cost;
};
#define cuo_PlayerData_PATH CUO_PATH_PLAYER_DATA
uint16_t cuo_PlayerData_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.PlayerSkillDto`). */
struct cuo_PlayerSkill {
    int32_t index;
    uint16_t value;
    uint16_t base;
    uint16_t cap;
    uint8_t lock; /* enum Lock (0=Up, 1=Down, 2=Locked) */
};

/* `cuo:player/skills` */
struct cuo_PlayerSkills {
    bool has_data;
    cuo_vec_PlayerSkill skills;
};
#define cuo_PlayerSkills_PATH CUO_PATH_PLAYER_SKILLS
uint16_t cuo_PlayerSkills_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.PlayerStepDto`). */
struct cuo_PlayerStep {
    uint8_t sequence;
    uint8_t direction; /* enum Direction (0=North, 1=Right, 2=East, 3=Down, 4=South, 5=Left, 6=West, 7=Up, 7=Mask, 128=Running, 237=NONE) */
    uint16_t x;
    uint16_t y;
    int8_t z;
};

/* `cuo:player/steps` */
struct cuo_PlayerSteps {
    float last_step;
    int32_t count;
    uint8_t sequence;
    bool resync_sent;
    cuo_vec_PlayerStep steps;
};
#define cuo_PlayerSteps_PATH CUO_PATH_PLAYER_STEPS
uint16_t cuo_PlayerSteps_id(void);

/* `cuo:gump/profile` */
struct cuo_ProfileWindow {
    uint32_t serial;
    int32_t special_height;
    float width;
    uint64_t mid_entity;
    uint64_t bottom_entity;
    uint64_t expander_entity;
    uint64_t footer_entity;
    int32_t footer_offset_from_bottom;
    bool minimized;
    uint64_t knob_entity;
};
#define cuo_ProfileWindow_PATH CUO_PATH_GUMP_PROFILE
uint16_t cuo_ProfileWindow_id(void);

/* `cuo:chat/prompt` */
struct cuo_PromptOpenedEvent {
    uint32_t serial;
    uint32_t prompt_id;
    bool unicode;
    const char *text;
};
#define cuo_PromptOpenedEvent_PATH CUO_PATH_CHAT_PROMPT
uint16_t cuo_PromptOpenedEvent_id(void);

/* `cuo:gump/racial-book` */
struct cuo_RacialBookWindow {
    int32_t page;
    int32_t sounded_page;
    int32_t page_count;
    int32_t dict_pages;
    int32_t ability_count;
    uint8_t race; /* enum RaceType (1=HUMAN, 2=ELF, 3=GARGOYLE) */
    bool dirty;
    uint64_t content;
    uint64_t left;
    uint64_t right;
};
#define cuo_RacialBookWindow_PATH CUO_PATH_GUMP_RACIAL_BOOK
uint16_t cuo_RacialBookWindow_id(void);

/* `cuo:ui/read-only-text` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_ReadOnlyText {
    uint8_t unused_; /* C needs one member */
};
#define cuo_ReadOnlyText_PATH CUO_PATH_UI_READ_ONLY_TEXT
uint16_t cuo_ReadOnlyText_id(void);

/* `cuo:ui/scroll` */
struct cuo_ScrollPosition {
    float offset_x;
    float offset_y;
};
#define cuo_ScrollPosition_PATH CUO_PATH_UI_SCROLL
uint16_t cuo_ScrollPosition_id(void);

/* `cuo:ent/server-flags` */
struct cuo_ServerFlags {
    uint8_t value; /* enum Flags (0=None, 1=Frozen, 2=Female, 4=Poisoned, 4=Flying, 8=YellowBar, 16=IgnoreMobiles, 32=Movable, 64=WarMode, 128=Hidden) */
};
#define cuo_ServerFlags_PATH CUO_PATH_ENT_SERVER_FLAGS
uint16_t cuo_ServerFlags_id(void);

/* `cuo:gump/server` */
struct cuo_ServerGump {
    uint32_t serial;
    uint32_t gump_id;
    int32_t page;
    int32_t x;
    int32_t y;
    cuo_vec_str layout;
    cuo_vec_str texts;
    cuo_vec_ServerGumpButton buttons;
    cuo_vec_ServerGumpTextEntry text_entries;
    cuo_vec_ServerGumpSwitch switches;
};
#define cuo_ServerGump_PATH CUO_PATH_GUMP_SERVER
uint16_t cuo_ServerGump_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.ServerGumpButtonDto`). */
struct cuo_ServerGumpButton {
    int32_t id;
    float x;
    float y;
    float w;
    float h;
};

/* `cuo:gump/server-closed` */
struct cuo_ServerGumpClosedEvent {
    uint32_t serial;
    uint32_t gump_id;
};
#define cuo_ServerGumpClosedEvent_PATH CUO_PATH_GUMP_SERVER_CLOSED
uint16_t cuo_ServerGumpClosedEvent_id(void);

/* `cuo:gump/server-opened` */
struct cuo_ServerGumpOpenedEvent {
    uint32_t serial;
    uint32_t gump_id;
};
#define cuo_ServerGumpOpenedEvent_PATH CUO_PATH_GUMP_SERVER_OPENED
uint16_t cuo_ServerGumpOpenedEvent_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.ServerGumpSwitchDto`). */
struct cuo_ServerGumpSwitch {
    uint32_t id;
    bool checked;
    bool is_radio;
    int32_t group;
};

/* Nested payload type (`ClassicUO.Ecs.Modding.ServerGumpTextEntryDto`). */
struct cuo_ServerGumpTextEntry {
    uint16_t id;
    const char *text;
};

/* Nested payload type (`ClassicUO.Ecs.ServerInfo`). */
struct cuo_ServerInfo {
    int32_t index;
    const char *name;
    uint8_t percent_full;
    uint8_t time_zone;
    uint32_t ip;
};

/* `cuo:scene/server-list` */
struct cuo_ServerSelectionInfoEvent {
    cuo_vec_ServerInfo servers;
};
#define cuo_ServerSelectionInfoEvent_PATH CUO_PATH_SCENE_SERVER_LIST
uint16_t cuo_ServerSelectionInfoEvent_id(void);

/* `cuo:scene/server-selection` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_ServerSelectionScene {
    uint8_t unused_; /* C needs one member */
};
#define cuo_ServerSelectionScene_PATH CUO_PATH_SCENE_SERVER_SELECTION
uint16_t cuo_ServerSelectionScene_id(void);

/* `cuo:gump/skills` */
struct cuo_SkillsWindow {
    int32_t special_height;
    bool minimized;
    bool show_real;
    bool show_caps;
    bool dirty;
    int32_t width;
    float list_width;
    float content_height;
    uint64_t list_entity;
    uint64_t top_entity;
    uint64_t mid_entity;
    uint64_t bottom_entity;
    uint64_t title_entity;
    uint64_t minimize_entity;
    uint64_t expander_entity;
    uint64_t sum_label_entity;
    uint64_t flag_entity;
    float last_sum;
};
#define cuo_SkillsWindow_PATH CUO_PATH_GUMP_SKILLS
uint16_t cuo_SkillsWindow_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.SpellbookDto`). */
struct cuo_Spellbook {
    uint32_t serial;
    uint8_t book_type; /* enum SpellBookType (0=Magery, 1=Necromancy, 2=Chivalry, 4=Bushido, 5=Ninjitsu, 6=Spellweaving, 7=Mysticism, 8=Mastery, 255=Unknown) */
    cuo_vec_i32 spells;
};

/* `cuo:gump/spellbook` */
struct cuo_SpellbookWindow {
    uint32_t serial;
    uint8_t school; /* enum SpellBookType (0=Magery, 1=Necromancy, 2=Chivalry, 4=Bushido, 5=Ninjitsu, 6=Spellweaving, 7=Mysticism, 8=Mastery, 255=Unknown) */
    int32_t page;
    int32_t sounded_page;
    int32_t page_count;
    int32_t built_revision;
    bool dirty;
    uint64_t content_entity;
    uint64_t left_corner;
    uint64_t right_corner;
    bool minimized;
};
#define cuo_SpellbookWindow_PATH CUO_PATH_GUMP_SPELLBOOK
uint16_t cuo_SpellbookWindow_id(void);

/* `cuo:player/spellbook` */
struct cuo_Spellbooks {
    int32_t revision;
    cuo_vec_Spellbook books;
};
#define cuo_Spellbooks_PATH CUO_PATH_PLAYER_SPELLBOOK
uint16_t cuo_Spellbooks_id(void);

/* `cuo:gump/split-menu` */
struct cuo_SplitMenuWindow {
    uint32_t serial;
    int32_t max_amount;
    uint64_t slider;
    uint64_t text;
    uint64_t ok;
    int32_t last_slider;
    const char *last_text;
    uint16_t graphic;
    uint16_t hue;
    uint64_t source_ui_entity;
    uint32_t source_container;
    uint16_t original_graphic;
    uint16_t original_hue;
    uint16_t original_amount;
    uint16_t original_x;
    uint16_t original_y;
    int8_t original_z;
    uint32_t original_container;
    uint8_t original_grid_index;
    bool original_from_slot;
};
#define cuo_SplitMenuWindow_PATH CUO_PATH_GUMP_SPLIT_MENU
uint16_t cuo_SplitMenuWindow_id(void);

/* `cuo:player/stamina` */
struct cuo_Stamina {
    uint16_t value;
    uint16_t max_value;
};
#define cuo_Stamina_PATH CUO_PATH_PLAYER_STAMINA
uint16_t cuo_Stamina_id(void);

/* `cuo:ui/stat-lock-button` */
struct cuo_StatLockButton {
    uint8_t stat; /* enum Stat (0=Str, 1=Dex, 2=Int) */
};
#define cuo_StatLockButton_PATH CUO_PATH_UI_STAT_LOCK_BUTTON
uint16_t cuo_StatLockButton_id(void);

/* `cuo:player/stat-locks` */
struct cuo_StatLocks {
    uint8_t str; /* enum Lock (0=Up, 1=Down, 2=Locked) */
    uint8_t dex; /* enum Lock (0=Up, 1=Down, 2=Locked) */
    uint8_t int_; /* enum Lock (0=Up, 1=Down, 2=Locked) */
};
#define cuo_StatLocks_PATH CUO_PATH_PLAYER_STAT_LOCKS
uint16_t cuo_StatLocks_id(void);

/* `cuo:ui/statusbar-window` */
struct cuo_StatusBarWindow {
    float minimize_x;
    float minimize_y;
};
#define cuo_StatusBarWindow_PATH CUO_PATH_UI_STATUSBAR_WINDOW
uint16_t cuo_StatusBarWindow_id(void);

/* `cuo:target/state` */
struct cuo_TargetingState {
    bool is_targeting;
    uint8_t mode; /* enum TargetMode (0=Object, 1=Position, 2=Multi) */
    bool local;
    uint32_t cursor_id;
    uint8_t cursor_type; /* enum TargetType (0=Neutral, 1=Harmful, 2=Beneficial, 3=Cancel) */
    bool just_targeted;
    uint16_t multi_id;
    int16_t multi_offset_x;
    int16_t multi_offset_y;
    int16_t multi_offset_z;
    uint16_t multi_hue;
    uint16_t preview_built_id;
    bool has_local_result;
    uint32_t local_serial;
    uint16_t local_graphic;
    uint16_t local_x;
    uint16_t local_y;
    int8_t local_z;
    bool local_cancelled;
};
#define cuo_TargetingState_PATH CUO_PATH_TARGET_STATE
uint16_t cuo_TargetingState_id(void);

/* `cuo:ui/text` */
struct cuo_Text {
    const char *value;
};
#define cuo_Text_PATH CUO_PATH_UI_TEXT
uint16_t cuo_Text_id(void);

/* `cuo:ui/text-caret` */
struct cuo_TextCaret {
    uint64_t entity;
    int32_t cursor;
    int32_t select_start;
    int32_t select_end;
    int32_t line;
    int32_t column;
    float screen_x;
    float screen_y;
    float row_height;
};
#define cuo_TextCaret_PATH CUO_PATH_UI_TEXT_CARET
uint16_t cuo_TextCaret_id(void);

/* `cuo:ui/text-color` */
struct cuo_TextColor {
    cuo_Color value;
};
#define cuo_TextColor_PATH CUO_PATH_UI_TEXT_COLOR
uint16_t cuo_TextColor_id(void);

/* `cuo:ui/text-completion`: the suggestions under the caret of a text input. `selected`: the
 * row the player highlighted, -1 none or nothing focused (host-owned, a write ignores it).
 * Point `pick` at an item index to put that item in the input, applied once (reads give
 * NULL); leave it NULL when only offering items. */
struct cuo_TextCompletion {
    uint64_t entity;
    const char *prefix;
    cuo_vec_str items;
    int32_t selected;
    const uint32_t *pick;
};
#define cuo_TextCompletion_PATH CUO_PATH_UI_TEXT_COMPLETION
uint16_t cuo_TextCompletion_id(void);


/* `cuo:ui/text-font` */
struct cuo_TextFont {
    uint16_t font_id;
    uint16_t size;
};
#define cuo_TextFont_PATH CUO_PATH_UI_TEXT_FONT
uint16_t cuo_TextFont_id(void);

/* `cuo:ui/text-hue` */
struct cuo_TextHue {
    uint16_t value;
};
#define cuo_TextHue_PATH CUO_PATH_UI_TEXT_HUE
uint16_t cuo_TextHue_id(void);

/* `cuo:ui/text-input` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_TextInput {
    uint8_t unused_; /* C needs one member */
};
#define cuo_TextInput_PATH CUO_PATH_UI_TEXT_INPUT
uint16_t cuo_TextInput_id(void);

/* Nested payload type (`TinyEcs.Bevy.UI.TextSpan`). */
struct cuo_TextSpan {
    int32_t start;
    int32_t length;
    cuo_Color color;
};

/* `cuo:ui/text-spans` */
struct cuo_TextSpans {
    cuo_vec_TextSpan spans;
};
#define cuo_TextSpans_PATH CUO_PATH_UI_TEXT_SPANS
uint16_t cuo_TextSpans_id(void);

/* `cuo:ui/text-wrap` */
struct cuo_TextWrap {
    uint8_t kind; /* enum TextWrapKind (0=Words, 1=Newlines, 2=None) */
};
#define cuo_TextWrap_PATH CUO_PATH_UI_TEXT_WRAP
uint16_t cuo_TextWrap_id(void);

/* `cuo:engine/time` */
struct cuo_Time {
    float total;
    float frame;
};
#define cuo_Time_PATH CUO_PATH_ENGINE_TIME
uint16_t cuo_Time_id(void);

/* `cuo:gump/tip-notice` */
struct cuo_TipNoticeWindow {
    uint16_t tip_serial;
    int32_t special_height;
    float width;
    uint64_t mid_entity;
    uint64_t bottom_entity;
    uint64_t expander_entity;
    uint64_t prev_entity;
    uint64_t next_entity;
};
#define cuo_TipNoticeWindow_PATH CUO_PATH_GUMP_TIP_NOTICE
uint16_t cuo_TipNoticeWindow_id(void);

/* `cuo:ui/topbar` */
struct cuo_TopBar {
    uint8_t part; /* enum TopBarPart (0=Root, 1=Bg, 2=Full, 3=Button) */
};
#define cuo_TopBar_PATH CUO_PATH_UI_TOPBAR
uint16_t cuo_TopBar_id(void);

/* Nested payload type (`ClassicUO.Ecs.Modding.TownInfoDto`). */
struct cuo_TownInfo {
    uint8_t index;
    const char *name;
    const char *building;
    uint16_t x;
    uint16_t y;
    int8_t z;
    uint32_t map;
    uint32_t cliloc_description;
};

/* `cuo:gump/trade` */
struct cuo_TradeWindow {
    uint32_t serial;
    uint32_t id1;
    uint32_t id2;
    bool im_accepting;
    bool he_is_accepting;
    bool is_new;
};
#define cuo_TradeWindow_PATH CUO_PATH_GUMP_TRADE
uint16_t cuo_TradeWindow_id(void);

/* `cuo:ui/button` */
struct cuo_UOButton {
    uint16_t normal;
    uint16_t pressed;
    uint16_t over;
};
#define cuo_UOButton_PATH CUO_PATH_UI_BUTTON
uint16_t cuo_UOButton_id(void);

/* `cuo:ui/anchorable` */
struct cuo_UiAnchorable {
    int32_t kind;
};
#define cuo_UiAnchorable_PATH CUO_PATH_UI_ANCHORABLE
uint16_t cuo_UiAnchorable_id(void);

/* `cuo:ui/contains-by-bounds` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiContainsByBounds {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiContainsByBounds_PATH CUO_PATH_UI_CONTAINS_BY_BOUNDS
uint16_t cuo_UiContainsByBounds_id(void);

/* `cuo:ui/custom` */
struct cuo_UiCustom {
    uint8_t kind; /* enum UOCustomKind (0=Gump, 1=GumpNinePatch, 2=GumpTiled, 3=Art, 4=Land, 5=Animation, 6=MiniMap, 7=None, 8=WrappedText, 9=GumpSlice, 10=HueGrid, 11=DynTexture, 12=WorldMap) */
    uint32_t asset_id;
    float hue_x;
    float hue_y;
    float hue_z;
    bool stacked;
};
#define cuo_UiCustom_PATH CUO_PATH_UI_CUSTOM
uint16_t cuo_UiCustom_id(void);

/* `cuo:ui/hover-tint` */
struct cuo_UiHoverTint {
    cuo_Color normal;
    cuo_Color hover;
};
#define cuo_UiHoverTint_PATH CUO_PATH_UI_HOVER_TINT
uint16_t cuo_UiHoverTint_id(void);

/* `cuo:ui/movable` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiMovable {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiMovable_PATH CUO_PATH_UI_MOVABLE
uint16_t cuo_UiMovable_id(void);

/* `cuo:ui/movable-no-drag` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiMovableNoDrag {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiMovableNoDrag_PATH CUO_PATH_UI_MOVABLE_NO_DRAG
uint16_t cuo_UiMovableNoDrag_id(void);

/* `cuo:ui/name` */
struct cuo_UiName {
    const char *value;
};
#define cuo_UiName_PATH CUO_PATH_UI_NAME
uint16_t cuo_UiName_id(void);

/* `cuo:ui/no-blur` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiNoBlur {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiNoBlur_PATH CUO_PATH_UI_NO_BLUR
uint16_t cuo_UiNoBlur_id(void);

/* `cuo:ui/no-right-click-close` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiNoRightClickClose {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiNoRightClickClose_PATH CUO_PATH_UI_NO_RIGHT_CLICK_CLOSE
uint16_t cuo_UiNoRightClickClose_id(void);

/* `cuo:ui/no-window-drag` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiNoWindowDrag {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiNoWindowDrag_PATH CUO_PATH_UI_NO_WINDOW_DRAG
uint16_t cuo_UiNoWindowDrag_id(void);

/* `cuo:ui/pick` */
struct cuo_UiPick {
    uint64_t entity;
    uint64_t root;
    int32_t paint_order;
    float x;
    float y;
};
#define cuo_UiPick_PATH CUO_PATH_UI_PICK
uint16_t cuo_UiPick_id(void);

/* `cuo:ui/popup` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_UiPopup {
    uint8_t unused_; /* C needs one member */
};
#define cuo_UiPopup_PATH CUO_PATH_UI_POPUP
uint16_t cuo_UiPopup_id(void);

/* `cuo:ui/resizable` */
struct cuo_UiResizable {
    float min_w;
    float min_h;
    float max_w;
    float max_h;
    float grip;
    float grip_inset;
    bool whole_pixels;
};
#define cuo_UiResizable_PATH CUO_PATH_UI_RESIZABLE
uint16_t cuo_UiResizable_id(void);

/* `cuo:ui/scrollbar` */
struct cuo_UiScrollbar {
    float width;
    uint8_t style; /* enum UiScrollbarStyle (0=Skinned, 1=Flat) */
};
#define cuo_UiScrollbar_PATH CUO_PATH_UI_SCROLLBAR
uint16_t cuo_UiScrollbar_id(void);

/* `cuo:ui/surface` */
struct cuo_UiSurface {
    float w;
    float h;
};
#define cuo_UiSurface_PATH CUO_PATH_UI_SURFACE
uint16_t cuo_UiSurface_id(void);

/* `cuo:ui/tooltip`: `text` wrapped at `max_width`, or with `serial` not 0 the properties of
 * that object (the server's tooltip). */
struct cuo_UiTooltip {
    const char *text;
    int32_t max_width;
    uint32_t serial;
};
#define cuo_UiTooltip_PATH CUO_PATH_UI_TOOLTIP
uint16_t cuo_UiTooltip_id(void);

/* `cuo:gump/vendor` */
/* Presence-only marker: a tag a mod can filter on but not insert. */
struct cuo_VendorWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_VendorWindow_PATH CUO_PATH_GUMP_VENDOR
uint16_t cuo_VendorWindow_id(void);

/* `cuo:worldmap/marker` */
struct cuo_WorldMapMarker {
    const char *name;
    int32_t x;
    int32_t y;
    int32_t map;
    cuo_Color color;
    uint16_t name_hue;
};
#define cuo_WorldMapMarker_PATH CUO_PATH_WORLDMAP_MARKER
uint16_t cuo_WorldMapMarker_id(void);

/* `cuo:worldmap/self-label` */
struct cuo_WorldMapSelfLabel {
    const char *name;
};
#define cuo_WorldMapSelfLabel_PATH CUO_PATH_WORLDMAP_SELF_LABEL
uint16_t cuo_WorldMapSelfLabel_id(void);

/* `cuo:gump/worldmap` */
/* Zero-size tag: crosses as no value (the typed functions take none). */
struct cuo_WorldMapWindow {
    uint8_t unused_; /* C needs one member */
};
#define cuo_WorldMapWindow_PATH CUO_PATH_GUMP_WORLDMAP
uint16_t cuo_WorldMapWindow_id(void);

/* `cuo:ent/world-position` */
struct cuo_WorldPosition {
    uint16_t x;
    uint16_t y;
    int8_t z;
};
#define cuo_WorldPosition_PATH CUO_PATH_ENT_WORLD_POSITION
uint16_t cuo_WorldPosition_id(void);

/* `cuo:input/world-single-click` */
struct cuo_WorldSingleClick {
    uint32_t serial;
    uint64_t at_ms;
};
#define cuo_WorldSingleClick_PATH CUO_PATH_INPUT_WORLD_SINGLE_CLICK
uint16_t cuo_WorldSingleClick_id(void);

/* Key places (cuo_KeyCode), the WIT key-code enum: the W3C KeyboardEvent.code, the same on
 * every layout. Ctrl, Shift and Alt are not keys: they are cuo_KeyMods. */
#define CUO_KEY_UNIDENTIFIED ((cuo_KeyCode)0)
#define CUO_KEY_BACKQUOTE ((cuo_KeyCode)1)
#define CUO_KEY_BACKSLASH ((cuo_KeyCode)2)
#define CUO_KEY_BRACKET_LEFT ((cuo_KeyCode)3)
#define CUO_KEY_BRACKET_RIGHT ((cuo_KeyCode)4)
#define CUO_KEY_COMMA ((cuo_KeyCode)5)
#define CUO_KEY_DIGIT0 ((cuo_KeyCode)6)
#define CUO_KEY_DIGIT1 ((cuo_KeyCode)7)
#define CUO_KEY_DIGIT2 ((cuo_KeyCode)8)
#define CUO_KEY_DIGIT3 ((cuo_KeyCode)9)
#define CUO_KEY_DIGIT4 ((cuo_KeyCode)10)
#define CUO_KEY_DIGIT5 ((cuo_KeyCode)11)
#define CUO_KEY_DIGIT6 ((cuo_KeyCode)12)
#define CUO_KEY_DIGIT7 ((cuo_KeyCode)13)
#define CUO_KEY_DIGIT8 ((cuo_KeyCode)14)
#define CUO_KEY_DIGIT9 ((cuo_KeyCode)15)
#define CUO_KEY_EQUAL ((cuo_KeyCode)16)
#define CUO_KEY_INTL_BACKSLASH ((cuo_KeyCode)17)
#define CUO_KEY_INTL_RO ((cuo_KeyCode)18)
#define CUO_KEY_INTL_YEN ((cuo_KeyCode)19)
#define CUO_KEY_KEY_A ((cuo_KeyCode)20)
#define CUO_KEY_KEY_B ((cuo_KeyCode)21)
#define CUO_KEY_KEY_C ((cuo_KeyCode)22)
#define CUO_KEY_KEY_D ((cuo_KeyCode)23)
#define CUO_KEY_KEY_E ((cuo_KeyCode)24)
#define CUO_KEY_KEY_F ((cuo_KeyCode)25)
#define CUO_KEY_KEY_G ((cuo_KeyCode)26)
#define CUO_KEY_KEY_H ((cuo_KeyCode)27)
#define CUO_KEY_KEY_I ((cuo_KeyCode)28)
#define CUO_KEY_KEY_J ((cuo_KeyCode)29)
#define CUO_KEY_KEY_K ((cuo_KeyCode)30)
#define CUO_KEY_KEY_L ((cuo_KeyCode)31)
#define CUO_KEY_KEY_M ((cuo_KeyCode)32)
#define CUO_KEY_KEY_N ((cuo_KeyCode)33)
#define CUO_KEY_KEY_O ((cuo_KeyCode)34)
#define CUO_KEY_KEY_P ((cuo_KeyCode)35)
#define CUO_KEY_KEY_Q ((cuo_KeyCode)36)
#define CUO_KEY_KEY_R ((cuo_KeyCode)37)
#define CUO_KEY_KEY_S ((cuo_KeyCode)38)
#define CUO_KEY_KEY_T ((cuo_KeyCode)39)
#define CUO_KEY_KEY_U ((cuo_KeyCode)40)
#define CUO_KEY_KEY_V ((cuo_KeyCode)41)
#define CUO_KEY_KEY_W ((cuo_KeyCode)42)
#define CUO_KEY_KEY_X ((cuo_KeyCode)43)
#define CUO_KEY_KEY_Y ((cuo_KeyCode)44)
#define CUO_KEY_KEY_Z ((cuo_KeyCode)45)
#define CUO_KEY_MINUS ((cuo_KeyCode)46)
#define CUO_KEY_PERIOD ((cuo_KeyCode)47)
#define CUO_KEY_QUOTE ((cuo_KeyCode)48)
#define CUO_KEY_SEMICOLON ((cuo_KeyCode)49)
#define CUO_KEY_SLASH ((cuo_KeyCode)50)
#define CUO_KEY_BACKSPACE ((cuo_KeyCode)51)
#define CUO_KEY_CAPS_LOCK ((cuo_KeyCode)52)
#define CUO_KEY_CONTEXT_MENU ((cuo_KeyCode)53)
#define CUO_KEY_ENTER ((cuo_KeyCode)54)
#define CUO_KEY_SUPER_LEFT ((cuo_KeyCode)55)
#define CUO_KEY_SUPER_RIGHT ((cuo_KeyCode)56)
#define CUO_KEY_SPACE ((cuo_KeyCode)57)
#define CUO_KEY_TAB ((cuo_KeyCode)58)
#define CUO_KEY_CONVERT ((cuo_KeyCode)59)
#define CUO_KEY_KANA_MODE ((cuo_KeyCode)60)
#define CUO_KEY_LANG1 ((cuo_KeyCode)61)
#define CUO_KEY_LANG2 ((cuo_KeyCode)62)
#define CUO_KEY_NON_CONVERT ((cuo_KeyCode)63)
#define CUO_KEY_DELETE ((cuo_KeyCode)64)
#define CUO_KEY_END ((cuo_KeyCode)65)
#define CUO_KEY_HELP ((cuo_KeyCode)66)
#define CUO_KEY_HOME ((cuo_KeyCode)67)
#define CUO_KEY_INSERT ((cuo_KeyCode)68)
#define CUO_KEY_PAGE_DOWN ((cuo_KeyCode)69)
#define CUO_KEY_PAGE_UP ((cuo_KeyCode)70)
#define CUO_KEY_ARROW_DOWN ((cuo_KeyCode)71)
#define CUO_KEY_ARROW_LEFT ((cuo_KeyCode)72)
#define CUO_KEY_ARROW_RIGHT ((cuo_KeyCode)73)
#define CUO_KEY_ARROW_UP ((cuo_KeyCode)74)
#define CUO_KEY_NUM_LOCK ((cuo_KeyCode)75)
#define CUO_KEY_NUMPAD0 ((cuo_KeyCode)76)
#define CUO_KEY_NUMPAD1 ((cuo_KeyCode)77)
#define CUO_KEY_NUMPAD2 ((cuo_KeyCode)78)
#define CUO_KEY_NUMPAD3 ((cuo_KeyCode)79)
#define CUO_KEY_NUMPAD4 ((cuo_KeyCode)80)
#define CUO_KEY_NUMPAD5 ((cuo_KeyCode)81)
#define CUO_KEY_NUMPAD6 ((cuo_KeyCode)82)
#define CUO_KEY_NUMPAD7 ((cuo_KeyCode)83)
#define CUO_KEY_NUMPAD8 ((cuo_KeyCode)84)
#define CUO_KEY_NUMPAD9 ((cuo_KeyCode)85)
#define CUO_KEY_NUMPAD_ADD ((cuo_KeyCode)86)
#define CUO_KEY_NUMPAD_COMMA ((cuo_KeyCode)87)
#define CUO_KEY_NUMPAD_DECIMAL ((cuo_KeyCode)88)
#define CUO_KEY_NUMPAD_DIVIDE ((cuo_KeyCode)89)
#define CUO_KEY_NUMPAD_ENTER ((cuo_KeyCode)90)
#define CUO_KEY_NUMPAD_EQUAL ((cuo_KeyCode)91)
#define CUO_KEY_NUMPAD_MULTIPLY ((cuo_KeyCode)92)
#define CUO_KEY_NUMPAD_SUBTRACT ((cuo_KeyCode)93)
#define CUO_KEY_ESCAPE ((cuo_KeyCode)94)
#define CUO_KEY_F1 ((cuo_KeyCode)95)
#define CUO_KEY_F2 ((cuo_KeyCode)96)
#define CUO_KEY_F3 ((cuo_KeyCode)97)
#define CUO_KEY_F4 ((cuo_KeyCode)98)
#define CUO_KEY_F5 ((cuo_KeyCode)99)
#define CUO_KEY_F6 ((cuo_KeyCode)100)
#define CUO_KEY_F7 ((cuo_KeyCode)101)
#define CUO_KEY_F8 ((cuo_KeyCode)102)
#define CUO_KEY_F9 ((cuo_KeyCode)103)
#define CUO_KEY_F10 ((cuo_KeyCode)104)
#define CUO_KEY_F11 ((cuo_KeyCode)105)
#define CUO_KEY_F12 ((cuo_KeyCode)106)
#define CUO_KEY_F13 ((cuo_KeyCode)107)
#define CUO_KEY_F14 ((cuo_KeyCode)108)
#define CUO_KEY_F15 ((cuo_KeyCode)109)
#define CUO_KEY_F16 ((cuo_KeyCode)110)
#define CUO_KEY_F17 ((cuo_KeyCode)111)
#define CUO_KEY_F18 ((cuo_KeyCode)112)
#define CUO_KEY_F19 ((cuo_KeyCode)113)
#define CUO_KEY_F20 ((cuo_KeyCode)114)
#define CUO_KEY_F21 ((cuo_KeyCode)115)
#define CUO_KEY_F22 ((cuo_KeyCode)116)
#define CUO_KEY_F23 ((cuo_KeyCode)117)
#define CUO_KEY_F24 ((cuo_KeyCode)118)
#define CUO_KEY_PRINT_SCREEN ((cuo_KeyCode)119)
#define CUO_KEY_SCROLL_LOCK ((cuo_KeyCode)120)
#define CUO_KEY_PAUSE ((cuo_KeyCode)121)
#define CUO_KEY_BROWSER_BACK ((cuo_KeyCode)122)
#define CUO_KEY_BROWSER_FAVORITES ((cuo_KeyCode)123)
#define CUO_KEY_BROWSER_FORWARD ((cuo_KeyCode)124)
#define CUO_KEY_BROWSER_HOME ((cuo_KeyCode)125)
#define CUO_KEY_BROWSER_REFRESH ((cuo_KeyCode)126)
#define CUO_KEY_BROWSER_SEARCH ((cuo_KeyCode)127)
#define CUO_KEY_BROWSER_STOP ((cuo_KeyCode)128)
#define CUO_KEY_LAUNCH_APP1 ((cuo_KeyCode)129)
#define CUO_KEY_LAUNCH_APP2 ((cuo_KeyCode)130)
#define CUO_KEY_LAUNCH_MAIL ((cuo_KeyCode)131)
#define CUO_KEY_MEDIA_PLAY_PAUSE ((cuo_KeyCode)132)
#define CUO_KEY_MEDIA_SELECT ((cuo_KeyCode)133)
#define CUO_KEY_MEDIA_STOP ((cuo_KeyCode)134)
#define CUO_KEY_MEDIA_TRACK_NEXT ((cuo_KeyCode)135)
#define CUO_KEY_MEDIA_TRACK_PREVIOUS ((cuo_KeyCode)136)
#define CUO_KEY_AUDIO_VOLUME_DOWN ((cuo_KeyCode)137)
#define CUO_KEY_AUDIO_VOLUME_MUTE ((cuo_KeyCode)138)
#define CUO_KEY_AUDIO_VOLUME_UP ((cuo_KeyCode)139)
#define CUO_KEY_SLEEP ((cuo_KeyCode)140)

/* Mouse buttons, mirrored from the host's MouseButtonType, plus the wheel pseudo-buttons. */
#define CUO_MOUSE_NONE 0
#define CUO_MOUSE_LEFT 1
#define CUO_MOUSE_MIDDLE 2
#define CUO_MOUSE_RIGHT 3
#define CUO_MOUSE_X_BUTTON1 4
#define CUO_MOUSE_X_BUTTON2 5
#define CUO_MOUSE_WHEEL_UP 8
#define CUO_MOUSE_WHEEL_DOWN 9

#ifdef __cplusplus
}
#endif

#endif
