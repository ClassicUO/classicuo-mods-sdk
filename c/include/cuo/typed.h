/* Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0. */
/* The value API of every registered type path (cuo:modding/components). See the
 * "components, resources, events" section of cuo.h for how to use it. */
#ifndef CUO_TYPED_H
#define CUO_TYPED_H

#ifdef __cplusplus
extern "C" {
#endif

/* `cuo:player/hits` */
const cuo_Hits *cuo_Hits_column(cuo_query q, size_t term);
const cuo_Hits *cuo_Hits_obs_value(const cuo_obs *ev);

/* `cuo:player/mana` */
const cuo_Mana *cuo_Mana_column(cuo_query q, size_t term);
const cuo_Mana *cuo_Mana_obs_value(const cuo_obs *ev);

/* `cuo:player/stamina` */
const cuo_Stamina *cuo_Stamina_column(cuo_query q, size_t term);
const cuo_Stamina *cuo_Stamina_obs_value(const cuo_obs *ev);

/* `cuo:player/data` */
const cuo_PlayerData *cuo_PlayerData_column(cuo_query q, size_t term);
const cuo_PlayerData *cuo_PlayerData_obs_value(const cuo_obs *ev);

/* `cuo:ent/serial` */
const cuo_NetworkSerial *cuo_NetworkSerial_column(cuo_query q, size_t term);
const cuo_NetworkSerial *cuo_NetworkSerial_obs_value(const cuo_obs *ev);

/* `cuo:ent/graphic` */
cuo_comp cuo_Graphic_comp(const cuo_Graphic *v);
const cuo_Graphic *cuo_Graphic_column(cuo_query q, size_t term);
void cuo_Graphic_set(cuo_query q, cuo_entity e, size_t term, const cuo_Graphic *v);
const cuo_Graphic *cuo_Graphic_obs_value(const cuo_obs *ev);

/* `cuo:ent/hue` */
cuo_comp cuo_Hue_comp(const cuo_Hue *v);
const cuo_Hue *cuo_Hue_column(cuo_query q, size_t term);
void cuo_Hue_set(cuo_query q, cuo_entity e, size_t term, const cuo_Hue *v);
const cuo_Hue *cuo_Hue_obs_value(const cuo_obs *ev);

/* `cuo:ent/world-position` */
cuo_comp cuo_WorldPosition_comp(const cuo_WorldPosition *v);
const cuo_WorldPosition *cuo_WorldPosition_column(cuo_query q, size_t term);
void cuo_WorldPosition_set(cuo_query q, cuo_entity e, size_t term, const cuo_WorldPosition *v);
const cuo_WorldPosition *cuo_WorldPosition_obs_value(const cuo_obs *ev);

/* `cuo:ent/notoriety` */
cuo_comp cuo_Notoriety_comp(const cuo_Notoriety *v);
const cuo_Notoriety *cuo_Notoriety_column(cuo_query q, size_t term);
void cuo_Notoriety_set(cuo_query q, cuo_entity e, size_t term, const cuo_Notoriety *v);
const cuo_Notoriety *cuo_Notoriety_obs_value(const cuo_obs *ev);

/* `cuo:ent/name` */
cuo_comp cuo_EntityName_comp(const cuo_EntityName *v);
const cuo_EntityName *cuo_EntityName_column(cuo_query q, size_t term);
void cuo_EntityName_set(cuo_query q, cuo_entity e, size_t term, const cuo_EntityName *v);
const cuo_EntityName *cuo_EntityName_obs_value(const cuo_obs *ev);

/* `cuo:ent/amount` */
cuo_comp cuo_Amount_comp(const cuo_Amount *v);
const cuo_Amount *cuo_Amount_column(cuo_query q, size_t term);
void cuo_Amount_set(cuo_query q, cuo_entity e, size_t term, const cuo_Amount *v);
const cuo_Amount *cuo_Amount_obs_value(const cuo_obs *ev);

/* `cuo:ui/node` */
cuo_comp cuo_Node_comp(const cuo_Node *v);
const cuo_Node *cuo_Node_column(cuo_query q, size_t term);
void cuo_Node_set(cuo_query q, cuo_entity e, size_t term, const cuo_Node *v);
const cuo_Node *cuo_Node_obs_value(const cuo_obs *ev);

/* `cuo:ui/text` */
cuo_comp cuo_Text_comp(const cuo_Text *v);
const cuo_Text *cuo_Text_column(cuo_query q, size_t term);
void cuo_Text_set(cuo_query q, cuo_entity e, size_t term, const cuo_Text *v);
const cuo_Text *cuo_Text_obs_value(const cuo_obs *ev);

/* `cuo:ui/text-font` */
cuo_comp cuo_TextFont_comp(const cuo_TextFont *v);
const cuo_TextFont *cuo_TextFont_column(cuo_query q, size_t term);
void cuo_TextFont_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextFont *v);
const cuo_TextFont *cuo_TextFont_obs_value(const cuo_obs *ev);

/* `cuo:ui/text-color` */
cuo_comp cuo_TextColor_comp(const cuo_TextColor *v);
const cuo_TextColor *cuo_TextColor_column(cuo_query q, size_t term);
void cuo_TextColor_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextColor *v);
const cuo_TextColor *cuo_TextColor_obs_value(const cuo_obs *ev);

/* `cuo:ui/bg-color` */
cuo_comp cuo_BackgroundColor_comp(const cuo_BackgroundColor *v);
const cuo_BackgroundColor *cuo_BackgroundColor_column(cuo_query q, size_t term);
void cuo_BackgroundColor_set(cuo_query q, cuo_entity e, size_t term, const cuo_BackgroundColor *v);
const cuo_BackgroundColor *cuo_BackgroundColor_obs_value(const cuo_obs *ev);

/* `cuo:ui/border-radius` */
cuo_comp cuo_BorderRadius_comp(const cuo_BorderRadius *v);
const cuo_BorderRadius *cuo_BorderRadius_column(cuo_query q, size_t term);
void cuo_BorderRadius_set(cuo_query q, cuo_entity e, size_t term, const cuo_BorderRadius *v);
const cuo_BorderRadius *cuo_BorderRadius_obs_value(const cuo_obs *ev);

/* `cuo:ecs/child-of` */
cuo_comp cuo_ChildOf_comp(const cuo_ChildOf *v);
const cuo_ChildOf *cuo_ChildOf_column(cuo_query q, size_t term);
void cuo_ChildOf_set(cuo_query q, cuo_entity e, size_t term, const cuo_ChildOf *v);
const cuo_ChildOf *cuo_ChildOf_obs_value(const cuo_obs *ev);

/* `cuo:ui/movable` */
cuo_comp cuo_UiMovable_comp(void);

/* `cuo:ui/no-window-drag` */
cuo_comp cuo_UiNoWindowDrag_comp(void);

/* `cuo:ui/global-z` */
cuo_comp cuo_GlobalZIndex_comp(const cuo_GlobalZIndex *v);
const cuo_GlobalZIndex *cuo_GlobalZIndex_column(cuo_query q, size_t term);
void cuo_GlobalZIndex_set(cuo_query q, cuo_entity e, size_t term, const cuo_GlobalZIndex *v);
const cuo_GlobalZIndex *cuo_GlobalZIndex_obs_value(const cuo_obs *ev);

/* `cuo:ui/interaction` */
cuo_comp cuo_Interaction_comp(const cuo_Interaction *v);
const cuo_Interaction *cuo_Interaction_column(cuo_query q, size_t term);
void cuo_Interaction_set(cuo_query q, cuo_entity e, size_t term, const cuo_Interaction *v);
const cuo_Interaction *cuo_Interaction_obs_value(const cuo_obs *ev);

/* `cuo:input/mouse` */
bool cuo_MouseInput_res(const cuo_input *in, cuo_param p, cuo_MouseInput *out);
bool cuo_MouseInput_obs_res(const cuo_obs *ev, cuo_param p, cuo_MouseInput *out);

/* `cuo:input/keyboard` */
bool cuo_KeyboardInput_res(const cuo_input *in, cuo_param p, cuo_KeyboardInput *out);
bool cuo_KeyboardInput_obs_res(const cuo_obs *ev, cuo_param p, cuo_KeyboardInput *out);

/* `cuo:chat/message` */
void cuo_ModChatMessage_send(cuo_cmds *c, const cuo_ModChatMessage *v);
const cuo_ModChatMessage *cuo_ModChatMessage_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ModChatMessage *cuo_ModChatMessage_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ModChatMessage *cuo_ModChatMessage_obs_value(const cuo_obs *ev);

/* `cuo:chat/prompt` */
void cuo_PromptOpenedEvent_send(cuo_cmds *c, const cuo_PromptOpenedEvent *v);
const cuo_PromptOpenedEvent *cuo_PromptOpenedEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_PromptOpenedEvent *cuo_PromptOpenedEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_PromptOpenedEvent *cuo_PromptOpenedEvent_obs_value(const cuo_obs *ev);

/* `cuo:engine/time` */
bool cuo_Time_res(const cuo_input *in, cuo_param p, cuo_Time *out);
bool cuo_Time_obs_res(const cuo_obs *ev, cuo_param p, cuo_Time *out);

/* `cuo:ent/auto-opened-corpse` */

/* `cuo:ent/contained-into` */

/* `cuo:ent/equipment` */
const cuo_EquipmentSlots *cuo_EquipmentSlots_column(cuo_query q, size_t term);
const cuo_EquipmentSlots *cuo_EquipmentSlots_obs_value(const cuo_obs *ev);

/* `cuo:ent/facing` */
cuo_comp cuo_Facing_comp(const cuo_Facing *v);
const cuo_Facing *cuo_Facing_column(cuo_query q, size_t term);
void cuo_Facing_set(cuo_query q, cuo_entity e, size_t term, const cuo_Facing *v);
const cuo_Facing *cuo_Facing_obs_value(const cuo_obs *ev);

/* `cuo:ent/is-container` */

/* `cuo:ent/is-item` */

/* `cuo:ent/is-mobile` */

/* `cuo:ent/manual-opened-corpse` */

/* `cuo:ent/properties` */
const cuo_EntityProperties *cuo_EntityProperties_column(cuo_query q, size_t term);
const cuo_EntityProperties *cuo_EntityProperties_obs_value(const cuo_obs *ev);

/* `cuo:ent/server-flags` */
const cuo_ServerFlags *cuo_ServerFlags_column(cuo_query q, size_t term);
const cuo_ServerFlags *cuo_ServerFlags_obs_value(const cuo_obs *ev);

/* `cuo:ent/slot-position` */
cuo_comp cuo_ContainerSlotPosition_comp(const cuo_ContainerSlotPosition *v);
const cuo_ContainerSlotPosition *cuo_ContainerSlotPosition_column(cuo_query q, size_t term);
void cuo_ContainerSlotPosition_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerSlotPosition *v);
const cuo_ContainerSlotPosition *cuo_ContainerSlotPosition_obs_value(const cuo_obs *ev);

/* `cuo:game/context` */
bool cuo_GameContext_res(const cuo_input *in, cuo_param p, cuo_GameContext *out);
bool cuo_GameContext_obs_res(const cuo_obs *ev, cuo_param p, cuo_GameContext *out);
void cuo_GameContext_put(const cuo_input *in, cuo_param p, const cuo_GameContext *v);
void cuo_GameContext_obs_put(const cuo_obs *ev, cuo_param p, const cuo_GameContext *v);
void cuo_GameContext_set_resource(cuo_cmds *c, const cuo_GameContext *v);

/* `cuo:game/settings` */
bool cuo_GameSettings_res(const cuo_input *in, cuo_param p, cuo_GameSettings *out);
bool cuo_GameSettings_obs_res(const cuo_obs *ev, cuo_param p, cuo_GameSettings *out);

/* `cuo:game/state` */
bool cuo_GameState_res(const cuo_input *in, cuo_param p, cuo_GameState *out);
bool cuo_GameState_obs_res(const cuo_obs *ev, cuo_param p, cuo_GameState *out);
void cuo_GameState_put(const cuo_input *in, cuo_param p, const cuo_GameState *v);
void cuo_GameState_obs_put(const cuo_obs *ev, cuo_param p, const cuo_GameState *v);
void cuo_GameState_set_resource(cuo_cmds *c, const cuo_GameState *v);

/* `cuo:gump/container` */
cuo_comp cuo_ContainerWindow_comp(const cuo_ContainerWindow *v);
const cuo_ContainerWindow *cuo_ContainerWindow_column(cuo_query q, size_t term);
void cuo_ContainerWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerWindow *v);
const cuo_ContainerWindow *cuo_ContainerWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/container-event` */
void cuo_ContainerEvent_send(cuo_cmds *c, const cuo_ContainerEvent *v);
const cuo_ContainerEvent *cuo_ContainerEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ContainerEvent *cuo_ContainerEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ContainerEvent *cuo_ContainerEvent_obs_value(const cuo_obs *ev);

/* `cuo:gump/container-positions` */
bool cuo_ContainerPositions_res(const cuo_input *in, cuo_param p, cuo_ContainerPositions *out);
bool cuo_ContainerPositions_obs_res(const cuo_obs *ev, cuo_param p, cuo_ContainerPositions *out);
void cuo_ContainerPositions_put(const cuo_input *in, cuo_param p, const cuo_ContainerPositions *v);
void cuo_ContainerPositions_obs_put(const cuo_obs *ev, cuo_param p, const cuo_ContainerPositions *v);
void cuo_ContainerPositions_set_resource(cuo_cmds *c, const cuo_ContainerPositions *v);

/* `cuo:gump/container-slot` */
void cuo_ContainerSlotEvent_send(cuo_cmds *c, const cuo_ContainerSlotEvent *v);
const cuo_ContainerSlotEvent *cuo_ContainerSlotEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ContainerSlotEvent *cuo_ContainerSlotEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ContainerSlotEvent *cuo_ContainerSlotEvent_obs_value(const cuo_obs *ev);

/* `cuo:gump/container-tag` */
cuo_comp cuo_ContainerGumpTag_comp(const cuo_ContainerGumpTag *v);
const cuo_ContainerGumpTag *cuo_ContainerGumpTag_column(cuo_query q, size_t term);
void cuo_ContainerGumpTag_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerGumpTag *v);
const cuo_ContainerGumpTag *cuo_ContainerGumpTag_obs_value(const cuo_obs *ev);

/* `cuo:gump/context-menu` */
void cuo_ContextMenuEvent_send(cuo_cmds *c, const cuo_ContextMenuEvent *v);
const cuo_ContextMenuEvent *cuo_ContextMenuEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ContextMenuEvent *cuo_ContextMenuEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ContextMenuEvent *cuo_ContextMenuEvent_obs_value(const cuo_obs *ev);

/* `cuo:gump/grid-container` */
cuo_comp cuo_GridContainerWindow_comp(const cuo_GridContainerWindow *v);
const cuo_GridContainerWindow *cuo_GridContainerWindow_column(cuo_query q, size_t term);
void cuo_GridContainerWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridContainerWindow *v);
const cuo_GridContainerWindow *cuo_GridContainerWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/grid-loot` */
cuo_comp cuo_GridLootWindow_comp(const cuo_GridLootWindow *v);
const cuo_GridLootWindow *cuo_GridLootWindow_column(cuo_query q, size_t term);
void cuo_GridLootWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridLootWindow *v);
const cuo_GridLootWindow *cuo_GridLootWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/health-bar` */
cuo_comp cuo_HealthBarWindow_comp(const cuo_HealthBarWindow *v);
const cuo_HealthBarWindow *cuo_HealthBarWindow_column(cuo_query q, size_t term);
void cuo_HealthBarWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_HealthBarWindow *v);
const cuo_HealthBarWindow *cuo_HealthBarWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/server` */
const cuo_ServerGump *cuo_ServerGump_column(cuo_query q, size_t term);
const cuo_ServerGump *cuo_ServerGump_obs_value(const cuo_obs *ev);

/* `cuo:gump/vendor` */

/* `cuo:input/consume` */
void cuo_ModInputConsume_send(cuo_cmds *c, const cuo_ModInputConsume *v);
const cuo_ModInputConsume *cuo_ModInputConsume_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ModInputConsume *cuo_ModInputConsume_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ModInputConsume *cuo_ModInputConsume_obs_value(const cuo_obs *ev);

/* `cuo:input/host-hotkeys` */
bool cuo_HostHotkeys_res(const cuo_input *in, cuo_param p, cuo_HostHotkeys *out);
bool cuo_HostHotkeys_obs_res(const cuo_obs *ev, cuo_param p, cuo_HostHotkeys *out);

/* `cuo:input/hotkey` */
void cuo_ModHotkeyFired_send(cuo_cmds *c, const cuo_ModHotkeyFired *v);
const cuo_ModHotkeyFired *cuo_ModHotkeyFired_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ModHotkeyFired *cuo_ModHotkeyFired_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ModHotkeyFired *cuo_ModHotkeyFired_obs_value(const cuo_obs *ev);

/* `cuo:input/mod-hotkeys` */
bool cuo_ModHotkeyBindings_res(const cuo_input *in, cuo_param p, cuo_ModHotkeyBindings *out);
bool cuo_ModHotkeyBindings_obs_res(const cuo_obs *ev, cuo_param p, cuo_ModHotkeyBindings *out);
void cuo_ModHotkeyBindings_put(const cuo_input *in, cuo_param p, const cuo_ModHotkeyBindings *v);
void cuo_ModHotkeyBindings_obs_put(const cuo_obs *ev, cuo_param p, const cuo_ModHotkeyBindings *v);
void cuo_ModHotkeyBindings_set_resource(cuo_cmds *c, const cuo_ModHotkeyBindings *v);

/* `cuo:input/world-single-click` */
bool cuo_WorldSingleClick_res(const cuo_input *in, cuo_param p, cuo_WorldSingleClick *out);
bool cuo_WorldSingleClick_obs_res(const cuo_obs *ev, cuo_param p, cuo_WorldSingleClick *out);

/* `cuo:item/drop-sent` */
void cuo_ItemDropSent_send(cuo_cmds *c, const cuo_ItemDropSent *v);
const cuo_ItemDropSent *cuo_ItemDropSent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ItemDropSent *cuo_ItemDropSent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ItemDropSent *cuo_ItemDropSent_obs_value(const cuo_obs *ev);

/* `cuo:item/move-result` */
void cuo_ItemMoveResult_send(cuo_cmds *c, const cuo_ItemMoveResult *v);
const cuo_ItemMoveResult *cuo_ItemMoveResult_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ItemMoveResult *cuo_ItemMoveResult_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ItemMoveResult *cuo_ItemMoveResult_obs_value(const cuo_obs *ev);

/* `cuo:options/schema` */
bool cuo_ModOptionsSchema_res(const cuo_input *in, cuo_param p, cuo_ModOptionsSchema *out);
bool cuo_ModOptionsSchema_obs_res(const cuo_obs *ev, cuo_param p, cuo_ModOptionsSchema *out);
void cuo_ModOptionsSchema_put(const cuo_input *in, cuo_param p, const cuo_ModOptionsSchema *v);
void cuo_ModOptionsSchema_obs_put(const cuo_obs *ev, cuo_param p, const cuo_ModOptionsSchema *v);
void cuo_ModOptionsSchema_set_resource(cuo_cmds *c, const cuo_ModOptionsSchema *v);

/* `cuo:options/values` */
bool cuo_ModOptionsValues_res(const cuo_input *in, cuo_param p, cuo_ModOptionsValues *out);
bool cuo_ModOptionsValues_obs_res(const cuo_obs *ev, cuo_param p, cuo_ModOptionsValues *out);

/* `cuo:player/buffs` */
bool cuo_PlayerBuffs_res(const cuo_input *in, cuo_param p, cuo_PlayerBuffs *out);
bool cuo_PlayerBuffs_obs_res(const cuo_obs *ev, cuo_param p, cuo_PlayerBuffs *out);

/* `cuo:player/grabbed-item` */
bool cuo_GrabbedItem_res(const cuo_input *in, cuo_param p, cuo_GrabbedItem *out);
bool cuo_GrabbedItem_obs_res(const cuo_obs *ev, cuo_param p, cuo_GrabbedItem *out);

/* `cuo:player/player` */
cuo_comp cuo_Player_comp(void);

/* `cuo:player/skills` */
bool cuo_PlayerSkills_res(const cuo_input *in, cuo_param p, cuo_PlayerSkills *out);
bool cuo_PlayerSkills_obs_res(const cuo_obs *ev, cuo_param p, cuo_PlayerSkills *out);

/* `cuo:player/stat-locks` */
const cuo_StatLocks *cuo_StatLocks_column(cuo_query q, size_t term);
const cuo_StatLocks *cuo_StatLocks_obs_value(const cuo_obs *ev);

/* `cuo:target/local-result` */
void cuo_LocalTargetResultEvent_send(cuo_cmds *c, const cuo_LocalTargetResultEvent *v);
const cuo_LocalTargetResultEvent *cuo_LocalTargetResultEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_LocalTargetResultEvent *cuo_LocalTargetResultEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_LocalTargetResultEvent *cuo_LocalTargetResultEvent_obs_value(const cuo_obs *ev);

/* `cuo:target/state` */
bool cuo_TargetingState_res(const cuo_input *in, cuo_param p, cuo_TargetingState *out);
bool cuo_TargetingState_obs_res(const cuo_obs *ev, cuo_param p, cuo_TargetingState *out);

/* `cuo:ui/anchorable` */
cuo_comp cuo_UiAnchorable_comp(const cuo_UiAnchorable *v);
const cuo_UiAnchorable *cuo_UiAnchorable_column(cuo_query q, size_t term);
void cuo_UiAnchorable_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiAnchorable *v);
const cuo_UiAnchorable *cuo_UiAnchorable_obs_value(const cuo_obs *ev);

/* `cuo:ui/border-color` */
cuo_comp cuo_BorderColor_comp(const cuo_BorderColor *v);
const cuo_BorderColor *cuo_BorderColor_column(cuo_query q, size_t term);
void cuo_BorderColor_set(cuo_query q, cuo_entity e, size_t term, const cuo_BorderColor *v);
const cuo_BorderColor *cuo_BorderColor_obs_value(const cuo_obs *ev);

/* `cuo:ui/button` */
cuo_comp cuo_UOButton_comp(const cuo_UOButton *v);
const cuo_UOButton *cuo_UOButton_column(cuo_query q, size_t term);
void cuo_UOButton_set(cuo_query q, cuo_entity e, size_t term, const cuo_UOButton *v);
const cuo_UOButton *cuo_UOButton_obs_value(const cuo_obs *ev);

/* `cuo:ui/click` */
void cuo_ModClick_send(cuo_cmds *c);
size_t cuo_ModClick_events(const cuo_input *in, cuo_param p);
size_t cuo_ModClick_obs_events(const cuo_obs *ev, cuo_param p);

/* `cuo:ui/computed` */
const cuo_ComputedNode *cuo_ComputedNode_column(cuo_query q, size_t term);
const cuo_ComputedNode *cuo_ComputedNode_obs_value(const cuo_obs *ev);

/* `cuo:ui/container-item` */
cuo_comp cuo_ContainerItemUI_comp(const cuo_ContainerItemUI *v);
const cuo_ContainerItemUI *cuo_ContainerItemUI_column(cuo_query q, size_t term);
void cuo_ContainerItemUI_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerItemUI *v);
const cuo_ContainerItemUI *cuo_ContainerItemUI_obs_value(const cuo_obs *ev);

/* `cuo:ui/contains-by-bounds` */
cuo_comp cuo_UiContainsByBounds_comp(void);

/* `cuo:ui/custom` */
cuo_comp cuo_UiCustom_comp(const cuo_UiCustom *v);
const cuo_UiCustom *cuo_UiCustom_column(cuo_query q, size_t term);
void cuo_UiCustom_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiCustom *v);
const cuo_UiCustom *cuo_UiCustom_obs_value(const cuo_obs *ev);

/* `cuo:ui/editable-text` */
cuo_comp cuo_EditableText_comp(const cuo_EditableText *v);
const cuo_EditableText *cuo_EditableText_column(cuo_query q, size_t term);
void cuo_EditableText_set(cuo_query q, cuo_entity e, size_t term, const cuo_EditableText *v);
const cuo_EditableText *cuo_EditableText_obs_value(const cuo_obs *ev);

/* `cuo:ui/hover` */
void cuo_ModHover_send(cuo_cmds *c, const cuo_ModHover *v);
const cuo_ModHover *cuo_ModHover_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ModHover *cuo_ModHover_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ModHover *cuo_ModHover_obs_value(const cuo_obs *ev);

/* `cuo:ui/hover-tint` */
cuo_comp cuo_UiHoverTint_comp(const cuo_UiHoverTint *v);
const cuo_UiHoverTint *cuo_UiHoverTint_column(cuo_query q, size_t term);
void cuo_UiHoverTint_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiHoverTint *v);
const cuo_UiHoverTint *cuo_UiHoverTint_obs_value(const cuo_obs *ev);

/* `cuo:ui/movable-no-drag` */
cuo_comp cuo_UiMovableNoDrag_comp(void);

/* `cuo:ui/name` */
cuo_comp cuo_UiName_comp(const cuo_UiName *v);
const cuo_UiName *cuo_UiName_column(cuo_query q, size_t term);
void cuo_UiName_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiName *v);
const cuo_UiName *cuo_UiName_obs_value(const cuo_obs *ev);

/* `cuo:ui/no-blur` */
cuo_comp cuo_UiNoBlur_comp(void);

/* `cuo:ui/no-pickup` */
cuo_comp cuo_NoPickup_comp(void);

/* `cuo:ui/no-right-click-close` */
cuo_comp cuo_UiNoRightClickClose_comp(void);

/* `cuo:ui/options-window` */
cuo_comp cuo_OptionsWindow_comp(void);

/* `cuo:ui/pick` */
bool cuo_UiPick_res(const cuo_input *in, cuo_param p, cuo_UiPick *out);
bool cuo_UiPick_obs_res(const cuo_obs *ev, cuo_param p, cuo_UiPick *out);

/* `cuo:ui/popup` */
cuo_comp cuo_UiPopup_comp(void);

/* `cuo:ui/resizable` */
cuo_comp cuo_UiResizable_comp(const cuo_UiResizable *v);
const cuo_UiResizable *cuo_UiResizable_column(cuo_query q, size_t term);
void cuo_UiResizable_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiResizable *v);
const cuo_UiResizable *cuo_UiResizable_obs_value(const cuo_obs *ev);

/* `cuo:ui/right-click` */
void cuo_ModRightClick_send(cuo_cmds *c, const cuo_ModRightClick *v);
const cuo_ModRightClick *cuo_ModRightClick_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ModRightClick *cuo_ModRightClick_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ModRightClick *cuo_ModRightClick_obs_value(const cuo_obs *ev);

/* `cuo:ui/scroll` */
cuo_comp cuo_ScrollPosition_comp(const cuo_ScrollPosition *v);
const cuo_ScrollPosition *cuo_ScrollPosition_column(cuo_query q, size_t term);
void cuo_ScrollPosition_set(cuo_query q, cuo_entity e, size_t term, const cuo_ScrollPosition *v);
const cuo_ScrollPosition *cuo_ScrollPosition_obs_value(const cuo_obs *ev);

/* `cuo:ui/scrollbar` */
cuo_comp cuo_UiScrollbar_comp(const cuo_UiScrollbar *v);
const cuo_UiScrollbar *cuo_UiScrollbar_column(cuo_query q, size_t term);
void cuo_UiScrollbar_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiScrollbar *v);
const cuo_UiScrollbar *cuo_UiScrollbar_obs_value(const cuo_obs *ev);

/* `cuo:ui/stat-lock-button` */
cuo_comp cuo_StatLockButton_comp(const cuo_StatLockButton *v);
const cuo_StatLockButton *cuo_StatLockButton_column(cuo_query q, size_t term);
void cuo_StatLockButton_set(cuo_query q, cuo_entity e, size_t term, const cuo_StatLockButton *v);
const cuo_StatLockButton *cuo_StatLockButton_obs_value(const cuo_obs *ev);

/* `cuo:ui/statusbar-window` */
cuo_comp cuo_StatusBarWindow_comp(const cuo_StatusBarWindow *v);
const cuo_StatusBarWindow *cuo_StatusBarWindow_column(cuo_query q, size_t term);
void cuo_StatusBarWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_StatusBarWindow *v);
const cuo_StatusBarWindow *cuo_StatusBarWindow_obs_value(const cuo_obs *ev);

/* `cuo:ui/supersedes` */
cuo_comp cuo_ModSupersedes_comp(const cuo_ModSupersedes *v);
const cuo_ModSupersedes *cuo_ModSupersedes_column(cuo_query q, size_t term);
void cuo_ModSupersedes_set(cuo_query q, cuo_entity e, size_t term, const cuo_ModSupersedes *v);
const cuo_ModSupersedes *cuo_ModSupersedes_obs_value(const cuo_obs *ev);

/* `cuo:ui/surface` */
bool cuo_UiSurface_res(const cuo_input *in, cuo_param p, cuo_UiSurface *out);
bool cuo_UiSurface_obs_res(const cuo_obs *ev, cuo_param p, cuo_UiSurface *out);

/* `cuo:ui/text-caret` */
bool cuo_TextCaret_res(const cuo_input *in, cuo_param p, cuo_TextCaret *out);
bool cuo_TextCaret_obs_res(const cuo_obs *ev, cuo_param p, cuo_TextCaret *out);

/* `cuo:ui/text-hue` */
cuo_comp cuo_TextHue_comp(const cuo_TextHue *v);
const cuo_TextHue *cuo_TextHue_column(cuo_query q, size_t term);
void cuo_TextHue_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextHue *v);
const cuo_TextHue *cuo_TextHue_obs_value(const cuo_obs *ev);

/* `cuo:ui/text-input` */
cuo_comp cuo_TextInput_comp(void);

/* `cuo:ui/text-spans` */
cuo_comp cuo_TextSpans_comp(const cuo_TextSpans *v);
const cuo_TextSpans *cuo_TextSpans_column(cuo_query q, size_t term);
void cuo_TextSpans_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextSpans *v);
const cuo_TextSpans *cuo_TextSpans_obs_value(const cuo_obs *ev);

/* `cuo:ui/text-wrap` */
cuo_comp cuo_TextWrap_comp(const cuo_TextWrap *v);
const cuo_TextWrap *cuo_TextWrap_column(cuo_query q, size_t term);
void cuo_TextWrap_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextWrap *v);
const cuo_TextWrap *cuo_TextWrap_obs_value(const cuo_obs *ev);

/* `cuo:ui/tooltip` */
cuo_comp cuo_UiTooltip_comp(const cuo_UiTooltip *v);
const cuo_UiTooltip *cuo_UiTooltip_column(cuo_query q, size_t term);
void cuo_UiTooltip_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiTooltip *v);
const cuo_UiTooltip *cuo_UiTooltip_obs_value(const cuo_obs *ev);

/* `cuo:ui/topbar` */
cuo_comp cuo_TopBar_comp(const cuo_TopBar *v);
const cuo_TopBar *cuo_TopBar_column(cuo_query q, size_t term);
void cuo_TopBar_set(cuo_query q, cuo_entity e, size_t term, const cuo_TopBar *v);
const cuo_TopBar *cuo_TopBar_obs_value(const cuo_obs *ev);

/* `cuo:ent/animation` */
const cuo_MobAnimation *cuo_MobAnimation_column(cuo_query q, size_t term);
const cuo_MobAnimation *cuo_MobAnimation_obs_value(const cuo_obs *ev);

/* `cuo:ent/is-multi` */

/* `cuo:ent/mob-steps` */
const cuo_MobileSteps *cuo_MobileSteps_column(cuo_query q, size_t term);
const cuo_MobileSteps *cuo_MobileSteps_obs_value(const cuo_obs *ev);

/* `cuo:gump/book` */

/* `cuo:gump/buff` */
cuo_comp cuo_BuffGumpUI_comp(void);

/* `cuo:gump/bulletin-board` */

/* `cuo:gump/combat-book` */
cuo_comp cuo_CombatBookWindow_comp(const cuo_CombatBookWindow *v);
const cuo_CombatBookWindow *cuo_CombatBookWindow_column(cuo_query q, size_t term);
void cuo_CombatBookWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_CombatBookWindow *v);
const cuo_CombatBookWindow *cuo_CombatBookWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/house-design` */
cuo_comp cuo_HouseDesignWindow_comp(const cuo_HouseDesignWindow *v);
const cuo_HouseDesignWindow *cuo_HouseDesignWindow_column(cuo_query q, size_t term);
void cuo_HouseDesignWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_HouseDesignWindow *v);
const cuo_HouseDesignWindow *cuo_HouseDesignWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/journal` */
cuo_comp cuo_JournalWindow_comp(const cuo_JournalWindow *v);
const cuo_JournalWindow *cuo_JournalWindow_column(cuo_query q, size_t term);
void cuo_JournalWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_JournalWindow *v);
const cuo_JournalWindow *cuo_JournalWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/logout` */
cuo_comp cuo_LogoutGumpWindow_comp(void);

/* `cuo:gump/map` */

/* `cuo:gump/menu` */
cuo_comp cuo_MenuGumpWindow_comp(const cuo_MenuGumpWindow *v);
const cuo_MenuGumpWindow *cuo_MenuGumpWindow_column(cuo_query q, size_t term);
void cuo_MenuGumpWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_MenuGumpWindow *v);
const cuo_MenuGumpWindow *cuo_MenuGumpWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/message-box` */
cuo_comp cuo_MessageBoxWindow_comp(void);

/* `cuo:gump/minimap` */
cuo_comp cuo_MiniMapWindow_comp(const cuo_MiniMapWindow *v);
const cuo_MiniMapWindow *cuo_MiniMapWindow_column(cuo_query q, size_t term);
void cuo_MiniMapWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_MiniMapWindow *v);
const cuo_MiniMapWindow *cuo_MiniMapWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/paperdoll` */
cuo_comp cuo_PaperdollWindow_comp(const cuo_PaperdollWindow *v);
const cuo_PaperdollWindow *cuo_PaperdollWindow_column(cuo_query q, size_t term);
void cuo_PaperdollWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_PaperdollWindow *v);
const cuo_PaperdollWindow *cuo_PaperdollWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/party-invite` */
cuo_comp cuo_PartyInviteWindow_comp(const cuo_PartyInviteWindow *v);
const cuo_PartyInviteWindow *cuo_PartyInviteWindow_column(cuo_query q, size_t term);
void cuo_PartyInviteWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_PartyInviteWindow *v);
const cuo_PartyInviteWindow *cuo_PartyInviteWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/party-manifest` */
cuo_comp cuo_PartyManifestWindow_comp(const cuo_PartyManifestWindow *v);
const cuo_PartyManifestWindow *cuo_PartyManifestWindow_column(cuo_query q, size_t term);
void cuo_PartyManifestWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_PartyManifestWindow *v);
const cuo_PartyManifestWindow *cuo_PartyManifestWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/profile` */
cuo_comp cuo_ProfileWindow_comp(const cuo_ProfileWindow *v);
const cuo_ProfileWindow *cuo_ProfileWindow_column(cuo_query q, size_t term);
void cuo_ProfileWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_ProfileWindow *v);
const cuo_ProfileWindow *cuo_ProfileWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/racial-book` */
cuo_comp cuo_RacialBookWindow_comp(const cuo_RacialBookWindow *v);
const cuo_RacialBookWindow *cuo_RacialBookWindow_column(cuo_query q, size_t term);
void cuo_RacialBookWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_RacialBookWindow *v);
const cuo_RacialBookWindow *cuo_RacialBookWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/server-closed` */
void cuo_ServerGumpClosedEvent_send(cuo_cmds *c, const cuo_ServerGumpClosedEvent *v);
const cuo_ServerGumpClosedEvent *cuo_ServerGumpClosedEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ServerGumpClosedEvent *cuo_ServerGumpClosedEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ServerGumpClosedEvent *cuo_ServerGumpClosedEvent_obs_value(const cuo_obs *ev);

/* `cuo:gump/server-opened` */
void cuo_ServerGumpOpenedEvent_send(cuo_cmds *c, const cuo_ServerGumpOpenedEvent *v);
const cuo_ServerGumpOpenedEvent *cuo_ServerGumpOpenedEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ServerGumpOpenedEvent *cuo_ServerGumpOpenedEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ServerGumpOpenedEvent *cuo_ServerGumpOpenedEvent_obs_value(const cuo_obs *ev);

/* `cuo:gump/skills` */
cuo_comp cuo_SkillsWindow_comp(const cuo_SkillsWindow *v);
const cuo_SkillsWindow *cuo_SkillsWindow_column(cuo_query q, size_t term);
void cuo_SkillsWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_SkillsWindow *v);
const cuo_SkillsWindow *cuo_SkillsWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/spellbook` */
cuo_comp cuo_SpellbookWindow_comp(const cuo_SpellbookWindow *v);
const cuo_SpellbookWindow *cuo_SpellbookWindow_column(cuo_query q, size_t term);
void cuo_SpellbookWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_SpellbookWindow *v);
const cuo_SpellbookWindow *cuo_SpellbookWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/split-menu` */
cuo_comp cuo_SplitMenuWindow_comp(const cuo_SplitMenuWindow *v);
const cuo_SplitMenuWindow *cuo_SplitMenuWindow_column(cuo_query q, size_t term);
void cuo_SplitMenuWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_SplitMenuWindow *v);
const cuo_SplitMenuWindow *cuo_SplitMenuWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/tip-notice` */
cuo_comp cuo_TipNoticeWindow_comp(const cuo_TipNoticeWindow *v);
const cuo_TipNoticeWindow *cuo_TipNoticeWindow_column(cuo_query q, size_t term);
void cuo_TipNoticeWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_TipNoticeWindow *v);
const cuo_TipNoticeWindow *cuo_TipNoticeWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/trade` */
cuo_comp cuo_TradeWindow_comp(const cuo_TradeWindow *v);
const cuo_TradeWindow *cuo_TradeWindow_column(cuo_query q, size_t term);
void cuo_TradeWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_TradeWindow *v);
const cuo_TradeWindow *cuo_TradeWindow_obs_value(const cuo_obs *ev);

/* `cuo:gump/worldmap` */
cuo_comp cuo_WorldMapWindow_comp(void);

/* `cuo:player/move-request` */
void cuo_ModMoveRequest_send(cuo_cmds *c, const cuo_ModMoveRequest *v);
const cuo_ModMoveRequest *cuo_ModMoveRequest_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ModMoveRequest *cuo_ModMoveRequest_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ModMoveRequest *cuo_ModMoveRequest_obs_value(const cuo_obs *ev);

/* `cuo:player/party` */
bool cuo_Party_res(const cuo_input *in, cuo_param p, cuo_Party *out);
bool cuo_Party_obs_res(const cuo_obs *ev, cuo_param p, cuo_Party *out);

/* `cuo:player/spellbook` */
bool cuo_Spellbooks_res(const cuo_input *in, cuo_param p, cuo_Spellbooks *out);
bool cuo_Spellbooks_obs_res(const cuo_obs *ev, cuo_param p, cuo_Spellbooks *out);

/* `cuo:player/steps` */
bool cuo_PlayerSteps_res(const cuo_input *in, cuo_param p, cuo_PlayerSteps *out);
bool cuo_PlayerSteps_obs_res(const cuo_obs *ev, cuo_param p, cuo_PlayerSteps *out);

/* `cuo:scene/character-creation` */
cuo_comp cuo_CharCreationScene_comp(void);

/* `cuo:scene/character-list` */
void cuo_CharacterSelection_send(cuo_cmds *c, const cuo_CharacterSelection *v);
const cuo_CharacterSelection *cuo_CharacterSelection_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_CharacterSelection *cuo_CharacterSelection_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_CharacterSelection *cuo_CharacterSelection_obs_value(const cuo_obs *ev);

/* `cuo:scene/character-selection` */
cuo_comp cuo_CharacterSelectionScene_comp(void);

/* `cuo:scene/game` */
cuo_comp cuo_GameScene_comp(void);

/* `cuo:scene/login` */
cuo_comp cuo_LoginScene_comp(void);

/* `cuo:scene/login-error` */
cuo_comp cuo_LoginErrorScene_comp(void);

/* `cuo:scene/login-error-info` */
void cuo_LoginErrorsInfoEvent_send(cuo_cmds *c, const cuo_LoginErrorsInfoEvent *v);
const cuo_LoginErrorsInfoEvent *cuo_LoginErrorsInfoEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_LoginErrorsInfoEvent *cuo_LoginErrorsInfoEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_LoginErrorsInfoEvent *cuo_LoginErrorsInfoEvent_obs_value(const cuo_obs *ev);

/* `cuo:scene/server-list` */
void cuo_ServerSelectionInfoEvent_send(cuo_cmds *c, const cuo_ServerSelectionInfoEvent *v);
const cuo_ServerSelectionInfoEvent *cuo_ServerSelectionInfoEvent_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_ServerSelectionInfoEvent *cuo_ServerSelectionInfoEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_ServerSelectionInfoEvent *cuo_ServerSelectionInfoEvent_obs_value(const cuo_obs *ev);

/* `cuo:scene/server-selection` */
cuo_comp cuo_ServerSelectionScene_comp(void);

/* `cuo:ui/clipboard` */
void cuo_Clipboard_send(cuo_cmds *c, const cuo_Clipboard *v);
const cuo_Clipboard *cuo_Clipboard_events(const cuo_input *in, cuo_param p, size_t *count);
const cuo_Clipboard *cuo_Clipboard_obs_events(const cuo_obs *ev, cuo_param p, size_t *count);
const cuo_Clipboard *cuo_Clipboard_obs_value(const cuo_obs *ev);

/* `cuo:ui/focused-input` */
bool cuo_InputFocus_res(const cuo_input *in, cuo_param p, cuo_InputFocus *out);
bool cuo_InputFocus_obs_res(const cuo_obs *ev, cuo_param p, cuo_InputFocus *out);
void cuo_InputFocus_put(const cuo_input *in, cuo_param p, const cuo_InputFocus *v);
void cuo_InputFocus_obs_put(const cuo_obs *ev, cuo_param p, const cuo_InputFocus *v);
void cuo_InputFocus_set_resource(cuo_cmds *c, const cuo_InputFocus *v);

/* `cuo:ui/grid-placement` */
cuo_comp cuo_GridPlacement_comp(const cuo_GridPlacement *v);
const cuo_GridPlacement *cuo_GridPlacement_column(cuo_query q, size_t term);
void cuo_GridPlacement_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridPlacement *v);
const cuo_GridPlacement *cuo_GridPlacement_obs_value(const cuo_obs *ev);

/* `cuo:ui/grid-placement-names` */
cuo_comp cuo_GridPlacementNames_comp(const cuo_GridPlacementNames *v);
const cuo_GridPlacementNames *cuo_GridPlacementNames_column(cuo_query q, size_t term);
void cuo_GridPlacementNames_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridPlacementNames *v);
const cuo_GridPlacementNames *cuo_GridPlacementNames_obs_value(const cuo_obs *ev);

/* `cuo:ui/grid-template` */
cuo_comp cuo_GridTemplate_comp(const cuo_GridTemplate *v);
const cuo_GridTemplate *cuo_GridTemplate_column(cuo_query q, size_t term);
void cuo_GridTemplate_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridTemplate *v);
const cuo_GridTemplate *cuo_GridTemplate_obs_value(const cuo_obs *ev);

/* `cuo:ui/read-only-text` */
cuo_comp cuo_ReadOnlyText_comp(void);

/* `cuo:ui/text-completion` */
bool cuo_TextCompletion_res(const cuo_input *in, cuo_param p, cuo_TextCompletion *out);
bool cuo_TextCompletion_obs_res(const cuo_obs *ev, cuo_param p, cuo_TextCompletion *out);
void cuo_TextCompletion_put(const cuo_input *in, cuo_param p, const cuo_TextCompletion *v);
void cuo_TextCompletion_obs_put(const cuo_obs *ev, cuo_param p, const cuo_TextCompletion *v);
void cuo_TextCompletion_set_resource(cuo_cmds *c, const cuo_TextCompletion *v);

/* `cuo:worldmap/marker` */
cuo_comp cuo_WorldMapMarker_comp(const cuo_WorldMapMarker *v);
const cuo_WorldMapMarker *cuo_WorldMapMarker_column(cuo_query q, size_t term);
void cuo_WorldMapMarker_set(cuo_query q, cuo_entity e, size_t term, const cuo_WorldMapMarker *v);
const cuo_WorldMapMarker *cuo_WorldMapMarker_obs_value(const cuo_obs *ev);

/* `cuo:worldmap/self-label` */
bool cuo_WorldMapSelfLabel_res(const cuo_input *in, cuo_param p, cuo_WorldMapSelfLabel *out);
bool cuo_WorldMapSelfLabel_obs_res(const cuo_obs *ev, cuo_param p, cuo_WorldMapSelfLabel *out);
void cuo_WorldMapSelfLabel_put(const cuo_input *in, cuo_param p, const cuo_WorldMapSelfLabel *v);
void cuo_WorldMapSelfLabel_obs_put(const cuo_obs *ev, cuo_param p, const cuo_WorldMapSelfLabel *v);
void cuo_WorldMapSelfLabel_set_resource(cuo_cmds *c, const cuo_WorldMapSelfLabel *v);

#ifdef __cplusplus
}
#endif

#endif
