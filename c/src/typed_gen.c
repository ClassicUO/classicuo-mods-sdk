/* Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0. */
/* The per-type half of the C SDK's components / resources / events (typed.c is the
 * generic half): cuo_X <-> wit-bindgen record converters, and the insert / column / set /
 * resource / event / trigger functions of every registered path. */
#include <string.h>

#include "internal.h"

#pragma clang diagnostic ignored "-Wunused-function"

static void to_Hits(cuo_modding_types_hits_t *w, const cuo_Hits *v);
static void from_Hits(cuo_Hits *o, const cuo_modding_types_hits_t *w);
static void to_Mana(cuo_modding_types_mana_t *w, const cuo_Mana *v);
static void from_Mana(cuo_Mana *o, const cuo_modding_types_mana_t *w);
static void to_Stamina(cuo_modding_types_stamina_t *w, const cuo_Stamina *v);
static void from_Stamina(cuo_Stamina *o, const cuo_modding_types_stamina_t *w);
static void to_PlayerData(cuo_modding_types_player_data_t *w, const cuo_PlayerData *v);
static void from_PlayerData(cuo_PlayerData *o, const cuo_modding_types_player_data_t *w);
static void to_Serial(cuo_modding_types_serial_t *w, const cuo_NetworkSerial *v);
static void from_Serial(cuo_NetworkSerial *o, const cuo_modding_types_serial_t *w);
static void to_Graphic(cuo_modding_types_graphic_t *w, const cuo_Graphic *v);
static void from_Graphic(cuo_Graphic *o, const cuo_modding_types_graphic_t *w);
static void to_Hue(cuo_modding_types_hue_t *w, const cuo_Hue *v);
static void from_Hue(cuo_Hue *o, const cuo_modding_types_hue_t *w);
static void to_WorldPosition(cuo_modding_types_world_position_t *w, const cuo_WorldPosition *v);
static void from_WorldPosition(cuo_WorldPosition *o, const cuo_modding_types_world_position_t *w);
static void to_Notoriety(cuo_modding_types_notoriety_t *w, const cuo_Notoriety *v);
static void from_Notoriety(cuo_Notoriety *o, const cuo_modding_types_notoriety_t *w);
static void to_EntityName(cuo_modding_types_entity_name_t *w, const cuo_EntityName *v);
static void from_EntityName(cuo_EntityName *o, const cuo_modding_types_entity_name_t *w);
static void to_Amount(cuo_modding_types_amount_t *w, const cuo_Amount *v);
static void from_Amount(cuo_Amount *o, const cuo_modding_types_amount_t *w);
static void to_Val(cuo_modding_types_val_t *w, const cuo_Val *v);
static void from_Val(cuo_Val *o, const cuo_modding_types_val_t *w);
static void to_UiRect(cuo_modding_types_ui_rect_t *w, const cuo_UiRect *v);
static void from_UiRect(cuo_UiRect *o, const cuo_modding_types_ui_rect_t *w);
static void to_Node(cuo_modding_types_node_t *w, const cuo_Node *v);
static void from_Node(cuo_Node *o, const cuo_modding_types_node_t *w);
static void to_Text(cuo_modding_types_text_t *w, const cuo_Text *v);
static void from_Text(cuo_Text *o, const cuo_modding_types_text_t *w);
static void to_TextFont(cuo_modding_types_text_font_t *w, const cuo_TextFont *v);
static void from_TextFont(cuo_TextFont *o, const cuo_modding_types_text_font_t *w);
static void to_Color(cuo_modding_types_color_t *w, const cuo_Color *v);
static void from_Color(cuo_Color *o, const cuo_modding_types_color_t *w);
static void to_TextColor(cuo_modding_types_text_color_t *w, const cuo_TextColor *v);
static void from_TextColor(cuo_TextColor *o, const cuo_modding_types_text_color_t *w);
static void to_BackgroundColor(cuo_modding_types_background_color_t *w, const cuo_BackgroundColor *v);
static void from_BackgroundColor(cuo_BackgroundColor *o, const cuo_modding_types_background_color_t *w);
static void to_BorderRadius(cuo_modding_types_border_radius_t *w, const cuo_BorderRadius *v);
static void from_BorderRadius(cuo_BorderRadius *o, const cuo_modding_types_border_radius_t *w);
static void to_ChildOf(cuo_modding_types_child_of_t *w, const cuo_ChildOf *v);
static void from_ChildOf(cuo_ChildOf *o, const cuo_modding_types_child_of_t *w);
static void to_GlobalZIndex(cuo_modding_types_global_z_index_t *w, const cuo_GlobalZIndex *v);
static void from_GlobalZIndex(cuo_GlobalZIndex *o, const cuo_modding_types_global_z_index_t *w);
static void to_Interaction(cuo_modding_types_interaction_t *w, const cuo_Interaction *v);
static void from_Interaction(cuo_Interaction *o, const cuo_modding_types_interaction_t *w);
static void to_MouseInput(cuo_modding_types_mouse_input_t *w, const cuo_MouseInput *v);
static void from_MouseInput(cuo_MouseInput *o, const cuo_modding_types_mouse_input_t *w);
static void to_KeyMods(cuo_modding_types_key_mods_t *w, const cuo_KeyMods *v);
static void from_KeyMods(cuo_KeyMods *o, const cuo_modding_types_key_mods_t *w);
static void to_Key(cuo_modding_types_key_t *w, const cuo_Key *v);
static void from_Key(cuo_Key *o, const cuo_modding_types_key_t *w);
static void to_KeyboardInput(cuo_modding_types_keyboard_input_t *w, const cuo_KeyboardInput *v);
static void from_KeyboardInput(cuo_KeyboardInput *o, const cuo_modding_types_keyboard_input_t *w);
static void to_ChatMessage(cuo_modding_types_chat_message_t *w, const cuo_ModChatMessage *v);
static void from_ChatMessage(cuo_ModChatMessage *o, const cuo_modding_types_chat_message_t *w);
static void to_PromptOpenedEvent(cuo_modding_types_prompt_opened_event_t *w, const cuo_PromptOpenedEvent *v);
static void from_PromptOpenedEvent(cuo_PromptOpenedEvent *o, const cuo_modding_types_prompt_opened_event_t *w);
static void to_Time(cuo_modding_types_time_t *w, const cuo_Time *v);
static void from_Time(cuo_Time *o, const cuo_modding_types_time_t *w);
static void to_EquipmentSlots(cuo_modding_types_equipment_slots_t *w, const cuo_EquipmentSlots *v);
static void from_EquipmentSlots(cuo_EquipmentSlots *o, const cuo_modding_types_equipment_slots_t *w);
static void to_Facing(cuo_modding_types_facing_t *w, const cuo_Facing *v);
static void from_Facing(cuo_Facing *o, const cuo_modding_types_facing_t *w);
static void to_OplLine(cuo_modding_types_opl_line_t *w, const cuo_OplLine *v);
static void from_OplLine(cuo_OplLine *o, const cuo_modding_types_opl_line_t *w);
static void to_EntityProperties(cuo_modding_types_entity_properties_t *w, const cuo_EntityProperties *v);
static void from_EntityProperties(cuo_EntityProperties *o, const cuo_modding_types_entity_properties_t *w);
static void to_ServerFlags(cuo_modding_types_server_flags_t *w, const cuo_ServerFlags *v);
static void from_ServerFlags(cuo_ServerFlags *o, const cuo_modding_types_server_flags_t *w);
static void to_ContainerSlotPosition(cuo_modding_types_container_slot_position_t *w, const cuo_ContainerSlotPosition *v);
static void from_ContainerSlotPosition(cuo_ContainerSlotPosition *o, const cuo_modding_types_container_slot_position_t *w);
static void to_GameContext(cuo_modding_types_game_context_t *w, const cuo_GameContext *v);
static void from_GameContext(cuo_GameContext *o, const cuo_modding_types_game_context_t *w);
static void to_GameSettings(cuo_modding_types_game_settings_t *w, const cuo_GameSettings *v);
static void from_GameSettings(cuo_GameSettings *o, const cuo_modding_types_game_settings_t *w);
static void to_GameState(cuo_modding_types_game_state_t *w, const cuo_GameState *v);
static void from_GameState(cuo_GameState *o, const cuo_modding_types_game_state_t *w);
static void to_ContainerWindow(cuo_modding_types_container_window_t *w, const cuo_ContainerWindow *v);
static void from_ContainerWindow(cuo_ContainerWindow *o, const cuo_modding_types_container_window_t *w);
static void to_ContainerEvent(cuo_modding_types_container_event_t *w, const cuo_ContainerEvent *v);
static void from_ContainerEvent(cuo_ContainerEvent *o, const cuo_modding_types_container_event_t *w);
static void to_ContainerPosition(cuo_modding_types_container_position_t *w, const cuo_ContainerPosition *v);
static void from_ContainerPosition(cuo_ContainerPosition *o, const cuo_modding_types_container_position_t *w);
static void to_ContainerPositions(cuo_modding_types_container_positions_t *w, const cuo_ContainerPositions *v);
static void from_ContainerPositions(cuo_ContainerPositions *o, const cuo_modding_types_container_positions_t *w);
static void to_ContainerSlotEvent(cuo_modding_types_container_slot_event_t *w, const cuo_ContainerSlotEvent *v);
static void from_ContainerSlotEvent(cuo_ContainerSlotEvent *o, const cuo_modding_types_container_slot_event_t *w);
static void to_ContainerGumpTag(cuo_modding_types_container_gump_tag_t *w, const cuo_ContainerGumpTag *v);
static void from_ContainerGumpTag(cuo_ContainerGumpTag *o, const cuo_modding_types_container_gump_tag_t *w);
static void to_ContextMenuEntry(cuo_modding_types_context_menu_entry_t *w, const cuo_ContextMenuEntry *v);
static void from_ContextMenuEntry(cuo_ContextMenuEntry *o, const cuo_modding_types_context_menu_entry_t *w);
static void to_ContextMenuEvent(cuo_modding_types_context_menu_event_t *w, const cuo_ContextMenuEvent *v);
static void from_ContextMenuEvent(cuo_ContextMenuEvent *o, const cuo_modding_types_context_menu_event_t *w);
static void to_GridContainerWindow(cuo_modding_types_grid_container_window_t *w, const cuo_GridContainerWindow *v);
static void from_GridContainerWindow(cuo_GridContainerWindow *o, const cuo_modding_types_grid_container_window_t *w);
static void to_GridLootWindow(cuo_modding_types_grid_loot_window_t *w, const cuo_GridLootWindow *v);
static void from_GridLootWindow(cuo_GridLootWindow *o, const cuo_modding_types_grid_loot_window_t *w);
static void to_HealthBarWindow(cuo_modding_types_health_bar_window_t *w, const cuo_HealthBarWindow *v);
static void from_HealthBarWindow(cuo_HealthBarWindow *o, const cuo_modding_types_health_bar_window_t *w);
static void to_ServerGumpButton(cuo_modding_types_server_gump_button_t *w, const cuo_ServerGumpButton *v);
static void from_ServerGumpButton(cuo_ServerGumpButton *o, const cuo_modding_types_server_gump_button_t *w);
static void to_ServerGumpTextEntry(cuo_modding_types_server_gump_text_entry_t *w, const cuo_ServerGumpTextEntry *v);
static void from_ServerGumpTextEntry(cuo_ServerGumpTextEntry *o, const cuo_modding_types_server_gump_text_entry_t *w);
static void to_ServerGumpSwitch(cuo_modding_types_server_gump_switch_t *w, const cuo_ServerGumpSwitch *v);
static void from_ServerGumpSwitch(cuo_ServerGumpSwitch *o, const cuo_modding_types_server_gump_switch_t *w);
static void to_ServerGump(cuo_modding_types_server_gump_t *w, const cuo_ServerGump *v);
static void from_ServerGump(cuo_ServerGump *o, const cuo_modding_types_server_gump_t *w);
static void to_InputConsume(cuo_modding_types_input_consume_t *w, const cuo_ModInputConsume *v);
static void from_InputConsume(cuo_ModInputConsume *o, const cuo_modding_types_input_consume_t *w);
static void to_HostHotkey(cuo_modding_types_host_hotkey_t *w, const cuo_HostHotkey *v);
static void from_HostHotkey(cuo_HostHotkey *o, const cuo_modding_types_host_hotkey_t *w);
static void to_HostHotkeys(cuo_modding_types_host_hotkeys_t *w, const cuo_HostHotkeys *v);
static void from_HostHotkeys(cuo_HostHotkeys *o, const cuo_modding_types_host_hotkeys_t *w);
static void to_ModHotkeyFired(cuo_modding_types_mod_hotkey_fired_t *w, const cuo_ModHotkeyFired *v);
static void from_ModHotkeyFired(cuo_ModHotkeyFired *o, const cuo_modding_types_mod_hotkey_fired_t *w);
static void to_ModHotkeyBinding(cuo_modding_types_mod_hotkey_binding_t *w, const cuo_ModHotkeyBinding *v);
static void from_ModHotkeyBinding(cuo_ModHotkeyBinding *o, const cuo_modding_types_mod_hotkey_binding_t *w);
static void to_ModHotkeyBindings(cuo_modding_types_mod_hotkey_bindings_t *w, const cuo_ModHotkeyBindings *v);
static void from_ModHotkeyBindings(cuo_ModHotkeyBindings *o, const cuo_modding_types_mod_hotkey_bindings_t *w);
static void to_WorldSingleClick(cuo_modding_types_world_single_click_t *w, const cuo_WorldSingleClick *v);
static void from_WorldSingleClick(cuo_WorldSingleClick *o, const cuo_modding_types_world_single_click_t *w);
static void to_ItemDropSent(cuo_modding_types_item_drop_sent_t *w, const cuo_ItemDropSent *v);
static void from_ItemDropSent(cuo_ItemDropSent *o, const cuo_modding_types_item_drop_sent_t *w);
static void to_ItemMoveResult(cuo_modding_types_item_move_result_t *w, const cuo_ItemMoveResult *v);
static void from_ItemMoveResult(cuo_ItemMoveResult *o, const cuo_modding_types_item_move_result_t *w);
static void to_ModOption(cuo_modding_types_mod_option_t *w, const cuo_ModOption *v);
static void from_ModOption(cuo_ModOption *o, const cuo_modding_types_mod_option_t *w);
static void to_ModOptionsSchema(cuo_modding_types_mod_options_schema_t *w, const cuo_ModOptionsSchema *v);
static void from_ModOptionsSchema(cuo_ModOptionsSchema *o, const cuo_modding_types_mod_options_schema_t *w);
static void to_ModOptionValue(cuo_modding_types_mod_option_value_t *w, const cuo_ModOptionValue *v);
static void from_ModOptionValue(cuo_ModOptionValue *o, const cuo_modding_types_mod_option_value_t *w);
static void to_ModOptionsValues(cuo_modding_types_mod_options_values_t *w, const cuo_ModOptionsValues *v);
static void from_ModOptionsValues(cuo_ModOptionsValues *o, const cuo_modding_types_mod_options_values_t *w);
static void to_PlayerBuff(cuo_modding_types_player_buff_t *w, const cuo_PlayerBuff *v);
static void from_PlayerBuff(cuo_PlayerBuff *o, const cuo_modding_types_player_buff_t *w);
static void to_PlayerBuffs(cuo_modding_types_player_buffs_t *w, const cuo_PlayerBuffs *v);
static void from_PlayerBuffs(cuo_PlayerBuffs *o, const cuo_modding_types_player_buffs_t *w);
static void to_Vector2(cuo_modding_types_vector2_t *w, const cuo_Vector2 *v);
static void from_Vector2(cuo_Vector2 *o, const cuo_modding_types_vector2_t *w);
static void to_GrabbedItem(cuo_modding_types_grabbed_item_t *w, const cuo_GrabbedItem *v);
static void from_GrabbedItem(cuo_GrabbedItem *o, const cuo_modding_types_grabbed_item_t *w);
static void to_PlayerSkill(cuo_modding_types_player_skill_t *w, const cuo_PlayerSkill *v);
static void from_PlayerSkill(cuo_PlayerSkill *o, const cuo_modding_types_player_skill_t *w);
static void to_PlayerSkills(cuo_modding_types_player_skills_t *w, const cuo_PlayerSkills *v);
static void from_PlayerSkills(cuo_PlayerSkills *o, const cuo_modding_types_player_skills_t *w);
static void to_StatLocks(cuo_modding_types_stat_locks_t *w, const cuo_StatLocks *v);
static void from_StatLocks(cuo_StatLocks *o, const cuo_modding_types_stat_locks_t *w);
static void to_LocalTargetResultEvent(cuo_modding_types_local_target_result_event_t *w, const cuo_LocalTargetResultEvent *v);
static void from_LocalTargetResultEvent(cuo_LocalTargetResultEvent *o, const cuo_modding_types_local_target_result_event_t *w);
static void to_TargetingState(cuo_modding_types_targeting_state_t *w, const cuo_TargetingState *v);
static void from_TargetingState(cuo_TargetingState *o, const cuo_modding_types_targeting_state_t *w);
static void to_UiAnchorable(cuo_modding_types_ui_anchorable_t *w, const cuo_UiAnchorable *v);
static void from_UiAnchorable(cuo_UiAnchorable *o, const cuo_modding_types_ui_anchorable_t *w);
static void to_BorderColor(cuo_modding_types_border_color_t *w, const cuo_BorderColor *v);
static void from_BorderColor(cuo_BorderColor *o, const cuo_modding_types_border_color_t *w);
static void to_UoButton(cuo_modding_types_uo_button_t *w, const cuo_UOButton *v);
static void from_UoButton(cuo_UOButton *o, const cuo_modding_types_uo_button_t *w);
static void to_ComputedNode(cuo_modding_types_computed_node_t *w, const cuo_ComputedNode *v);
static void from_ComputedNode(cuo_ComputedNode *o, const cuo_modding_types_computed_node_t *w);
static void to_Vector3(cuo_modding_types_vector3_t *w, const cuo_Vector3 *v);
static void from_Vector3(cuo_Vector3 *o, const cuo_modding_types_vector3_t *w);
static void to_ContainerItemUi(cuo_modding_types_container_item_ui_t *w, const cuo_ContainerItemUI *v);
static void from_ContainerItemUi(cuo_ContainerItemUI *o, const cuo_modding_types_container_item_ui_t *w);
static void to_UiCustom(cuo_modding_types_ui_custom_t *w, const cuo_UiCustom *v);
static void from_UiCustom(cuo_UiCustom *o, const cuo_modding_types_ui_custom_t *w);
static void to_EditableText(cuo_modding_types_editable_text_t *w, const cuo_EditableText *v);
static void from_EditableText(cuo_EditableText *o, const cuo_modding_types_editable_text_t *w);
static void to_UiHover(cuo_modding_types_ui_hover_t *w, const cuo_ModHover *v);
static void from_UiHover(cuo_ModHover *o, const cuo_modding_types_ui_hover_t *w);
static void to_UiHoverTint(cuo_modding_types_ui_hover_tint_t *w, const cuo_UiHoverTint *v);
static void from_UiHoverTint(cuo_UiHoverTint *o, const cuo_modding_types_ui_hover_tint_t *w);
static void to_UiName(cuo_modding_types_ui_name_t *w, const cuo_UiName *v);
static void from_UiName(cuo_UiName *o, const cuo_modding_types_ui_name_t *w);
static void to_UiPick(cuo_modding_types_ui_pick_t *w, const cuo_UiPick *v);
static void from_UiPick(cuo_UiPick *o, const cuo_modding_types_ui_pick_t *w);
static void to_UiResizable(cuo_modding_types_ui_resizable_t *w, const cuo_UiResizable *v);
static void from_UiResizable(cuo_UiResizable *o, const cuo_modding_types_ui_resizable_t *w);
static void to_UiRightClick(cuo_modding_types_ui_right_click_t *w, const cuo_ModRightClick *v);
static void from_UiRightClick(cuo_ModRightClick *o, const cuo_modding_types_ui_right_click_t *w);
static void to_ScrollPosition(cuo_modding_types_scroll_position_t *w, const cuo_ScrollPosition *v);
static void from_ScrollPosition(cuo_ScrollPosition *o, const cuo_modding_types_scroll_position_t *w);
static void to_UiScrollbar(cuo_modding_types_ui_scrollbar_t *w, const cuo_UiScrollbar *v);
static void from_UiScrollbar(cuo_UiScrollbar *o, const cuo_modding_types_ui_scrollbar_t *w);
static void to_StatLockButton(cuo_modding_types_stat_lock_button_t *w, const cuo_StatLockButton *v);
static void from_StatLockButton(cuo_StatLockButton *o, const cuo_modding_types_stat_lock_button_t *w);
static void to_StatusBarWindow(cuo_modding_types_status_bar_window_t *w, const cuo_StatusBarWindow *v);
static void from_StatusBarWindow(cuo_StatusBarWindow *o, const cuo_modding_types_status_bar_window_t *w);
static void to_ModSupersedes(cuo_modding_types_mod_supersedes_t *w, const cuo_ModSupersedes *v);
static void from_ModSupersedes(cuo_ModSupersedes *o, const cuo_modding_types_mod_supersedes_t *w);
static void to_UiSurface(cuo_modding_types_ui_surface_t *w, const cuo_UiSurface *v);
static void from_UiSurface(cuo_UiSurface *o, const cuo_modding_types_ui_surface_t *w);
static void to_TextCaret(cuo_modding_types_text_caret_t *w, const cuo_TextCaret *v);
static void from_TextCaret(cuo_TextCaret *o, const cuo_modding_types_text_caret_t *w);
static void to_TextHue(cuo_modding_types_text_hue_t *w, const cuo_TextHue *v);
static void from_TextHue(cuo_TextHue *o, const cuo_modding_types_text_hue_t *w);
static void to_TextSpan(cuo_modding_types_text_span_t *w, const cuo_TextSpan *v);
static void from_TextSpan(cuo_TextSpan *o, const cuo_modding_types_text_span_t *w);
static void to_TextSpans(cuo_modding_types_text_spans_t *w, const cuo_TextSpans *v);
static void from_TextSpans(cuo_TextSpans *o, const cuo_modding_types_text_spans_t *w);
static void to_TextWrap(cuo_modding_types_text_wrap_t *w, const cuo_TextWrap *v);
static void from_TextWrap(cuo_TextWrap *o, const cuo_modding_types_text_wrap_t *w);
static void to_TopBar(cuo_modding_types_top_bar_t *w, const cuo_TopBar *v);
static void from_TopBar(cuo_TopBar *o, const cuo_modding_types_top_bar_t *w);
static void to_UiTooltip(cuo_modding_types_ui_tooltip_t *w, const cuo_UiTooltip *v);
static void from_UiTooltip(cuo_UiTooltip *o, const cuo_modding_types_ui_tooltip_t *w);
static void to_MobAnimation(cuo_modding_types_mob_animation_t *w, const cuo_MobAnimation *v);
static void from_MobAnimation(cuo_MobAnimation *o, const cuo_modding_types_mob_animation_t *w);
static void to_MobStep(cuo_modding_types_mob_step_t *w, const cuo_MobStep *v);
static void from_MobStep(cuo_MobStep *o, const cuo_modding_types_mob_step_t *w);
static void to_MobileSteps(cuo_modding_types_mobile_steps_t *w, const cuo_MobileSteps *v);
static void from_MobileSteps(cuo_MobileSteps *o, const cuo_modding_types_mobile_steps_t *w);
static void to_CombatBookWindow(cuo_modding_types_combat_book_window_t *w, const cuo_CombatBookWindow *v);
static void from_CombatBookWindow(cuo_CombatBookWindow *o, const cuo_modding_types_combat_book_window_t *w);
static void to_HouseDesignWindow(cuo_modding_types_house_design_window_t *w, const cuo_HouseDesignWindow *v);
static void from_HouseDesignWindow(cuo_HouseDesignWindow *o, const cuo_modding_types_house_design_window_t *w);
static void to_JournalWindow(cuo_modding_types_journal_window_t *w, const cuo_JournalWindow *v);
static void from_JournalWindow(cuo_JournalWindow *o, const cuo_modding_types_journal_window_t *w);
static void to_MenuGumpWindow(cuo_modding_types_menu_gump_window_t *w, const cuo_MenuGumpWindow *v);
static void from_MenuGumpWindow(cuo_MenuGumpWindow *o, const cuo_modding_types_menu_gump_window_t *w);
static void to_MiniMapWindow(cuo_modding_types_mini_map_window_t *w, const cuo_MiniMapWindow *v);
static void from_MiniMapWindow(cuo_MiniMapWindow *o, const cuo_modding_types_mini_map_window_t *w);
static void to_PaperdollWindow(cuo_modding_types_paperdoll_window_t *w, const cuo_PaperdollWindow *v);
static void from_PaperdollWindow(cuo_PaperdollWindow *o, const cuo_modding_types_paperdoll_window_t *w);
static void to_PartyInviteWindow(cuo_modding_types_party_invite_window_t *w, const cuo_PartyInviteWindow *v);
static void from_PartyInviteWindow(cuo_PartyInviteWindow *o, const cuo_modding_types_party_invite_window_t *w);
static void to_PartyManifestWindow(cuo_modding_types_party_manifest_window_t *w, const cuo_PartyManifestWindow *v);
static void from_PartyManifestWindow(cuo_PartyManifestWindow *o, const cuo_modding_types_party_manifest_window_t *w);
static void to_ProfileWindow(cuo_modding_types_profile_window_t *w, const cuo_ProfileWindow *v);
static void from_ProfileWindow(cuo_ProfileWindow *o, const cuo_modding_types_profile_window_t *w);
static void to_RacialBookWindow(cuo_modding_types_racial_book_window_t *w, const cuo_RacialBookWindow *v);
static void from_RacialBookWindow(cuo_RacialBookWindow *o, const cuo_modding_types_racial_book_window_t *w);
static void to_ServerGumpClosedEvent(cuo_modding_types_server_gump_closed_event_t *w, const cuo_ServerGumpClosedEvent *v);
static void from_ServerGumpClosedEvent(cuo_ServerGumpClosedEvent *o, const cuo_modding_types_server_gump_closed_event_t *w);
static void to_ServerGumpOpenedEvent(cuo_modding_types_server_gump_opened_event_t *w, const cuo_ServerGumpOpenedEvent *v);
static void from_ServerGumpOpenedEvent(cuo_ServerGumpOpenedEvent *o, const cuo_modding_types_server_gump_opened_event_t *w);
static void to_SkillsWindow(cuo_modding_types_skills_window_t *w, const cuo_SkillsWindow *v);
static void from_SkillsWindow(cuo_SkillsWindow *o, const cuo_modding_types_skills_window_t *w);
static void to_SpellbookWindow(cuo_modding_types_spellbook_window_t *w, const cuo_SpellbookWindow *v);
static void from_SpellbookWindow(cuo_SpellbookWindow *o, const cuo_modding_types_spellbook_window_t *w);
static void to_SplitMenuWindow(cuo_modding_types_split_menu_window_t *w, const cuo_SplitMenuWindow *v);
static void from_SplitMenuWindow(cuo_SplitMenuWindow *o, const cuo_modding_types_split_menu_window_t *w);
static void to_TipNoticeWindow(cuo_modding_types_tip_notice_window_t *w, const cuo_TipNoticeWindow *v);
static void from_TipNoticeWindow(cuo_TipNoticeWindow *o, const cuo_modding_types_tip_notice_window_t *w);
static void to_TradeWindow(cuo_modding_types_trade_window_t *w, const cuo_TradeWindow *v);
static void from_TradeWindow(cuo_TradeWindow *o, const cuo_modding_types_trade_window_t *w);
static void to_ModMoveRequest(cuo_modding_types_mod_move_request_t *w, const cuo_ModMoveRequest *v);
static void from_ModMoveRequest(cuo_ModMoveRequest *o, const cuo_modding_types_mod_move_request_t *w);
static void to_PartyMember(cuo_modding_types_party_member_t *w, const cuo_PartyMember *v);
static void from_PartyMember(cuo_PartyMember *o, const cuo_modding_types_party_member_t *w);
static void to_Party(cuo_modding_types_party_t *w, const cuo_Party *v);
static void from_Party(cuo_Party *o, const cuo_modding_types_party_t *w);
static void to_Spellbook(cuo_modding_types_spellbook_t *w, const cuo_Spellbook *v);
static void from_Spellbook(cuo_Spellbook *o, const cuo_modding_types_spellbook_t *w);
static void to_Spellbooks(cuo_modding_types_spellbooks_t *w, const cuo_Spellbooks *v);
static void from_Spellbooks(cuo_Spellbooks *o, const cuo_modding_types_spellbooks_t *w);
static void to_PlayerStep(cuo_modding_types_player_step_t *w, const cuo_PlayerStep *v);
static void from_PlayerStep(cuo_PlayerStep *o, const cuo_modding_types_player_step_t *w);
static void to_PlayerSteps(cuo_modding_types_player_steps_t *w, const cuo_PlayerSteps *v);
static void from_PlayerSteps(cuo_PlayerSteps *o, const cuo_modding_types_player_steps_t *w);
static void to_CharInfo(cuo_modding_types_char_info_t *w, const cuo_CharInfo *v);
static void from_CharInfo(cuo_CharInfo *o, const cuo_modding_types_char_info_t *w);
static void to_TownInfo(cuo_modding_types_town_info_t *w, const cuo_TownInfo *v);
static void from_TownInfo(cuo_TownInfo *o, const cuo_modding_types_town_info_t *w);
static void to_CharacterSelection(cuo_modding_types_character_selection_t *w, const cuo_CharacterSelection *v);
static void from_CharacterSelection(cuo_CharacterSelection *o, const cuo_modding_types_character_selection_t *w);
static void to_LoginErrorInfo(cuo_modding_types_login_error_info_t *w, const cuo_LoginErrorInfo *v);
static void from_LoginErrorInfo(cuo_LoginErrorInfo *o, const cuo_modding_types_login_error_info_t *w);
static void to_LoginErrorsInfoEvent(cuo_modding_types_login_errors_info_event_t *w, const cuo_LoginErrorsInfoEvent *v);
static void from_LoginErrorsInfoEvent(cuo_LoginErrorsInfoEvent *o, const cuo_modding_types_login_errors_info_event_t *w);
static void to_ServerInfo(cuo_modding_types_server_info_t *w, const cuo_ServerInfo *v);
static void from_ServerInfo(cuo_ServerInfo *o, const cuo_modding_types_server_info_t *w);
static void to_ServerSelectionInfoEvent(cuo_modding_types_server_selection_info_event_t *w, const cuo_ServerSelectionInfoEvent *v);
static void from_ServerSelectionInfoEvent(cuo_ServerSelectionInfoEvent *o, const cuo_modding_types_server_selection_info_event_t *w);
static void to_Clipboard(cuo_modding_types_clipboard_t *w, const cuo_Clipboard *v);
static void from_Clipboard(cuo_Clipboard *o, const cuo_modding_types_clipboard_t *w);
static void to_InputFocus(cuo_modding_types_input_focus_t *w, const cuo_InputFocus *v);
static void from_InputFocus(cuo_InputFocus *o, const cuo_modding_types_input_focus_t *w);
static void to_GridPlacement(cuo_modding_types_grid_placement_t *w, const cuo_GridPlacement *v);
static void from_GridPlacement(cuo_GridPlacement *o, const cuo_modding_types_grid_placement_t *w);
static void to_GridPlacementNames(cuo_modding_types_grid_placement_names_t *w, const cuo_GridPlacementNames *v);
static void from_GridPlacementNames(cuo_GridPlacementNames *o, const cuo_modding_types_grid_placement_names_t *w);
static void to_GridBreadth(cuo_modding_types_grid_breadth_t *w, const cuo_GridBreadth *v);
static void from_GridBreadth(cuo_GridBreadth *o, const cuo_modding_types_grid_breadth_t *w);
static void to_GridTrack(cuo_modding_types_grid_track_t *w, const cuo_GridTrack *v);
static void from_GridTrack(cuo_GridTrack *o, const cuo_modding_types_grid_track_t *w);
static void to_GridLineNames(cuo_modding_types_grid_line_names_t *w, const cuo_GridLineNames *v);
static void from_GridLineNames(cuo_GridLineNames *o, const cuo_modding_types_grid_line_names_t *w);
static void to_GridRepeat(cuo_modding_types_grid_repeat_t *w, const cuo_GridRepeat *v);
static void from_GridRepeat(cuo_GridRepeat *o, const cuo_modding_types_grid_repeat_t *w);
static void to_GridTemplateTrack(cuo_modding_types_grid_template_track_t *w, const cuo_GridTemplateTrack *v);
static void from_GridTemplateTrack(cuo_GridTemplateTrack *o, const cuo_modding_types_grid_template_track_t *w);
static void to_GridArea(cuo_modding_types_grid_area_t *w, const cuo_GridArea *v);
static void from_GridArea(cuo_GridArea *o, const cuo_modding_types_grid_area_t *w);
static void to_GridTemplate(cuo_modding_types_grid_template_t *w, const cuo_GridTemplate *v);
static void from_GridTemplate(cuo_GridTemplate *o, const cuo_modding_types_grid_template_t *w);
static void to_TextCompletion(cuo_modding_types_text_completion_t *w, const cuo_TextCompletion *v);
static void from_TextCompletion(cuo_TextCompletion *o, const cuo_modding_types_text_completion_t *w);
static void to_WorldMapMarker(cuo_modding_types_world_map_marker_t *w, const cuo_WorldMapMarker *v);
static void from_WorldMapMarker(cuo_WorldMapMarker *o, const cuo_modding_types_world_map_marker_t *w);
static void to_WorldMapSelfLabel(cuo_modding_types_world_map_self_label_t *w, const cuo_WorldMapSelfLabel *v);
static void from_WorldMapSelfLabel(cuo_WorldMapSelfLabel *o, const cuo_modding_types_world_map_self_label_t *w);

static void to_Hits(cuo_modding_types_hits_t *w, const cuo_Hits *v)
{
    w->value = v->value;
    w->max_value = v->max_value;
}

static void from_Hits(cuo_Hits *o, const cuo_modding_types_hits_t *w)
{
    o->value = w->value;
    o->max_value = w->max_value;
}

static void to_Mana(cuo_modding_types_mana_t *w, const cuo_Mana *v)
{
    w->value = v->value;
    w->max_value = v->max_value;
}

static void from_Mana(cuo_Mana *o, const cuo_modding_types_mana_t *w)
{
    o->value = w->value;
    o->max_value = w->max_value;
}

static void to_Stamina(cuo_modding_types_stamina_t *w, const cuo_Stamina *v)
{
    w->value = v->value;
    w->max_value = v->max_value;
}

static void from_Stamina(cuo_Stamina *o, const cuo_modding_types_stamina_t *w)
{
    o->value = w->value;
    o->max_value = w->max_value;
}

static void to_PlayerData(cuo_modding_types_player_data_t *w, const cuo_PlayerData *v)
{
    w->str = v->str;
    w->str_max = v->str_max;
    w->dex = v->dex;
    w->dex_max = v->dex_max;
    w->int_ = v->int_;
    w->int_max = v->int_max;
    w->stats_cap = v->stats_cap;
    w->followers = v->followers;
    w->followers_max = v->followers_max;
    w->weight = v->weight;
    w->weight_max = v->weight_max;
    w->gold = v->gold;
    w->thithing_points = v->thithing_points;
    w->luck = v->luck;
    w->damage_min = v->damage_min;
    w->damage_max = v->damage_max;
    w->physical_res = v->physical_res;
    w->fire_res = v->fire_res;
    w->cold_res = v->cold_res;
    w->poison_res = v->poison_res;
    w->energy_res = v->energy_res;
    w->is_female = v->is_female;
    w->race = v->race;
    w->max_physical_res = v->max_physical_res;
    w->max_fire_res = v->max_fire_res;
    w->max_cold_res = v->max_cold_res;
    w->max_poison_res = v->max_poison_res;
    w->max_energy_res = v->max_energy_res;
    w->defense_chance_inc = v->defense_chance_inc;
    w->max_defense_chance_inc = v->max_defense_chance_inc;
    w->hit_chance_inc = v->hit_chance_inc;
    w->swing_speed_inc = v->swing_speed_inc;
    w->damage_inc = v->damage_inc;
    w->lower_reagent_cost = v->lower_reagent_cost;
    w->spell_damage_inc = v->spell_damage_inc;
    w->faster_cast_recovery = v->faster_cast_recovery;
    w->faster_casting = v->faster_casting;
    w->lower_mana_cost = v->lower_mana_cost;
}

static void from_PlayerData(cuo_PlayerData *o, const cuo_modding_types_player_data_t *w)
{
    o->str = w->str;
    o->str_max = w->str_max;
    o->dex = w->dex;
    o->dex_max = w->dex_max;
    o->int_ = w->int_;
    o->int_max = w->int_max;
    o->stats_cap = w->stats_cap;
    o->followers = w->followers;
    o->followers_max = w->followers_max;
    o->weight = w->weight;
    o->weight_max = w->weight_max;
    o->gold = w->gold;
    o->thithing_points = w->thithing_points;
    o->luck = w->luck;
    o->damage_min = w->damage_min;
    o->damage_max = w->damage_max;
    o->physical_res = w->physical_res;
    o->fire_res = w->fire_res;
    o->cold_res = w->cold_res;
    o->poison_res = w->poison_res;
    o->energy_res = w->energy_res;
    o->is_female = w->is_female;
    o->race = w->race;
    o->max_physical_res = w->max_physical_res;
    o->max_fire_res = w->max_fire_res;
    o->max_cold_res = w->max_cold_res;
    o->max_poison_res = w->max_poison_res;
    o->max_energy_res = w->max_energy_res;
    o->defense_chance_inc = w->defense_chance_inc;
    o->max_defense_chance_inc = w->max_defense_chance_inc;
    o->hit_chance_inc = w->hit_chance_inc;
    o->swing_speed_inc = w->swing_speed_inc;
    o->damage_inc = w->damage_inc;
    o->lower_reagent_cost = w->lower_reagent_cost;
    o->spell_damage_inc = w->spell_damage_inc;
    o->faster_cast_recovery = w->faster_cast_recovery;
    o->faster_casting = w->faster_casting;
    o->lower_mana_cost = w->lower_mana_cost;
}

static void to_Serial(cuo_modding_types_serial_t *w, const cuo_NetworkSerial *v)
{
    w->value = v->value;
}

static void from_Serial(cuo_NetworkSerial *o, const cuo_modding_types_serial_t *w)
{
    o->value = w->value;
}

static void to_Graphic(cuo_modding_types_graphic_t *w, const cuo_Graphic *v)
{
    w->value = v->value;
}

static void from_Graphic(cuo_Graphic *o, const cuo_modding_types_graphic_t *w)
{
    o->value = w->value;
}

static void to_Hue(cuo_modding_types_hue_t *w, const cuo_Hue *v)
{
    w->value = v->value;
}

static void from_Hue(cuo_Hue *o, const cuo_modding_types_hue_t *w)
{
    o->value = w->value;
}

static void to_WorldPosition(cuo_modding_types_world_position_t *w, const cuo_WorldPosition *v)
{
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
}

static void from_WorldPosition(cuo_WorldPosition *o, const cuo_modding_types_world_position_t *w)
{
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
}

static void to_Notoriety(cuo_modding_types_notoriety_t *w, const cuo_Notoriety *v)
{
    w->value = (uint32_t)(v->value) < 8u ? (v->value) : 0;
}

static void from_Notoriety(cuo_Notoriety *o, const cuo_modding_types_notoriety_t *w)
{
    o->value = w->value;
}

static void to_EntityName(cuo_modding_types_entity_name_t *w, const cuo_EntityName *v)
{
    w->value = cuo__wstr_copy(v->value);
}

static void from_EntityName(cuo_EntityName *o, const cuo_modding_types_entity_name_t *w)
{
    o->value = cuo_strndup((const char *)w->value.ptr, w->value.len);
}

static void to_Amount(cuo_modding_types_amount_t *w, const cuo_Amount *v)
{
    w->value = v->value;
}

static void from_Amount(cuo_Amount *o, const cuo_modding_types_amount_t *w)
{
    o->value = w->value;
}

static void to_Val(cuo_modding_types_val_t *w, const cuo_Val *v)
{
    w->type = (uint32_t)(v->type) < 4u ? (v->type) : 0;
    w->value = v->value;
}

static void from_Val(cuo_Val *o, const cuo_modding_types_val_t *w)
{
    o->type = w->type;
    o->value = w->value;
    o->is_auto = o->type == CUO_VAL_TYPE_AUTO;
}

static void to_UiRect(cuo_modding_types_ui_rect_t *w, const cuo_UiRect *v)
{
    to_Val(&w->left, &v->left);
    to_Val(&w->right, &v->right);
    to_Val(&w->top, &v->top);
    to_Val(&w->bottom, &v->bottom);
}

static void from_UiRect(cuo_UiRect *o, const cuo_modding_types_ui_rect_t *w)
{
    from_Val(&o->left, &w->left);
    from_Val(&o->right, &w->right);
    from_Val(&o->top, &w->top);
    from_Val(&o->bottom, &w->bottom);
}

static void to_Node(cuo_modding_types_node_t *w, const cuo_Node *v)
{
    w->display = (uint32_t)(v->display) < 4u ? (v->display) : 0;
    w->position_type = (uint32_t)(v->position_type) < 2u ? (v->position_type) : 0;
    w->overflow = (uint32_t)(v->overflow) < 3u ? (v->overflow) : 0;
    w->flex_direction = (uint32_t)(v->flex_direction) < 4u ? (v->flex_direction) : 0;
    w->justify_content = (uint32_t)(v->justify_content) < 9u ? (v->justify_content) : 0;
    w->align_items = (uint32_t)(v->align_items) < 7u ? (v->align_items) : 0;
    to_Val(&w->width, &v->width);
    to_Val(&w->height, &v->height);
    to_Val(&w->min_width, &v->min_width);
    to_Val(&w->min_height, &v->min_height);
    to_Val(&w->max_width, &v->max_width);
    to_Val(&w->max_height, &v->max_height);
    to_Val(&w->left, &v->left);
    to_Val(&w->top, &v->top);
    to_Val(&w->right, &v->right);
    to_Val(&w->bottom, &v->bottom);
    to_UiRect(&w->padding, &v->padding);
    to_UiRect(&w->border, &v->border);
    to_Val(&w->gap, &v->gap);
    w->aspect_ratio = v->aspect_ratio;
    to_UiRect(&w->margin, &v->margin);
    w->flex_grow.is_some = v->flex_grow != NULL;
    if (v->flex_grow) {
        w->flex_grow.val = (*v->flex_grow);
    }
    w->flex_shrink.is_some = v->flex_shrink != NULL;
    if (v->flex_shrink) {
        w->flex_shrink.val = (*v->flex_shrink);
    }
    to_Val(&w->flex_basis, &v->flex_basis);
    w->flex_wrap = (uint32_t)(v->flex_wrap) < 3u ? (v->flex_wrap) : 0;
    w->align_self = (uint32_t)(v->align_self) < 8u ? (v->align_self) : 0;
    w->box_sizing = (uint32_t)(v->box_sizing) < 2u ? (v->box_sizing) : 0;
    w->row_gap.is_some = v->row_gap != NULL;
    if (v->row_gap) {
        to_Val(&w->row_gap.val, &(*v->row_gap));
    }
    w->column_gap.is_some = v->column_gap != NULL;
    if (v->column_gap) {
        to_Val(&w->column_gap.val, &(*v->column_gap));
    }
    w->align_content.is_some = v->align_content != NULL;
    if (v->align_content) {
        w->align_content.val = (uint32_t)((*v->align_content)) < 9u ? ((*v->align_content)) : 0;
    }
    w->justify_items.is_some = v->justify_items != NULL;
    if (v->justify_items) {
        w->justify_items.val = (uint32_t)((*v->justify_items)) < 7u ? ((*v->justify_items)) : 0;
    }
    w->justify_self = (uint32_t)(v->justify_self) < 8u ? (v->justify_self) : 0;
    w->overflow_x.is_some = v->overflow_x != NULL;
    if (v->overflow_x) {
        w->overflow_x.val = (uint32_t)((*v->overflow_x)) < 3u ? ((*v->overflow_x)) : 0;
    }
    w->overflow_y.is_some = v->overflow_y != NULL;
    if (v->overflow_y) {
        w->overflow_y.val = (uint32_t)((*v->overflow_y)) < 3u ? ((*v->overflow_y)) : 0;
    }
    w->scrollbar_width = v->scrollbar_width;
    w->relative_insets = v->relative_insets;
    w->border_in_layout = v->border_in_layout;
    w->float_ = (uint32_t)(v->float_) < 3u ? (v->float_) : 0;
    w->clear = (uint32_t)(v->clear) < 4u ? (v->clear) : 0;
    w->direction = (uint32_t)(v->direction) < 2u ? (v->direction) : 0;
}

static void from_Node(cuo_Node *o, const cuo_modding_types_node_t *w)
{
    o->display = w->display;
    o->position_type = w->position_type;
    o->overflow = w->overflow;
    o->flex_direction = w->flex_direction;
    o->justify_content = w->justify_content;
    o->align_items = w->align_items;
    from_Val(&o->width, &w->width);
    from_Val(&o->height, &w->height);
    from_Val(&o->min_width, &w->min_width);
    from_Val(&o->min_height, &w->min_height);
    from_Val(&o->max_width, &w->max_width);
    from_Val(&o->max_height, &w->max_height);
    from_Val(&o->left, &w->left);
    from_Val(&o->top, &w->top);
    from_Val(&o->right, &w->right);
    from_Val(&o->bottom, &w->bottom);
    from_UiRect(&o->padding, &w->padding);
    from_UiRect(&o->border, &w->border);
    from_Val(&o->gap, &w->gap);
    o->aspect_ratio = w->aspect_ratio;
    from_UiRect(&o->margin, &w->margin);
    o->flex_grow = NULL;
    if (w->flex_grow.is_some) {
        float *p0 = cuo_alloc(sizeof *p0);
        (*p0) = w->flex_grow.val;
        o->flex_grow = p0;
    }
    o->flex_shrink = NULL;
    if (w->flex_shrink.is_some) {
        float *p1 = cuo_alloc(sizeof *p1);
        (*p1) = w->flex_shrink.val;
        o->flex_shrink = p1;
    }
    from_Val(&o->flex_basis, &w->flex_basis);
    o->flex_wrap = w->flex_wrap;
    o->align_self = w->align_self;
    o->box_sizing = w->box_sizing;
    o->row_gap = NULL;
    if (w->row_gap.is_some) {
        cuo_Val *p2 = cuo_alloc(sizeof *p2);
        from_Val(&(*p2), &w->row_gap.val);
        o->row_gap = p2;
    }
    o->column_gap = NULL;
    if (w->column_gap.is_some) {
        cuo_Val *p3 = cuo_alloc(sizeof *p3);
        from_Val(&(*p3), &w->column_gap.val);
        o->column_gap = p3;
    }
    o->align_content = NULL;
    if (w->align_content.is_some) {
        cuo_AlignContent *p4 = cuo_alloc(sizeof *p4);
        (*p4) = w->align_content.val;
        o->align_content = p4;
    }
    o->justify_items = NULL;
    if (w->justify_items.is_some) {
        cuo_AlignItems *p5 = cuo_alloc(sizeof *p5);
        (*p5) = w->justify_items.val;
        o->justify_items = p5;
    }
    o->justify_self = w->justify_self;
    o->overflow_x = NULL;
    if (w->overflow_x.is_some) {
        cuo_Overflow *p6 = cuo_alloc(sizeof *p6);
        (*p6) = w->overflow_x.val;
        o->overflow_x = p6;
    }
    o->overflow_y = NULL;
    if (w->overflow_y.is_some) {
        cuo_Overflow *p7 = cuo_alloc(sizeof *p7);
        (*p7) = w->overflow_y.val;
        o->overflow_y = p7;
    }
    o->scrollbar_width = w->scrollbar_width;
    o->relative_insets = w->relative_insets;
    o->border_in_layout = w->border_in_layout;
    o->float_ = w->float_;
    o->clear = w->clear;
    o->direction = w->direction;
}

static void to_Text(cuo_modding_types_text_t *w, const cuo_Text *v)
{
    w->value = cuo__wstr_copy(v->value);
}

static void from_Text(cuo_Text *o, const cuo_modding_types_text_t *w)
{
    o->value = cuo_strndup((const char *)w->value.ptr, w->value.len);
}

static void to_TextFont(cuo_modding_types_text_font_t *w, const cuo_TextFont *v)
{
    w->font_id = v->font_id;
    w->size = v->size;
}

static void from_TextFont(cuo_TextFont *o, const cuo_modding_types_text_font_t *w)
{
    o->font_id = w->font_id;
    o->size = w->size;
}

static void to_Color(cuo_modding_types_color_t *w, const cuo_Color *v)
{
    w->r = v->r;
    w->g = v->g;
    w->b = v->b;
    w->a = v->a;
}

static void from_Color(cuo_Color *o, const cuo_modding_types_color_t *w)
{
    o->r = w->r;
    o->g = w->g;
    o->b = w->b;
    o->a = w->a;
    o->is_visible = o->a > 0;
}

static void to_TextColor(cuo_modding_types_text_color_t *w, const cuo_TextColor *v)
{
    to_Color(&w->value, &v->value);
}

static void from_TextColor(cuo_TextColor *o, const cuo_modding_types_text_color_t *w)
{
    from_Color(&o->value, &w->value);
}

static void to_BackgroundColor(cuo_modding_types_background_color_t *w, const cuo_BackgroundColor *v)
{
    to_Color(&w->value, &v->value);
}

static void from_BackgroundColor(cuo_BackgroundColor *o, const cuo_modding_types_background_color_t *w)
{
    from_Color(&o->value, &w->value);
}

static void to_BorderRadius(cuo_modding_types_border_radius_t *w, const cuo_BorderRadius *v)
{
    w->top_left = v->top_left;
    w->top_right = v->top_right;
    w->bottom_left = v->bottom_left;
    w->bottom_right = v->bottom_right;
}

static void from_BorderRadius(cuo_BorderRadius *o, const cuo_modding_types_border_radius_t *w)
{
    o->top_left = w->top_left;
    o->top_right = w->top_right;
    o->bottom_left = w->bottom_left;
    o->bottom_right = w->bottom_right;
}

static void to_ChildOf(cuo_modding_types_child_of_t *w, const cuo_ChildOf *v)
{
    w->parent = v->parent;
}

static void from_ChildOf(cuo_ChildOf *o, const cuo_modding_types_child_of_t *w)
{
    o->parent = w->parent;
}

static void to_GlobalZIndex(cuo_modding_types_global_z_index_t *w, const cuo_GlobalZIndex *v)
{
    w->value = v->value;
}

static void from_GlobalZIndex(cuo_GlobalZIndex *o, const cuo_modding_types_global_z_index_t *w)
{
    o->value = w->value;
}

static void to_Interaction(cuo_modding_types_interaction_t *w, const cuo_Interaction *v)
{
    w->state = (uint32_t)(v->state) < 3u ? (v->state) : 0;
}

static void from_Interaction(cuo_Interaction *o, const cuo_modding_types_interaction_t *w)
{
    o->state = w->state;
}

static void to_MouseInput(cuo_modding_types_mouse_input_t *w, const cuo_MouseInput *v)
{
    w->x = v->x;
    w->y = v->y;
    w->left = v->left;
    w->right = v->right;
    w->middle = v->middle;
    w->x1 = v->x1;
    w->x2 = v->x2;
    w->wheel = v->wheel;
    w->left_pressed = v->left_pressed;
    w->left_released = v->left_released;
    w->left_double = v->left_double;
    w->right_pressed = v->right_pressed;
    w->right_released = v->right_released;
    w->middle_pressed = v->middle_pressed;
    w->middle_released = v->middle_released;
    w->x1_pressed = v->x1_pressed;
    w->x2_pressed = v->x2_pressed;
}

static void from_MouseInput(cuo_MouseInput *o, const cuo_modding_types_mouse_input_t *w)
{
    o->x = w->x;
    o->y = w->y;
    o->left = w->left;
    o->right = w->right;
    o->middle = w->middle;
    o->x1 = w->x1;
    o->x2 = w->x2;
    o->wheel = w->wheel;
    o->left_pressed = w->left_pressed;
    o->left_released = w->left_released;
    o->left_double = w->left_double;
    o->right_pressed = w->right_pressed;
    o->right_released = w->right_released;
    o->middle_pressed = w->middle_pressed;
    o->middle_released = w->middle_released;
    o->x1_pressed = w->x1_pressed;
    o->x2_pressed = w->x2_pressed;
}

static void to_KeyMods(cuo_modding_types_key_mods_t *w, const cuo_KeyMods *v)
{
    w->ctrl = v->ctrl;
    w->shift = v->shift;
    w->alt = v->alt;
}

static void from_KeyMods(cuo_KeyMods *o, const cuo_modding_types_key_mods_t *w)
{
    o->ctrl = w->ctrl;
    o->shift = w->shift;
    o->alt = w->alt;
}

static void to_Key(cuo_modding_types_key_t *w, const cuo_Key *v)
{
    w->code = (uint32_t)(v->code) < 141u ? (v->code) : 0;
    w->name = cuo__wstr_copy(v->name);
    to_KeyMods(&w->mods, &v->mods);
}

static void from_Key(cuo_Key *o, const cuo_modding_types_key_t *w)
{
    o->code = w->code;
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    from_KeyMods(&o->mods, &w->mods);
}

static void to_KeyboardInput(cuo_modding_types_keyboard_input_t *w, const cuo_KeyboardInput *v)
{
    w->pressed.len = v->pressed.len;
    w->pressed.ptr = cuo_alloc((v->pressed.len ? v->pressed.len : 1) * sizeof *w->pressed.ptr);
    for (size_t i0 = 0; i0 < v->pressed.len; i0++) {
        to_Key(&w->pressed.ptr[i0], &v->pressed.items[i0]);
    }
    w->pressed_once.len = v->pressed_once.len;
    w->pressed_once.ptr = cuo_alloc((v->pressed_once.len ? v->pressed_once.len : 1) * sizeof *w->pressed_once.ptr);
    for (size_t i1 = 0; i1 < v->pressed_once.len; i1++) {
        to_Key(&w->pressed_once.ptr[i1], &v->pressed_once.items[i1]);
    }
    to_KeyMods(&w->mods, &v->mods);
}

static void from_KeyboardInput(cuo_KeyboardInput *o, const cuo_modding_types_keyboard_input_t *w)
{
    o->pressed.len = w->pressed.len;
    o->pressed.items = cuo_alloc((w->pressed.len ? w->pressed.len : 1) * sizeof *o->pressed.items);
    for (size_t i0 = 0; i0 < w->pressed.len; i0++) {
        from_Key(&o->pressed.items[i0], &w->pressed.ptr[i0]);
    }
    o->pressed_once.len = w->pressed_once.len;
    o->pressed_once.items = cuo_alloc((w->pressed_once.len ? w->pressed_once.len : 1) * sizeof *o->pressed_once.items);
    for (size_t i1 = 0; i1 < w->pressed_once.len; i1++) {
        from_Key(&o->pressed_once.items[i1], &w->pressed_once.ptr[i1]);
    }
    from_KeyMods(&o->mods, &w->mods);
}

static void to_ChatMessage(cuo_modding_types_chat_message_t *w, const cuo_ModChatMessage *v)
{
    w->serial = v->serial;
    w->text = cuo__wstr_copy(v->text);
    w->name = cuo__wstr_copy(v->name);
    w->hue = v->hue;
    w->font = v->font;
    w->is_unicode = v->is_unicode;
    w->message_type = v->message_type;
    w->time = v->time;
    w->kind = (uint32_t)(v->kind) < 2u ? (v->kind) : 0;
}

static void from_ChatMessage(cuo_ModChatMessage *o, const cuo_modding_types_chat_message_t *w)
{
    o->serial = w->serial;
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->hue = w->hue;
    o->font = w->font;
    o->is_unicode = w->is_unicode;
    o->message_type = w->message_type;
    o->time = w->time;
    o->kind = w->kind;
}

static void to_PromptOpenedEvent(cuo_modding_types_prompt_opened_event_t *w, const cuo_PromptOpenedEvent *v)
{
    w->serial = v->serial;
    w->prompt_id = v->prompt_id;
    w->unicode = v->unicode;
    w->text = cuo__wstr_copy(v->text);
}

static void from_PromptOpenedEvent(cuo_PromptOpenedEvent *o, const cuo_modding_types_prompt_opened_event_t *w)
{
    o->serial = w->serial;
    o->prompt_id = w->prompt_id;
    o->unicode = w->unicode;
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
}

static void to_Time(cuo_modding_types_time_t *w, const cuo_Time *v)
{
    w->total = v->total;
    w->frame = v->frame;
}

static void from_Time(cuo_Time *o, const cuo_modding_types_time_t *w)
{
    o->total = w->total;
    o->frame = w->frame;
}

static void to_EquipmentSlots(cuo_modding_types_equipment_slots_t *w, const cuo_EquipmentSlots *v)
{
    w->serials.len = v->serials.len;
    w->serials.ptr = cuo_alloc((v->serials.len ? v->serials.len : 1) * sizeof *w->serials.ptr);
    for (size_t i0 = 0; i0 < v->serials.len; i0++) {
        w->serials.ptr[i0] = v->serials.items[i0];
    }
}

static void from_EquipmentSlots(cuo_EquipmentSlots *o, const cuo_modding_types_equipment_slots_t *w)
{
    o->serials.len = w->serials.len;
    o->serials.items = cuo_alloc((w->serials.len ? w->serials.len : 1) * sizeof *o->serials.items);
    for (size_t i0 = 0; i0 < w->serials.len; i0++) {
        o->serials.items[i0] = w->serials.ptr[i0];
    }
}

static void to_Facing(cuo_modding_types_facing_t *w, const cuo_Facing *v)
{
    w->value = v->value;
}

static void from_Facing(cuo_Facing *o, const cuo_modding_types_facing_t *w)
{
    o->value = w->value;
}

static void to_OplLine(cuo_modding_types_opl_line_t *w, const cuo_OplLine *v)
{
    w->cliloc = v->cliloc;
    w->args = cuo__wstr_copy(v->args);
    w->text = cuo__wstr_copy(v->text);
}

static void from_OplLine(cuo_OplLine *o, const cuo_modding_types_opl_line_t *w)
{
    o->cliloc = w->cliloc;
    o->args = cuo_strndup((const char *)w->args.ptr, w->args.len);
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
}

static void to_EntityProperties(cuo_modding_types_entity_properties_t *w, const cuo_EntityProperties *v)
{
    w->serial = v->serial;
    w->revision = v->revision;
    w->name = cuo__wstr_copy(v->name);
    w->lines.len = v->lines.len;
    w->lines.ptr = cuo_alloc((v->lines.len ? v->lines.len : 1) * sizeof *w->lines.ptr);
    for (size_t i0 = 0; i0 < v->lines.len; i0++) {
        to_OplLine(&w->lines.ptr[i0], &v->lines.items[i0]);
    }
}

static void from_EntityProperties(cuo_EntityProperties *o, const cuo_modding_types_entity_properties_t *w)
{
    o->serial = w->serial;
    o->revision = w->revision;
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->lines.len = w->lines.len;
    o->lines.items = cuo_alloc((w->lines.len ? w->lines.len : 1) * sizeof *o->lines.items);
    for (size_t i0 = 0; i0 < w->lines.len; i0++) {
        from_OplLine(&o->lines.items[i0], &w->lines.ptr[i0]);
    }
}

static void to_ServerFlags(cuo_modding_types_server_flags_t *w, const cuo_ServerFlags *v)
{
    w->value = v->value;
}

static void from_ServerFlags(cuo_ServerFlags *o, const cuo_modding_types_server_flags_t *w)
{
    o->value = w->value;
}

static void to_ContainerSlotPosition(cuo_modding_types_container_slot_position_t *w, const cuo_ContainerSlotPosition *v)
{
    w->x = v->x;
    w->y = v->y;
    w->grid_index = v->grid_index;
}

static void from_ContainerSlotPosition(cuo_ContainerSlotPosition *o, const cuo_modding_types_container_slot_position_t *w)
{
    o->x = w->x;
    o->y = w->y;
    o->grid_index = w->grid_index;
}

static void to_GameContext(cuo_modding_types_game_context_t *w, const cuo_GameContext *v)
{
    w->player_serial = v->player_serial;
    w->player_name = cuo__wstr_copy(v->player_name);
    w->map = v->map;
    w->season = v->season;
    w->client_version = v->client_version;
    w->use_old_status_gump = v->use_old_status_gump;
    w->shard_id = v->shard_id;
    w->shard_name = cuo__wstr_copy(v->shard_name);
    w->shard_rules = cuo__wstr_copy(v->shard_rules);
}

static void from_GameContext(cuo_GameContext *o, const cuo_modding_types_game_context_t *w)
{
    o->player_serial = w->player_serial;
    o->player_name = cuo_strndup((const char *)w->player_name.ptr, w->player_name.len);
    o->map = w->map;
    o->season = w->season;
    o->client_version = w->client_version;
    o->use_old_status_gump = w->use_old_status_gump;
    o->shard_id = w->shard_id;
    o->shard_name = cuo_strndup((const char *)w->shard_name.ptr, w->shard_name.len);
    o->shard_rules = cuo_strndup((const char *)w->shard_rules.ptr, w->shard_rules.len);
}

static void to_GameSettings(cuo_modding_types_game_settings_t *w, const cuo_GameSettings *v)
{
    w->grid_loot_type = v->grid_loot_type;
    w->skip_empty_corpse = v->skip_empty_corpse;
    w->auto_open_corpses = v->auto_open_corpses;
    w->auto_open_corpse_range = v->auto_open_corpse_range;
    w->corpse_open_options = v->corpse_open_options;
    w->double_click_to_loot_inside_containers = v->double_click_to_loot_inside_containers;
    w->hold_shift_to_split_stack = v->hold_shift_to_split_stack;
    w->relative_drag_and_drop_items = v->relative_drag_and_drop_items;
    w->speech_hue = v->speech_hue;
    w->always_run = v->always_run;
    w->highlight_game_objects = v->highlight_game_objects;
}

static void from_GameSettings(cuo_GameSettings *o, const cuo_modding_types_game_settings_t *w)
{
    o->grid_loot_type = w->grid_loot_type;
    o->skip_empty_corpse = w->skip_empty_corpse;
    o->auto_open_corpses = w->auto_open_corpses;
    o->auto_open_corpse_range = w->auto_open_corpse_range;
    o->corpse_open_options = w->corpse_open_options;
    o->double_click_to_loot_inside_containers = w->double_click_to_loot_inside_containers;
    o->hold_shift_to_split_stack = w->hold_shift_to_split_stack;
    o->relative_drag_and_drop_items = w->relative_drag_and_drop_items;
    o->speech_hue = w->speech_hue;
    o->always_run = w->always_run;
    o->highlight_game_objects = w->highlight_game_objects;
}

static void to_GameState(cuo_modding_types_game_state_t *w, const cuo_GameState *v)
{
    w->current = (uint32_t)(v->current) < 7u ? (v->current) : 0;
}

static void from_GameState(cuo_GameState *o, const cuo_modding_types_game_state_t *w)
{
    o->current = w->current;
}

static void to_ContainerWindow(cuo_modding_types_container_window_t *w, const cuo_ContainerWindow *v)
{
    w->serial = v->serial;
}

static void from_ContainerWindow(cuo_ContainerWindow *o, const cuo_modding_types_container_window_t *w)
{
    o->serial = w->serial;
}

static void to_ContainerEvent(cuo_modding_types_container_event_t *w, const cuo_ContainerEvent *v)
{
    w->serial = v->serial;
    w->opened = v->opened;
    w->graphic = v->graphic;
    w->user_initiated = v->user_initiated;
}

static void from_ContainerEvent(cuo_ContainerEvent *o, const cuo_modding_types_container_event_t *w)
{
    o->serial = w->serial;
    o->opened = w->opened;
    o->graphic = w->graphic;
    o->user_initiated = w->user_initiated;
}

static void to_ContainerPosition(cuo_modding_types_container_position_t *w, const cuo_ContainerPosition *v)
{
    w->serial = v->serial;
    w->x = v->x;
    w->y = v->y;
}

static void from_ContainerPosition(cuo_ContainerPosition *o, const cuo_modding_types_container_position_t *w)
{
    o->serial = w->serial;
    o->x = w->x;
    o->y = w->y;
}

static void to_ContainerPositions(cuo_modding_types_container_positions_t *w, const cuo_ContainerPositions *v)
{
    w->saved.len = v->saved.len;
    w->saved.ptr = cuo_alloc((v->saved.len ? v->saved.len : 1) * sizeof *w->saved.ptr);
    for (size_t i0 = 0; i0 < v->saved.len; i0++) {
        to_ContainerPosition(&w->saved.ptr[i0], &v->saved.items[i0]);
    }
}

static void from_ContainerPositions(cuo_ContainerPositions *o, const cuo_modding_types_container_positions_t *w)
{
    o->saved.len = w->saved.len;
    o->saved.items = cuo_alloc((w->saved.len ? w->saved.len : 1) * sizeof *o->saved.items);
    for (size_t i0 = 0; i0 < w->saved.len; i0++) {
        from_ContainerPosition(&o->saved.items[i0], &w->saved.ptr[i0]);
    }
}

static void to_ContainerSlotEvent(cuo_modding_types_container_slot_event_t *w, const cuo_ContainerSlotEvent *v)
{
    w->action = (uint32_t)(v->action) < 2u ? (v->action) : 0;
    w->container_serial = v->container_serial;
    w->item_serial = v->item_serial;
    w->graphic = v->graphic;
    w->hue = v->hue;
    w->x = v->x;
    w->y = v->y;
    w->amount = v->amount;
}

static void from_ContainerSlotEvent(cuo_ContainerSlotEvent *o, const cuo_modding_types_container_slot_event_t *w)
{
    o->action = w->action;
    o->container_serial = w->container_serial;
    o->item_serial = w->item_serial;
    o->graphic = w->graphic;
    o->hue = w->hue;
    o->x = w->x;
    o->y = w->y;
    o->amount = w->amount;
}

static void to_ContainerGumpTag(cuo_modding_types_container_gump_tag_t *w, const cuo_ContainerGumpTag *v)
{
    w->graphic = v->graphic;
    w->original_graphic = v->original_graphic;
    w->scale = v->scale;
    w->bounds_x = v->bounds_x;
    w->bounds_y = v->bounds_y;
    w->bounds_w = v->bounds_w;
    w->bounds_h = v->bounds_h;
}

static void from_ContainerGumpTag(cuo_ContainerGumpTag *o, const cuo_modding_types_container_gump_tag_t *w)
{
    o->graphic = w->graphic;
    o->original_graphic = w->original_graphic;
    o->scale = w->scale;
    o->bounds_x = w->bounds_x;
    o->bounds_y = w->bounds_y;
    o->bounds_w = w->bounds_w;
    o->bounds_h = w->bounds_h;
}

static void to_ContextMenuEntry(cuo_modding_types_context_menu_entry_t *w, const cuo_ContextMenuEntry *v)
{
    w->index = v->index;
    w->cliloc = v->cliloc;
    w->text = cuo__wstr_copy(v->text);
    w->flags = v->flags;
    w->hue = v->hue;
}

static void from_ContextMenuEntry(cuo_ContextMenuEntry *o, const cuo_modding_types_context_menu_entry_t *w)
{
    o->index = w->index;
    o->cliloc = w->cliloc;
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
    o->flags = w->flags;
    o->hue = w->hue;
}

static void to_ContextMenuEvent(cuo_modding_types_context_menu_event_t *w, const cuo_ContextMenuEvent *v)
{
    w->serial = v->serial;
    w->entries.len = v->entries.len;
    w->entries.ptr = cuo_alloc((v->entries.len ? v->entries.len : 1) * sizeof *w->entries.ptr);
    for (size_t i0 = 0; i0 < v->entries.len; i0++) {
        to_ContextMenuEntry(&w->entries.ptr[i0], &v->entries.items[i0]);
    }
}

static void from_ContextMenuEvent(cuo_ContextMenuEvent *o, const cuo_modding_types_context_menu_event_t *w)
{
    o->serial = w->serial;
    o->entries.len = w->entries.len;
    o->entries.items = cuo_alloc((w->entries.len ? w->entries.len : 1) * sizeof *o->entries.items);
    for (size_t i0 = 0; i0 < w->entries.len; i0++) {
        from_ContextMenuEntry(&o->entries.items[i0], &w->entries.ptr[i0]);
    }
}

static void to_GridContainerWindow(cuo_modding_types_grid_container_window_t *w, const cuo_GridContainerWindow *v)
{
    w->serial = v->serial;
}

static void from_GridContainerWindow(cuo_GridContainerWindow *o, const cuo_modding_types_grid_container_window_t *w)
{
    o->serial = w->serial;
}

static void to_GridLootWindow(cuo_modding_types_grid_loot_window_t *w, const cuo_GridLootWindow *v)
{
    w->corpse_serial = v->corpse_serial;
    w->corpse_entity = v->corpse_entity;
    w->content_sig = v->content_sig;
}

static void from_GridLootWindow(cuo_GridLootWindow *o, const cuo_modding_types_grid_loot_window_t *w)
{
    o->corpse_serial = w->corpse_serial;
    o->corpse_entity = w->corpse_entity;
    o->content_sig = w->content_sig;
}

static void to_HealthBarWindow(cuo_modding_types_health_bar_window_t *w, const cuo_HealthBarWindow *v)
{
    w->serial = v->serial;
    w->is_player = v->is_player;
    w->out_of_range = v->out_of_range;
    w->hp_requested = v->hp_requested;
    w->was_dead = v->was_dead;
    w->in_party = v->in_party;
    w->name_editable = v->name_editable;
}

static void from_HealthBarWindow(cuo_HealthBarWindow *o, const cuo_modding_types_health_bar_window_t *w)
{
    o->serial = w->serial;
    o->is_player = w->is_player;
    o->out_of_range = w->out_of_range;
    o->hp_requested = w->hp_requested;
    o->was_dead = w->was_dead;
    o->in_party = w->in_party;
    o->name_editable = w->name_editable;
}

static void to_ServerGumpButton(cuo_modding_types_server_gump_button_t *w, const cuo_ServerGumpButton *v)
{
    w->id = v->id;
    w->x = v->x;
    w->y = v->y;
    w->w = v->w;
    w->h = v->h;
}

static void from_ServerGumpButton(cuo_ServerGumpButton *o, const cuo_modding_types_server_gump_button_t *w)
{
    o->id = w->id;
    o->x = w->x;
    o->y = w->y;
    o->w = w->w;
    o->h = w->h;
}

static void to_ServerGumpTextEntry(cuo_modding_types_server_gump_text_entry_t *w, const cuo_ServerGumpTextEntry *v)
{
    w->id = v->id;
    w->text = cuo__wstr_copy(v->text);
}

static void from_ServerGumpTextEntry(cuo_ServerGumpTextEntry *o, const cuo_modding_types_server_gump_text_entry_t *w)
{
    o->id = w->id;
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
}

static void to_ServerGumpSwitch(cuo_modding_types_server_gump_switch_t *w, const cuo_ServerGumpSwitch *v)
{
    w->id = v->id;
    w->checked = v->checked;
    w->is_radio = v->is_radio;
    w->group = v->group;
}

static void from_ServerGumpSwitch(cuo_ServerGumpSwitch *o, const cuo_modding_types_server_gump_switch_t *w)
{
    o->id = w->id;
    o->checked = w->checked;
    o->is_radio = w->is_radio;
    o->group = w->group;
}

static void to_ServerGump(cuo_modding_types_server_gump_t *w, const cuo_ServerGump *v)
{
    w->serial = v->serial;
    w->gump_id = v->gump_id;
    w->page = v->page;
    w->x = v->x;
    w->y = v->y;
    w->layout.len = v->layout.len;
    w->layout.ptr = cuo_alloc((v->layout.len ? v->layout.len : 1) * sizeof *w->layout.ptr);
    for (size_t i0 = 0; i0 < v->layout.len; i0++) {
        w->layout.ptr[i0] = cuo__wstr_copy(v->layout.items[i0]);
    }
    w->texts.len = v->texts.len;
    w->texts.ptr = cuo_alloc((v->texts.len ? v->texts.len : 1) * sizeof *w->texts.ptr);
    for (size_t i1 = 0; i1 < v->texts.len; i1++) {
        w->texts.ptr[i1] = cuo__wstr_copy(v->texts.items[i1]);
    }
    w->buttons.len = v->buttons.len;
    w->buttons.ptr = cuo_alloc((v->buttons.len ? v->buttons.len : 1) * sizeof *w->buttons.ptr);
    for (size_t i2 = 0; i2 < v->buttons.len; i2++) {
        to_ServerGumpButton(&w->buttons.ptr[i2], &v->buttons.items[i2]);
    }
    w->text_entries.len = v->text_entries.len;
    w->text_entries.ptr = cuo_alloc((v->text_entries.len ? v->text_entries.len : 1) * sizeof *w->text_entries.ptr);
    for (size_t i3 = 0; i3 < v->text_entries.len; i3++) {
        to_ServerGumpTextEntry(&w->text_entries.ptr[i3], &v->text_entries.items[i3]);
    }
    w->switches.len = v->switches.len;
    w->switches.ptr = cuo_alloc((v->switches.len ? v->switches.len : 1) * sizeof *w->switches.ptr);
    for (size_t i4 = 0; i4 < v->switches.len; i4++) {
        to_ServerGumpSwitch(&w->switches.ptr[i4], &v->switches.items[i4]);
    }
}

static void from_ServerGump(cuo_ServerGump *o, const cuo_modding_types_server_gump_t *w)
{
    o->serial = w->serial;
    o->gump_id = w->gump_id;
    o->page = w->page;
    o->x = w->x;
    o->y = w->y;
    o->layout.len = w->layout.len;
    o->layout.items = cuo_alloc((w->layout.len ? w->layout.len : 1) * sizeof *o->layout.items);
    for (size_t i0 = 0; i0 < w->layout.len; i0++) {
        o->layout.items[i0] = cuo_strndup((const char *)w->layout.ptr[i0].ptr, w->layout.ptr[i0].len);
    }
    o->texts.len = w->texts.len;
    o->texts.items = cuo_alloc((w->texts.len ? w->texts.len : 1) * sizeof *o->texts.items);
    for (size_t i1 = 0; i1 < w->texts.len; i1++) {
        o->texts.items[i1] = cuo_strndup((const char *)w->texts.ptr[i1].ptr, w->texts.ptr[i1].len);
    }
    o->buttons.len = w->buttons.len;
    o->buttons.items = cuo_alloc((w->buttons.len ? w->buttons.len : 1) * sizeof *o->buttons.items);
    for (size_t i2 = 0; i2 < w->buttons.len; i2++) {
        from_ServerGumpButton(&o->buttons.items[i2], &w->buttons.ptr[i2]);
    }
    o->text_entries.len = w->text_entries.len;
    o->text_entries.items = cuo_alloc((w->text_entries.len ? w->text_entries.len : 1) * sizeof *o->text_entries.items);
    for (size_t i3 = 0; i3 < w->text_entries.len; i3++) {
        from_ServerGumpTextEntry(&o->text_entries.items[i3], &w->text_entries.ptr[i3]);
    }
    o->switches.len = w->switches.len;
    o->switches.items = cuo_alloc((w->switches.len ? w->switches.len : 1) * sizeof *o->switches.items);
    for (size_t i4 = 0; i4 < w->switches.len; i4++) {
        from_ServerGumpSwitch(&o->switches.items[i4], &w->switches.ptr[i4]);
    }
}

static void to_InputConsume(cuo_modding_types_input_consume_t *w, const cuo_ModInputConsume *v)
{
    w->mouse = v->mouse;
    w->key = (uint32_t)(v->key) < 141u ? (v->key) : 0;
}

static void from_InputConsume(cuo_ModInputConsume *o, const cuo_modding_types_input_consume_t *w)
{
    o->mouse = w->mouse;
    o->key = w->key;
}

static void to_HostHotkey(cuo_modding_types_host_hotkey_t *w, const cuo_HostHotkey *v)
{
    to_Key(&w->key, &v->key);
    w->action = cuo__wstr_copy(v->action);
}

static void from_HostHotkey(cuo_HostHotkey *o, const cuo_modding_types_host_hotkey_t *w)
{
    from_Key(&o->key, &w->key);
    o->action = cuo_strndup((const char *)w->action.ptr, w->action.len);
}

static void to_HostHotkeys(cuo_modding_types_host_hotkeys_t *w, const cuo_HostHotkeys *v)
{
    w->hotkeys.len = v->hotkeys.len;
    w->hotkeys.ptr = cuo_alloc((v->hotkeys.len ? v->hotkeys.len : 1) * sizeof *w->hotkeys.ptr);
    for (size_t i0 = 0; i0 < v->hotkeys.len; i0++) {
        to_HostHotkey(&w->hotkeys.ptr[i0], &v->hotkeys.items[i0]);
    }
}

static void from_HostHotkeys(cuo_HostHotkeys *o, const cuo_modding_types_host_hotkeys_t *w)
{
    o->hotkeys.len = w->hotkeys.len;
    o->hotkeys.items = cuo_alloc((w->hotkeys.len ? w->hotkeys.len : 1) * sizeof *o->hotkeys.items);
    for (size_t i0 = 0; i0 < w->hotkeys.len; i0++) {
        from_HostHotkey(&o->hotkeys.items[i0], &w->hotkeys.ptr[i0]);
    }
}

static void to_ModHotkeyFired(cuo_modding_types_mod_hotkey_fired_t *w, const cuo_ModHotkeyFired *v)
{
    w->name = cuo__wstr_copy(v->name);
    to_Key(&w->key, &v->key);
    w->mouse = v->mouse;
    w->from_mod = v->from_mod;
}

static void from_ModHotkeyFired(cuo_ModHotkeyFired *o, const cuo_modding_types_mod_hotkey_fired_t *w)
{
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    from_Key(&o->key, &w->key);
    o->mouse = w->mouse;
    o->from_mod = w->from_mod;
}

static void to_ModHotkeyBinding(cuo_modding_types_mod_hotkey_binding_t *w, const cuo_ModHotkeyBinding *v)
{
    w->name = cuo__wstr_copy(v->name);
    to_Key(&w->key, &v->key);
    w->mouse = v->mouse;
    w->consume = v->consume;
}

static void from_ModHotkeyBinding(cuo_ModHotkeyBinding *o, const cuo_modding_types_mod_hotkey_binding_t *w)
{
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    from_Key(&o->key, &w->key);
    o->mouse = w->mouse;
    o->consume = w->consume;
}

static void to_ModHotkeyBindings(cuo_modding_types_mod_hotkey_bindings_t *w, const cuo_ModHotkeyBindings *v)
{
    w->bindings.len = v->bindings.len;
    w->bindings.ptr = cuo_alloc((v->bindings.len ? v->bindings.len : 1) * sizeof *w->bindings.ptr);
    for (size_t i0 = 0; i0 < v->bindings.len; i0++) {
        to_ModHotkeyBinding(&w->bindings.ptr[i0], &v->bindings.items[i0]);
    }
    w->consume_keys = v->consume_keys;
}

static void from_ModHotkeyBindings(cuo_ModHotkeyBindings *o, const cuo_modding_types_mod_hotkey_bindings_t *w)
{
    o->bindings.len = w->bindings.len;
    o->bindings.items = cuo_alloc((w->bindings.len ? w->bindings.len : 1) * sizeof *o->bindings.items);
    for (size_t i0 = 0; i0 < w->bindings.len; i0++) {
        from_ModHotkeyBinding(&o->bindings.items[i0], &w->bindings.ptr[i0]);
    }
    o->consume_keys = w->consume_keys;
}

static void to_WorldSingleClick(cuo_modding_types_world_single_click_t *w, const cuo_WorldSingleClick *v)
{
    w->serial = v->serial;
    w->at_ms = v->at_ms;
}

static void from_WorldSingleClick(cuo_WorldSingleClick *o, const cuo_modding_types_world_single_click_t *w)
{
    o->serial = w->serial;
    o->at_ms = w->at_ms;
}

static void to_ItemDropSent(cuo_modding_types_item_drop_sent_t *w, const cuo_ItemDropSent *v)
{
    w->serial = v->serial;
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
    w->container = v->container;
}

static void from_ItemDropSent(cuo_ItemDropSent *o, const cuo_modding_types_item_drop_sent_t *w)
{
    o->serial = w->serial;
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
    o->container = w->container;
}

static void to_ItemMoveResult(cuo_modding_types_item_move_result_t *w, const cuo_ItemMoveResult *v)
{
    w->result = (uint32_t)(v->result) < 3u ? (v->result) : 0;
    w->code = v->code;
}

static void from_ItemMoveResult(cuo_ItemMoveResult *o, const cuo_modding_types_item_move_result_t *w)
{
    o->result = w->result;
    o->code = w->code;
}

static void to_ModOption(cuo_modding_types_mod_option_t *w, const cuo_ModOption *v)
{
    w->key = cuo__wstr_copy(v->key);
    w->label = cuo__wstr_copy(v->label);
    w->group = cuo__wstr_copy(v->group);
    w->keywords = cuo__wstr_copy(v->keywords);
    w->kind = (uint32_t)(v->kind) < 4u ? (v->kind) : 0;
    w->min = v->min;
    w->max = v->max;
    w->step = v->step;
    w->default_ = v->default_;
    w->choices.len = v->choices.len;
    w->choices.ptr = cuo_alloc((v->choices.len ? v->choices.len : 1) * sizeof *w->choices.ptr);
    for (size_t i0 = 0; i0 < v->choices.len; i0++) {
        w->choices.ptr[i0] = cuo__wstr_copy(v->choices.items[i0]);
    }
}

static void from_ModOption(cuo_ModOption *o, const cuo_modding_types_mod_option_t *w)
{
    o->key = cuo_strndup((const char *)w->key.ptr, w->key.len);
    o->label = cuo_strndup((const char *)w->label.ptr, w->label.len);
    o->group = cuo_strndup((const char *)w->group.ptr, w->group.len);
    o->keywords = cuo_strndup((const char *)w->keywords.ptr, w->keywords.len);
    o->kind = w->kind;
    o->min = w->min;
    o->max = w->max;
    o->step = w->step;
    o->default_ = w->default_;
    o->choices.len = w->choices.len;
    o->choices.items = cuo_alloc((w->choices.len ? w->choices.len : 1) * sizeof *o->choices.items);
    for (size_t i0 = 0; i0 < w->choices.len; i0++) {
        o->choices.items[i0] = cuo_strndup((const char *)w->choices.ptr[i0].ptr, w->choices.ptr[i0].len);
    }
}

static void to_ModOptionsSchema(cuo_modding_types_mod_options_schema_t *w, const cuo_ModOptionsSchema *v)
{
    w->options.len = v->options.len;
    w->options.ptr = cuo_alloc((v->options.len ? v->options.len : 1) * sizeof *w->options.ptr);
    for (size_t i0 = 0; i0 < v->options.len; i0++) {
        to_ModOption(&w->options.ptr[i0], &v->options.items[i0]);
    }
}

static void from_ModOptionsSchema(cuo_ModOptionsSchema *o, const cuo_modding_types_mod_options_schema_t *w)
{
    o->options.len = w->options.len;
    o->options.items = cuo_alloc((w->options.len ? w->options.len : 1) * sizeof *o->options.items);
    for (size_t i0 = 0; i0 < w->options.len; i0++) {
        from_ModOption(&o->options.items[i0], &w->options.ptr[i0]);
    }
}

static void to_ModOptionValue(cuo_modding_types_mod_option_value_t *w, const cuo_ModOptionValue *v)
{
    w->key = cuo__wstr_copy(v->key);
    w->value = v->value;
}

static void from_ModOptionValue(cuo_ModOptionValue *o, const cuo_modding_types_mod_option_value_t *w)
{
    o->key = cuo_strndup((const char *)w->key.ptr, w->key.len);
    o->value = w->value;
}

static void to_ModOptionsValues(cuo_modding_types_mod_options_values_t *w, const cuo_ModOptionsValues *v)
{
    w->values.len = v->values.len;
    w->values.ptr = cuo_alloc((v->values.len ? v->values.len : 1) * sizeof *w->values.ptr);
    for (size_t i0 = 0; i0 < v->values.len; i0++) {
        to_ModOptionValue(&w->values.ptr[i0], &v->values.items[i0]);
    }
}

static void from_ModOptionsValues(cuo_ModOptionsValues *o, const cuo_modding_types_mod_options_values_t *w)
{
    o->values.len = w->values.len;
    o->values.items = cuo_alloc((w->values.len ? w->values.len : 1) * sizeof *o->values.items);
    for (size_t i0 = 0; i0 < w->values.len; i0++) {
        from_ModOptionValue(&o->values.items[i0], &w->values.ptr[i0]);
    }
}

static void to_PlayerBuff(cuo_modding_types_player_buff_t *w, const cuo_PlayerBuff *v)
{
    w->type = v->type;
    w->graphic = v->graphic;
    w->expires_at = v->expires_at;
    w->text = cuo__wstr_copy(v->text);
}

static void from_PlayerBuff(cuo_PlayerBuff *o, const cuo_modding_types_player_buff_t *w)
{
    o->type = w->type;
    o->graphic = w->graphic;
    o->expires_at = w->expires_at;
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
}

static void to_PlayerBuffs(cuo_modding_types_player_buffs_t *w, const cuo_PlayerBuffs *v)
{
    w->buffs.len = v->buffs.len;
    w->buffs.ptr = cuo_alloc((v->buffs.len ? v->buffs.len : 1) * sizeof *w->buffs.ptr);
    for (size_t i0 = 0; i0 < v->buffs.len; i0++) {
        to_PlayerBuff(&w->buffs.ptr[i0], &v->buffs.items[i0]);
    }
}

static void from_PlayerBuffs(cuo_PlayerBuffs *o, const cuo_modding_types_player_buffs_t *w)
{
    o->buffs.len = w->buffs.len;
    o->buffs.items = cuo_alloc((w->buffs.len ? w->buffs.len : 1) * sizeof *o->buffs.items);
    for (size_t i0 = 0; i0 < w->buffs.len; i0++) {
        from_PlayerBuff(&o->buffs.items[i0], &w->buffs.ptr[i0]);
    }
}

static void to_Vector2(cuo_modding_types_vector2_t *w, const cuo_Vector2 *v)
{
    w->x = v->x;
    w->y = v->y;
}

static void from_Vector2(cuo_Vector2 *o, const cuo_modding_types_vector2_t *w)
{
    o->x = w->x;
    o->y = w->y;
}

static void to_GrabbedItem(cuo_modding_types_grabbed_item_t *w, const cuo_GrabbedItem *v)
{
    w->is_active = v->is_active;
    w->serial = v->serial;
    w->graphic = v->graphic;
    w->hue = v->hue;
    w->amount = v->amount;
    w->source_ui_entity = v->source_ui_entity;
    w->original_graphic = v->original_graphic;
    w->original_hue = v->original_hue;
    w->original_amount = v->original_amount;
    w->original_x = v->original_x;
    w->original_y = v->original_y;
    w->original_z = v->original_z;
    w->original_container = v->original_container;
    w->original_grid_index = v->original_grid_index;
    w->original_from_slot = v->original_from_slot;
    w->original_layer = (uint32_t)(v->original_layer) < 30u ? (v->original_layer) : 0;
    w->pending_drop = v->pending_drop;
    w->drop_target_serial = v->drop_target_serial;
    w->failed_drop = v->failed_drop;
    to_Vector2(&w->mouse_offset, &v->mouse_offset);
}

static void from_GrabbedItem(cuo_GrabbedItem *o, const cuo_modding_types_grabbed_item_t *w)
{
    o->is_active = w->is_active;
    o->serial = w->serial;
    o->graphic = w->graphic;
    o->hue = w->hue;
    o->amount = w->amount;
    o->source_ui_entity = w->source_ui_entity;
    o->original_graphic = w->original_graphic;
    o->original_hue = w->original_hue;
    o->original_amount = w->original_amount;
    o->original_x = w->original_x;
    o->original_y = w->original_y;
    o->original_z = w->original_z;
    o->original_container = w->original_container;
    o->original_grid_index = w->original_grid_index;
    o->original_from_slot = w->original_from_slot;
    o->original_layer = w->original_layer;
    o->pending_drop = w->pending_drop;
    o->drop_target_serial = w->drop_target_serial;
    o->failed_drop = w->failed_drop;
    from_Vector2(&o->mouse_offset, &w->mouse_offset);
}

static void to_PlayerSkill(cuo_modding_types_player_skill_t *w, const cuo_PlayerSkill *v)
{
    w->index = v->index;
    w->value = v->value;
    w->base = v->base;
    w->cap = v->cap;
    w->lock = (uint32_t)(v->lock) < 3u ? (v->lock) : 0;
}

static void from_PlayerSkill(cuo_PlayerSkill *o, const cuo_modding_types_player_skill_t *w)
{
    o->index = w->index;
    o->value = w->value;
    o->base = w->base;
    o->cap = w->cap;
    o->lock = w->lock;
}

static void to_PlayerSkills(cuo_modding_types_player_skills_t *w, const cuo_PlayerSkills *v)
{
    w->has_data = v->has_data;
    w->skills.len = v->skills.len;
    w->skills.ptr = cuo_alloc((v->skills.len ? v->skills.len : 1) * sizeof *w->skills.ptr);
    for (size_t i0 = 0; i0 < v->skills.len; i0++) {
        to_PlayerSkill(&w->skills.ptr[i0], &v->skills.items[i0]);
    }
}

static void from_PlayerSkills(cuo_PlayerSkills *o, const cuo_modding_types_player_skills_t *w)
{
    o->has_data = w->has_data;
    o->skills.len = w->skills.len;
    o->skills.items = cuo_alloc((w->skills.len ? w->skills.len : 1) * sizeof *o->skills.items);
    for (size_t i0 = 0; i0 < w->skills.len; i0++) {
        from_PlayerSkill(&o->skills.items[i0], &w->skills.ptr[i0]);
    }
}

static void to_StatLocks(cuo_modding_types_stat_locks_t *w, const cuo_StatLocks *v)
{
    w->str = (uint32_t)(v->str) < 3u ? (v->str) : 0;
    w->dex = (uint32_t)(v->dex) < 3u ? (v->dex) : 0;
    w->int_ = (uint32_t)(v->int_) < 3u ? (v->int_) : 0;
}

static void from_StatLocks(cuo_StatLocks *o, const cuo_modding_types_stat_locks_t *w)
{
    o->str = w->str;
    o->dex = w->dex;
    o->int_ = w->int_;
}

static void to_LocalTargetResultEvent(cuo_modding_types_local_target_result_event_t *w, const cuo_LocalTargetResultEvent *v)
{
    w->entity = v->entity;
    w->serial = v->serial;
    w->graphic = v->graphic;
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
    w->cancelled = v->cancelled;
}

static void from_LocalTargetResultEvent(cuo_LocalTargetResultEvent *o, const cuo_modding_types_local_target_result_event_t *w)
{
    o->entity = w->entity;
    o->serial = w->serial;
    o->graphic = w->graphic;
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
    o->cancelled = w->cancelled;
}

static void to_TargetingState(cuo_modding_types_targeting_state_t *w, const cuo_TargetingState *v)
{
    w->is_targeting = v->is_targeting;
    w->mode = (uint32_t)(v->mode) < 3u ? (v->mode) : 0;
    w->local = v->local;
    w->cursor_id = v->cursor_id;
    w->cursor_type = (uint32_t)(v->cursor_type) < 4u ? (v->cursor_type) : 0;
    w->just_targeted = v->just_targeted;
    w->multi_id = v->multi_id;
    w->multi_offset_x = v->multi_offset_x;
    w->multi_offset_y = v->multi_offset_y;
    w->multi_offset_z = v->multi_offset_z;
    w->multi_hue = v->multi_hue;
    w->preview_built_id = v->preview_built_id;
    w->has_local_result = v->has_local_result;
    w->local_serial = v->local_serial;
    w->local_graphic = v->local_graphic;
    w->local_x = v->local_x;
    w->local_y = v->local_y;
    w->local_z = v->local_z;
    w->local_cancelled = v->local_cancelled;
}

static void from_TargetingState(cuo_TargetingState *o, const cuo_modding_types_targeting_state_t *w)
{
    o->is_targeting = w->is_targeting;
    o->mode = w->mode;
    o->local = w->local;
    o->cursor_id = w->cursor_id;
    o->cursor_type = w->cursor_type;
    o->just_targeted = w->just_targeted;
    o->multi_id = w->multi_id;
    o->multi_offset_x = w->multi_offset_x;
    o->multi_offset_y = w->multi_offset_y;
    o->multi_offset_z = w->multi_offset_z;
    o->multi_hue = w->multi_hue;
    o->preview_built_id = w->preview_built_id;
    o->has_local_result = w->has_local_result;
    o->local_serial = w->local_serial;
    o->local_graphic = w->local_graphic;
    o->local_x = w->local_x;
    o->local_y = w->local_y;
    o->local_z = w->local_z;
    o->local_cancelled = w->local_cancelled;
}

static void to_UiAnchorable(cuo_modding_types_ui_anchorable_t *w, const cuo_UiAnchorable *v)
{
    w->kind = v->kind;
}

static void from_UiAnchorable(cuo_UiAnchorable *o, const cuo_modding_types_ui_anchorable_t *w)
{
    o->kind = w->kind;
}

static void to_BorderColor(cuo_modding_types_border_color_t *w, const cuo_BorderColor *v)
{
    w->r = v->r;
    w->g = v->g;
    w->b = v->b;
    w->a = v->a;
}

static void from_BorderColor(cuo_BorderColor *o, const cuo_modding_types_border_color_t *w)
{
    o->r = w->r;
    o->g = w->g;
    o->b = w->b;
    o->a = w->a;
}

static void to_UoButton(cuo_modding_types_uo_button_t *w, const cuo_UOButton *v)
{
    w->normal = v->normal;
    w->pressed = v->pressed;
    w->over = v->over;
}

static void from_UoButton(cuo_UOButton *o, const cuo_modding_types_uo_button_t *w)
{
    o->normal = w->normal;
    o->pressed = w->pressed;
    o->over = w->over;
}

static void to_ComputedNode(cuo_modding_types_computed_node_t *w, const cuo_ComputedNode *v)
{
    to_Vector2(&w->size, &v->size);
    to_Vector2(&w->position, &v->position);
    w->layout_id = v->layout_id;
    w->paint_order = v->paint_order;
}

static void from_ComputedNode(cuo_ComputedNode *o, const cuo_modding_types_computed_node_t *w)
{
    from_Vector2(&o->size, &w->size);
    from_Vector2(&o->position, &w->position);
    o->layout_id = w->layout_id;
    o->paint_order = w->paint_order;
}

static void to_Vector3(cuo_modding_types_vector3_t *w, const cuo_Vector3 *v)
{
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
}

static void from_Vector3(cuo_Vector3 *o, const cuo_modding_types_vector3_t *w)
{
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
}

static void to_ContainerItemUi(cuo_modding_types_container_item_ui_t *w, const cuo_ContainerItemUI *v)
{
    w->container = v->container;
    w->serial = v->serial;
    to_Vector3(&w->original_hue, &v->original_hue);
    to_Vector3(&w->hover_hue, &v->hover_hue);
}

static void from_ContainerItemUi(cuo_ContainerItemUI *o, const cuo_modding_types_container_item_ui_t *w)
{
    o->container = w->container;
    o->serial = w->serial;
    from_Vector3(&o->original_hue, &w->original_hue);
    from_Vector3(&o->hover_hue, &w->hover_hue);
}

static void to_UiCustom(cuo_modding_types_ui_custom_t *w, const cuo_UiCustom *v)
{
    w->kind = (uint32_t)(v->kind) < 13u ? (v->kind) : 0;
    w->asset_id = v->asset_id;
    w->hue_x = v->hue_x;
    w->hue_y = v->hue_y;
    w->hue_z = v->hue_z;
    w->stacked = v->stacked;
}

static void from_UiCustom(cuo_UiCustom *o, const cuo_modding_types_ui_custom_t *w)
{
    o->kind = w->kind;
    o->asset_id = w->asset_id;
    o->hue_x = w->hue_x;
    o->hue_y = w->hue_y;
    o->hue_z = w->hue_z;
    o->stacked = w->stacked;
}

static void to_EditableText(cuo_modding_types_editable_text_t *w, const cuo_EditableText *v)
{
    w->multiline = v->multiline;
}

static void from_EditableText(cuo_EditableText *o, const cuo_modding_types_editable_text_t *w)
{
    o->multiline = w->multiline;
}

static void to_UiHover(cuo_modding_types_ui_hover_t *w, const cuo_ModHover *v)
{
    w->over = v->over;
}

static void from_UiHover(cuo_ModHover *o, const cuo_modding_types_ui_hover_t *w)
{
    o->over = w->over;
}

static void to_UiHoverTint(cuo_modding_types_ui_hover_tint_t *w, const cuo_UiHoverTint *v)
{
    to_Color(&w->normal, &v->normal);
    to_Color(&w->hover, &v->hover);
}

static void from_UiHoverTint(cuo_UiHoverTint *o, const cuo_modding_types_ui_hover_tint_t *w)
{
    from_Color(&o->normal, &w->normal);
    from_Color(&o->hover, &w->hover);
}

static void to_UiName(cuo_modding_types_ui_name_t *w, const cuo_UiName *v)
{
    w->value = cuo__wstr_copy(v->value);
}

static void from_UiName(cuo_UiName *o, const cuo_modding_types_ui_name_t *w)
{
    o->value = cuo_strndup((const char *)w->value.ptr, w->value.len);
}

static void to_UiPick(cuo_modding_types_ui_pick_t *w, const cuo_UiPick *v)
{
    w->entity = v->entity;
    w->root = v->root;
    w->paint_order = v->paint_order;
    w->x = v->x;
    w->y = v->y;
}

static void from_UiPick(cuo_UiPick *o, const cuo_modding_types_ui_pick_t *w)
{
    o->entity = w->entity;
    o->root = w->root;
    o->paint_order = w->paint_order;
    o->x = w->x;
    o->y = w->y;
}

static void to_UiResizable(cuo_modding_types_ui_resizable_t *w, const cuo_UiResizable *v)
{
    w->min_w = v->min_w;
    w->min_h = v->min_h;
    w->max_w = v->max_w;
    w->max_h = v->max_h;
    w->grip = v->grip;
    w->grip_inset = v->grip_inset;
    w->whole_pixels = v->whole_pixels;
}

static void from_UiResizable(cuo_UiResizable *o, const cuo_modding_types_ui_resizable_t *w)
{
    o->min_w = w->min_w;
    o->min_h = w->min_h;
    o->max_w = w->max_w;
    o->max_h = w->max_h;
    o->grip = w->grip;
    o->grip_inset = w->grip_inset;
    o->whole_pixels = w->whole_pixels;
}

static void to_UiRightClick(cuo_modding_types_ui_right_click_t *w, const cuo_ModRightClick *v)
{
    w->x = v->x;
    w->y = v->y;
}

static void from_UiRightClick(cuo_ModRightClick *o, const cuo_modding_types_ui_right_click_t *w)
{
    o->x = w->x;
    o->y = w->y;
}

static void to_ScrollPosition(cuo_modding_types_scroll_position_t *w, const cuo_ScrollPosition *v)
{
    w->offset_x = v->offset_x;
    w->offset_y = v->offset_y;
}

static void from_ScrollPosition(cuo_ScrollPosition *o, const cuo_modding_types_scroll_position_t *w)
{
    o->offset_x = w->offset_x;
    o->offset_y = w->offset_y;
}

static void to_UiScrollbar(cuo_modding_types_ui_scrollbar_t *w, const cuo_UiScrollbar *v)
{
    w->width = v->width;
    w->style = (uint32_t)(v->style) < 2u ? (v->style) : 0;
}

static void from_UiScrollbar(cuo_UiScrollbar *o, const cuo_modding_types_ui_scrollbar_t *w)
{
    o->width = w->width;
    o->style = w->style;
}

static void to_StatLockButton(cuo_modding_types_stat_lock_button_t *w, const cuo_StatLockButton *v)
{
    w->stat = (uint32_t)(v->stat) < 3u ? (v->stat) : 0;
}

static void from_StatLockButton(cuo_StatLockButton *o, const cuo_modding_types_stat_lock_button_t *w)
{
    o->stat = w->stat;
}

static void to_StatusBarWindow(cuo_modding_types_status_bar_window_t *w, const cuo_StatusBarWindow *v)
{
    w->minimize_x = v->minimize_x;
    w->minimize_y = v->minimize_y;
}

static void from_StatusBarWindow(cuo_StatusBarWindow *o, const cuo_modding_types_status_bar_window_t *w)
{
    o->minimize_x = w->minimize_x;
    o->minimize_y = w->minimize_y;
}

static void to_ModSupersedes(cuo_modding_types_mod_supersedes_t *w, const cuo_ModSupersedes *v)
{
    w->feature = cuo__wstr_copy(v->feature);
}

static void from_ModSupersedes(cuo_ModSupersedes *o, const cuo_modding_types_mod_supersedes_t *w)
{
    o->feature = cuo_strndup((const char *)w->feature.ptr, w->feature.len);
}

static void to_UiSurface(cuo_modding_types_ui_surface_t *w, const cuo_UiSurface *v)
{
    w->w = v->w;
    w->h = v->h;
}

static void from_UiSurface(cuo_UiSurface *o, const cuo_modding_types_ui_surface_t *w)
{
    o->w = w->w;
    o->h = w->h;
}

static void to_TextCaret(cuo_modding_types_text_caret_t *w, const cuo_TextCaret *v)
{
    w->entity = v->entity;
    w->cursor = v->cursor;
    w->select_start = v->select_start;
    w->select_end = v->select_end;
    w->line = v->line;
    w->column = v->column;
    w->screen_x = v->screen_x;
    w->screen_y = v->screen_y;
    w->row_height = v->row_height;
}

static void from_TextCaret(cuo_TextCaret *o, const cuo_modding_types_text_caret_t *w)
{
    o->entity = w->entity;
    o->cursor = w->cursor;
    o->select_start = w->select_start;
    o->select_end = w->select_end;
    o->line = w->line;
    o->column = w->column;
    o->screen_x = w->screen_x;
    o->screen_y = w->screen_y;
    o->row_height = w->row_height;
}

static void to_TextHue(cuo_modding_types_text_hue_t *w, const cuo_TextHue *v)
{
    w->value = v->value;
}

static void from_TextHue(cuo_TextHue *o, const cuo_modding_types_text_hue_t *w)
{
    o->value = w->value;
}

static void to_TextSpan(cuo_modding_types_text_span_t *w, const cuo_TextSpan *v)
{
    w->start = v->start;
    w->length = v->length;
    to_Color(&w->color, &v->color);
}

static void from_TextSpan(cuo_TextSpan *o, const cuo_modding_types_text_span_t *w)
{
    o->start = w->start;
    o->length = w->length;
    from_Color(&o->color, &w->color);
}

static void to_TextSpans(cuo_modding_types_text_spans_t *w, const cuo_TextSpans *v)
{
    w->spans.len = v->spans.len;
    w->spans.ptr = cuo_alloc((v->spans.len ? v->spans.len : 1) * sizeof *w->spans.ptr);
    for (size_t i0 = 0; i0 < v->spans.len; i0++) {
        to_TextSpan(&w->spans.ptr[i0], &v->spans.items[i0]);
    }
}

static void from_TextSpans(cuo_TextSpans *o, const cuo_modding_types_text_spans_t *w)
{
    o->spans.len = w->spans.len;
    o->spans.items = cuo_alloc((w->spans.len ? w->spans.len : 1) * sizeof *o->spans.items);
    for (size_t i0 = 0; i0 < w->spans.len; i0++) {
        from_TextSpan(&o->spans.items[i0], &w->spans.ptr[i0]);
    }
}

static void to_TextWrap(cuo_modding_types_text_wrap_t *w, const cuo_TextWrap *v)
{
    w->kind = (uint32_t)(v->kind) < 3u ? (v->kind) : 0;
}

static void from_TextWrap(cuo_TextWrap *o, const cuo_modding_types_text_wrap_t *w)
{
    o->kind = w->kind;
}

static void to_TopBar(cuo_modding_types_top_bar_t *w, const cuo_TopBar *v)
{
    w->part = v->part;
}

static void from_TopBar(cuo_TopBar *o, const cuo_modding_types_top_bar_t *w)
{
    o->part = w->part;
}

static void to_UiTooltip(cuo_modding_types_ui_tooltip_t *w, const cuo_UiTooltip *v)
{
    w->text = cuo__wstr_copy(v->text);
    w->max_width = v->max_width;
    w->serial = v->serial;
}

static void from_UiTooltip(cuo_UiTooltip *o, const cuo_modding_types_ui_tooltip_t *w)
{
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
    o->max_width = w->max_width;
    o->serial = w->serial;
}

static void to_MobAnimation(cuo_modding_types_mob_animation_t *w, const cuo_MobAnimation *v)
{
    w->index = v->index;
    w->frames_count = v->frames_count;
    w->interval = v->interval;
    w->repeat_mode = v->repeat_mode;
    w->repeat_mode_count = v->repeat_mode_count;
    w->repeat = v->repeat;
    w->is_from_server = v->is_from_server;
    w->forward_direction = v->forward_direction;
    w->action = v->action;
    w->mount_action = v->mount_action;
    w->direction = v->direction;
    w->time = v->time;
    w->run = v->run;
}

static void from_MobAnimation(cuo_MobAnimation *o, const cuo_modding_types_mob_animation_t *w)
{
    o->index = w->index;
    o->frames_count = w->frames_count;
    o->interval = w->interval;
    o->repeat_mode = w->repeat_mode;
    o->repeat_mode_count = w->repeat_mode_count;
    o->repeat = w->repeat;
    o->is_from_server = w->is_from_server;
    o->forward_direction = w->forward_direction;
    o->action = w->action;
    o->mount_action = w->mount_action;
    o->direction = w->direction;
    o->time = w->time;
    o->run = w->run;
}

static void to_MobStep(cuo_modding_types_mob_step_t *w, const cuo_MobStep *v)
{
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
    w->direction = v->direction;
    w->run = v->run;
}

static void from_MobStep(cuo_MobStep *o, const cuo_modding_types_mob_step_t *w)
{
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
    o->direction = w->direction;
    o->run = w->run;
}

static void to_MobileSteps(cuo_modding_types_mobile_steps_t *w, const cuo_MobileSteps *v)
{
    w->index = v->index;
    w->time = v->time;
    w->steps.len = v->steps.len;
    w->steps.ptr = cuo_alloc((v->steps.len ? v->steps.len : 1) * sizeof *w->steps.ptr);
    for (size_t i0 = 0; i0 < v->steps.len; i0++) {
        to_MobStep(&w->steps.ptr[i0], &v->steps.items[i0]);
    }
}

static void from_MobileSteps(cuo_MobileSteps *o, const cuo_modding_types_mobile_steps_t *w)
{
    o->index = w->index;
    o->time = w->time;
    o->steps.len = w->steps.len;
    o->steps.items = cuo_alloc((w->steps.len ? w->steps.len : 1) * sizeof *o->steps.items);
    for (size_t i0 = 0; i0 < w->steps.len; i0++) {
        from_MobStep(&o->steps.items[i0], &w->steps.ptr[i0]);
    }
}

static void to_CombatBookWindow(cuo_modding_types_combat_book_window_t *w, const cuo_CombatBookWindow *v)
{
    w->page = v->page;
    w->sounded_page = v->sounded_page;
    w->page_count = v->page_count;
    w->dict_pages = v->dict_pages;
    w->ability_count = v->ability_count;
    w->dirty = v->dirty;
    w->content = v->content;
    w->left = v->left;
    w->right = v->right;
}

static void from_CombatBookWindow(cuo_CombatBookWindow *o, const cuo_modding_types_combat_book_window_t *w)
{
    o->page = w->page;
    o->sounded_page = w->sounded_page;
    o->page_count = w->page_count;
    o->dict_pages = w->dict_pages;
    o->ability_count = w->ability_count;
    o->dirty = w->dirty;
    o->content = w->content;
    o->left = w->left;
    o->right = w->right;
}

static void to_HouseDesignWindow(cuo_modding_types_house_design_window_t *w, const cuo_HouseDesignWindow *v)
{
    w->content = v->content;
    w->serial = v->serial;
}

static void from_HouseDesignWindow(cuo_HouseDesignWindow *o, const cuo_modding_types_house_design_window_t *w)
{
    o->content = w->content;
    o->serial = w->serial;
}

static void to_JournalWindow(cuo_modding_types_journal_window_t *w, const cuo_JournalWindow *v)
{
    w->special_height = v->special_height;
    w->minimized = v->minimized;
    w->dark_mode = v->dark_mode;
    w->show_system = v->show_system;
    w->show_objects = v->show_objects;
    w->show_client = v->show_client;
    w->show_guild = v->show_guild;
    w->built_revision = v->built_revision;
    w->style_epoch = v->style_epoch;
    w->built_style_epoch = v->built_style_epoch;
    w->list_entity = v->list_entity;
    w->flag_entity = v->flag_entity;
    w->top_entity = v->top_entity;
    w->mid_entity = v->mid_entity;
    w->bottom_entity = v->bottom_entity;
    w->title_entity = v->title_entity;
    w->minimize_entity = v->minimize_entity;
    w->dark_check_entity = v->dark_check_entity;
    w->expander_entity = v->expander_entity;
    w->width = v->width;
    w->list_width = v->list_width;
    w->content_height = v->content_height;
}

static void from_JournalWindow(cuo_JournalWindow *o, const cuo_modding_types_journal_window_t *w)
{
    o->special_height = w->special_height;
    o->minimized = w->minimized;
    o->dark_mode = w->dark_mode;
    o->show_system = w->show_system;
    o->show_objects = w->show_objects;
    o->show_client = w->show_client;
    o->show_guild = w->show_guild;
    o->built_revision = w->built_revision;
    o->style_epoch = w->style_epoch;
    o->built_style_epoch = w->built_style_epoch;
    o->list_entity = w->list_entity;
    o->flag_entity = w->flag_entity;
    o->top_entity = w->top_entity;
    o->mid_entity = w->mid_entity;
    o->bottom_entity = w->bottom_entity;
    o->title_entity = w->title_entity;
    o->minimize_entity = w->minimize_entity;
    o->dark_check_entity = w->dark_check_entity;
    o->expander_entity = w->expander_entity;
    o->width = w->width;
    o->list_width = w->list_width;
    o->content_height = w->content_height;
}

static void to_MenuGumpWindow(cuo_modding_types_menu_gump_window_t *w, const cuo_MenuGumpWindow *v)
{
    w->serial = v->serial;
    w->server_menu_id = v->server_menu_id;
    w->is_gray = v->is_gray;
    w->responded = v->responded;
}

static void from_MenuGumpWindow(cuo_MenuGumpWindow *o, const cuo_modding_types_menu_gump_window_t *w)
{
    o->serial = w->serial;
    o->server_menu_id = w->server_menu_id;
    o->is_gray = w->is_gray;
    o->responded = w->responded;
}

static void to_MiniMapWindow(cuo_modding_types_mini_map_window_t *w, const cuo_MiniMapWindow *v)
{
    w->use_large_map = v->use_large_map;
}

static void from_MiniMapWindow(cuo_MiniMapWindow *o, const cuo_modding_types_mini_map_window_t *w)
{
    o->use_large_map = w->use_large_map;
}

static void to_PaperdollWindow(cuo_modding_types_paperdoll_window_t *w, const cuo_PaperdollWindow *v)
{
    w->serial = v->serial;
    w->is_player = v->is_player;
    w->can_lift = v->can_lift;
    w->minimized = v->minimized;
}

static void from_PaperdollWindow(cuo_PaperdollWindow *o, const cuo_modding_types_paperdoll_window_t *w)
{
    o->serial = w->serial;
    o->is_player = w->is_player;
    o->can_lift = w->can_lift;
    o->minimized = w->minimized;
}

static void to_PartyInviteWindow(cuo_modding_types_party_invite_window_t *w, const cuo_PartyInviteWindow *v)
{
    w->inviter = v->inviter;
}

static void from_PartyInviteWindow(cuo_PartyInviteWindow *o, const cuo_modding_types_party_invite_window_t *w)
{
    o->inviter = w->inviter;
}

static void to_PartyManifestWindow(cuo_modding_types_party_manifest_window_t *w, const cuo_PartyManifestWindow *v)
{
    w->can_loot = v->can_loot;
}

static void from_PartyManifestWindow(cuo_PartyManifestWindow *o, const cuo_modding_types_party_manifest_window_t *w)
{
    o->can_loot = w->can_loot;
}

static void to_ProfileWindow(cuo_modding_types_profile_window_t *w, const cuo_ProfileWindow *v)
{
    w->serial = v->serial;
    w->special_height = v->special_height;
    w->width = v->width;
    w->mid_entity = v->mid_entity;
    w->bottom_entity = v->bottom_entity;
    w->expander_entity = v->expander_entity;
    w->footer_entity = v->footer_entity;
    w->footer_offset_from_bottom = v->footer_offset_from_bottom;
    w->minimized = v->minimized;
    w->knob_entity = v->knob_entity;
}

static void from_ProfileWindow(cuo_ProfileWindow *o, const cuo_modding_types_profile_window_t *w)
{
    o->serial = w->serial;
    o->special_height = w->special_height;
    o->width = w->width;
    o->mid_entity = w->mid_entity;
    o->bottom_entity = w->bottom_entity;
    o->expander_entity = w->expander_entity;
    o->footer_entity = w->footer_entity;
    o->footer_offset_from_bottom = w->footer_offset_from_bottom;
    o->minimized = w->minimized;
    o->knob_entity = w->knob_entity;
}

static void to_RacialBookWindow(cuo_modding_types_racial_book_window_t *w, const cuo_RacialBookWindow *v)
{
    w->page = v->page;
    w->sounded_page = v->sounded_page;
    w->page_count = v->page_count;
    w->dict_pages = v->dict_pages;
    w->ability_count = v->ability_count;
    w->race = v->race;
    w->dirty = v->dirty;
    w->content = v->content;
    w->left = v->left;
    w->right = v->right;
}

static void from_RacialBookWindow(cuo_RacialBookWindow *o, const cuo_modding_types_racial_book_window_t *w)
{
    o->page = w->page;
    o->sounded_page = w->sounded_page;
    o->page_count = w->page_count;
    o->dict_pages = w->dict_pages;
    o->ability_count = w->ability_count;
    o->race = w->race;
    o->dirty = w->dirty;
    o->content = w->content;
    o->left = w->left;
    o->right = w->right;
}

static void to_ServerGumpClosedEvent(cuo_modding_types_server_gump_closed_event_t *w, const cuo_ServerGumpClosedEvent *v)
{
    w->serial = v->serial;
    w->gump_id = v->gump_id;
}

static void from_ServerGumpClosedEvent(cuo_ServerGumpClosedEvent *o, const cuo_modding_types_server_gump_closed_event_t *w)
{
    o->serial = w->serial;
    o->gump_id = w->gump_id;
}

static void to_ServerGumpOpenedEvent(cuo_modding_types_server_gump_opened_event_t *w, const cuo_ServerGumpOpenedEvent *v)
{
    w->serial = v->serial;
    w->gump_id = v->gump_id;
}

static void from_ServerGumpOpenedEvent(cuo_ServerGumpOpenedEvent *o, const cuo_modding_types_server_gump_opened_event_t *w)
{
    o->serial = w->serial;
    o->gump_id = w->gump_id;
}

static void to_SkillsWindow(cuo_modding_types_skills_window_t *w, const cuo_SkillsWindow *v)
{
    w->special_height = v->special_height;
    w->minimized = v->minimized;
    w->show_real = v->show_real;
    w->show_caps = v->show_caps;
    w->dirty = v->dirty;
    w->width = v->width;
    w->list_width = v->list_width;
    w->content_height = v->content_height;
    w->list_entity = v->list_entity;
    w->top_entity = v->top_entity;
    w->mid_entity = v->mid_entity;
    w->bottom_entity = v->bottom_entity;
    w->title_entity = v->title_entity;
    w->minimize_entity = v->minimize_entity;
    w->expander_entity = v->expander_entity;
    w->sum_label_entity = v->sum_label_entity;
    w->flag_entity = v->flag_entity;
    w->last_sum = v->last_sum;
}

static void from_SkillsWindow(cuo_SkillsWindow *o, const cuo_modding_types_skills_window_t *w)
{
    o->special_height = w->special_height;
    o->minimized = w->minimized;
    o->show_real = w->show_real;
    o->show_caps = w->show_caps;
    o->dirty = w->dirty;
    o->width = w->width;
    o->list_width = w->list_width;
    o->content_height = w->content_height;
    o->list_entity = w->list_entity;
    o->top_entity = w->top_entity;
    o->mid_entity = w->mid_entity;
    o->bottom_entity = w->bottom_entity;
    o->title_entity = w->title_entity;
    o->minimize_entity = w->minimize_entity;
    o->expander_entity = w->expander_entity;
    o->sum_label_entity = w->sum_label_entity;
    o->flag_entity = w->flag_entity;
    o->last_sum = w->last_sum;
}

static void to_SpellbookWindow(cuo_modding_types_spellbook_window_t *w, const cuo_SpellbookWindow *v)
{
    w->serial = v->serial;
    w->school = v->school;
    w->page = v->page;
    w->sounded_page = v->sounded_page;
    w->page_count = v->page_count;
    w->built_revision = v->built_revision;
    w->dirty = v->dirty;
    w->content_entity = v->content_entity;
    w->left_corner = v->left_corner;
    w->right_corner = v->right_corner;
    w->minimized = v->minimized;
}

static void from_SpellbookWindow(cuo_SpellbookWindow *o, const cuo_modding_types_spellbook_window_t *w)
{
    o->serial = w->serial;
    o->school = w->school;
    o->page = w->page;
    o->sounded_page = w->sounded_page;
    o->page_count = w->page_count;
    o->built_revision = w->built_revision;
    o->dirty = w->dirty;
    o->content_entity = w->content_entity;
    o->left_corner = w->left_corner;
    o->right_corner = w->right_corner;
    o->minimized = w->minimized;
}

static void to_SplitMenuWindow(cuo_modding_types_split_menu_window_t *w, const cuo_SplitMenuWindow *v)
{
    w->serial = v->serial;
    w->max_amount = v->max_amount;
    w->slider = v->slider;
    w->text = v->text;
    w->ok = v->ok;
    w->last_slider = v->last_slider;
    w->last_text = cuo__wstr_copy(v->last_text);
    w->graphic = v->graphic;
    w->hue = v->hue;
    w->source_ui_entity = v->source_ui_entity;
    w->source_container = v->source_container;
    w->original_graphic = v->original_graphic;
    w->original_hue = v->original_hue;
    w->original_amount = v->original_amount;
    w->original_x = v->original_x;
    w->original_y = v->original_y;
    w->original_z = v->original_z;
    w->original_container = v->original_container;
    w->original_grid_index = v->original_grid_index;
    w->original_from_slot = v->original_from_slot;
}

static void from_SplitMenuWindow(cuo_SplitMenuWindow *o, const cuo_modding_types_split_menu_window_t *w)
{
    o->serial = w->serial;
    o->max_amount = w->max_amount;
    o->slider = w->slider;
    o->text = w->text;
    o->ok = w->ok;
    o->last_slider = w->last_slider;
    o->last_text = cuo_strndup((const char *)w->last_text.ptr, w->last_text.len);
    o->graphic = w->graphic;
    o->hue = w->hue;
    o->source_ui_entity = w->source_ui_entity;
    o->source_container = w->source_container;
    o->original_graphic = w->original_graphic;
    o->original_hue = w->original_hue;
    o->original_amount = w->original_amount;
    o->original_x = w->original_x;
    o->original_y = w->original_y;
    o->original_z = w->original_z;
    o->original_container = w->original_container;
    o->original_grid_index = w->original_grid_index;
    o->original_from_slot = w->original_from_slot;
}

static void to_TipNoticeWindow(cuo_modding_types_tip_notice_window_t *w, const cuo_TipNoticeWindow *v)
{
    w->tip_serial = v->tip_serial;
    w->special_height = v->special_height;
    w->width = v->width;
    w->mid_entity = v->mid_entity;
    w->bottom_entity = v->bottom_entity;
    w->expander_entity = v->expander_entity;
    w->prev_entity = v->prev_entity;
    w->next_entity = v->next_entity;
}

static void from_TipNoticeWindow(cuo_TipNoticeWindow *o, const cuo_modding_types_tip_notice_window_t *w)
{
    o->tip_serial = w->tip_serial;
    o->special_height = w->special_height;
    o->width = w->width;
    o->mid_entity = w->mid_entity;
    o->bottom_entity = w->bottom_entity;
    o->expander_entity = w->expander_entity;
    o->prev_entity = w->prev_entity;
    o->next_entity = w->next_entity;
}

static void to_TradeWindow(cuo_modding_types_trade_window_t *w, const cuo_TradeWindow *v)
{
    w->serial = v->serial;
    w->id1 = v->id1;
    w->id2 = v->id2;
    w->im_accepting = v->im_accepting;
    w->he_is_accepting = v->he_is_accepting;
    w->is_new = v->is_new;
}

static void from_TradeWindow(cuo_TradeWindow *o, const cuo_modding_types_trade_window_t *w)
{
    o->serial = w->serial;
    o->id1 = w->id1;
    o->id2 = w->id2;
    o->im_accepting = w->im_accepting;
    o->he_is_accepting = w->he_is_accepting;
    o->is_new = w->is_new;
}

static void to_ModMoveRequest(cuo_modding_types_mod_move_request_t *w, const cuo_ModMoveRequest *v)
{
    w->direction = v->direction;
    w->run = v->run;
    w->sequence = v->sequence;
}

static void from_ModMoveRequest(cuo_ModMoveRequest *o, const cuo_modding_types_mod_move_request_t *w)
{
    o->direction = w->direction;
    o->run = w->run;
    o->sequence = w->sequence;
}

static void to_PartyMember(cuo_modding_types_party_member_t *w, const cuo_PartyMember *v)
{
    w->serial = v->serial;
    w->name = cuo__wstr_copy(v->name);
}

static void from_PartyMember(cuo_PartyMember *o, const cuo_modding_types_party_member_t *w)
{
    o->serial = w->serial;
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
}

static void to_Party(cuo_modding_types_party_t *w, const cuo_Party *v)
{
    w->leader = v->leader;
    w->members.len = v->members.len;
    w->members.ptr = cuo_alloc((v->members.len ? v->members.len : 1) * sizeof *w->members.ptr);
    for (size_t i0 = 0; i0 < v->members.len; i0++) {
        to_PartyMember(&w->members.ptr[i0], &v->members.items[i0]);
    }
    w->in_party = v->in_party;
    w->can_loot = v->can_loot;
}

static void from_Party(cuo_Party *o, const cuo_modding_types_party_t *w)
{
    o->leader = w->leader;
    o->members.len = w->members.len;
    o->members.items = cuo_alloc((w->members.len ? w->members.len : 1) * sizeof *o->members.items);
    for (size_t i0 = 0; i0 < w->members.len; i0++) {
        from_PartyMember(&o->members.items[i0], &w->members.ptr[i0]);
    }
    o->in_party = w->in_party;
    o->can_loot = w->can_loot;
}

static void to_Spellbook(cuo_modding_types_spellbook_t *w, const cuo_Spellbook *v)
{
    w->serial = v->serial;
    w->book_type = v->book_type;
    w->spells.len = v->spells.len;
    w->spells.ptr = cuo_alloc((v->spells.len ? v->spells.len : 1) * sizeof *w->spells.ptr);
    for (size_t i0 = 0; i0 < v->spells.len; i0++) {
        w->spells.ptr[i0] = v->spells.items[i0];
    }
}

static void from_Spellbook(cuo_Spellbook *o, const cuo_modding_types_spellbook_t *w)
{
    o->serial = w->serial;
    o->book_type = w->book_type;
    o->spells.len = w->spells.len;
    o->spells.items = cuo_alloc((w->spells.len ? w->spells.len : 1) * sizeof *o->spells.items);
    for (size_t i0 = 0; i0 < w->spells.len; i0++) {
        o->spells.items[i0] = w->spells.ptr[i0];
    }
}

static void to_Spellbooks(cuo_modding_types_spellbooks_t *w, const cuo_Spellbooks *v)
{
    w->revision = v->revision;
    w->books.len = v->books.len;
    w->books.ptr = cuo_alloc((v->books.len ? v->books.len : 1) * sizeof *w->books.ptr);
    for (size_t i0 = 0; i0 < v->books.len; i0++) {
        to_Spellbook(&w->books.ptr[i0], &v->books.items[i0]);
    }
}

static void from_Spellbooks(cuo_Spellbooks *o, const cuo_modding_types_spellbooks_t *w)
{
    o->revision = w->revision;
    o->books.len = w->books.len;
    o->books.items = cuo_alloc((w->books.len ? w->books.len : 1) * sizeof *o->books.items);
    for (size_t i0 = 0; i0 < w->books.len; i0++) {
        from_Spellbook(&o->books.items[i0], &w->books.ptr[i0]);
    }
}

static void to_PlayerStep(cuo_modding_types_player_step_t *w, const cuo_PlayerStep *v)
{
    w->sequence = v->sequence;
    w->direction = v->direction;
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
}

static void from_PlayerStep(cuo_PlayerStep *o, const cuo_modding_types_player_step_t *w)
{
    o->sequence = w->sequence;
    o->direction = w->direction;
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
}

static void to_PlayerSteps(cuo_modding_types_player_steps_t *w, const cuo_PlayerSteps *v)
{
    w->last_step = v->last_step;
    w->count = v->count;
    w->sequence = v->sequence;
    w->resync_sent = v->resync_sent;
    w->steps.len = v->steps.len;
    w->steps.ptr = cuo_alloc((v->steps.len ? v->steps.len : 1) * sizeof *w->steps.ptr);
    for (size_t i0 = 0; i0 < v->steps.len; i0++) {
        to_PlayerStep(&w->steps.ptr[i0], &v->steps.items[i0]);
    }
}

static void from_PlayerSteps(cuo_PlayerSteps *o, const cuo_modding_types_player_steps_t *w)
{
    o->last_step = w->last_step;
    o->count = w->count;
    o->sequence = w->sequence;
    o->resync_sent = w->resync_sent;
    o->steps.len = w->steps.len;
    o->steps.items = cuo_alloc((w->steps.len ? w->steps.len : 1) * sizeof *o->steps.items);
    for (size_t i0 = 0; i0 < w->steps.len; i0++) {
        from_PlayerStep(&o->steps.items[i0], &w->steps.ptr[i0]);
    }
}

static void to_CharInfo(cuo_modding_types_char_info_t *w, const cuo_CharInfo *v)
{
    w->name = cuo__wstr_copy(v->name);
    w->index = v->index;
}

static void from_CharInfo(cuo_CharInfo *o, const cuo_modding_types_char_info_t *w)
{
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->index = w->index;
}

static void to_TownInfo(cuo_modding_types_town_info_t *w, const cuo_TownInfo *v)
{
    w->index = v->index;
    w->name = cuo__wstr_copy(v->name);
    w->building = cuo__wstr_copy(v->building);
    w->x = v->x;
    w->y = v->y;
    w->z = v->z;
    w->map = v->map;
    w->cliloc_description = v->cliloc_description;
}

static void from_TownInfo(cuo_TownInfo *o, const cuo_modding_types_town_info_t *w)
{
    o->index = w->index;
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->building = cuo_strndup((const char *)w->building.ptr, w->building.len);
    o->x = w->x;
    o->y = w->y;
    o->z = w->z;
    o->map = w->map;
    o->cliloc_description = w->cliloc_description;
}

static void to_CharacterSelection(cuo_modding_types_character_selection_t *w, const cuo_CharacterSelection *v)
{
    w->characters.len = v->characters.len;
    w->characters.ptr = cuo_alloc((v->characters.len ? v->characters.len : 1) * sizeof *w->characters.ptr);
    for (size_t i0 = 0; i0 < v->characters.len; i0++) {
        to_CharInfo(&w->characters.ptr[i0], &v->characters.items[i0]);
    }
    w->towns.len = v->towns.len;
    w->towns.ptr = cuo_alloc((v->towns.len ? v->towns.len : 1) * sizeof *w->towns.ptr);
    for (size_t i1 = 0; i1 < v->towns.len; i1++) {
        to_TownInfo(&w->towns.ptr[i1], &v->towns.items[i1]);
    }
}

static void from_CharacterSelection(cuo_CharacterSelection *o, const cuo_modding_types_character_selection_t *w)
{
    o->characters.len = w->characters.len;
    o->characters.items = cuo_alloc((w->characters.len ? w->characters.len : 1) * sizeof *o->characters.items);
    for (size_t i0 = 0; i0 < w->characters.len; i0++) {
        from_CharInfo(&o->characters.items[i0], &w->characters.ptr[i0]);
    }
    o->towns.len = w->towns.len;
    o->towns.items = cuo_alloc((w->towns.len ? w->towns.len : 1) * sizeof *o->towns.items);
    for (size_t i1 = 0; i1 < w->towns.len; i1++) {
        from_TownInfo(&o->towns.items[i1], &w->towns.ptr[i1]);
    }
}

static void to_LoginErrorInfo(cuo_modding_types_login_error_info_t *w, const cuo_LoginErrorInfo *v)
{
    w->error_message = cuo__wstr_copy(v->error_message);
}

static void from_LoginErrorInfo(cuo_LoginErrorInfo *o, const cuo_modding_types_login_error_info_t *w)
{
    o->error_message = cuo_strndup((const char *)w->error_message.ptr, w->error_message.len);
}

static void to_LoginErrorsInfoEvent(cuo_modding_types_login_errors_info_event_t *w, const cuo_LoginErrorsInfoEvent *v)
{
    to_LoginErrorInfo(&w->error, &v->error);
}

static void from_LoginErrorsInfoEvent(cuo_LoginErrorsInfoEvent *o, const cuo_modding_types_login_errors_info_event_t *w)
{
    from_LoginErrorInfo(&o->error, &w->error);
}

static void to_ServerInfo(cuo_modding_types_server_info_t *w, const cuo_ServerInfo *v)
{
    w->index = v->index;
    w->name = cuo__wstr_copy(v->name);
    w->percent_full = v->percent_full;
    w->time_zone = v->time_zone;
    w->ip = v->ip;
}

static void from_ServerInfo(cuo_ServerInfo *o, const cuo_modding_types_server_info_t *w)
{
    o->index = w->index;
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->percent_full = w->percent_full;
    o->time_zone = w->time_zone;
    o->ip = w->ip;
}

static void to_ServerSelectionInfoEvent(cuo_modding_types_server_selection_info_event_t *w, const cuo_ServerSelectionInfoEvent *v)
{
    w->servers.len = v->servers.len;
    w->servers.ptr = cuo_alloc((v->servers.len ? v->servers.len : 1) * sizeof *w->servers.ptr);
    for (size_t i0 = 0; i0 < v->servers.len; i0++) {
        to_ServerInfo(&w->servers.ptr[i0], &v->servers.items[i0]);
    }
}

static void from_ServerSelectionInfoEvent(cuo_ServerSelectionInfoEvent *o, const cuo_modding_types_server_selection_info_event_t *w)
{
    o->servers.len = w->servers.len;
    o->servers.items = cuo_alloc((w->servers.len ? w->servers.len : 1) * sizeof *o->servers.items);
    for (size_t i0 = 0; i0 < w->servers.len; i0++) {
        from_ServerInfo(&o->servers.items[i0], &w->servers.ptr[i0]);
    }
}

static void to_Clipboard(cuo_modding_types_clipboard_t *w, const cuo_Clipboard *v)
{
    w->entity = v->entity;
    w->action = v->action;
    w->text = cuo__wstr_copy(v->text);
}

static void from_Clipboard(cuo_Clipboard *o, const cuo_modding_types_clipboard_t *w)
{
    o->entity = w->entity;
    o->action = w->action;
    o->text = cuo_strndup((const char *)w->text.ptr, w->text.len);
}

static void to_InputFocus(cuo_modding_types_input_focus_t *w, const cuo_InputFocus *v)
{
    w->entity = v->entity;
}

static void from_InputFocus(cuo_InputFocus *o, const cuo_modding_types_input_focus_t *w)
{
    o->entity = w->entity;
}

static void to_GridPlacement(cuo_modding_types_grid_placement_t *w, const cuo_GridPlacement *v)
{
    w->column_start = v->column_start;
    w->column_span = v->column_span;
    w->row_start = v->row_start;
    w->row_span = v->row_span;
    w->column_end = v->column_end;
    w->row_end = v->row_end;
}

static void from_GridPlacement(cuo_GridPlacement *o, const cuo_modding_types_grid_placement_t *w)
{
    o->column_start = w->column_start;
    o->column_span = w->column_span;
    o->row_start = w->row_start;
    o->row_span = w->row_span;
    o->column_end = w->column_end;
    o->row_end = w->row_end;
}

static void to_GridPlacementNames(cuo_modding_types_grid_placement_names_t *w, const cuo_GridPlacementNames *v)
{
    w->column_start = cuo__wstr_copy(v->column_start);
    w->column_end = cuo__wstr_copy(v->column_end);
    w->row_start = cuo__wstr_copy(v->row_start);
    w->row_end = cuo__wstr_copy(v->row_end);
}

static void from_GridPlacementNames(cuo_GridPlacementNames *o, const cuo_modding_types_grid_placement_names_t *w)
{
    o->column_start = cuo_strndup((const char *)w->column_start.ptr, w->column_start.len);
    o->column_end = cuo_strndup((const char *)w->column_end.ptr, w->column_end.len);
    o->row_start = cuo_strndup((const char *)w->row_start.ptr, w->row_start.len);
    o->row_end = cuo_strndup((const char *)w->row_end.ptr, w->row_end.len);
}

static void to_GridBreadth(cuo_modding_types_grid_breadth_t *w, const cuo_GridBreadth *v)
{
    w->kind = (uint32_t)(v->kind) < 6u ? (v->kind) : 0;
    w->value = v->value;
}

static void from_GridBreadth(cuo_GridBreadth *o, const cuo_modding_types_grid_breadth_t *w)
{
    o->kind = w->kind;
    o->value = w->value;
}

static void to_GridTrack(cuo_modding_types_grid_track_t *w, const cuo_GridTrack *v)
{
    w->kind = (uint32_t)(v->kind) < 8u ? (v->kind) : 0;
    w->value = v->value;
    to_GridBreadth(&w->min, &v->min);
    to_GridBreadth(&w->max, &v->max);
    to_Val(&w->fit_limit, &v->fit_limit);
}

static void from_GridTrack(cuo_GridTrack *o, const cuo_modding_types_grid_track_t *w)
{
    o->kind = w->kind;
    o->value = w->value;
    from_GridBreadth(&o->min, &w->min);
    from_GridBreadth(&o->max, &w->max);
    from_Val(&o->fit_limit, &w->fit_limit);
}

static void to_GridLineNames(cuo_modding_types_grid_line_names_t *w, const cuo_GridLineNames *v)
{
    w->names.len = v->names.len;
    w->names.ptr = cuo_alloc((v->names.len ? v->names.len : 1) * sizeof *w->names.ptr);
    for (size_t i0 = 0; i0 < v->names.len; i0++) {
        w->names.ptr[i0] = cuo__wstr_copy(v->names.items[i0]);
    }
}

static void from_GridLineNames(cuo_GridLineNames *o, const cuo_modding_types_grid_line_names_t *w)
{
    o->names.len = w->names.len;
    o->names.items = cuo_alloc((w->names.len ? w->names.len : 1) * sizeof *o->names.items);
    for (size_t i0 = 0; i0 < w->names.len; i0++) {
        o->names.items[i0] = cuo_strndup((const char *)w->names.ptr[i0].ptr, w->names.ptr[i0].len);
    }
}

static void to_GridRepeat(cuo_modding_types_grid_repeat_t *w, const cuo_GridRepeat *v)
{
    w->kind = (uint32_t)(v->kind) < 3u ? (v->kind) : 0;
    w->count = v->count;
    w->tracks.len = v->tracks.len;
    w->tracks.ptr = cuo_alloc((v->tracks.len ? v->tracks.len : 1) * sizeof *w->tracks.ptr);
    for (size_t i0 = 0; i0 < v->tracks.len; i0++) {
        to_GridTrack(&w->tracks.ptr[i0], &v->tracks.items[i0]);
    }
    w->line_names.len = v->line_names.len;
    w->line_names.ptr = cuo_alloc((v->line_names.len ? v->line_names.len : 1) * sizeof *w->line_names.ptr);
    for (size_t i1 = 0; i1 < v->line_names.len; i1++) {
        to_GridLineNames(&w->line_names.ptr[i1], &v->line_names.items[i1]);
    }
}

static void from_GridRepeat(cuo_GridRepeat *o, const cuo_modding_types_grid_repeat_t *w)
{
    o->kind = w->kind;
    o->count = w->count;
    o->tracks.len = w->tracks.len;
    o->tracks.items = cuo_alloc((w->tracks.len ? w->tracks.len : 1) * sizeof *o->tracks.items);
    for (size_t i0 = 0; i0 < w->tracks.len; i0++) {
        from_GridTrack(&o->tracks.items[i0], &w->tracks.ptr[i0]);
    }
    o->line_names.len = w->line_names.len;
    o->line_names.items = cuo_alloc((w->line_names.len ? w->line_names.len : 1) * sizeof *o->line_names.items);
    for (size_t i1 = 0; i1 < w->line_names.len; i1++) {
        from_GridLineNames(&o->line_names.items[i1], &w->line_names.ptr[i1]);
    }
}

static void to_GridTemplateTrack(cuo_modding_types_grid_template_track_t *w, const cuo_GridTemplateTrack *v)
{
    to_GridTrack(&w->track, &v->track);
    w->repeat.is_some = v->repeat != NULL;
    if (v->repeat) {
        to_GridRepeat(&w->repeat.val, &(*v->repeat));
    }
}

static void from_GridTemplateTrack(cuo_GridTemplateTrack *o, const cuo_modding_types_grid_template_track_t *w)
{
    from_GridTrack(&o->track, &w->track);
    o->repeat = NULL;
    if (w->repeat.is_some) {
        cuo_GridRepeat *p0 = cuo_alloc(sizeof *p0);
        from_GridRepeat(&(*p0), &w->repeat.val);
        o->repeat = p0;
    }
}

static void to_GridArea(cuo_modding_types_grid_area_t *w, const cuo_GridArea *v)
{
    w->name = cuo__wstr_copy(v->name);
    w->row_start = v->row_start;
    w->row_end = v->row_end;
    w->column_start = v->column_start;
    w->column_end = v->column_end;
}

static void from_GridArea(cuo_GridArea *o, const cuo_modding_types_grid_area_t *w)
{
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->row_start = w->row_start;
    o->row_end = w->row_end;
    o->column_start = w->column_start;
    o->column_end = w->column_end;
}

static void to_GridTemplate(cuo_modding_types_grid_template_t *w, const cuo_GridTemplate *v)
{
    w->columns.len = v->columns.len;
    w->columns.ptr = cuo_alloc((v->columns.len ? v->columns.len : 1) * sizeof *w->columns.ptr);
    for (size_t i0 = 0; i0 < v->columns.len; i0++) {
        to_GridTemplateTrack(&w->columns.ptr[i0], &v->columns.items[i0]);
    }
    w->rows.len = v->rows.len;
    w->rows.ptr = cuo_alloc((v->rows.len ? v->rows.len : 1) * sizeof *w->rows.ptr);
    for (size_t i1 = 0; i1 < v->rows.len; i1++) {
        to_GridTemplateTrack(&w->rows.ptr[i1], &v->rows.items[i1]);
    }
    w->auto_rows.len = v->auto_rows.len;
    w->auto_rows.ptr = cuo_alloc((v->auto_rows.len ? v->auto_rows.len : 1) * sizeof *w->auto_rows.ptr);
    for (size_t i2 = 0; i2 < v->auto_rows.len; i2++) {
        to_GridTrack(&w->auto_rows.ptr[i2], &v->auto_rows.items[i2]);
    }
    w->auto_columns.len = v->auto_columns.len;
    w->auto_columns.ptr = cuo_alloc((v->auto_columns.len ? v->auto_columns.len : 1) * sizeof *w->auto_columns.ptr);
    for (size_t i3 = 0; i3 < v->auto_columns.len; i3++) {
        to_GridTrack(&w->auto_columns.ptr[i3], &v->auto_columns.items[i3]);
    }
    w->auto_flow = (uint32_t)(v->auto_flow) < 4u ? (v->auto_flow) : 0;
    w->areas.len = v->areas.len;
    w->areas.ptr = cuo_alloc((v->areas.len ? v->areas.len : 1) * sizeof *w->areas.ptr);
    for (size_t i4 = 0; i4 < v->areas.len; i4++) {
        to_GridArea(&w->areas.ptr[i4], &v->areas.items[i4]);
    }
    w->column_names.len = v->column_names.len;
    w->column_names.ptr = cuo_alloc((v->column_names.len ? v->column_names.len : 1) * sizeof *w->column_names.ptr);
    for (size_t i5 = 0; i5 < v->column_names.len; i5++) {
        to_GridLineNames(&w->column_names.ptr[i5], &v->column_names.items[i5]);
    }
    w->row_names.len = v->row_names.len;
    w->row_names.ptr = cuo_alloc((v->row_names.len ? v->row_names.len : 1) * sizeof *w->row_names.ptr);
    for (size_t i6 = 0; i6 < v->row_names.len; i6++) {
        to_GridLineNames(&w->row_names.ptr[i6], &v->row_names.items[i6]);
    }
}

static void from_GridTemplate(cuo_GridTemplate *o, const cuo_modding_types_grid_template_t *w)
{
    o->columns.len = w->columns.len;
    o->columns.items = cuo_alloc((w->columns.len ? w->columns.len : 1) * sizeof *o->columns.items);
    for (size_t i0 = 0; i0 < w->columns.len; i0++) {
        from_GridTemplateTrack(&o->columns.items[i0], &w->columns.ptr[i0]);
    }
    o->rows.len = w->rows.len;
    o->rows.items = cuo_alloc((w->rows.len ? w->rows.len : 1) * sizeof *o->rows.items);
    for (size_t i1 = 0; i1 < w->rows.len; i1++) {
        from_GridTemplateTrack(&o->rows.items[i1], &w->rows.ptr[i1]);
    }
    o->auto_rows.len = w->auto_rows.len;
    o->auto_rows.items = cuo_alloc((w->auto_rows.len ? w->auto_rows.len : 1) * sizeof *o->auto_rows.items);
    for (size_t i2 = 0; i2 < w->auto_rows.len; i2++) {
        from_GridTrack(&o->auto_rows.items[i2], &w->auto_rows.ptr[i2]);
    }
    o->auto_columns.len = w->auto_columns.len;
    o->auto_columns.items = cuo_alloc((w->auto_columns.len ? w->auto_columns.len : 1) * sizeof *o->auto_columns.items);
    for (size_t i3 = 0; i3 < w->auto_columns.len; i3++) {
        from_GridTrack(&o->auto_columns.items[i3], &w->auto_columns.ptr[i3]);
    }
    o->auto_flow = w->auto_flow;
    o->areas.len = w->areas.len;
    o->areas.items = cuo_alloc((w->areas.len ? w->areas.len : 1) * sizeof *o->areas.items);
    for (size_t i4 = 0; i4 < w->areas.len; i4++) {
        from_GridArea(&o->areas.items[i4], &w->areas.ptr[i4]);
    }
    o->column_names.len = w->column_names.len;
    o->column_names.items = cuo_alloc((w->column_names.len ? w->column_names.len : 1) * sizeof *o->column_names.items);
    for (size_t i5 = 0; i5 < w->column_names.len; i5++) {
        from_GridLineNames(&o->column_names.items[i5], &w->column_names.ptr[i5]);
    }
    o->row_names.len = w->row_names.len;
    o->row_names.items = cuo_alloc((w->row_names.len ? w->row_names.len : 1) * sizeof *o->row_names.items);
    for (size_t i6 = 0; i6 < w->row_names.len; i6++) {
        from_GridLineNames(&o->row_names.items[i6], &w->row_names.ptr[i6]);
    }
}

static void to_TextCompletion(cuo_modding_types_text_completion_t *w, const cuo_TextCompletion *v)
{
    w->entity = v->entity;
    w->prefix = cuo__wstr_copy(v->prefix);
    w->items.len = v->items.len;
    w->items.ptr = cuo_alloc((v->items.len ? v->items.len : 1) * sizeof *w->items.ptr);
    for (size_t i0 = 0; i0 < v->items.len; i0++) {
        w->items.ptr[i0] = cuo__wstr_copy(v->items.items[i0]);
    }
    w->selected = v->selected;
    w->pick.is_some = v->pick != NULL;
    if (v->pick) {
        w->pick.val = (*v->pick);
    }
}

static void from_TextCompletion(cuo_TextCompletion *o, const cuo_modding_types_text_completion_t *w)
{
    o->entity = w->entity;
    o->prefix = cuo_strndup((const char *)w->prefix.ptr, w->prefix.len);
    o->items.len = w->items.len;
    o->items.items = cuo_alloc((w->items.len ? w->items.len : 1) * sizeof *o->items.items);
    for (size_t i0 = 0; i0 < w->items.len; i0++) {
        o->items.items[i0] = cuo_strndup((const char *)w->items.ptr[i0].ptr, w->items.ptr[i0].len);
    }
    o->selected = w->selected;
    o->pick = NULL;
    if (w->pick.is_some) {
        uint32_t *p0 = cuo_alloc(sizeof *p0);
        (*p0) = w->pick.val;
        o->pick = p0;
    }
}

static void to_WorldMapMarker(cuo_modding_types_world_map_marker_t *w, const cuo_WorldMapMarker *v)
{
    w->name = cuo__wstr_copy(v->name);
    w->x = v->x;
    w->y = v->y;
    w->map = v->map;
    to_Color(&w->color, &v->color);
    w->name_hue = v->name_hue;
}

static void from_WorldMapMarker(cuo_WorldMapMarker *o, const cuo_modding_types_world_map_marker_t *w)
{
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
    o->x = w->x;
    o->y = w->y;
    o->map = w->map;
    from_Color(&o->color, &w->color);
    o->name_hue = w->name_hue;
}

static void to_WorldMapSelfLabel(cuo_modding_types_world_map_self_label_t *w, const cuo_WorldMapSelfLabel *v)
{
    w->name = cuo__wstr_copy(v->name);
}

static void from_WorldMapSelfLabel(cuo_WorldMapSelfLabel *o, const cuo_modding_types_world_map_self_label_t *w)
{
    o->name = cuo_strndup((const char *)w->name.ptr, w->name.len);
}

/* ── inserts ── */

cuo_comp cuo_Graphic_comp(const cuo_Graphic *v)
{
    cuo_modding_types_graphic_t *w = cuo_alloc(sizeof *w);
    to_Graphic(w, v);
    return cuo__comp(cuo_Graphic_id(), 1, w);
}
cuo_comp cuo_Hue_comp(const cuo_Hue *v)
{
    cuo_modding_types_hue_t *w = cuo_alloc(sizeof *w);
    to_Hue(w, v);
    return cuo__comp(cuo_Hue_id(), 2, w);
}
cuo_comp cuo_WorldPosition_comp(const cuo_WorldPosition *v)
{
    cuo_modding_types_world_position_t *w = cuo_alloc(sizeof *w);
    to_WorldPosition(w, v);
    return cuo__comp(cuo_WorldPosition_id(), 3, w);
}
cuo_comp cuo_Notoriety_comp(const cuo_Notoriety *v)
{
    cuo_modding_types_notoriety_t *w = cuo_alloc(sizeof *w);
    to_Notoriety(w, v);
    return cuo__comp(cuo_Notoriety_id(), 4, w);
}
cuo_comp cuo_EntityName_comp(const cuo_EntityName *v)
{
    cuo_modding_types_entity_name_t *w = cuo_alloc(sizeof *w);
    to_EntityName(w, v);
    return cuo__comp(cuo_EntityName_id(), 5, w);
}
cuo_comp cuo_Amount_comp(const cuo_Amount *v)
{
    cuo_modding_types_amount_t *w = cuo_alloc(sizeof *w);
    to_Amount(w, v);
    return cuo__comp(cuo_Amount_id(), 6, w);
}
cuo_comp cuo_Node_comp(const cuo_Node *v)
{
    cuo_modding_types_node_t *w = cuo_alloc(sizeof *w);
    to_Node(w, v);
    return cuo__comp(cuo_Node_id(), 7, w);
}
cuo_comp cuo_Text_comp(const cuo_Text *v)
{
    cuo_modding_types_text_t *w = cuo_alloc(sizeof *w);
    to_Text(w, v);
    return cuo__comp(cuo_Text_id(), 8, w);
}
cuo_comp cuo_TextFont_comp(const cuo_TextFont *v)
{
    cuo_modding_types_text_font_t *w = cuo_alloc(sizeof *w);
    to_TextFont(w, v);
    return cuo__comp(cuo_TextFont_id(), 9, w);
}
cuo_comp cuo_TextColor_comp(const cuo_TextColor *v)
{
    cuo_modding_types_text_color_t *w = cuo_alloc(sizeof *w);
    to_TextColor(w, v);
    return cuo__comp(cuo_TextColor_id(), 10, w);
}
cuo_comp cuo_BackgroundColor_comp(const cuo_BackgroundColor *v)
{
    cuo_modding_types_background_color_t *w = cuo_alloc(sizeof *w);
    to_BackgroundColor(w, v);
    return cuo__comp(cuo_BackgroundColor_id(), 11, w);
}
cuo_comp cuo_BorderRadius_comp(const cuo_BorderRadius *v)
{
    cuo_modding_types_border_radius_t *w = cuo_alloc(sizeof *w);
    to_BorderRadius(w, v);
    return cuo__comp(cuo_BorderRadius_id(), 12, w);
}
cuo_comp cuo_ChildOf_comp(const cuo_ChildOf *v)
{
    cuo_modding_types_child_of_t *w = cuo_alloc(sizeof *w);
    to_ChildOf(w, v);
    return cuo__comp(cuo_ChildOf_id(), 13, w);
}
cuo_comp cuo_UiMovable_comp(void) { return cuo__comp(cuo_UiMovable_id(), 14, NULL); }
cuo_comp cuo_UiNoWindowDrag_comp(void) { return cuo__comp(cuo_UiNoWindowDrag_id(), 15, NULL); }
cuo_comp cuo_GlobalZIndex_comp(const cuo_GlobalZIndex *v)
{
    cuo_modding_types_global_z_index_t *w = cuo_alloc(sizeof *w);
    to_GlobalZIndex(w, v);
    return cuo__comp(cuo_GlobalZIndex_id(), 16, w);
}
cuo_comp cuo_Interaction_comp(const cuo_Interaction *v)
{
    cuo_modding_types_interaction_t *w = cuo_alloc(sizeof *w);
    to_Interaction(w, v);
    return cuo__comp(cuo_Interaction_id(), 17, w);
}
cuo_comp cuo_Facing_comp(const cuo_Facing *v)
{
    cuo_modding_types_facing_t *w = cuo_alloc(sizeof *w);
    to_Facing(w, v);
    return cuo__comp(cuo_Facing_id(), 18, w);
}
cuo_comp cuo_ContainerSlotPosition_comp(const cuo_ContainerSlotPosition *v)
{
    cuo_modding_types_container_slot_position_t *w = cuo_alloc(sizeof *w);
    to_ContainerSlotPosition(w, v);
    return cuo__comp(cuo_ContainerSlotPosition_id(), 19, w);
}
cuo_comp cuo_ContainerWindow_comp(const cuo_ContainerWindow *v)
{
    cuo_modding_types_container_window_t *w = cuo_alloc(sizeof *w);
    to_ContainerWindow(w, v);
    return cuo__comp(cuo_ContainerWindow_id(), 20, w);
}
cuo_comp cuo_ContainerGumpTag_comp(const cuo_ContainerGumpTag *v)
{
    cuo_modding_types_container_gump_tag_t *w = cuo_alloc(sizeof *w);
    to_ContainerGumpTag(w, v);
    return cuo__comp(cuo_ContainerGumpTag_id(), 21, w);
}
cuo_comp cuo_GridContainerWindow_comp(const cuo_GridContainerWindow *v)
{
    cuo_modding_types_grid_container_window_t *w = cuo_alloc(sizeof *w);
    to_GridContainerWindow(w, v);
    return cuo__comp(cuo_GridContainerWindow_id(), 22, w);
}
cuo_comp cuo_GridLootWindow_comp(const cuo_GridLootWindow *v)
{
    cuo_modding_types_grid_loot_window_t *w = cuo_alloc(sizeof *w);
    to_GridLootWindow(w, v);
    return cuo__comp(cuo_GridLootWindow_id(), 23, w);
}
cuo_comp cuo_HealthBarWindow_comp(const cuo_HealthBarWindow *v)
{
    cuo_modding_types_health_bar_window_t *w = cuo_alloc(sizeof *w);
    to_HealthBarWindow(w, v);
    return cuo__comp(cuo_HealthBarWindow_id(), 24, w);
}
cuo_comp cuo_Player_comp(void) { return cuo__comp(cuo_Player_id(), 25, NULL); }
cuo_comp cuo_UiAnchorable_comp(const cuo_UiAnchorable *v)
{
    cuo_modding_types_ui_anchorable_t *w = cuo_alloc(sizeof *w);
    to_UiAnchorable(w, v);
    return cuo__comp(cuo_UiAnchorable_id(), 26, w);
}
cuo_comp cuo_BorderColor_comp(const cuo_BorderColor *v)
{
    cuo_modding_types_border_color_t *w = cuo_alloc(sizeof *w);
    to_BorderColor(w, v);
    return cuo__comp(cuo_BorderColor_id(), 27, w);
}
cuo_comp cuo_UOButton_comp(const cuo_UOButton *v)
{
    cuo_modding_types_uo_button_t *w = cuo_alloc(sizeof *w);
    to_UoButton(w, v);
    return cuo__comp(cuo_UOButton_id(), 28, w);
}
cuo_comp cuo_ContainerItemUI_comp(const cuo_ContainerItemUI *v)
{
    cuo_modding_types_container_item_ui_t *w = cuo_alloc(sizeof *w);
    to_ContainerItemUi(w, v);
    return cuo__comp(cuo_ContainerItemUI_id(), 29, w);
}
cuo_comp cuo_UiContainsByBounds_comp(void) { return cuo__comp(cuo_UiContainsByBounds_id(), 30, NULL); }
cuo_comp cuo_UiCustom_comp(const cuo_UiCustom *v)
{
    cuo_modding_types_ui_custom_t *w = cuo_alloc(sizeof *w);
    to_UiCustom(w, v);
    return cuo__comp(cuo_UiCustom_id(), 31, w);
}
cuo_comp cuo_EditableText_comp(const cuo_EditableText *v)
{
    cuo_modding_types_editable_text_t *w = cuo_alloc(sizeof *w);
    to_EditableText(w, v);
    return cuo__comp(cuo_EditableText_id(), 32, w);
}
cuo_comp cuo_UiHoverTint_comp(const cuo_UiHoverTint *v)
{
    cuo_modding_types_ui_hover_tint_t *w = cuo_alloc(sizeof *w);
    to_UiHoverTint(w, v);
    return cuo__comp(cuo_UiHoverTint_id(), 33, w);
}
cuo_comp cuo_UiMovableNoDrag_comp(void) { return cuo__comp(cuo_UiMovableNoDrag_id(), 34, NULL); }
cuo_comp cuo_UiName_comp(const cuo_UiName *v)
{
    cuo_modding_types_ui_name_t *w = cuo_alloc(sizeof *w);
    to_UiName(w, v);
    return cuo__comp(cuo_UiName_id(), 35, w);
}
cuo_comp cuo_UiNoBlur_comp(void) { return cuo__comp(cuo_UiNoBlur_id(), 36, NULL); }
cuo_comp cuo_NoPickup_comp(void) { return cuo__comp(cuo_NoPickup_id(), 37, NULL); }
cuo_comp cuo_UiNoRightClickClose_comp(void) { return cuo__comp(cuo_UiNoRightClickClose_id(), 38, NULL); }
cuo_comp cuo_OptionsWindow_comp(void) { return cuo__comp(cuo_OptionsWindow_id(), 39, NULL); }
cuo_comp cuo_UiPopup_comp(void) { return cuo__comp(cuo_UiPopup_id(), 40, NULL); }
cuo_comp cuo_UiResizable_comp(const cuo_UiResizable *v)
{
    cuo_modding_types_ui_resizable_t *w = cuo_alloc(sizeof *w);
    to_UiResizable(w, v);
    return cuo__comp(cuo_UiResizable_id(), 41, w);
}
cuo_comp cuo_ScrollPosition_comp(const cuo_ScrollPosition *v)
{
    cuo_modding_types_scroll_position_t *w = cuo_alloc(sizeof *w);
    to_ScrollPosition(w, v);
    return cuo__comp(cuo_ScrollPosition_id(), 42, w);
}
cuo_comp cuo_UiScrollbar_comp(const cuo_UiScrollbar *v)
{
    cuo_modding_types_ui_scrollbar_t *w = cuo_alloc(sizeof *w);
    to_UiScrollbar(w, v);
    return cuo__comp(cuo_UiScrollbar_id(), 43, w);
}
cuo_comp cuo_StatLockButton_comp(const cuo_StatLockButton *v)
{
    cuo_modding_types_stat_lock_button_t *w = cuo_alloc(sizeof *w);
    to_StatLockButton(w, v);
    return cuo__comp(cuo_StatLockButton_id(), 44, w);
}
cuo_comp cuo_StatusBarWindow_comp(const cuo_StatusBarWindow *v)
{
    cuo_modding_types_status_bar_window_t *w = cuo_alloc(sizeof *w);
    to_StatusBarWindow(w, v);
    return cuo__comp(cuo_StatusBarWindow_id(), 45, w);
}
cuo_comp cuo_ModSupersedes_comp(const cuo_ModSupersedes *v)
{
    cuo_modding_types_mod_supersedes_t *w = cuo_alloc(sizeof *w);
    to_ModSupersedes(w, v);
    return cuo__comp(cuo_ModSupersedes_id(), 46, w);
}
cuo_comp cuo_TextHue_comp(const cuo_TextHue *v)
{
    cuo_modding_types_text_hue_t *w = cuo_alloc(sizeof *w);
    to_TextHue(w, v);
    return cuo__comp(cuo_TextHue_id(), 47, w);
}
cuo_comp cuo_TextInput_comp(void) { return cuo__comp(cuo_TextInput_id(), 48, NULL); }
cuo_comp cuo_TextSpans_comp(const cuo_TextSpans *v)
{
    cuo_modding_types_text_spans_t *w = cuo_alloc(sizeof *w);
    to_TextSpans(w, v);
    return cuo__comp(cuo_TextSpans_id(), 49, w);
}
cuo_comp cuo_TextWrap_comp(const cuo_TextWrap *v)
{
    cuo_modding_types_text_wrap_t *w = cuo_alloc(sizeof *w);
    to_TextWrap(w, v);
    return cuo__comp(cuo_TextWrap_id(), 50, w);
}
cuo_comp cuo_UiTooltip_comp(const cuo_UiTooltip *v)
{
    cuo_modding_types_ui_tooltip_t *w = cuo_alloc(sizeof *w);
    to_UiTooltip(w, v);
    return cuo__comp(cuo_UiTooltip_id(), 51, w);
}
cuo_comp cuo_TopBar_comp(const cuo_TopBar *v)
{
    cuo_modding_types_top_bar_t *w = cuo_alloc(sizeof *w);
    to_TopBar(w, v);
    return cuo__comp(cuo_TopBar_id(), 52, w);
}
cuo_comp cuo_BuffGumpUI_comp(void) { return cuo__comp(cuo_BuffGumpUI_id(), 56, NULL); }
cuo_comp cuo_CombatBookWindow_comp(const cuo_CombatBookWindow *v)
{
    cuo_modding_types_combat_book_window_t *w = cuo_alloc(sizeof *w);
    to_CombatBookWindow(w, v);
    return cuo__comp(cuo_CombatBookWindow_id(), 57, w);
}
cuo_comp cuo_HouseDesignWindow_comp(const cuo_HouseDesignWindow *v)
{
    cuo_modding_types_house_design_window_t *w = cuo_alloc(sizeof *w);
    to_HouseDesignWindow(w, v);
    return cuo__comp(cuo_HouseDesignWindow_id(), 58, w);
}
cuo_comp cuo_JournalWindow_comp(const cuo_JournalWindow *v)
{
    cuo_modding_types_journal_window_t *w = cuo_alloc(sizeof *w);
    to_JournalWindow(w, v);
    return cuo__comp(cuo_JournalWindow_id(), 59, w);
}
cuo_comp cuo_LogoutGumpWindow_comp(void) { return cuo__comp(cuo_LogoutGumpWindow_id(), 60, NULL); }
cuo_comp cuo_MenuGumpWindow_comp(const cuo_MenuGumpWindow *v)
{
    cuo_modding_types_menu_gump_window_t *w = cuo_alloc(sizeof *w);
    to_MenuGumpWindow(w, v);
    return cuo__comp(cuo_MenuGumpWindow_id(), 61, w);
}
cuo_comp cuo_MessageBoxWindow_comp(void) { return cuo__comp(cuo_MessageBoxWindow_id(), 62, NULL); }
cuo_comp cuo_MiniMapWindow_comp(const cuo_MiniMapWindow *v)
{
    cuo_modding_types_mini_map_window_t *w = cuo_alloc(sizeof *w);
    to_MiniMapWindow(w, v);
    return cuo__comp(cuo_MiniMapWindow_id(), 63, w);
}
cuo_comp cuo_PaperdollWindow_comp(const cuo_PaperdollWindow *v)
{
    cuo_modding_types_paperdoll_window_t *w = cuo_alloc(sizeof *w);
    to_PaperdollWindow(w, v);
    return cuo__comp(cuo_PaperdollWindow_id(), 64, w);
}
cuo_comp cuo_PartyInviteWindow_comp(const cuo_PartyInviteWindow *v)
{
    cuo_modding_types_party_invite_window_t *w = cuo_alloc(sizeof *w);
    to_PartyInviteWindow(w, v);
    return cuo__comp(cuo_PartyInviteWindow_id(), 65, w);
}
cuo_comp cuo_PartyManifestWindow_comp(const cuo_PartyManifestWindow *v)
{
    cuo_modding_types_party_manifest_window_t *w = cuo_alloc(sizeof *w);
    to_PartyManifestWindow(w, v);
    return cuo__comp(cuo_PartyManifestWindow_id(), 66, w);
}
cuo_comp cuo_ProfileWindow_comp(const cuo_ProfileWindow *v)
{
    cuo_modding_types_profile_window_t *w = cuo_alloc(sizeof *w);
    to_ProfileWindow(w, v);
    return cuo__comp(cuo_ProfileWindow_id(), 67, w);
}
cuo_comp cuo_RacialBookWindow_comp(const cuo_RacialBookWindow *v)
{
    cuo_modding_types_racial_book_window_t *w = cuo_alloc(sizeof *w);
    to_RacialBookWindow(w, v);
    return cuo__comp(cuo_RacialBookWindow_id(), 68, w);
}
cuo_comp cuo_SkillsWindow_comp(const cuo_SkillsWindow *v)
{
    cuo_modding_types_skills_window_t *w = cuo_alloc(sizeof *w);
    to_SkillsWindow(w, v);
    return cuo__comp(cuo_SkillsWindow_id(), 69, w);
}
cuo_comp cuo_SpellbookWindow_comp(const cuo_SpellbookWindow *v)
{
    cuo_modding_types_spellbook_window_t *w = cuo_alloc(sizeof *w);
    to_SpellbookWindow(w, v);
    return cuo__comp(cuo_SpellbookWindow_id(), 70, w);
}
cuo_comp cuo_SplitMenuWindow_comp(const cuo_SplitMenuWindow *v)
{
    cuo_modding_types_split_menu_window_t *w = cuo_alloc(sizeof *w);
    to_SplitMenuWindow(w, v);
    return cuo__comp(cuo_SplitMenuWindow_id(), 71, w);
}
cuo_comp cuo_TipNoticeWindow_comp(const cuo_TipNoticeWindow *v)
{
    cuo_modding_types_tip_notice_window_t *w = cuo_alloc(sizeof *w);
    to_TipNoticeWindow(w, v);
    return cuo__comp(cuo_TipNoticeWindow_id(), 72, w);
}
cuo_comp cuo_TradeWindow_comp(const cuo_TradeWindow *v)
{
    cuo_modding_types_trade_window_t *w = cuo_alloc(sizeof *w);
    to_TradeWindow(w, v);
    return cuo__comp(cuo_TradeWindow_id(), 73, w);
}
cuo_comp cuo_WorldMapWindow_comp(void) { return cuo__comp(cuo_WorldMapWindow_id(), 74, NULL); }
cuo_comp cuo_CharCreationScene_comp(void) { return cuo__comp(cuo_CharCreationScene_id(), 75, NULL); }
cuo_comp cuo_CharacterSelectionScene_comp(void) { return cuo__comp(cuo_CharacterSelectionScene_id(), 76, NULL); }
cuo_comp cuo_GameScene_comp(void) { return cuo__comp(cuo_GameScene_id(), 77, NULL); }
cuo_comp cuo_LoginScene_comp(void) { return cuo__comp(cuo_LoginScene_id(), 78, NULL); }
cuo_comp cuo_LoginErrorScene_comp(void) { return cuo__comp(cuo_LoginErrorScene_id(), 79, NULL); }
cuo_comp cuo_ServerSelectionScene_comp(void) { return cuo__comp(cuo_ServerSelectionScene_id(), 80, NULL); }
cuo_comp cuo_GridPlacement_comp(const cuo_GridPlacement *v)
{
    cuo_modding_types_grid_placement_t *w = cuo_alloc(sizeof *w);
    to_GridPlacement(w, v);
    return cuo__comp(cuo_GridPlacement_id(), 81, w);
}
cuo_comp cuo_GridPlacementNames_comp(const cuo_GridPlacementNames *v)
{
    cuo_modding_types_grid_placement_names_t *w = cuo_alloc(sizeof *w);
    to_GridPlacementNames(w, v);
    return cuo__comp(cuo_GridPlacementNames_id(), 82, w);
}
cuo_comp cuo_GridTemplate_comp(const cuo_GridTemplate *v)
{
    cuo_modding_types_grid_template_t *w = cuo_alloc(sizeof *w);
    to_GridTemplate(w, v);
    return cuo__comp(cuo_GridTemplate_id(), 83, w);
}
cuo_comp cuo_ReadOnlyText_comp(void) { return cuo__comp(cuo_ReadOnlyText_id(), 85, NULL); }
cuo_comp cuo_WorldMapMarker_comp(const cuo_WorldMapMarker *v)
{
    cuo_modding_types_world_map_marker_t *w = cuo_alloc(sizeof *w);
    to_WorldMapMarker(w, v);
    return cuo__comp(cuo_WorldMapMarker_id(), 87, w);
}

cuo__own_eb cuo__typed_push(cuo__borrow_eb b, const cuo_comp *comp)
{
    void *w = (void *)comp->rec;
    switch (comp->kind) {
    case 1: return cuo_modding_components_method_entity_builder_graphic(b, w);
    case 2: return cuo_modding_components_method_entity_builder_hue(b, w);
    case 3: return cuo_modding_components_method_entity_builder_world_position(b, w);
    case 4: return cuo_modding_components_method_entity_builder_notoriety(b, w);
    case 5: return cuo_modding_components_method_entity_builder_name(b, w);
    case 6: return cuo_modding_components_method_entity_builder_amount(b, w);
    case 7: return cuo_modding_components_method_entity_builder_node(b, w);
    case 8: return cuo_modding_components_method_entity_builder_text(b, w);
    case 9: return cuo_modding_components_method_entity_builder_text_font(b, w);
    case 10: return cuo_modding_components_method_entity_builder_text_color(b, w);
    case 11: return cuo_modding_components_method_entity_builder_bg_color(b, w);
    case 12: return cuo_modding_components_method_entity_builder_border_radius(b, w);
    case 13: return cuo_modding_components_method_entity_builder_child_of(b, w);
    case 14: return cuo_modding_components_method_entity_builder_movable(b);
    case 15: return cuo_modding_components_method_entity_builder_no_window_drag(b);
    case 16: return cuo_modding_components_method_entity_builder_global_z(b, w);
    case 17: return cuo_modding_components_method_entity_builder_interaction(b, w);
    case 18: return cuo_modding_components_method_entity_builder_facing(b, w);
    case 19: return cuo_modding_components_method_entity_builder_slot_position(b, w);
    case 20: return cuo_modding_components_method_entity_builder_container(b, w);
    case 21: return cuo_modding_components_method_entity_builder_container_tag(b, w);
    case 22: return cuo_modding_components_method_entity_builder_grid_container(b, w);
    case 23: return cuo_modding_components_method_entity_builder_grid_loot(b, w);
    case 24: return cuo_modding_components_method_entity_builder_health_bar(b, w);
    case 25: return cuo_modding_components_method_entity_builder_player(b);
    case 26: return cuo_modding_components_method_entity_builder_anchorable(b, w);
    case 27: return cuo_modding_components_method_entity_builder_border_color(b, w);
    case 28: return cuo_modding_components_method_entity_builder_button(b, w);
    case 29: return cuo_modding_components_method_entity_builder_container_item(b, w);
    case 30: return cuo_modding_components_method_entity_builder_contains_by_bounds(b);
    case 31: return cuo_modding_components_method_entity_builder_custom(b, w);
    case 32: return cuo_modding_components_method_entity_builder_editable_text(b, w);
    case 33: return cuo_modding_components_method_entity_builder_hover_tint(b, w);
    case 34: return cuo_modding_components_method_entity_builder_movable_no_drag(b);
    case 35: return cuo_modding_components_method_entity_builder_ui_name(b, w);
    case 36: return cuo_modding_components_method_entity_builder_no_blur(b);
    case 37: return cuo_modding_components_method_entity_builder_no_pickup(b);
    case 38: return cuo_modding_components_method_entity_builder_no_right_click_close(b);
    case 39: return cuo_modding_components_method_entity_builder_options_window(b);
    case 40: return cuo_modding_components_method_entity_builder_popup(b);
    case 41: return cuo_modding_components_method_entity_builder_resizable(b, w);
    case 42: return cuo_modding_components_method_entity_builder_scroll(b, w);
    case 43: return cuo_modding_components_method_entity_builder_scrollbar(b, w);
    case 44: return cuo_modding_components_method_entity_builder_stat_lock_button(b, w);
    case 45: return cuo_modding_components_method_entity_builder_statusbar_window(b, w);
    case 46: return cuo_modding_components_method_entity_builder_supersedes(b, w);
    case 47: return cuo_modding_components_method_entity_builder_text_hue(b, w);
    case 48: return cuo_modding_components_method_entity_builder_text_input(b);
    case 49: return cuo_modding_components_method_entity_builder_text_spans(b, w);
    case 50: return cuo_modding_components_method_entity_builder_text_wrap(b, w);
    case 51: return cuo_modding_components_method_entity_builder_tooltip(b, w);
    case 52: return cuo_modding_components_method_entity_builder_topbar(b, w);
    case 56: return cuo_modding_components_method_entity_builder_buff(b);
    case 57: return cuo_modding_components_method_entity_builder_combat_book(b, w);
    case 58: return cuo_modding_components_method_entity_builder_house_design(b, w);
    case 59: return cuo_modding_components_method_entity_builder_journal(b, w);
    case 60: return cuo_modding_components_method_entity_builder_logout(b);
    case 61: return cuo_modding_components_method_entity_builder_menu(b, w);
    case 62: return cuo_modding_components_method_entity_builder_message_box(b);
    case 63: return cuo_modding_components_method_entity_builder_minimap(b, w);
    case 64: return cuo_modding_components_method_entity_builder_paperdoll(b, w);
    case 65: return cuo_modding_components_method_entity_builder_party_invite(b, w);
    case 66: return cuo_modding_components_method_entity_builder_party_manifest(b, w);
    case 67: return cuo_modding_components_method_entity_builder_profile(b, w);
    case 68: return cuo_modding_components_method_entity_builder_racial_book(b, w);
    case 69: return cuo_modding_components_method_entity_builder_gump_skills(b, w);
    case 70: return cuo_modding_components_method_entity_builder_spellbook(b, w);
    case 71: return cuo_modding_components_method_entity_builder_split_menu(b, w);
    case 72: return cuo_modding_components_method_entity_builder_tip_notice(b, w);
    case 73: return cuo_modding_components_method_entity_builder_trade(b, w);
    case 74: return cuo_modding_components_method_entity_builder_worldmap(b);
    case 75: return cuo_modding_components_method_entity_builder_character_creation(b);
    case 76: return cuo_modding_components_method_entity_builder_character_selection(b);
    case 77: return cuo_modding_components_method_entity_builder_game(b);
    case 78: return cuo_modding_components_method_entity_builder_login(b);
    case 79: return cuo_modding_components_method_entity_builder_login_error(b);
    case 80: return cuo_modding_components_method_entity_builder_server_selection(b);
    case 81: return cuo_modding_components_method_entity_builder_grid_placement(b, w);
    case 82: return cuo_modding_components_method_entity_builder_grid_placement_names(b, w);
    case 83: return cuo_modding_components_method_entity_builder_grid_template(b, w);
    case 85: return cuo_modding_components_method_entity_builder_read_only_text(b);
    case 87: return cuo_modding_components_method_entity_builder_marker(b, w);
    default: cuo__trap("cuo: unknown typed component");
    }
}

/* ── columns / sets ── */

const cuo_Hits *cuo_Hits_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_hits_t l;
    cuo_modding_components_column_hits(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Hits *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Hits(&out[i], &l.ptr[i]);
    cuo_modding_components_list_hits_free(&l);
    return out;
}

const cuo_Mana *cuo_Mana_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_mana_t l;
    cuo_modding_components_column_mana(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Mana *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Mana(&out[i], &l.ptr[i]);
    cuo_modding_components_list_mana_free(&l);
    return out;
}

const cuo_Stamina *cuo_Stamina_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_stamina_t l;
    cuo_modding_components_column_stamina(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Stamina *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Stamina(&out[i], &l.ptr[i]);
    cuo_modding_components_list_stamina_free(&l);
    return out;
}

const cuo_PlayerData *cuo_PlayerData_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_player_data_t l;
    cuo_modding_components_column_data(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_PlayerData *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_PlayerData(&out[i], &l.ptr[i]);
    cuo_modding_components_list_player_data_free(&l);
    return out;
}

const cuo_NetworkSerial *cuo_NetworkSerial_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_serial_t l;
    cuo_modding_components_column_serial(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_NetworkSerial *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Serial(&out[i], &l.ptr[i]);
    cuo_modding_components_list_serial_free(&l);
    return out;
}

const cuo_Graphic *cuo_Graphic_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_graphic_t l;
    cuo_modding_components_column_graphic(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Graphic *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Graphic(&out[i], &l.ptr[i]);
    cuo_modding_components_list_graphic_free(&l);
    return out;
}

void cuo_Graphic_set(cuo_query q, cuo_entity e, size_t term, const cuo_Graphic *v)
{
    cuo_modding_types_graphic_t w;
    to_Graphic(&w, v);
    cuo_modding_components_set_graphic(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_Hue *cuo_Hue_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_hue_t l;
    cuo_modding_components_column_hue(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Hue *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Hue(&out[i], &l.ptr[i]);
    cuo_modding_components_list_hue_free(&l);
    return out;
}

void cuo_Hue_set(cuo_query q, cuo_entity e, size_t term, const cuo_Hue *v)
{
    cuo_modding_types_hue_t w;
    to_Hue(&w, v);
    cuo_modding_components_set_hue(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_WorldPosition *cuo_WorldPosition_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_world_position_t l;
    cuo_modding_components_column_world_position(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_WorldPosition *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_WorldPosition(&out[i], &l.ptr[i]);
    cuo_modding_components_list_world_position_free(&l);
    return out;
}

void cuo_WorldPosition_set(cuo_query q, cuo_entity e, size_t term, const cuo_WorldPosition *v)
{
    cuo_modding_types_world_position_t w;
    to_WorldPosition(&w, v);
    cuo_modding_components_set_world_position(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_Notoriety *cuo_Notoriety_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_notoriety_t l;
    cuo_modding_components_column_notoriety(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Notoriety *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Notoriety(&out[i], &l.ptr[i]);
    cuo_modding_components_list_notoriety_free(&l);
    return out;
}

void cuo_Notoriety_set(cuo_query q, cuo_entity e, size_t term, const cuo_Notoriety *v)
{
    cuo_modding_types_notoriety_t w;
    to_Notoriety(&w, v);
    cuo_modding_components_set_notoriety(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_EntityName *cuo_EntityName_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_entity_name_t l;
    cuo_modding_components_column_name(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_EntityName *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_EntityName(&out[i], &l.ptr[i]);
    cuo_modding_components_list_entity_name_free(&l);
    return out;
}

void cuo_EntityName_set(cuo_query q, cuo_entity e, size_t term, const cuo_EntityName *v)
{
    cuo_modding_types_entity_name_t w;
    to_EntityName(&w, v);
    cuo_modding_components_set_name(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_Amount *cuo_Amount_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_amount_t l;
    cuo_modding_components_column_amount(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Amount *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Amount(&out[i], &l.ptr[i]);
    cuo_modding_components_list_amount_free(&l);
    return out;
}

void cuo_Amount_set(cuo_query q, cuo_entity e, size_t term, const cuo_Amount *v)
{
    cuo_modding_types_amount_t w;
    to_Amount(&w, v);
    cuo_modding_components_set_amount(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_Node *cuo_Node_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_node_t l;
    cuo_modding_components_column_node(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Node *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Node(&out[i], &l.ptr[i]);
    cuo_modding_components_list_node_free(&l);
    return out;
}

void cuo_Node_set(cuo_query q, cuo_entity e, size_t term, const cuo_Node *v)
{
    cuo_modding_types_node_t w;
    to_Node(&w, v);
    cuo_modding_components_set_node(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_Text *cuo_Text_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_text_t l;
    cuo_modding_components_column_text(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Text *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Text(&out[i], &l.ptr[i]);
    cuo_modding_components_list_text_free(&l);
    return out;
}

void cuo_Text_set(cuo_query q, cuo_entity e, size_t term, const cuo_Text *v)
{
    cuo_modding_types_text_t w;
    to_Text(&w, v);
    cuo_modding_components_set_text(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TextFont *cuo_TextFont_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_text_font_t l;
    cuo_modding_components_column_text_font(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TextFont *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TextFont(&out[i], &l.ptr[i]);
    cuo_modding_components_list_text_font_free(&l);
    return out;
}

void cuo_TextFont_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextFont *v)
{
    cuo_modding_types_text_font_t w;
    to_TextFont(&w, v);
    cuo_modding_components_set_text_font(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TextColor *cuo_TextColor_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_text_color_t l;
    cuo_modding_components_column_text_color(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TextColor *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TextColor(&out[i], &l.ptr[i]);
    cuo_modding_components_list_text_color_free(&l);
    return out;
}

void cuo_TextColor_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextColor *v)
{
    cuo_modding_types_text_color_t w;
    to_TextColor(&w, v);
    cuo_modding_components_set_text_color(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_BackgroundColor *cuo_BackgroundColor_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_background_color_t l;
    cuo_modding_components_column_bg_color(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_BackgroundColor *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_BackgroundColor(&out[i], &l.ptr[i]);
    cuo_modding_components_list_background_color_free(&l);
    return out;
}

void cuo_BackgroundColor_set(cuo_query q, cuo_entity e, size_t term, const cuo_BackgroundColor *v)
{
    cuo_modding_types_background_color_t w;
    to_BackgroundColor(&w, v);
    cuo_modding_components_set_bg_color(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_BorderRadius *cuo_BorderRadius_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_border_radius_t l;
    cuo_modding_components_column_border_radius(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_BorderRadius *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_BorderRadius(&out[i], &l.ptr[i]);
    cuo_modding_components_list_border_radius_free(&l);
    return out;
}

void cuo_BorderRadius_set(cuo_query q, cuo_entity e, size_t term, const cuo_BorderRadius *v)
{
    cuo_modding_types_border_radius_t w;
    to_BorderRadius(&w, v);
    cuo_modding_components_set_border_radius(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ChildOf *cuo_ChildOf_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_child_of_t l;
    cuo_modding_components_column_child_of(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ChildOf *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ChildOf(&out[i], &l.ptr[i]);
    cuo_modding_components_list_child_of_free(&l);
    return out;
}

void cuo_ChildOf_set(cuo_query q, cuo_entity e, size_t term, const cuo_ChildOf *v)
{
    cuo_modding_types_child_of_t w;
    to_ChildOf(&w, v);
    cuo_modding_components_set_child_of(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_GlobalZIndex *cuo_GlobalZIndex_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_global_z_index_t l;
    cuo_modding_components_column_global_z(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_GlobalZIndex *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_GlobalZIndex(&out[i], &l.ptr[i]);
    cuo_modding_components_list_global_z_index_free(&l);
    return out;
}

void cuo_GlobalZIndex_set(cuo_query q, cuo_entity e, size_t term, const cuo_GlobalZIndex *v)
{
    cuo_modding_types_global_z_index_t w;
    to_GlobalZIndex(&w, v);
    cuo_modding_components_set_global_z(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_Interaction *cuo_Interaction_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_interaction_t l;
    cuo_modding_components_column_interaction(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Interaction *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Interaction(&out[i], &l.ptr[i]);
    cuo_modding_components_list_interaction_free(&l);
    return out;
}

void cuo_Interaction_set(cuo_query q, cuo_entity e, size_t term, const cuo_Interaction *v)
{
    cuo_modding_types_interaction_t w;
    to_Interaction(&w, v);
    cuo_modding_components_set_interaction(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_EquipmentSlots *cuo_EquipmentSlots_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_equipment_slots_t l;
    cuo_modding_components_column_equipment(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_EquipmentSlots *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_EquipmentSlots(&out[i], &l.ptr[i]);
    cuo_modding_components_list_equipment_slots_free(&l);
    return out;
}

const cuo_Facing *cuo_Facing_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_facing_t l;
    cuo_modding_components_column_facing(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_Facing *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Facing(&out[i], &l.ptr[i]);
    cuo_modding_components_list_facing_free(&l);
    return out;
}

void cuo_Facing_set(cuo_query q, cuo_entity e, size_t term, const cuo_Facing *v)
{
    cuo_modding_types_facing_t w;
    to_Facing(&w, v);
    cuo_modding_components_set_facing(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_EntityProperties *cuo_EntityProperties_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_entity_properties_t l;
    cuo_modding_components_column_properties(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_EntityProperties *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_EntityProperties(&out[i], &l.ptr[i]);
    cuo_modding_components_list_entity_properties_free(&l);
    return out;
}

const cuo_ServerFlags *cuo_ServerFlags_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_server_flags_t l;
    cuo_modding_components_column_server_flags(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ServerFlags *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ServerFlags(&out[i], &l.ptr[i]);
    cuo_modding_components_list_server_flags_free(&l);
    return out;
}

const cuo_ContainerSlotPosition *cuo_ContainerSlotPosition_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_container_slot_position_t l;
    cuo_modding_components_column_slot_position(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ContainerSlotPosition *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContainerSlotPosition(&out[i], &l.ptr[i]);
    cuo_modding_components_list_container_slot_position_free(&l);
    return out;
}

void cuo_ContainerSlotPosition_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerSlotPosition *v)
{
    cuo_modding_types_container_slot_position_t w;
    to_ContainerSlotPosition(&w, v);
    cuo_modding_components_set_slot_position(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ContainerWindow *cuo_ContainerWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_container_window_t l;
    cuo_modding_components_column_container(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ContainerWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContainerWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_container_window_free(&l);
    return out;
}

void cuo_ContainerWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerWindow *v)
{
    cuo_modding_types_container_window_t w;
    to_ContainerWindow(&w, v);
    cuo_modding_components_set_container(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ContainerGumpTag *cuo_ContainerGumpTag_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_container_gump_tag_t l;
    cuo_modding_components_column_container_tag(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ContainerGumpTag *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContainerGumpTag(&out[i], &l.ptr[i]);
    cuo_modding_components_list_container_gump_tag_free(&l);
    return out;
}

void cuo_ContainerGumpTag_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerGumpTag *v)
{
    cuo_modding_types_container_gump_tag_t w;
    to_ContainerGumpTag(&w, v);
    cuo_modding_components_set_container_tag(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_GridContainerWindow *cuo_GridContainerWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_grid_container_window_t l;
    cuo_modding_components_column_grid_container(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_GridContainerWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_GridContainerWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_grid_container_window_free(&l);
    return out;
}

void cuo_GridContainerWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridContainerWindow *v)
{
    cuo_modding_types_grid_container_window_t w;
    to_GridContainerWindow(&w, v);
    cuo_modding_components_set_grid_container(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_GridLootWindow *cuo_GridLootWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_grid_loot_window_t l;
    cuo_modding_components_column_grid_loot(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_GridLootWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_GridLootWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_grid_loot_window_free(&l);
    return out;
}

void cuo_GridLootWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridLootWindow *v)
{
    cuo_modding_types_grid_loot_window_t w;
    to_GridLootWindow(&w, v);
    cuo_modding_components_set_grid_loot(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_HealthBarWindow *cuo_HealthBarWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_health_bar_window_t l;
    cuo_modding_components_column_health_bar(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_HealthBarWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_HealthBarWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_health_bar_window_free(&l);
    return out;
}

void cuo_HealthBarWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_HealthBarWindow *v)
{
    cuo_modding_types_health_bar_window_t w;
    to_HealthBarWindow(&w, v);
    cuo_modding_components_set_health_bar(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ServerGump *cuo_ServerGump_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_server_gump_t l;
    cuo_modding_components_column_server(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ServerGump *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ServerGump(&out[i], &l.ptr[i]);
    cuo_modding_components_list_server_gump_free(&l);
    return out;
}

const cuo_StatLocks *cuo_StatLocks_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_stat_locks_t l;
    cuo_modding_components_column_stat_locks(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_StatLocks *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_StatLocks(&out[i], &l.ptr[i]);
    cuo_modding_components_list_stat_locks_free(&l);
    return out;
}

const cuo_UiAnchorable *cuo_UiAnchorable_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_anchorable_t l;
    cuo_modding_components_column_anchorable(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiAnchorable *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiAnchorable(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_anchorable_free(&l);
    return out;
}

void cuo_UiAnchorable_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiAnchorable *v)
{
    cuo_modding_types_ui_anchorable_t w;
    to_UiAnchorable(&w, v);
    cuo_modding_components_set_anchorable(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_BorderColor *cuo_BorderColor_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_border_color_t l;
    cuo_modding_components_column_border_color(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_BorderColor *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_BorderColor(&out[i], &l.ptr[i]);
    cuo_modding_components_list_border_color_free(&l);
    return out;
}

void cuo_BorderColor_set(cuo_query q, cuo_entity e, size_t term, const cuo_BorderColor *v)
{
    cuo_modding_types_border_color_t w;
    to_BorderColor(&w, v);
    cuo_modding_components_set_border_color(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UOButton *cuo_UOButton_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_uo_button_t l;
    cuo_modding_components_column_button(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UOButton *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UoButton(&out[i], &l.ptr[i]);
    cuo_modding_components_list_uo_button_free(&l);
    return out;
}

void cuo_UOButton_set(cuo_query q, cuo_entity e, size_t term, const cuo_UOButton *v)
{
    cuo_modding_types_uo_button_t w;
    to_UoButton(&w, v);
    cuo_modding_components_set_button(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ComputedNode *cuo_ComputedNode_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_computed_node_t l;
    cuo_modding_components_column_computed(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ComputedNode *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ComputedNode(&out[i], &l.ptr[i]);
    cuo_modding_components_list_computed_node_free(&l);
    return out;
}

const cuo_ContainerItemUI *cuo_ContainerItemUI_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_container_item_ui_t l;
    cuo_modding_components_column_container_item(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ContainerItemUI *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContainerItemUi(&out[i], &l.ptr[i]);
    cuo_modding_components_list_container_item_ui_free(&l);
    return out;
}

void cuo_ContainerItemUI_set(cuo_query q, cuo_entity e, size_t term, const cuo_ContainerItemUI *v)
{
    cuo_modding_types_container_item_ui_t w;
    to_ContainerItemUi(&w, v);
    cuo_modding_components_set_container_item(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UiCustom *cuo_UiCustom_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_custom_t l;
    cuo_modding_components_column_custom(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiCustom *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiCustom(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_custom_free(&l);
    return out;
}

void cuo_UiCustom_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiCustom *v)
{
    cuo_modding_types_ui_custom_t w;
    to_UiCustom(&w, v);
    cuo_modding_components_set_custom(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_EditableText *cuo_EditableText_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_editable_text_t l;
    cuo_modding_components_column_editable_text(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_EditableText *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_EditableText(&out[i], &l.ptr[i]);
    cuo_modding_components_list_editable_text_free(&l);
    return out;
}

void cuo_EditableText_set(cuo_query q, cuo_entity e, size_t term, const cuo_EditableText *v)
{
    cuo_modding_types_editable_text_t w;
    to_EditableText(&w, v);
    cuo_modding_components_set_editable_text(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UiHoverTint *cuo_UiHoverTint_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_hover_tint_t l;
    cuo_modding_components_column_hover_tint(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiHoverTint *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiHoverTint(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_hover_tint_free(&l);
    return out;
}

void cuo_UiHoverTint_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiHoverTint *v)
{
    cuo_modding_types_ui_hover_tint_t w;
    to_UiHoverTint(&w, v);
    cuo_modding_components_set_hover_tint(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UiName *cuo_UiName_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_name_t l;
    cuo_modding_components_column_ui_name(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiName *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiName(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_name_free(&l);
    return out;
}

void cuo_UiName_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiName *v)
{
    cuo_modding_types_ui_name_t w;
    to_UiName(&w, v);
    cuo_modding_components_set_ui_name(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UiResizable *cuo_UiResizable_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_resizable_t l;
    cuo_modding_components_column_resizable(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiResizable *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiResizable(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_resizable_free(&l);
    return out;
}

void cuo_UiResizable_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiResizable *v)
{
    cuo_modding_types_ui_resizable_t w;
    to_UiResizable(&w, v);
    cuo_modding_components_set_resizable(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ScrollPosition *cuo_ScrollPosition_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_scroll_position_t l;
    cuo_modding_components_column_scroll(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ScrollPosition *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ScrollPosition(&out[i], &l.ptr[i]);
    cuo_modding_components_list_scroll_position_free(&l);
    return out;
}

void cuo_ScrollPosition_set(cuo_query q, cuo_entity e, size_t term, const cuo_ScrollPosition *v)
{
    cuo_modding_types_scroll_position_t w;
    to_ScrollPosition(&w, v);
    cuo_modding_components_set_scroll(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UiScrollbar *cuo_UiScrollbar_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_scrollbar_t l;
    cuo_modding_components_column_scrollbar(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiScrollbar *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiScrollbar(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_scrollbar_free(&l);
    return out;
}

void cuo_UiScrollbar_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiScrollbar *v)
{
    cuo_modding_types_ui_scrollbar_t w;
    to_UiScrollbar(&w, v);
    cuo_modding_components_set_scrollbar(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_StatLockButton *cuo_StatLockButton_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_stat_lock_button_t l;
    cuo_modding_components_column_stat_lock_button(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_StatLockButton *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_StatLockButton(&out[i], &l.ptr[i]);
    cuo_modding_components_list_stat_lock_button_free(&l);
    return out;
}

void cuo_StatLockButton_set(cuo_query q, cuo_entity e, size_t term, const cuo_StatLockButton *v)
{
    cuo_modding_types_stat_lock_button_t w;
    to_StatLockButton(&w, v);
    cuo_modding_components_set_stat_lock_button(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_StatusBarWindow *cuo_StatusBarWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_status_bar_window_t l;
    cuo_modding_components_column_statusbar_window(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_StatusBarWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_StatusBarWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_status_bar_window_free(&l);
    return out;
}

void cuo_StatusBarWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_StatusBarWindow *v)
{
    cuo_modding_types_status_bar_window_t w;
    to_StatusBarWindow(&w, v);
    cuo_modding_components_set_statusbar_window(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ModSupersedes *cuo_ModSupersedes_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_mod_supersedes_t l;
    cuo_modding_components_column_supersedes(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ModSupersedes *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ModSupersedes(&out[i], &l.ptr[i]);
    cuo_modding_components_list_mod_supersedes_free(&l);
    return out;
}

void cuo_ModSupersedes_set(cuo_query q, cuo_entity e, size_t term, const cuo_ModSupersedes *v)
{
    cuo_modding_types_mod_supersedes_t w;
    to_ModSupersedes(&w, v);
    cuo_modding_components_set_supersedes(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TextHue *cuo_TextHue_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_text_hue_t l;
    cuo_modding_components_column_text_hue(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TextHue *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TextHue(&out[i], &l.ptr[i]);
    cuo_modding_components_list_text_hue_free(&l);
    return out;
}

void cuo_TextHue_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextHue *v)
{
    cuo_modding_types_text_hue_t w;
    to_TextHue(&w, v);
    cuo_modding_components_set_text_hue(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TextSpans *cuo_TextSpans_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_text_spans_t l;
    cuo_modding_components_column_text_spans(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TextSpans *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TextSpans(&out[i], &l.ptr[i]);
    cuo_modding_components_list_text_spans_free(&l);
    return out;
}

void cuo_TextSpans_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextSpans *v)
{
    cuo_modding_types_text_spans_t w;
    to_TextSpans(&w, v);
    cuo_modding_components_set_text_spans(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TextWrap *cuo_TextWrap_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_text_wrap_t l;
    cuo_modding_components_column_text_wrap(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TextWrap *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TextWrap(&out[i], &l.ptr[i]);
    cuo_modding_components_list_text_wrap_free(&l);
    return out;
}

void cuo_TextWrap_set(cuo_query q, cuo_entity e, size_t term, const cuo_TextWrap *v)
{
    cuo_modding_types_text_wrap_t w;
    to_TextWrap(&w, v);
    cuo_modding_components_set_text_wrap(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_UiTooltip *cuo_UiTooltip_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_ui_tooltip_t l;
    cuo_modding_components_column_tooltip(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_UiTooltip *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiTooltip(&out[i], &l.ptr[i]);
    cuo_modding_components_list_ui_tooltip_free(&l);
    return out;
}

void cuo_UiTooltip_set(cuo_query q, cuo_entity e, size_t term, const cuo_UiTooltip *v)
{
    cuo_modding_types_ui_tooltip_t w;
    to_UiTooltip(&w, v);
    cuo_modding_components_set_tooltip(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TopBar *cuo_TopBar_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_top_bar_t l;
    cuo_modding_components_column_topbar(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TopBar *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TopBar(&out[i], &l.ptr[i]);
    cuo_modding_components_list_top_bar_free(&l);
    return out;
}

void cuo_TopBar_set(cuo_query q, cuo_entity e, size_t term, const cuo_TopBar *v)
{
    cuo_modding_types_top_bar_t w;
    to_TopBar(&w, v);
    cuo_modding_components_set_topbar(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_MobAnimation *cuo_MobAnimation_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_mob_animation_t l;
    cuo_modding_components_column_animation(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_MobAnimation *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_MobAnimation(&out[i], &l.ptr[i]);
    cuo_modding_components_list_mob_animation_free(&l);
    return out;
}

const cuo_MobileSteps *cuo_MobileSteps_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_mobile_steps_t l;
    cuo_modding_components_column_mob_steps(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_MobileSteps *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_MobileSteps(&out[i], &l.ptr[i]);
    cuo_modding_components_list_mobile_steps_free(&l);
    return out;
}

const cuo_CombatBookWindow *cuo_CombatBookWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_combat_book_window_t l;
    cuo_modding_components_column_combat_book(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_CombatBookWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_CombatBookWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_combat_book_window_free(&l);
    return out;
}

void cuo_CombatBookWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_CombatBookWindow *v)
{
    cuo_modding_types_combat_book_window_t w;
    to_CombatBookWindow(&w, v);
    cuo_modding_components_set_combat_book(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_HouseDesignWindow *cuo_HouseDesignWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_house_design_window_t l;
    cuo_modding_components_column_house_design(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_HouseDesignWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_HouseDesignWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_house_design_window_free(&l);
    return out;
}

void cuo_HouseDesignWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_HouseDesignWindow *v)
{
    cuo_modding_types_house_design_window_t w;
    to_HouseDesignWindow(&w, v);
    cuo_modding_components_set_house_design(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_JournalWindow *cuo_JournalWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_journal_window_t l;
    cuo_modding_components_column_journal(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_JournalWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_JournalWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_journal_window_free(&l);
    return out;
}

void cuo_JournalWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_JournalWindow *v)
{
    cuo_modding_types_journal_window_t w;
    to_JournalWindow(&w, v);
    cuo_modding_components_set_journal(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_MenuGumpWindow *cuo_MenuGumpWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_menu_gump_window_t l;
    cuo_modding_components_column_menu(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_MenuGumpWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_MenuGumpWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_menu_gump_window_free(&l);
    return out;
}

void cuo_MenuGumpWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_MenuGumpWindow *v)
{
    cuo_modding_types_menu_gump_window_t w;
    to_MenuGumpWindow(&w, v);
    cuo_modding_components_set_menu(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_MiniMapWindow *cuo_MiniMapWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_mini_map_window_t l;
    cuo_modding_components_column_minimap(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_MiniMapWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_MiniMapWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_mini_map_window_free(&l);
    return out;
}

void cuo_MiniMapWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_MiniMapWindow *v)
{
    cuo_modding_types_mini_map_window_t w;
    to_MiniMapWindow(&w, v);
    cuo_modding_components_set_minimap(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_PaperdollWindow *cuo_PaperdollWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_paperdoll_window_t l;
    cuo_modding_components_column_paperdoll(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_PaperdollWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_PaperdollWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_paperdoll_window_free(&l);
    return out;
}

void cuo_PaperdollWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_PaperdollWindow *v)
{
    cuo_modding_types_paperdoll_window_t w;
    to_PaperdollWindow(&w, v);
    cuo_modding_components_set_paperdoll(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_PartyInviteWindow *cuo_PartyInviteWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_party_invite_window_t l;
    cuo_modding_components_column_party_invite(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_PartyInviteWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_PartyInviteWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_party_invite_window_free(&l);
    return out;
}

void cuo_PartyInviteWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_PartyInviteWindow *v)
{
    cuo_modding_types_party_invite_window_t w;
    to_PartyInviteWindow(&w, v);
    cuo_modding_components_set_party_invite(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_PartyManifestWindow *cuo_PartyManifestWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_party_manifest_window_t l;
    cuo_modding_components_column_party_manifest(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_PartyManifestWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_PartyManifestWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_party_manifest_window_free(&l);
    return out;
}

void cuo_PartyManifestWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_PartyManifestWindow *v)
{
    cuo_modding_types_party_manifest_window_t w;
    to_PartyManifestWindow(&w, v);
    cuo_modding_components_set_party_manifest(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_ProfileWindow *cuo_ProfileWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_profile_window_t l;
    cuo_modding_components_column_profile(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_ProfileWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ProfileWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_profile_window_free(&l);
    return out;
}

void cuo_ProfileWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_ProfileWindow *v)
{
    cuo_modding_types_profile_window_t w;
    to_ProfileWindow(&w, v);
    cuo_modding_components_set_profile(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_RacialBookWindow *cuo_RacialBookWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_racial_book_window_t l;
    cuo_modding_components_column_racial_book(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_RacialBookWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_RacialBookWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_racial_book_window_free(&l);
    return out;
}

void cuo_RacialBookWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_RacialBookWindow *v)
{
    cuo_modding_types_racial_book_window_t w;
    to_RacialBookWindow(&w, v);
    cuo_modding_components_set_racial_book(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_SkillsWindow *cuo_SkillsWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_skills_window_t l;
    cuo_modding_components_column_gump_skills(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_SkillsWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_SkillsWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_skills_window_free(&l);
    return out;
}

void cuo_SkillsWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_SkillsWindow *v)
{
    cuo_modding_types_skills_window_t w;
    to_SkillsWindow(&w, v);
    cuo_modding_components_set_gump_skills(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_SpellbookWindow *cuo_SpellbookWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_spellbook_window_t l;
    cuo_modding_components_column_spellbook(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_SpellbookWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_SpellbookWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_spellbook_window_free(&l);
    return out;
}

void cuo_SpellbookWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_SpellbookWindow *v)
{
    cuo_modding_types_spellbook_window_t w;
    to_SpellbookWindow(&w, v);
    cuo_modding_components_set_spellbook(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_SplitMenuWindow *cuo_SplitMenuWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_split_menu_window_t l;
    cuo_modding_components_column_split_menu(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_SplitMenuWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_SplitMenuWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_split_menu_window_free(&l);
    return out;
}

void cuo_SplitMenuWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_SplitMenuWindow *v)
{
    cuo_modding_types_split_menu_window_t w;
    to_SplitMenuWindow(&w, v);
    cuo_modding_components_set_split_menu(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TipNoticeWindow *cuo_TipNoticeWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_tip_notice_window_t l;
    cuo_modding_components_column_tip_notice(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TipNoticeWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TipNoticeWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_tip_notice_window_free(&l);
    return out;
}

void cuo_TipNoticeWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_TipNoticeWindow *v)
{
    cuo_modding_types_tip_notice_window_t w;
    to_TipNoticeWindow(&w, v);
    cuo_modding_components_set_tip_notice(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_TradeWindow *cuo_TradeWindow_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_trade_window_t l;
    cuo_modding_components_column_trade(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_TradeWindow *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_TradeWindow(&out[i], &l.ptr[i]);
    cuo_modding_components_list_trade_window_free(&l);
    return out;
}

void cuo_TradeWindow_set(cuo_query q, cuo_entity e, size_t term, const cuo_TradeWindow *v)
{
    cuo_modding_types_trade_window_t w;
    to_TradeWindow(&w, v);
    cuo_modding_components_set_trade(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_GridPlacement *cuo_GridPlacement_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_grid_placement_t l;
    cuo_modding_components_column_grid_placement(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_GridPlacement *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_GridPlacement(&out[i], &l.ptr[i]);
    cuo_modding_components_list_grid_placement_free(&l);
    return out;
}

void cuo_GridPlacement_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridPlacement *v)
{
    cuo_modding_types_grid_placement_t w;
    to_GridPlacement(&w, v);
    cuo_modding_components_set_grid_placement(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_GridPlacementNames *cuo_GridPlacementNames_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_grid_placement_names_t l;
    cuo_modding_components_column_grid_placement_names(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_GridPlacementNames *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_GridPlacementNames(&out[i], &l.ptr[i]);
    cuo_modding_components_list_grid_placement_names_free(&l);
    return out;
}

void cuo_GridPlacementNames_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridPlacementNames *v)
{
    cuo_modding_types_grid_placement_names_t w;
    to_GridPlacementNames(&w, v);
    cuo_modding_components_set_grid_placement_names(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_GridTemplate *cuo_GridTemplate_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_grid_template_t l;
    cuo_modding_components_column_grid_template(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_GridTemplate *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_GridTemplate(&out[i], &l.ptr[i]);
    cuo_modding_components_list_grid_template_free(&l);
    return out;
}

void cuo_GridTemplate_set(cuo_query q, cuo_entity e, size_t term, const cuo_GridTemplate *v)
{
    cuo_modding_types_grid_template_t w;
    to_GridTemplate(&w, v);
    cuo_modding_components_set_grid_template(cuo__typed_query(q), e, (uint8_t)term, &w);
}

const cuo_WorldMapMarker *cuo_WorldMapMarker_column(cuo_query q, size_t term)
{
    if (!q.len)
        return NULL;
    cuo_modding_components_list_world_map_marker_t l;
    cuo_modding_components_column_marker(cuo__typed_query(q), (uint8_t)term, &l);
    cuo_WorldMapMarker *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_WorldMapMarker(&out[i], &l.ptr[i]);
    cuo_modding_components_list_world_map_marker_free(&l);
    return out;
}

void cuo_WorldMapMarker_set(cuo_query q, cuo_entity e, size_t term, const cuo_WorldMapMarker *v)
{
    cuo_modding_types_world_map_marker_t w;
    to_WorldMapMarker(&w, v);
    cuo_modding_components_set_marker(cuo__typed_query(q), e, (uint8_t)term, &w);
}

/* ── resources (kind = cuo__res_cache.kind) ── */

size_t cuo__typed_res_size(uint16_t kind)
{
    switch (kind) {
    case 1: return sizeof(cuo_modding_types_mouse_input_t);
    case 2: return sizeof(cuo_modding_types_keyboard_input_t);
    case 3: return sizeof(cuo_modding_types_time_t);
    case 4: return sizeof(cuo_modding_types_game_context_t);
    case 5: return sizeof(cuo_modding_types_game_settings_t);
    case 6: return sizeof(cuo_modding_types_game_state_t);
    case 7: return sizeof(cuo_modding_types_container_positions_t);
    case 8: return sizeof(cuo_modding_types_host_hotkeys_t);
    case 9: return sizeof(cuo_modding_types_mod_hotkey_bindings_t);
    case 10: return sizeof(cuo_modding_types_world_single_click_t);
    case 11: return sizeof(cuo_modding_types_mod_options_schema_t);
    case 12: return sizeof(cuo_modding_types_mod_options_values_t);
    case 13: return sizeof(cuo_modding_types_player_buffs_t);
    case 14: return sizeof(cuo_modding_types_grabbed_item_t);
    case 15: return sizeof(cuo_modding_types_player_skills_t);
    case 16: return sizeof(cuo_modding_types_targeting_state_t);
    case 17: return sizeof(cuo_modding_types_ui_pick_t);
    case 18: return sizeof(cuo_modding_types_ui_surface_t);
    case 19: return sizeof(cuo_modding_types_text_caret_t);
    case 21: return sizeof(cuo_modding_types_party_t);
    case 22: return sizeof(cuo_modding_types_spellbooks_t);
    case 23: return sizeof(cuo_modding_types_player_steps_t);
    case 25: return sizeof(cuo_modding_types_input_focus_t);
    case 27: return sizeof(cuo_modding_types_text_completion_t);
    case 29: return sizeof(cuo_modding_types_world_map_self_label_t);
    default: cuo__trap("cuo: unknown typed resource");
    }
}

bool cuo__typed_res_get(uint16_t kind, int32_t handle, void *out)
{
    cuo_modding_components_borrow_res_t h = { handle };
    switch (kind) {
    case 1: return cuo_modding_components_get_mouse(h, out);
    case 2: return cuo_modding_components_get_keyboard(h, out);
    case 3: return cuo_modding_components_get_time(h, out);
    case 4: return cuo_modding_components_get_context(h, out);
    case 5: return cuo_modding_components_get_settings(h, out);
    case 6: return cuo_modding_components_get_state(h, out);
    case 7: return cuo_modding_components_get_container_positions(h, out);
    case 8: return cuo_modding_components_get_host_hotkeys(h, out);
    case 9: return cuo_modding_components_get_mod_hotkeys(h, out);
    case 10: return cuo_modding_components_get_world_single_click(h, out);
    case 11: return cuo_modding_components_get_schema(h, out);
    case 12: return cuo_modding_components_get_values(h, out);
    case 13: return cuo_modding_components_get_buffs(h, out);
    case 14: return cuo_modding_components_get_grabbed_item(h, out);
    case 15: return cuo_modding_components_get_skills(h, out);
    case 16: return cuo_modding_components_get_target_state(h, out);
    case 17: return cuo_modding_components_get_pick(h, out);
    case 18: return cuo_modding_components_get_surface(h, out);
    case 19: return cuo_modding_components_get_text_caret(h, out);
    case 21: return cuo_modding_components_get_party(h, out);
    case 22: return cuo_modding_components_get_player_spellbook(h, out);
    case 23: return cuo_modding_components_get_steps(h, out);
    case 25: return cuo_modding_components_get_focused_input(h, out);
    case 27: return cuo_modding_components_get_text_completion(h, out);
    case 29: return cuo_modding_components_get_self_label(h, out);
    default: cuo__trap("cuo: unknown typed resource");
    }
}

void cuo__typed_res_free(uint16_t kind, void *rec)
{
    switch (kind) {
    case 2: cuo_modding_types_keyboard_input_free(rec); break;
    case 4: cuo_modding_types_game_context_free(rec); break;
    case 7: cuo_modding_types_container_positions_free(rec); break;
    case 8: cuo_modding_types_host_hotkeys_free(rec); break;
    case 9: cuo_modding_types_mod_hotkey_bindings_free(rec); break;
    case 11: cuo_modding_types_mod_options_schema_free(rec); break;
    case 12: cuo_modding_types_mod_options_values_free(rec); break;
    case 13: cuo_modding_types_player_buffs_free(rec); break;
    case 15: cuo_modding_types_player_skills_free(rec); break;
    case 21: cuo_modding_types_party_free(rec); break;
    case 22: cuo_modding_types_spellbooks_free(rec); break;
    case 23: cuo_modding_types_player_steps_free(rec); break;
    case 27: cuo_modding_types_text_completion_free(rec); break;
    case 29: cuo_modding_types_world_map_self_label_free(rec); break;
    default: break;
    }
}

static bool res_MouseInput(const cuo__params *ps, cuo_param p, cuo_MouseInput *out)
{
    const cuo_modding_types_mouse_input_t *w = cuo__res_typed(ps, p, 1);
    if (w)
        from_MouseInput(out, w);
    return w != NULL;
}
bool cuo_MouseInput_res(const cuo_input *in, cuo_param p, cuo_MouseInput *out) { return res_MouseInput(in->params, p, out); }
bool cuo_MouseInput_obs_res(const cuo_obs *ev, cuo_param p, cuo_MouseInput *out) { return res_MouseInput(ev->params, p, out); }

static bool res_KeyboardInput(const cuo__params *ps, cuo_param p, cuo_KeyboardInput *out)
{
    const cuo_modding_types_keyboard_input_t *w = cuo__res_typed(ps, p, 2);
    if (w)
        from_KeyboardInput(out, w);
    return w != NULL;
}
bool cuo_KeyboardInput_res(const cuo_input *in, cuo_param p, cuo_KeyboardInput *out) { return res_KeyboardInput(in->params, p, out); }
bool cuo_KeyboardInput_obs_res(const cuo_obs *ev, cuo_param p, cuo_KeyboardInput *out) { return res_KeyboardInput(ev->params, p, out); }

static bool res_Time(const cuo__params *ps, cuo_param p, cuo_Time *out)
{
    const cuo_modding_types_time_t *w = cuo__res_typed(ps, p, 3);
    if (w)
        from_Time(out, w);
    return w != NULL;
}
bool cuo_Time_res(const cuo_input *in, cuo_param p, cuo_Time *out) { return res_Time(in->params, p, out); }
bool cuo_Time_obs_res(const cuo_obs *ev, cuo_param p, cuo_Time *out) { return res_Time(ev->params, p, out); }

static bool res_GameContext(const cuo__params *ps, cuo_param p, cuo_GameContext *out)
{
    const cuo_modding_types_game_context_t *w = cuo__res_typed(ps, p, 4);
    if (w)
        from_GameContext(out, w);
    return w != NULL;
}
bool cuo_GameContext_res(const cuo_input *in, cuo_param p, cuo_GameContext *out) { return res_GameContext(in->params, p, out); }
bool cuo_GameContext_obs_res(const cuo_obs *ev, cuo_param p, cuo_GameContext *out) { return res_GameContext(ev->params, p, out); }
static void put_GameContext(const cuo__params *ps, cuo_param p, const cuo_GameContext *v)
{
    cuo_modding_types_game_context_t w;
    to_GameContext(&w, v);
    cuo_modding_components_put_context(cuo__res_put(ps, p), &w);
}
void cuo_GameContext_put(const cuo_input *in, cuo_param p, const cuo_GameContext *v) { put_GameContext(in->params, p, v); }
void cuo_GameContext_obs_put(const cuo_obs *ev, cuo_param p, const cuo_GameContext *v) { put_GameContext(ev->params, p, v); }
void cuo_GameContext_set_resource(cuo_cmds *c, const cuo_GameContext *v)
{
    cuo_modding_types_game_context_t w;
    to_GameContext(&w, v);
    cuo_modding_components_set_resource_context(cuo__typed_cmds(c), &w);
}

static bool res_GameSettings(const cuo__params *ps, cuo_param p, cuo_GameSettings *out)
{
    const cuo_modding_types_game_settings_t *w = cuo__res_typed(ps, p, 5);
    if (w)
        from_GameSettings(out, w);
    return w != NULL;
}
bool cuo_GameSettings_res(const cuo_input *in, cuo_param p, cuo_GameSettings *out) { return res_GameSettings(in->params, p, out); }
bool cuo_GameSettings_obs_res(const cuo_obs *ev, cuo_param p, cuo_GameSettings *out) { return res_GameSettings(ev->params, p, out); }

static bool res_GameState(const cuo__params *ps, cuo_param p, cuo_GameState *out)
{
    const cuo_modding_types_game_state_t *w = cuo__res_typed(ps, p, 6);
    if (w)
        from_GameState(out, w);
    return w != NULL;
}
bool cuo_GameState_res(const cuo_input *in, cuo_param p, cuo_GameState *out) { return res_GameState(in->params, p, out); }
bool cuo_GameState_obs_res(const cuo_obs *ev, cuo_param p, cuo_GameState *out) { return res_GameState(ev->params, p, out); }
static void put_GameState(const cuo__params *ps, cuo_param p, const cuo_GameState *v)
{
    cuo_modding_types_game_state_t w;
    to_GameState(&w, v);
    cuo_modding_components_put_state(cuo__res_put(ps, p), &w);
}
void cuo_GameState_put(const cuo_input *in, cuo_param p, const cuo_GameState *v) { put_GameState(in->params, p, v); }
void cuo_GameState_obs_put(const cuo_obs *ev, cuo_param p, const cuo_GameState *v) { put_GameState(ev->params, p, v); }
void cuo_GameState_set_resource(cuo_cmds *c, const cuo_GameState *v)
{
    cuo_modding_types_game_state_t w;
    to_GameState(&w, v);
    cuo_modding_components_set_resource_state(cuo__typed_cmds(c), &w);
}

static bool res_ContainerPositions(const cuo__params *ps, cuo_param p, cuo_ContainerPositions *out)
{
    const cuo_modding_types_container_positions_t *w = cuo__res_typed(ps, p, 7);
    if (w)
        from_ContainerPositions(out, w);
    return w != NULL;
}
bool cuo_ContainerPositions_res(const cuo_input *in, cuo_param p, cuo_ContainerPositions *out) { return res_ContainerPositions(in->params, p, out); }
bool cuo_ContainerPositions_obs_res(const cuo_obs *ev, cuo_param p, cuo_ContainerPositions *out) { return res_ContainerPositions(ev->params, p, out); }
static void put_ContainerPositions(const cuo__params *ps, cuo_param p, const cuo_ContainerPositions *v)
{
    cuo_modding_types_container_positions_t w;
    to_ContainerPositions(&w, v);
    cuo_modding_components_put_container_positions(cuo__res_put(ps, p), &w);
}
void cuo_ContainerPositions_put(const cuo_input *in, cuo_param p, const cuo_ContainerPositions *v) { put_ContainerPositions(in->params, p, v); }
void cuo_ContainerPositions_obs_put(const cuo_obs *ev, cuo_param p, const cuo_ContainerPositions *v) { put_ContainerPositions(ev->params, p, v); }
void cuo_ContainerPositions_set_resource(cuo_cmds *c, const cuo_ContainerPositions *v)
{
    cuo_modding_types_container_positions_t w;
    to_ContainerPositions(&w, v);
    cuo_modding_components_set_resource_container_positions(cuo__typed_cmds(c), &w);
}

static bool res_HostHotkeys(const cuo__params *ps, cuo_param p, cuo_HostHotkeys *out)
{
    const cuo_modding_types_host_hotkeys_t *w = cuo__res_typed(ps, p, 8);
    if (w)
        from_HostHotkeys(out, w);
    return w != NULL;
}
bool cuo_HostHotkeys_res(const cuo_input *in, cuo_param p, cuo_HostHotkeys *out) { return res_HostHotkeys(in->params, p, out); }
bool cuo_HostHotkeys_obs_res(const cuo_obs *ev, cuo_param p, cuo_HostHotkeys *out) { return res_HostHotkeys(ev->params, p, out); }

static bool res_ModHotkeyBindings(const cuo__params *ps, cuo_param p, cuo_ModHotkeyBindings *out)
{
    const cuo_modding_types_mod_hotkey_bindings_t *w = cuo__res_typed(ps, p, 9);
    if (w)
        from_ModHotkeyBindings(out, w);
    return w != NULL;
}
bool cuo_ModHotkeyBindings_res(const cuo_input *in, cuo_param p, cuo_ModHotkeyBindings *out) { return res_ModHotkeyBindings(in->params, p, out); }
bool cuo_ModHotkeyBindings_obs_res(const cuo_obs *ev, cuo_param p, cuo_ModHotkeyBindings *out) { return res_ModHotkeyBindings(ev->params, p, out); }
static void put_ModHotkeyBindings(const cuo__params *ps, cuo_param p, const cuo_ModHotkeyBindings *v)
{
    cuo_modding_types_mod_hotkey_bindings_t w;
    to_ModHotkeyBindings(&w, v);
    cuo_modding_components_put_mod_hotkeys(cuo__res_put(ps, p), &w);
}
void cuo_ModHotkeyBindings_put(const cuo_input *in, cuo_param p, const cuo_ModHotkeyBindings *v) { put_ModHotkeyBindings(in->params, p, v); }
void cuo_ModHotkeyBindings_obs_put(const cuo_obs *ev, cuo_param p, const cuo_ModHotkeyBindings *v) { put_ModHotkeyBindings(ev->params, p, v); }
void cuo_ModHotkeyBindings_set_resource(cuo_cmds *c, const cuo_ModHotkeyBindings *v)
{
    cuo_modding_types_mod_hotkey_bindings_t w;
    to_ModHotkeyBindings(&w, v);
    cuo_modding_components_set_resource_mod_hotkeys(cuo__typed_cmds(c), &w);
}

static bool res_WorldSingleClick(const cuo__params *ps, cuo_param p, cuo_WorldSingleClick *out)
{
    const cuo_modding_types_world_single_click_t *w = cuo__res_typed(ps, p, 10);
    if (w)
        from_WorldSingleClick(out, w);
    return w != NULL;
}
bool cuo_WorldSingleClick_res(const cuo_input *in, cuo_param p, cuo_WorldSingleClick *out) { return res_WorldSingleClick(in->params, p, out); }
bool cuo_WorldSingleClick_obs_res(const cuo_obs *ev, cuo_param p, cuo_WorldSingleClick *out) { return res_WorldSingleClick(ev->params, p, out); }

static bool res_ModOptionsSchema(const cuo__params *ps, cuo_param p, cuo_ModOptionsSchema *out)
{
    const cuo_modding_types_mod_options_schema_t *w = cuo__res_typed(ps, p, 11);
    if (w)
        from_ModOptionsSchema(out, w);
    return w != NULL;
}
bool cuo_ModOptionsSchema_res(const cuo_input *in, cuo_param p, cuo_ModOptionsSchema *out) { return res_ModOptionsSchema(in->params, p, out); }
bool cuo_ModOptionsSchema_obs_res(const cuo_obs *ev, cuo_param p, cuo_ModOptionsSchema *out) { return res_ModOptionsSchema(ev->params, p, out); }
static void put_ModOptionsSchema(const cuo__params *ps, cuo_param p, const cuo_ModOptionsSchema *v)
{
    cuo_modding_types_mod_options_schema_t w;
    to_ModOptionsSchema(&w, v);
    cuo_modding_components_put_schema(cuo__res_put(ps, p), &w);
}
void cuo_ModOptionsSchema_put(const cuo_input *in, cuo_param p, const cuo_ModOptionsSchema *v) { put_ModOptionsSchema(in->params, p, v); }
void cuo_ModOptionsSchema_obs_put(const cuo_obs *ev, cuo_param p, const cuo_ModOptionsSchema *v) { put_ModOptionsSchema(ev->params, p, v); }
void cuo_ModOptionsSchema_set_resource(cuo_cmds *c, const cuo_ModOptionsSchema *v)
{
    cuo_modding_types_mod_options_schema_t w;
    to_ModOptionsSchema(&w, v);
    cuo_modding_components_set_resource_schema(cuo__typed_cmds(c), &w);
}

static bool res_ModOptionsValues(const cuo__params *ps, cuo_param p, cuo_ModOptionsValues *out)
{
    const cuo_modding_types_mod_options_values_t *w = cuo__res_typed(ps, p, 12);
    if (w)
        from_ModOptionsValues(out, w);
    return w != NULL;
}
bool cuo_ModOptionsValues_res(const cuo_input *in, cuo_param p, cuo_ModOptionsValues *out) { return res_ModOptionsValues(in->params, p, out); }
bool cuo_ModOptionsValues_obs_res(const cuo_obs *ev, cuo_param p, cuo_ModOptionsValues *out) { return res_ModOptionsValues(ev->params, p, out); }

static bool res_PlayerBuffs(const cuo__params *ps, cuo_param p, cuo_PlayerBuffs *out)
{
    const cuo_modding_types_player_buffs_t *w = cuo__res_typed(ps, p, 13);
    if (w)
        from_PlayerBuffs(out, w);
    return w != NULL;
}
bool cuo_PlayerBuffs_res(const cuo_input *in, cuo_param p, cuo_PlayerBuffs *out) { return res_PlayerBuffs(in->params, p, out); }
bool cuo_PlayerBuffs_obs_res(const cuo_obs *ev, cuo_param p, cuo_PlayerBuffs *out) { return res_PlayerBuffs(ev->params, p, out); }

static bool res_GrabbedItem(const cuo__params *ps, cuo_param p, cuo_GrabbedItem *out)
{
    const cuo_modding_types_grabbed_item_t *w = cuo__res_typed(ps, p, 14);
    if (w)
        from_GrabbedItem(out, w);
    return w != NULL;
}
bool cuo_GrabbedItem_res(const cuo_input *in, cuo_param p, cuo_GrabbedItem *out) { return res_GrabbedItem(in->params, p, out); }
bool cuo_GrabbedItem_obs_res(const cuo_obs *ev, cuo_param p, cuo_GrabbedItem *out) { return res_GrabbedItem(ev->params, p, out); }

static bool res_PlayerSkills(const cuo__params *ps, cuo_param p, cuo_PlayerSkills *out)
{
    const cuo_modding_types_player_skills_t *w = cuo__res_typed(ps, p, 15);
    if (w)
        from_PlayerSkills(out, w);
    return w != NULL;
}
bool cuo_PlayerSkills_res(const cuo_input *in, cuo_param p, cuo_PlayerSkills *out) { return res_PlayerSkills(in->params, p, out); }
bool cuo_PlayerSkills_obs_res(const cuo_obs *ev, cuo_param p, cuo_PlayerSkills *out) { return res_PlayerSkills(ev->params, p, out); }

static bool res_TargetingState(const cuo__params *ps, cuo_param p, cuo_TargetingState *out)
{
    const cuo_modding_types_targeting_state_t *w = cuo__res_typed(ps, p, 16);
    if (w)
        from_TargetingState(out, w);
    return w != NULL;
}
bool cuo_TargetingState_res(const cuo_input *in, cuo_param p, cuo_TargetingState *out) { return res_TargetingState(in->params, p, out); }
bool cuo_TargetingState_obs_res(const cuo_obs *ev, cuo_param p, cuo_TargetingState *out) { return res_TargetingState(ev->params, p, out); }

static bool res_UiPick(const cuo__params *ps, cuo_param p, cuo_UiPick *out)
{
    const cuo_modding_types_ui_pick_t *w = cuo__res_typed(ps, p, 17);
    if (w)
        from_UiPick(out, w);
    return w != NULL;
}
bool cuo_UiPick_res(const cuo_input *in, cuo_param p, cuo_UiPick *out) { return res_UiPick(in->params, p, out); }
bool cuo_UiPick_obs_res(const cuo_obs *ev, cuo_param p, cuo_UiPick *out) { return res_UiPick(ev->params, p, out); }

static bool res_UiSurface(const cuo__params *ps, cuo_param p, cuo_UiSurface *out)
{
    const cuo_modding_types_ui_surface_t *w = cuo__res_typed(ps, p, 18);
    if (w)
        from_UiSurface(out, w);
    return w != NULL;
}
bool cuo_UiSurface_res(const cuo_input *in, cuo_param p, cuo_UiSurface *out) { return res_UiSurface(in->params, p, out); }
bool cuo_UiSurface_obs_res(const cuo_obs *ev, cuo_param p, cuo_UiSurface *out) { return res_UiSurface(ev->params, p, out); }

static bool res_TextCaret(const cuo__params *ps, cuo_param p, cuo_TextCaret *out)
{
    const cuo_modding_types_text_caret_t *w = cuo__res_typed(ps, p, 19);
    if (w)
        from_TextCaret(out, w);
    return w != NULL;
}
bool cuo_TextCaret_res(const cuo_input *in, cuo_param p, cuo_TextCaret *out) { return res_TextCaret(in->params, p, out); }
bool cuo_TextCaret_obs_res(const cuo_obs *ev, cuo_param p, cuo_TextCaret *out) { return res_TextCaret(ev->params, p, out); }

static bool res_Party(const cuo__params *ps, cuo_param p, cuo_Party *out)
{
    const cuo_modding_types_party_t *w = cuo__res_typed(ps, p, 21);
    if (w)
        from_Party(out, w);
    return w != NULL;
}
bool cuo_Party_res(const cuo_input *in, cuo_param p, cuo_Party *out) { return res_Party(in->params, p, out); }
bool cuo_Party_obs_res(const cuo_obs *ev, cuo_param p, cuo_Party *out) { return res_Party(ev->params, p, out); }

static bool res_Spellbooks(const cuo__params *ps, cuo_param p, cuo_Spellbooks *out)
{
    const cuo_modding_types_spellbooks_t *w = cuo__res_typed(ps, p, 22);
    if (w)
        from_Spellbooks(out, w);
    return w != NULL;
}
bool cuo_Spellbooks_res(const cuo_input *in, cuo_param p, cuo_Spellbooks *out) { return res_Spellbooks(in->params, p, out); }
bool cuo_Spellbooks_obs_res(const cuo_obs *ev, cuo_param p, cuo_Spellbooks *out) { return res_Spellbooks(ev->params, p, out); }

static bool res_PlayerSteps(const cuo__params *ps, cuo_param p, cuo_PlayerSteps *out)
{
    const cuo_modding_types_player_steps_t *w = cuo__res_typed(ps, p, 23);
    if (w)
        from_PlayerSteps(out, w);
    return w != NULL;
}
bool cuo_PlayerSteps_res(const cuo_input *in, cuo_param p, cuo_PlayerSteps *out) { return res_PlayerSteps(in->params, p, out); }
bool cuo_PlayerSteps_obs_res(const cuo_obs *ev, cuo_param p, cuo_PlayerSteps *out) { return res_PlayerSteps(ev->params, p, out); }

static bool res_InputFocus(const cuo__params *ps, cuo_param p, cuo_InputFocus *out)
{
    const cuo_modding_types_input_focus_t *w = cuo__res_typed(ps, p, 25);
    if (w)
        from_InputFocus(out, w);
    return w != NULL;
}
bool cuo_InputFocus_res(const cuo_input *in, cuo_param p, cuo_InputFocus *out) { return res_InputFocus(in->params, p, out); }
bool cuo_InputFocus_obs_res(const cuo_obs *ev, cuo_param p, cuo_InputFocus *out) { return res_InputFocus(ev->params, p, out); }
static void put_InputFocus(const cuo__params *ps, cuo_param p, const cuo_InputFocus *v)
{
    cuo_modding_types_input_focus_t w;
    to_InputFocus(&w, v);
    cuo_modding_components_put_focused_input(cuo__res_put(ps, p), &w);
}
void cuo_InputFocus_put(const cuo_input *in, cuo_param p, const cuo_InputFocus *v) { put_InputFocus(in->params, p, v); }
void cuo_InputFocus_obs_put(const cuo_obs *ev, cuo_param p, const cuo_InputFocus *v) { put_InputFocus(ev->params, p, v); }
void cuo_InputFocus_set_resource(cuo_cmds *c, const cuo_InputFocus *v)
{
    cuo_modding_types_input_focus_t w;
    to_InputFocus(&w, v);
    cuo_modding_components_set_resource_focused_input(cuo__typed_cmds(c), &w);
}

static bool res_TextCompletion(const cuo__params *ps, cuo_param p, cuo_TextCompletion *out)
{
    const cuo_modding_types_text_completion_t *w = cuo__res_typed(ps, p, 27);
    if (w)
        from_TextCompletion(out, w);
    return w != NULL;
}
bool cuo_TextCompletion_res(const cuo_input *in, cuo_param p, cuo_TextCompletion *out) { return res_TextCompletion(in->params, p, out); }
bool cuo_TextCompletion_obs_res(const cuo_obs *ev, cuo_param p, cuo_TextCompletion *out) { return res_TextCompletion(ev->params, p, out); }
static void put_TextCompletion(const cuo__params *ps, cuo_param p, const cuo_TextCompletion *v)
{
    cuo_modding_types_text_completion_t w;
    to_TextCompletion(&w, v);
    cuo_modding_components_put_text_completion(cuo__res_put(ps, p), &w);
}
void cuo_TextCompletion_put(const cuo_input *in, cuo_param p, const cuo_TextCompletion *v) { put_TextCompletion(in->params, p, v); }
void cuo_TextCompletion_obs_put(const cuo_obs *ev, cuo_param p, const cuo_TextCompletion *v) { put_TextCompletion(ev->params, p, v); }
void cuo_TextCompletion_set_resource(cuo_cmds *c, const cuo_TextCompletion *v)
{
    cuo_modding_types_text_completion_t w;
    to_TextCompletion(&w, v);
    cuo_modding_components_set_resource_text_completion(cuo__typed_cmds(c), &w);
}

static bool res_WorldMapSelfLabel(const cuo__params *ps, cuo_param p, cuo_WorldMapSelfLabel *out)
{
    const cuo_modding_types_world_map_self_label_t *w = cuo__res_typed(ps, p, 29);
    if (w)
        from_WorldMapSelfLabel(out, w);
    return w != NULL;
}
bool cuo_WorldMapSelfLabel_res(const cuo_input *in, cuo_param p, cuo_WorldMapSelfLabel *out) { return res_WorldMapSelfLabel(in->params, p, out); }
bool cuo_WorldMapSelfLabel_obs_res(const cuo_obs *ev, cuo_param p, cuo_WorldMapSelfLabel *out) { return res_WorldMapSelfLabel(ev->params, p, out); }
static void put_WorldMapSelfLabel(const cuo__params *ps, cuo_param p, const cuo_WorldMapSelfLabel *v)
{
    cuo_modding_types_world_map_self_label_t w;
    to_WorldMapSelfLabel(&w, v);
    cuo_modding_components_put_self_label(cuo__res_put(ps, p), &w);
}
void cuo_WorldMapSelfLabel_put(const cuo_input *in, cuo_param p, const cuo_WorldMapSelfLabel *v) { put_WorldMapSelfLabel(in->params, p, v); }
void cuo_WorldMapSelfLabel_obs_put(const cuo_obs *ev, cuo_param p, const cuo_WorldMapSelfLabel *v) { put_WorldMapSelfLabel(ev->params, p, v); }
void cuo_WorldMapSelfLabel_set_resource(cuo_cmds *c, const cuo_WorldMapSelfLabel *v)
{
    cuo_modding_types_world_map_self_label_t w;
    to_WorldMapSelfLabel(&w, v);
    cuo_modding_components_set_resource_self_label(cuo__typed_cmds(c), &w);
}

/* ── events ── */

void cuo_ModChatMessage_send(cuo_cmds *c, const cuo_ModChatMessage *v)
{
    cuo_modding_types_chat_message_t w;
    to_ChatMessage(&w, v);
    cuo_modding_components_send_message(cuo__typed_cmds(c), &w);
}
static const cuo_ModChatMessage *events_message(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_chat_message_t l;
    cuo_modding_components_read_message((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ModChatMessage *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ChatMessage(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_chat_message_free(&l);
    return out;
}
const cuo_ModChatMessage *cuo_ModChatMessage_events(const cuo_input *in, cuo_param p, size_t *count) { return events_message(in->params, p, count); }
const cuo_ModChatMessage *cuo_ModChatMessage_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_message(ev->params, p, count); }

void cuo_PromptOpenedEvent_send(cuo_cmds *c, const cuo_PromptOpenedEvent *v)
{
    cuo_modding_types_prompt_opened_event_t w;
    to_PromptOpenedEvent(&w, v);
    cuo_modding_components_send_prompt(cuo__typed_cmds(c), &w);
}
static const cuo_PromptOpenedEvent *events_prompt(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_prompt_opened_event_t l;
    cuo_modding_components_read_prompt((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_PromptOpenedEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_PromptOpenedEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_prompt_opened_event_free(&l);
    return out;
}
const cuo_PromptOpenedEvent *cuo_PromptOpenedEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_prompt(in->params, p, count); }
const cuo_PromptOpenedEvent *cuo_PromptOpenedEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_prompt(ev->params, p, count); }

void cuo_ContainerEvent_send(cuo_cmds *c, const cuo_ContainerEvent *v)
{
    cuo_modding_types_container_event_t w;
    to_ContainerEvent(&w, v);
    cuo_modding_components_send_container_event(cuo__typed_cmds(c), &w);
}
static const cuo_ContainerEvent *events_container_event(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_container_event_t l;
    cuo_modding_components_read_container_event((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ContainerEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContainerEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_container_event_free(&l);
    return out;
}
const cuo_ContainerEvent *cuo_ContainerEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_container_event(in->params, p, count); }
const cuo_ContainerEvent *cuo_ContainerEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_container_event(ev->params, p, count); }

void cuo_ContainerSlotEvent_send(cuo_cmds *c, const cuo_ContainerSlotEvent *v)
{
    cuo_modding_types_container_slot_event_t w;
    to_ContainerSlotEvent(&w, v);
    cuo_modding_components_send_container_slot(cuo__typed_cmds(c), &w);
}
static const cuo_ContainerSlotEvent *events_container_slot(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_container_slot_event_t l;
    cuo_modding_components_read_container_slot((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ContainerSlotEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContainerSlotEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_container_slot_event_free(&l);
    return out;
}
const cuo_ContainerSlotEvent *cuo_ContainerSlotEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_container_slot(in->params, p, count); }
const cuo_ContainerSlotEvent *cuo_ContainerSlotEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_container_slot(ev->params, p, count); }

void cuo_ContextMenuEvent_send(cuo_cmds *c, const cuo_ContextMenuEvent *v)
{
    cuo_modding_types_context_menu_event_t w;
    to_ContextMenuEvent(&w, v);
    cuo_modding_components_send_context_menu(cuo__typed_cmds(c), &w);
}
static const cuo_ContextMenuEvent *events_context_menu(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_context_menu_event_t l;
    cuo_modding_components_read_context_menu((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ContextMenuEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ContextMenuEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_context_menu_event_free(&l);
    return out;
}
const cuo_ContextMenuEvent *cuo_ContextMenuEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_context_menu(in->params, p, count); }
const cuo_ContextMenuEvent *cuo_ContextMenuEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_context_menu(ev->params, p, count); }

void cuo_ModInputConsume_send(cuo_cmds *c, const cuo_ModInputConsume *v)
{
    cuo_modding_types_input_consume_t w;
    to_InputConsume(&w, v);
    cuo_modding_components_send_consume(cuo__typed_cmds(c), &w);
}
static const cuo_ModInputConsume *events_consume(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_input_consume_t l;
    cuo_modding_components_read_consume((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ModInputConsume *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_InputConsume(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_input_consume_free(&l);
    return out;
}
const cuo_ModInputConsume *cuo_ModInputConsume_events(const cuo_input *in, cuo_param p, size_t *count) { return events_consume(in->params, p, count); }
const cuo_ModInputConsume *cuo_ModInputConsume_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_consume(ev->params, p, count); }

void cuo_ModHotkeyFired_send(cuo_cmds *c, const cuo_ModHotkeyFired *v)
{
    cuo_modding_types_mod_hotkey_fired_t w;
    to_ModHotkeyFired(&w, v);
    cuo_modding_components_send_hotkey(cuo__typed_cmds(c), &w);
}
static const cuo_ModHotkeyFired *events_hotkey(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_mod_hotkey_fired_t l;
    cuo_modding_components_read_hotkey((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ModHotkeyFired *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ModHotkeyFired(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_mod_hotkey_fired_free(&l);
    return out;
}
const cuo_ModHotkeyFired *cuo_ModHotkeyFired_events(const cuo_input *in, cuo_param p, size_t *count) { return events_hotkey(in->params, p, count); }
const cuo_ModHotkeyFired *cuo_ModHotkeyFired_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_hotkey(ev->params, p, count); }

void cuo_ItemDropSent_send(cuo_cmds *c, const cuo_ItemDropSent *v)
{
    cuo_modding_types_item_drop_sent_t w;
    to_ItemDropSent(&w, v);
    cuo_modding_components_send_drop_sent(cuo__typed_cmds(c), &w);
}
static const cuo_ItemDropSent *events_drop_sent(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_item_drop_sent_t l;
    cuo_modding_components_read_drop_sent((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ItemDropSent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ItemDropSent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_item_drop_sent_free(&l);
    return out;
}
const cuo_ItemDropSent *cuo_ItemDropSent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_drop_sent(in->params, p, count); }
const cuo_ItemDropSent *cuo_ItemDropSent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_drop_sent(ev->params, p, count); }

void cuo_ItemMoveResult_send(cuo_cmds *c, const cuo_ItemMoveResult *v)
{
    cuo_modding_types_item_move_result_t w;
    to_ItemMoveResult(&w, v);
    cuo_modding_components_send_move_result(cuo__typed_cmds(c), &w);
}
static const cuo_ItemMoveResult *events_move_result(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_item_move_result_t l;
    cuo_modding_components_read_move_result((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ItemMoveResult *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ItemMoveResult(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_item_move_result_free(&l);
    return out;
}
const cuo_ItemMoveResult *cuo_ItemMoveResult_events(const cuo_input *in, cuo_param p, size_t *count) { return events_move_result(in->params, p, count); }
const cuo_ItemMoveResult *cuo_ItemMoveResult_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_move_result(ev->params, p, count); }

void cuo_LocalTargetResultEvent_send(cuo_cmds *c, const cuo_LocalTargetResultEvent *v)
{
    cuo_modding_types_local_target_result_event_t w;
    to_LocalTargetResultEvent(&w, v);
    cuo_modding_components_send_local_result(cuo__typed_cmds(c), &w);
}
static const cuo_LocalTargetResultEvent *events_local_result(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_local_target_result_event_t l;
    cuo_modding_components_read_local_result((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_LocalTargetResultEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_LocalTargetResultEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_local_target_result_event_free(&l);
    return out;
}
const cuo_LocalTargetResultEvent *cuo_LocalTargetResultEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_local_result(in->params, p, count); }
const cuo_LocalTargetResultEvent *cuo_LocalTargetResultEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_local_result(ev->params, p, count); }

void cuo_ModClick_send(cuo_cmds *c) { cuo_modding_components_send_click(cuo__typed_cmds(c)); }
static size_t events_click(const cuo__params *ps, cuo_param p)
{
    int32_t h = cuo__events_handle(ps, p);
    return h < 0 ? 0 : cuo_modding_components_read_click((cuo_modding_components_borrow_events_t){ h });
}
size_t cuo_ModClick_events(const cuo_input *in, cuo_param p) { return events_click(in->params, p); }
size_t cuo_ModClick_obs_events(const cuo_obs *ev, cuo_param p) { return events_click(ev->params, p); }

void cuo_ModHover_send(cuo_cmds *c, const cuo_ModHover *v)
{
    cuo_modding_types_ui_hover_t w;
    to_UiHover(&w, v);
    cuo_modding_components_send_hover(cuo__typed_cmds(c), &w);
}
static const cuo_ModHover *events_hover(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_ui_hover_t l;
    cuo_modding_components_read_hover((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ModHover *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiHover(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_ui_hover_free(&l);
    return out;
}
const cuo_ModHover *cuo_ModHover_events(const cuo_input *in, cuo_param p, size_t *count) { return events_hover(in->params, p, count); }
const cuo_ModHover *cuo_ModHover_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_hover(ev->params, p, count); }

void cuo_ModRightClick_send(cuo_cmds *c, const cuo_ModRightClick *v)
{
    cuo_modding_types_ui_right_click_t w;
    to_UiRightClick(&w, v);
    cuo_modding_components_send_right_click(cuo__typed_cmds(c), &w);
}
static const cuo_ModRightClick *events_right_click(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_ui_right_click_t l;
    cuo_modding_components_read_right_click((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ModRightClick *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_UiRightClick(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_ui_right_click_free(&l);
    return out;
}
const cuo_ModRightClick *cuo_ModRightClick_events(const cuo_input *in, cuo_param p, size_t *count) { return events_right_click(in->params, p, count); }
const cuo_ModRightClick *cuo_ModRightClick_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_right_click(ev->params, p, count); }

void cuo_ServerGumpClosedEvent_send(cuo_cmds *c, const cuo_ServerGumpClosedEvent *v)
{
    cuo_modding_types_server_gump_closed_event_t w;
    to_ServerGumpClosedEvent(&w, v);
    cuo_modding_components_send_server_closed(cuo__typed_cmds(c), &w);
}
static const cuo_ServerGumpClosedEvent *events_server_closed(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_server_gump_closed_event_t l;
    cuo_modding_components_read_server_closed((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ServerGumpClosedEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ServerGumpClosedEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_server_gump_closed_event_free(&l);
    return out;
}
const cuo_ServerGumpClosedEvent *cuo_ServerGumpClosedEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_server_closed(in->params, p, count); }
const cuo_ServerGumpClosedEvent *cuo_ServerGumpClosedEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_server_closed(ev->params, p, count); }

void cuo_ServerGumpOpenedEvent_send(cuo_cmds *c, const cuo_ServerGumpOpenedEvent *v)
{
    cuo_modding_types_server_gump_opened_event_t w;
    to_ServerGumpOpenedEvent(&w, v);
    cuo_modding_components_send_server_opened(cuo__typed_cmds(c), &w);
}
static const cuo_ServerGumpOpenedEvent *events_server_opened(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_server_gump_opened_event_t l;
    cuo_modding_components_read_server_opened((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ServerGumpOpenedEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ServerGumpOpenedEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_server_gump_opened_event_free(&l);
    return out;
}
const cuo_ServerGumpOpenedEvent *cuo_ServerGumpOpenedEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_server_opened(in->params, p, count); }
const cuo_ServerGumpOpenedEvent *cuo_ServerGumpOpenedEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_server_opened(ev->params, p, count); }

void cuo_ModMoveRequest_send(cuo_cmds *c, const cuo_ModMoveRequest *v)
{
    cuo_modding_types_mod_move_request_t w;
    to_ModMoveRequest(&w, v);
    cuo_modding_components_send_move_request(cuo__typed_cmds(c), &w);
}
static const cuo_ModMoveRequest *events_move_request(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_mod_move_request_t l;
    cuo_modding_components_read_move_request((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ModMoveRequest *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ModMoveRequest(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_mod_move_request_free(&l);
    return out;
}
const cuo_ModMoveRequest *cuo_ModMoveRequest_events(const cuo_input *in, cuo_param p, size_t *count) { return events_move_request(in->params, p, count); }
const cuo_ModMoveRequest *cuo_ModMoveRequest_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_move_request(ev->params, p, count); }

void cuo_CharacterSelection_send(cuo_cmds *c, const cuo_CharacterSelection *v)
{
    cuo_modding_types_character_selection_t w;
    to_CharacterSelection(&w, v);
    cuo_modding_components_send_character_list(cuo__typed_cmds(c), &w);
}
static const cuo_CharacterSelection *events_character_list(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_character_selection_t l;
    cuo_modding_components_read_character_list((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_CharacterSelection *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_CharacterSelection(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_character_selection_free(&l);
    return out;
}
const cuo_CharacterSelection *cuo_CharacterSelection_events(const cuo_input *in, cuo_param p, size_t *count) { return events_character_list(in->params, p, count); }
const cuo_CharacterSelection *cuo_CharacterSelection_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_character_list(ev->params, p, count); }

void cuo_LoginErrorsInfoEvent_send(cuo_cmds *c, const cuo_LoginErrorsInfoEvent *v)
{
    cuo_modding_types_login_errors_info_event_t w;
    to_LoginErrorsInfoEvent(&w, v);
    cuo_modding_components_send_login_error_info(cuo__typed_cmds(c), &w);
}
static const cuo_LoginErrorsInfoEvent *events_login_error_info(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_login_errors_info_event_t l;
    cuo_modding_components_read_login_error_info((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_LoginErrorsInfoEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_LoginErrorsInfoEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_login_errors_info_event_free(&l);
    return out;
}
const cuo_LoginErrorsInfoEvent *cuo_LoginErrorsInfoEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_login_error_info(in->params, p, count); }
const cuo_LoginErrorsInfoEvent *cuo_LoginErrorsInfoEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_login_error_info(ev->params, p, count); }

void cuo_ServerSelectionInfoEvent_send(cuo_cmds *c, const cuo_ServerSelectionInfoEvent *v)
{
    cuo_modding_types_server_selection_info_event_t w;
    to_ServerSelectionInfoEvent(&w, v);
    cuo_modding_components_send_server_list(cuo__typed_cmds(c), &w);
}
static const cuo_ServerSelectionInfoEvent *events_server_list(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_server_selection_info_event_t l;
    cuo_modding_components_read_server_list((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_ServerSelectionInfoEvent *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_ServerSelectionInfoEvent(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_server_selection_info_event_free(&l);
    return out;
}
const cuo_ServerSelectionInfoEvent *cuo_ServerSelectionInfoEvent_events(const cuo_input *in, cuo_param p, size_t *count) { return events_server_list(in->params, p, count); }
const cuo_ServerSelectionInfoEvent *cuo_ServerSelectionInfoEvent_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_server_list(ev->params, p, count); }

void cuo_Clipboard_send(cuo_cmds *c, const cuo_Clipboard *v)
{
    cuo_modding_types_clipboard_t w;
    to_Clipboard(&w, v);
    cuo_modding_components_send_clipboard(cuo__typed_cmds(c), &w);
}
static const cuo_Clipboard *events_clipboard(const cuo__params *ps, cuo_param p, size_t *count)
{
    int32_t h = cuo__events_handle(ps, p);
    *count = 0;
    if (h < 0)
        return NULL;
    cuo_modding_components_list_clipboard_t l;
    cuo_modding_components_read_clipboard((cuo_modding_components_borrow_events_t){ h }, &l);
    cuo_Clipboard *out = cuo_alloc((l.len ? l.len : 1) * sizeof *out);
    for (size_t i = 0; i < l.len; i++)
        from_Clipboard(&out[i], &l.ptr[i]);
    *count = l.len;
    cuo_modding_components_list_clipboard_free(&l);
    return out;
}
const cuo_Clipboard *cuo_Clipboard_events(const cuo_input *in, cuo_param p, size_t *count) { return events_clipboard(in->params, p, count); }
const cuo_Clipboard *cuo_Clipboard_obs_events(const cuo_obs *ev, cuo_param p, size_t *count) { return events_clipboard(ev->params, p, count); }

/* ── observer triggers ── */

int cuo__trigger_kind(const char *path, const char **record)
{
    *record = NULL;
    if (strcmp(path, "cuo:player/hits") == 0) return *record = "hits", 16;
    if (strcmp(path, "cuo:player/mana") == 0) return *record = "mana", 17;
    if (strcmp(path, "cuo:player/stamina") == 0) return *record = "stamina", 18;
    if (strcmp(path, "cuo:player/data") == 0) return *record = "player-data", 19;
    if (strcmp(path, "cuo:ent/serial") == 0) return *record = "serial", 20;
    if (strcmp(path, "cuo:ent/graphic") == 0) return *record = "graphic", 21;
    if (strcmp(path, "cuo:ent/hue") == 0) return *record = "hue", 22;
    if (strcmp(path, "cuo:ent/world-position") == 0) return *record = "world-position", 23;
    if (strcmp(path, "cuo:ent/notoriety") == 0) return *record = "notoriety", 24;
    if (strcmp(path, "cuo:ent/name") == 0) return *record = "entity-name", 25;
    if (strcmp(path, "cuo:ent/amount") == 0) return *record = "amount", 26;
    if (strcmp(path, "cuo:ui/node") == 0) return *record = "node", 27;
    if (strcmp(path, "cuo:ui/text") == 0) return *record = "text", 28;
    if (strcmp(path, "cuo:ui/text-font") == 0) return *record = "text-font", 29;
    if (strcmp(path, "cuo:ui/text-color") == 0) return *record = "text-color", 30;
    if (strcmp(path, "cuo:ui/bg-color") == 0) return *record = "background-color", 31;
    if (strcmp(path, "cuo:ui/border-radius") == 0) return *record = "border-radius", 32;
    if (strcmp(path, "cuo:ecs/child-of") == 0) return *record = "child-of", 33;
    if (strcmp(path, "cuo:ui/movable") == 0) return 0;
    if (strcmp(path, "cuo:ui/no-window-drag") == 0) return 0;
    if (strcmp(path, "cuo:ui/global-z") == 0) return *record = "global-z-index", 34;
    if (strcmp(path, "cuo:ui/interaction") == 0) return *record = "interaction", 35;
    if (strcmp(path, "cuo:chat/message") == 0) return *record = "chat-message", 36;
    if (strcmp(path, "cuo:chat/prompt") == 0) return *record = "prompt-opened-event", 37;
    if (strcmp(path, "cuo:ent/auto-opened-corpse") == 0) return 0;
    if (strcmp(path, "cuo:ent/contained-into") == 0) return 0;
    if (strcmp(path, "cuo:ent/equipment") == 0) return *record = "equipment-slots", 38;
    if (strcmp(path, "cuo:ent/facing") == 0) return *record = "facing", 39;
    if (strcmp(path, "cuo:ent/is-container") == 0) return 0;
    if (strcmp(path, "cuo:ent/is-item") == 0) return 0;
    if (strcmp(path, "cuo:ent/is-mobile") == 0) return 0;
    if (strcmp(path, "cuo:ent/manual-opened-corpse") == 0) return 0;
    if (strcmp(path, "cuo:ent/properties") == 0) return *record = "entity-properties", 40;
    if (strcmp(path, "cuo:ent/server-flags") == 0) return *record = "server-flags", 41;
    if (strcmp(path, "cuo:ent/slot-position") == 0) return *record = "container-slot-position", 42;
    if (strcmp(path, "cuo:gump/container") == 0) return *record = "container-window", 43;
    if (strcmp(path, "cuo:gump/container-event") == 0) return *record = "container-event", 44;
    if (strcmp(path, "cuo:gump/container-slot") == 0) return *record = "container-slot-event", 46;
    if (strcmp(path, "cuo:gump/container-tag") == 0) return *record = "container-gump-tag", 47;
    if (strcmp(path, "cuo:gump/context-menu") == 0) return *record = "context-menu-event", 48;
    if (strcmp(path, "cuo:gump/grid-container") == 0) return *record = "grid-container-window", 49;
    if (strcmp(path, "cuo:gump/grid-loot") == 0) return *record = "grid-loot-window", 50;
    if (strcmp(path, "cuo:gump/health-bar") == 0) return *record = "health-bar-window", 51;
    if (strcmp(path, "cuo:gump/server") == 0) return *record = "server-gump", 52;
    if (strcmp(path, "cuo:gump/vendor") == 0) return 0;
    if (strcmp(path, "cuo:input/consume") == 0) return *record = "input-consume", 53;
    if (strcmp(path, "cuo:input/hotkey") == 0) return *record = "mod-hotkey-fired", 54;
    if (strcmp(path, "cuo:item/drop-sent") == 0) return *record = "item-drop-sent", 55;
    if (strcmp(path, "cuo:item/move-result") == 0) return *record = "item-move-result", 56;
    if (strcmp(path, "cuo:player/player") == 0) return 0;
    if (strcmp(path, "cuo:player/stat-locks") == 0) return *record = "stat-locks", 57;
    if (strcmp(path, "cuo:target/local-result") == 0) return *record = "local-target-result-event", 58;
    if (strcmp(path, "cuo:ui/anchorable") == 0) return *record = "ui-anchorable", 59;
    if (strcmp(path, "cuo:ui/border-color") == 0) return *record = "border-color", 60;
    if (strcmp(path, "cuo:ui/button") == 0) return *record = "uo-button", 61;
    if (strcmp(path, "cuo:ui/click") == 0) return 0;
    if (strcmp(path, "cuo:ui/computed") == 0) return *record = "computed-node", 62;
    if (strcmp(path, "cuo:ui/container-item") == 0) return *record = "container-item-ui", 63;
    if (strcmp(path, "cuo:ui/contains-by-bounds") == 0) return 0;
    if (strcmp(path, "cuo:ui/custom") == 0) return *record = "ui-custom", 64;
    if (strcmp(path, "cuo:ui/editable-text") == 0) return *record = "editable-text", 65;
    if (strcmp(path, "cuo:ui/hover") == 0) return *record = "ui-hover", 66;
    if (strcmp(path, "cuo:ui/hover-tint") == 0) return *record = "ui-hover-tint", 67;
    if (strcmp(path, "cuo:ui/movable-no-drag") == 0) return 0;
    if (strcmp(path, "cuo:ui/name") == 0) return *record = "ui-name", 68;
    if (strcmp(path, "cuo:ui/no-blur") == 0) return 0;
    if (strcmp(path, "cuo:ui/no-pickup") == 0) return 0;
    if (strcmp(path, "cuo:ui/no-right-click-close") == 0) return 0;
    if (strcmp(path, "cuo:ui/options-window") == 0) return 0;
    if (strcmp(path, "cuo:ui/popup") == 0) return 0;
    if (strcmp(path, "cuo:ui/resizable") == 0) return *record = "ui-resizable", 69;
    if (strcmp(path, "cuo:ui/right-click") == 0) return *record = "ui-right-click", 70;
    if (strcmp(path, "cuo:ui/scroll") == 0) return *record = "scroll-position", 71;
    if (strcmp(path, "cuo:ui/scrollbar") == 0) return *record = "ui-scrollbar", 72;
    if (strcmp(path, "cuo:ui/stat-lock-button") == 0) return *record = "stat-lock-button", 73;
    if (strcmp(path, "cuo:ui/statusbar-window") == 0) return *record = "status-bar-window", 74;
    if (strcmp(path, "cuo:ui/supersedes") == 0) return *record = "mod-supersedes", 75;
    if (strcmp(path, "cuo:ui/text-hue") == 0) return *record = "text-hue", 76;
    if (strcmp(path, "cuo:ui/text-input") == 0) return 0;
    if (strcmp(path, "cuo:ui/text-spans") == 0) return *record = "text-spans", 77;
    if (strcmp(path, "cuo:ui/text-wrap") == 0) return *record = "text-wrap", 78;
    if (strcmp(path, "cuo:ui/tooltip") == 0) return *record = "ui-tooltip", 79;
    if (strcmp(path, "cuo:ui/topbar") == 0) return *record = "top-bar", 45;
    if (strcmp(path, "cuo:ent/animation") == 0) return *record = "mob-animation", 80;
    if (strcmp(path, "cuo:ent/is-multi") == 0) return 0;
    if (strcmp(path, "cuo:ent/mob-steps") == 0) return *record = "mobile-steps", 81;
    if (strcmp(path, "cuo:gump/book") == 0) return 0;
    if (strcmp(path, "cuo:gump/buff") == 0) return 0;
    if (strcmp(path, "cuo:gump/bulletin-board") == 0) return 0;
    if (strcmp(path, "cuo:gump/combat-book") == 0) return *record = "combat-book-window", 82;
    if (strcmp(path, "cuo:gump/house-design") == 0) return *record = "house-design-window", 83;
    if (strcmp(path, "cuo:gump/journal") == 0) return *record = "journal-window", 84;
    if (strcmp(path, "cuo:gump/logout") == 0) return 0;
    if (strcmp(path, "cuo:gump/map") == 0) return 0;
    if (strcmp(path, "cuo:gump/menu") == 0) return *record = "menu-gump-window", 85;
    if (strcmp(path, "cuo:gump/message-box") == 0) return 0;
    if (strcmp(path, "cuo:gump/minimap") == 0) return *record = "mini-map-window", 86;
    if (strcmp(path, "cuo:gump/paperdoll") == 0) return *record = "paperdoll-window", 87;
    if (strcmp(path, "cuo:gump/party-invite") == 0) return *record = "party-invite-window", 88;
    if (strcmp(path, "cuo:gump/party-manifest") == 0) return *record = "party-manifest-window", 89;
    if (strcmp(path, "cuo:gump/profile") == 0) return *record = "profile-window", 90;
    if (strcmp(path, "cuo:gump/racial-book") == 0) return *record = "racial-book-window", 91;
    if (strcmp(path, "cuo:gump/server-closed") == 0) return *record = "server-gump-closed-event", 92;
    if (strcmp(path, "cuo:gump/server-opened") == 0) return *record = "server-gump-opened-event", 93;
    if (strcmp(path, "cuo:gump/skills") == 0) return *record = "skills-window", 94;
    if (strcmp(path, "cuo:gump/spellbook") == 0) return *record = "spellbook-window", 95;
    if (strcmp(path, "cuo:gump/split-menu") == 0) return *record = "split-menu-window", 96;
    if (strcmp(path, "cuo:gump/tip-notice") == 0) return *record = "tip-notice-window", 97;
    if (strcmp(path, "cuo:gump/trade") == 0) return *record = "trade-window", 98;
    if (strcmp(path, "cuo:gump/worldmap") == 0) return 0;
    if (strcmp(path, "cuo:player/move-request") == 0) return *record = "mod-move-request", 99;
    if (strcmp(path, "cuo:scene/character-creation") == 0) return 0;
    if (strcmp(path, "cuo:scene/character-list") == 0) return *record = "character-selection", 100;
    if (strcmp(path, "cuo:scene/character-selection") == 0) return 0;
    if (strcmp(path, "cuo:scene/game") == 0) return 0;
    if (strcmp(path, "cuo:scene/login") == 0) return 0;
    if (strcmp(path, "cuo:scene/login-error") == 0) return 0;
    if (strcmp(path, "cuo:scene/login-error-info") == 0) return *record = "login-errors-info-event", 101;
    if (strcmp(path, "cuo:scene/server-list") == 0) return *record = "server-selection-info-event", 102;
    if (strcmp(path, "cuo:scene/server-selection") == 0) return 0;
    if (strcmp(path, "cuo:ui/grid-placement") == 0) return *record = "grid-placement", 103;
    if (strcmp(path, "cuo:ui/grid-placement-names") == 0) return *record = "grid-placement-names", 104;
    if (strcmp(path, "cuo:ui/grid-template") == 0) return *record = "grid-template", 105;
    if (strcmp(path, "cuo:ui/clipboard") == 0) return *record = "clipboard", 106;
    if (strcmp(path, "cuo:ui/read-only-text") == 0) return 0;
    if (strcmp(path, "cuo:worldmap/marker") == 0) return *record = "world-map-marker", 108;
    return -1;
}

const void *cuo__trigger_value(uint8_t kind, void *rec)
{
    switch (kind) {
    case 16: {
        cuo_Hits *o = cuo_alloc(sizeof *o);
        from_Hits(o, rec);
        return o;
    }
    case 17: {
        cuo_Mana *o = cuo_alloc(sizeof *o);
        from_Mana(o, rec);
        return o;
    }
    case 18: {
        cuo_Stamina *o = cuo_alloc(sizeof *o);
        from_Stamina(o, rec);
        return o;
    }
    case 19: {
        cuo_PlayerData *o = cuo_alloc(sizeof *o);
        from_PlayerData(o, rec);
        return o;
    }
    case 20: {
        cuo_NetworkSerial *o = cuo_alloc(sizeof *o);
        from_Serial(o, rec);
        return o;
    }
    case 21: {
        cuo_Graphic *o = cuo_alloc(sizeof *o);
        from_Graphic(o, rec);
        return o;
    }
    case 22: {
        cuo_Hue *o = cuo_alloc(sizeof *o);
        from_Hue(o, rec);
        return o;
    }
    case 23: {
        cuo_WorldPosition *o = cuo_alloc(sizeof *o);
        from_WorldPosition(o, rec);
        return o;
    }
    case 24: {
        cuo_Notoriety *o = cuo_alloc(sizeof *o);
        from_Notoriety(o, rec);
        return o;
    }
    case 25: {
        cuo_EntityName *o = cuo_alloc(sizeof *o);
        from_EntityName(o, rec);
        cuo_modding_types_entity_name_free(rec);
        return o;
    }
    case 26: {
        cuo_Amount *o = cuo_alloc(sizeof *o);
        from_Amount(o, rec);
        return o;
    }
    case 27: {
        cuo_Node *o = cuo_alloc(sizeof *o);
        from_Node(o, rec);
        return o;
    }
    case 28: {
        cuo_Text *o = cuo_alloc(sizeof *o);
        from_Text(o, rec);
        cuo_modding_types_text_free(rec);
        return o;
    }
    case 29: {
        cuo_TextFont *o = cuo_alloc(sizeof *o);
        from_TextFont(o, rec);
        return o;
    }
    case 30: {
        cuo_TextColor *o = cuo_alloc(sizeof *o);
        from_TextColor(o, rec);
        return o;
    }
    case 31: {
        cuo_BackgroundColor *o = cuo_alloc(sizeof *o);
        from_BackgroundColor(o, rec);
        return o;
    }
    case 32: {
        cuo_BorderRadius *o = cuo_alloc(sizeof *o);
        from_BorderRadius(o, rec);
        return o;
    }
    case 33: {
        cuo_ChildOf *o = cuo_alloc(sizeof *o);
        from_ChildOf(o, rec);
        return o;
    }
    case 34: {
        cuo_GlobalZIndex *o = cuo_alloc(sizeof *o);
        from_GlobalZIndex(o, rec);
        return o;
    }
    case 35: {
        cuo_Interaction *o = cuo_alloc(sizeof *o);
        from_Interaction(o, rec);
        return o;
    }
    case 36: {
        cuo_ModChatMessage *o = cuo_alloc(sizeof *o);
        from_ChatMessage(o, rec);
        cuo_modding_types_chat_message_free(rec);
        return o;
    }
    case 37: {
        cuo_PromptOpenedEvent *o = cuo_alloc(sizeof *o);
        from_PromptOpenedEvent(o, rec);
        cuo_modding_types_prompt_opened_event_free(rec);
        return o;
    }
    case 38: {
        cuo_EquipmentSlots *o = cuo_alloc(sizeof *o);
        from_EquipmentSlots(o, rec);
        cuo_modding_types_equipment_slots_free(rec);
        return o;
    }
    case 39: {
        cuo_Facing *o = cuo_alloc(sizeof *o);
        from_Facing(o, rec);
        return o;
    }
    case 40: {
        cuo_EntityProperties *o = cuo_alloc(sizeof *o);
        from_EntityProperties(o, rec);
        cuo_modding_types_entity_properties_free(rec);
        return o;
    }
    case 41: {
        cuo_ServerFlags *o = cuo_alloc(sizeof *o);
        from_ServerFlags(o, rec);
        return o;
    }
    case 42: {
        cuo_ContainerSlotPosition *o = cuo_alloc(sizeof *o);
        from_ContainerSlotPosition(o, rec);
        return o;
    }
    case 43: {
        cuo_ContainerWindow *o = cuo_alloc(sizeof *o);
        from_ContainerWindow(o, rec);
        return o;
    }
    case 44: {
        cuo_ContainerEvent *o = cuo_alloc(sizeof *o);
        from_ContainerEvent(o, rec);
        return o;
    }
    case 45: {
        cuo_TopBar *o = cuo_alloc(sizeof *o);
        from_TopBar(o, rec);
        return o;
    }
    case 46: {
        cuo_ContainerSlotEvent *o = cuo_alloc(sizeof *o);
        from_ContainerSlotEvent(o, rec);
        return o;
    }
    case 47: {
        cuo_ContainerGumpTag *o = cuo_alloc(sizeof *o);
        from_ContainerGumpTag(o, rec);
        return o;
    }
    case 48: {
        cuo_ContextMenuEvent *o = cuo_alloc(sizeof *o);
        from_ContextMenuEvent(o, rec);
        cuo_modding_types_context_menu_event_free(rec);
        return o;
    }
    case 49: {
        cuo_GridContainerWindow *o = cuo_alloc(sizeof *o);
        from_GridContainerWindow(o, rec);
        return o;
    }
    case 50: {
        cuo_GridLootWindow *o = cuo_alloc(sizeof *o);
        from_GridLootWindow(o, rec);
        return o;
    }
    case 51: {
        cuo_HealthBarWindow *o = cuo_alloc(sizeof *o);
        from_HealthBarWindow(o, rec);
        return o;
    }
    case 52: {
        cuo_ServerGump *o = cuo_alloc(sizeof *o);
        from_ServerGump(o, rec);
        cuo_modding_types_server_gump_free(rec);
        return o;
    }
    case 53: {
        cuo_ModInputConsume *o = cuo_alloc(sizeof *o);
        from_InputConsume(o, rec);
        return o;
    }
    case 54: {
        cuo_ModHotkeyFired *o = cuo_alloc(sizeof *o);
        from_ModHotkeyFired(o, rec);
        cuo_modding_types_mod_hotkey_fired_free(rec);
        return o;
    }
    case 55: {
        cuo_ItemDropSent *o = cuo_alloc(sizeof *o);
        from_ItemDropSent(o, rec);
        return o;
    }
    case 56: {
        cuo_ItemMoveResult *o = cuo_alloc(sizeof *o);
        from_ItemMoveResult(o, rec);
        return o;
    }
    case 57: {
        cuo_StatLocks *o = cuo_alloc(sizeof *o);
        from_StatLocks(o, rec);
        return o;
    }
    case 58: {
        cuo_LocalTargetResultEvent *o = cuo_alloc(sizeof *o);
        from_LocalTargetResultEvent(o, rec);
        return o;
    }
    case 59: {
        cuo_UiAnchorable *o = cuo_alloc(sizeof *o);
        from_UiAnchorable(o, rec);
        return o;
    }
    case 60: {
        cuo_BorderColor *o = cuo_alloc(sizeof *o);
        from_BorderColor(o, rec);
        return o;
    }
    case 61: {
        cuo_UOButton *o = cuo_alloc(sizeof *o);
        from_UoButton(o, rec);
        return o;
    }
    case 62: {
        cuo_ComputedNode *o = cuo_alloc(sizeof *o);
        from_ComputedNode(o, rec);
        return o;
    }
    case 63: {
        cuo_ContainerItemUI *o = cuo_alloc(sizeof *o);
        from_ContainerItemUi(o, rec);
        return o;
    }
    case 64: {
        cuo_UiCustom *o = cuo_alloc(sizeof *o);
        from_UiCustom(o, rec);
        return o;
    }
    case 65: {
        cuo_EditableText *o = cuo_alloc(sizeof *o);
        from_EditableText(o, rec);
        return o;
    }
    case 66: {
        cuo_ModHover *o = cuo_alloc(sizeof *o);
        from_UiHover(o, rec);
        return o;
    }
    case 67: {
        cuo_UiHoverTint *o = cuo_alloc(sizeof *o);
        from_UiHoverTint(o, rec);
        return o;
    }
    case 68: {
        cuo_UiName *o = cuo_alloc(sizeof *o);
        from_UiName(o, rec);
        cuo_modding_types_ui_name_free(rec);
        return o;
    }
    case 69: {
        cuo_UiResizable *o = cuo_alloc(sizeof *o);
        from_UiResizable(o, rec);
        return o;
    }
    case 70: {
        cuo_ModRightClick *o = cuo_alloc(sizeof *o);
        from_UiRightClick(o, rec);
        return o;
    }
    case 71: {
        cuo_ScrollPosition *o = cuo_alloc(sizeof *o);
        from_ScrollPosition(o, rec);
        return o;
    }
    case 72: {
        cuo_UiScrollbar *o = cuo_alloc(sizeof *o);
        from_UiScrollbar(o, rec);
        return o;
    }
    case 73: {
        cuo_StatLockButton *o = cuo_alloc(sizeof *o);
        from_StatLockButton(o, rec);
        return o;
    }
    case 74: {
        cuo_StatusBarWindow *o = cuo_alloc(sizeof *o);
        from_StatusBarWindow(o, rec);
        return o;
    }
    case 75: {
        cuo_ModSupersedes *o = cuo_alloc(sizeof *o);
        from_ModSupersedes(o, rec);
        cuo_modding_types_mod_supersedes_free(rec);
        return o;
    }
    case 76: {
        cuo_TextHue *o = cuo_alloc(sizeof *o);
        from_TextHue(o, rec);
        return o;
    }
    case 77: {
        cuo_TextSpans *o = cuo_alloc(sizeof *o);
        from_TextSpans(o, rec);
        cuo_modding_types_text_spans_free(rec);
        return o;
    }
    case 78: {
        cuo_TextWrap *o = cuo_alloc(sizeof *o);
        from_TextWrap(o, rec);
        return o;
    }
    case 79: {
        cuo_UiTooltip *o = cuo_alloc(sizeof *o);
        from_UiTooltip(o, rec);
        cuo_modding_types_ui_tooltip_free(rec);
        return o;
    }
    case 80: {
        cuo_MobAnimation *o = cuo_alloc(sizeof *o);
        from_MobAnimation(o, rec);
        return o;
    }
    case 81: {
        cuo_MobileSteps *o = cuo_alloc(sizeof *o);
        from_MobileSteps(o, rec);
        cuo_modding_types_mobile_steps_free(rec);
        return o;
    }
    case 82: {
        cuo_CombatBookWindow *o = cuo_alloc(sizeof *o);
        from_CombatBookWindow(o, rec);
        return o;
    }
    case 83: {
        cuo_HouseDesignWindow *o = cuo_alloc(sizeof *o);
        from_HouseDesignWindow(o, rec);
        return o;
    }
    case 84: {
        cuo_JournalWindow *o = cuo_alloc(sizeof *o);
        from_JournalWindow(o, rec);
        return o;
    }
    case 85: {
        cuo_MenuGumpWindow *o = cuo_alloc(sizeof *o);
        from_MenuGumpWindow(o, rec);
        return o;
    }
    case 86: {
        cuo_MiniMapWindow *o = cuo_alloc(sizeof *o);
        from_MiniMapWindow(o, rec);
        return o;
    }
    case 87: {
        cuo_PaperdollWindow *o = cuo_alloc(sizeof *o);
        from_PaperdollWindow(o, rec);
        return o;
    }
    case 88: {
        cuo_PartyInviteWindow *o = cuo_alloc(sizeof *o);
        from_PartyInviteWindow(o, rec);
        return o;
    }
    case 89: {
        cuo_PartyManifestWindow *o = cuo_alloc(sizeof *o);
        from_PartyManifestWindow(o, rec);
        return o;
    }
    case 90: {
        cuo_ProfileWindow *o = cuo_alloc(sizeof *o);
        from_ProfileWindow(o, rec);
        return o;
    }
    case 91: {
        cuo_RacialBookWindow *o = cuo_alloc(sizeof *o);
        from_RacialBookWindow(o, rec);
        return o;
    }
    case 92: {
        cuo_ServerGumpClosedEvent *o = cuo_alloc(sizeof *o);
        from_ServerGumpClosedEvent(o, rec);
        return o;
    }
    case 93: {
        cuo_ServerGumpOpenedEvent *o = cuo_alloc(sizeof *o);
        from_ServerGumpOpenedEvent(o, rec);
        return o;
    }
    case 94: {
        cuo_SkillsWindow *o = cuo_alloc(sizeof *o);
        from_SkillsWindow(o, rec);
        return o;
    }
    case 95: {
        cuo_SpellbookWindow *o = cuo_alloc(sizeof *o);
        from_SpellbookWindow(o, rec);
        return o;
    }
    case 96: {
        cuo_SplitMenuWindow *o = cuo_alloc(sizeof *o);
        from_SplitMenuWindow(o, rec);
        cuo_modding_types_split_menu_window_free(rec);
        return o;
    }
    case 97: {
        cuo_TipNoticeWindow *o = cuo_alloc(sizeof *o);
        from_TipNoticeWindow(o, rec);
        return o;
    }
    case 98: {
        cuo_TradeWindow *o = cuo_alloc(sizeof *o);
        from_TradeWindow(o, rec);
        return o;
    }
    case 99: {
        cuo_ModMoveRequest *o = cuo_alloc(sizeof *o);
        from_ModMoveRequest(o, rec);
        return o;
    }
    case 100: {
        cuo_CharacterSelection *o = cuo_alloc(sizeof *o);
        from_CharacterSelection(o, rec);
        cuo_modding_types_character_selection_free(rec);
        return o;
    }
    case 101: {
        cuo_LoginErrorsInfoEvent *o = cuo_alloc(sizeof *o);
        from_LoginErrorsInfoEvent(o, rec);
        cuo_modding_types_login_errors_info_event_free(rec);
        return o;
    }
    case 102: {
        cuo_ServerSelectionInfoEvent *o = cuo_alloc(sizeof *o);
        from_ServerSelectionInfoEvent(o, rec);
        cuo_modding_types_server_selection_info_event_free(rec);
        return o;
    }
    case 103: {
        cuo_GridPlacement *o = cuo_alloc(sizeof *o);
        from_GridPlacement(o, rec);
        return o;
    }
    case 104: {
        cuo_GridPlacementNames *o = cuo_alloc(sizeof *o);
        from_GridPlacementNames(o, rec);
        cuo_modding_types_grid_placement_names_free(rec);
        return o;
    }
    case 105: {
        cuo_GridTemplate *o = cuo_alloc(sizeof *o);
        from_GridTemplate(o, rec);
        cuo_modding_types_grid_template_free(rec);
        return o;
    }
    case 106: {
        cuo_Clipboard *o = cuo_alloc(sizeof *o);
        from_Clipboard(o, rec);
        cuo_modding_types_clipboard_free(rec);
        return o;
    }
    case 108: {
        cuo_WorldMapMarker *o = cuo_alloc(sizeof *o);
        from_WorldMapMarker(o, rec);
        cuo_modding_types_world_map_marker_free(rec);
        return o;
    }
    default: cuo__trap("cuo: unknown typed trigger");
    }
}

const cuo_Hits *cuo_Hits_obs_value(const cuo_obs *ev) { return ev->value_kind == 16 ? ev->value : NULL; }
const cuo_Mana *cuo_Mana_obs_value(const cuo_obs *ev) { return ev->value_kind == 17 ? ev->value : NULL; }
const cuo_Stamina *cuo_Stamina_obs_value(const cuo_obs *ev) { return ev->value_kind == 18 ? ev->value : NULL; }
const cuo_PlayerData *cuo_PlayerData_obs_value(const cuo_obs *ev) { return ev->value_kind == 19 ? ev->value : NULL; }
const cuo_NetworkSerial *cuo_NetworkSerial_obs_value(const cuo_obs *ev) { return ev->value_kind == 20 ? ev->value : NULL; }
const cuo_Graphic *cuo_Graphic_obs_value(const cuo_obs *ev) { return ev->value_kind == 21 ? ev->value : NULL; }
const cuo_Hue *cuo_Hue_obs_value(const cuo_obs *ev) { return ev->value_kind == 22 ? ev->value : NULL; }
const cuo_WorldPosition *cuo_WorldPosition_obs_value(const cuo_obs *ev) { return ev->value_kind == 23 ? ev->value : NULL; }
const cuo_Notoriety *cuo_Notoriety_obs_value(const cuo_obs *ev) { return ev->value_kind == 24 ? ev->value : NULL; }
const cuo_EntityName *cuo_EntityName_obs_value(const cuo_obs *ev) { return ev->value_kind == 25 ? ev->value : NULL; }
const cuo_Amount *cuo_Amount_obs_value(const cuo_obs *ev) { return ev->value_kind == 26 ? ev->value : NULL; }
const cuo_Node *cuo_Node_obs_value(const cuo_obs *ev) { return ev->value_kind == 27 ? ev->value : NULL; }
const cuo_Text *cuo_Text_obs_value(const cuo_obs *ev) { return ev->value_kind == 28 ? ev->value : NULL; }
const cuo_TextFont *cuo_TextFont_obs_value(const cuo_obs *ev) { return ev->value_kind == 29 ? ev->value : NULL; }
const cuo_TextColor *cuo_TextColor_obs_value(const cuo_obs *ev) { return ev->value_kind == 30 ? ev->value : NULL; }
const cuo_BackgroundColor *cuo_BackgroundColor_obs_value(const cuo_obs *ev) { return ev->value_kind == 31 ? ev->value : NULL; }
const cuo_BorderRadius *cuo_BorderRadius_obs_value(const cuo_obs *ev) { return ev->value_kind == 32 ? ev->value : NULL; }
const cuo_ChildOf *cuo_ChildOf_obs_value(const cuo_obs *ev) { return ev->value_kind == 33 ? ev->value : NULL; }
const cuo_GlobalZIndex *cuo_GlobalZIndex_obs_value(const cuo_obs *ev) { return ev->value_kind == 34 ? ev->value : NULL; }
const cuo_Interaction *cuo_Interaction_obs_value(const cuo_obs *ev) { return ev->value_kind == 35 ? ev->value : NULL; }
const cuo_ModChatMessage *cuo_ModChatMessage_obs_value(const cuo_obs *ev) { return ev->value_kind == 36 ? ev->value : NULL; }
const cuo_PromptOpenedEvent *cuo_PromptOpenedEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 37 ? ev->value : NULL; }
const cuo_EquipmentSlots *cuo_EquipmentSlots_obs_value(const cuo_obs *ev) { return ev->value_kind == 38 ? ev->value : NULL; }
const cuo_Facing *cuo_Facing_obs_value(const cuo_obs *ev) { return ev->value_kind == 39 ? ev->value : NULL; }
const cuo_EntityProperties *cuo_EntityProperties_obs_value(const cuo_obs *ev) { return ev->value_kind == 40 ? ev->value : NULL; }
const cuo_ServerFlags *cuo_ServerFlags_obs_value(const cuo_obs *ev) { return ev->value_kind == 41 ? ev->value : NULL; }
const cuo_ContainerSlotPosition *cuo_ContainerSlotPosition_obs_value(const cuo_obs *ev) { return ev->value_kind == 42 ? ev->value : NULL; }
const cuo_ContainerWindow *cuo_ContainerWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 43 ? ev->value : NULL; }
const cuo_ContainerEvent *cuo_ContainerEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 44 ? ev->value : NULL; }
const cuo_TopBar *cuo_TopBar_obs_value(const cuo_obs *ev) { return ev->value_kind == 45 ? ev->value : NULL; }
const cuo_ContainerSlotEvent *cuo_ContainerSlotEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 46 ? ev->value : NULL; }
const cuo_ContainerGumpTag *cuo_ContainerGumpTag_obs_value(const cuo_obs *ev) { return ev->value_kind == 47 ? ev->value : NULL; }
const cuo_ContextMenuEvent *cuo_ContextMenuEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 48 ? ev->value : NULL; }
const cuo_GridContainerWindow *cuo_GridContainerWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 49 ? ev->value : NULL; }
const cuo_GridLootWindow *cuo_GridLootWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 50 ? ev->value : NULL; }
const cuo_HealthBarWindow *cuo_HealthBarWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 51 ? ev->value : NULL; }
const cuo_ServerGump *cuo_ServerGump_obs_value(const cuo_obs *ev) { return ev->value_kind == 52 ? ev->value : NULL; }
const cuo_ModInputConsume *cuo_ModInputConsume_obs_value(const cuo_obs *ev) { return ev->value_kind == 53 ? ev->value : NULL; }
const cuo_ModHotkeyFired *cuo_ModHotkeyFired_obs_value(const cuo_obs *ev) { return ev->value_kind == 54 ? ev->value : NULL; }
const cuo_ItemDropSent *cuo_ItemDropSent_obs_value(const cuo_obs *ev) { return ev->value_kind == 55 ? ev->value : NULL; }
const cuo_ItemMoveResult *cuo_ItemMoveResult_obs_value(const cuo_obs *ev) { return ev->value_kind == 56 ? ev->value : NULL; }
const cuo_StatLocks *cuo_StatLocks_obs_value(const cuo_obs *ev) { return ev->value_kind == 57 ? ev->value : NULL; }
const cuo_LocalTargetResultEvent *cuo_LocalTargetResultEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 58 ? ev->value : NULL; }
const cuo_UiAnchorable *cuo_UiAnchorable_obs_value(const cuo_obs *ev) { return ev->value_kind == 59 ? ev->value : NULL; }
const cuo_BorderColor *cuo_BorderColor_obs_value(const cuo_obs *ev) { return ev->value_kind == 60 ? ev->value : NULL; }
const cuo_UOButton *cuo_UOButton_obs_value(const cuo_obs *ev) { return ev->value_kind == 61 ? ev->value : NULL; }
const cuo_ComputedNode *cuo_ComputedNode_obs_value(const cuo_obs *ev) { return ev->value_kind == 62 ? ev->value : NULL; }
const cuo_ContainerItemUI *cuo_ContainerItemUI_obs_value(const cuo_obs *ev) { return ev->value_kind == 63 ? ev->value : NULL; }
const cuo_UiCustom *cuo_UiCustom_obs_value(const cuo_obs *ev) { return ev->value_kind == 64 ? ev->value : NULL; }
const cuo_EditableText *cuo_EditableText_obs_value(const cuo_obs *ev) { return ev->value_kind == 65 ? ev->value : NULL; }
const cuo_ModHover *cuo_ModHover_obs_value(const cuo_obs *ev) { return ev->value_kind == 66 ? ev->value : NULL; }
const cuo_UiHoverTint *cuo_UiHoverTint_obs_value(const cuo_obs *ev) { return ev->value_kind == 67 ? ev->value : NULL; }
const cuo_UiName *cuo_UiName_obs_value(const cuo_obs *ev) { return ev->value_kind == 68 ? ev->value : NULL; }
const cuo_UiResizable *cuo_UiResizable_obs_value(const cuo_obs *ev) { return ev->value_kind == 69 ? ev->value : NULL; }
const cuo_ModRightClick *cuo_ModRightClick_obs_value(const cuo_obs *ev) { return ev->value_kind == 70 ? ev->value : NULL; }
const cuo_ScrollPosition *cuo_ScrollPosition_obs_value(const cuo_obs *ev) { return ev->value_kind == 71 ? ev->value : NULL; }
const cuo_UiScrollbar *cuo_UiScrollbar_obs_value(const cuo_obs *ev) { return ev->value_kind == 72 ? ev->value : NULL; }
const cuo_StatLockButton *cuo_StatLockButton_obs_value(const cuo_obs *ev) { return ev->value_kind == 73 ? ev->value : NULL; }
const cuo_StatusBarWindow *cuo_StatusBarWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 74 ? ev->value : NULL; }
const cuo_ModSupersedes *cuo_ModSupersedes_obs_value(const cuo_obs *ev) { return ev->value_kind == 75 ? ev->value : NULL; }
const cuo_TextHue *cuo_TextHue_obs_value(const cuo_obs *ev) { return ev->value_kind == 76 ? ev->value : NULL; }
const cuo_TextSpans *cuo_TextSpans_obs_value(const cuo_obs *ev) { return ev->value_kind == 77 ? ev->value : NULL; }
const cuo_TextWrap *cuo_TextWrap_obs_value(const cuo_obs *ev) { return ev->value_kind == 78 ? ev->value : NULL; }
const cuo_UiTooltip *cuo_UiTooltip_obs_value(const cuo_obs *ev) { return ev->value_kind == 79 ? ev->value : NULL; }
const cuo_MobAnimation *cuo_MobAnimation_obs_value(const cuo_obs *ev) { return ev->value_kind == 80 ? ev->value : NULL; }
const cuo_MobileSteps *cuo_MobileSteps_obs_value(const cuo_obs *ev) { return ev->value_kind == 81 ? ev->value : NULL; }
const cuo_CombatBookWindow *cuo_CombatBookWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 82 ? ev->value : NULL; }
const cuo_HouseDesignWindow *cuo_HouseDesignWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 83 ? ev->value : NULL; }
const cuo_JournalWindow *cuo_JournalWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 84 ? ev->value : NULL; }
const cuo_MenuGumpWindow *cuo_MenuGumpWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 85 ? ev->value : NULL; }
const cuo_MiniMapWindow *cuo_MiniMapWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 86 ? ev->value : NULL; }
const cuo_PaperdollWindow *cuo_PaperdollWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 87 ? ev->value : NULL; }
const cuo_PartyInviteWindow *cuo_PartyInviteWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 88 ? ev->value : NULL; }
const cuo_PartyManifestWindow *cuo_PartyManifestWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 89 ? ev->value : NULL; }
const cuo_ProfileWindow *cuo_ProfileWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 90 ? ev->value : NULL; }
const cuo_RacialBookWindow *cuo_RacialBookWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 91 ? ev->value : NULL; }
const cuo_ServerGumpClosedEvent *cuo_ServerGumpClosedEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 92 ? ev->value : NULL; }
const cuo_ServerGumpOpenedEvent *cuo_ServerGumpOpenedEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 93 ? ev->value : NULL; }
const cuo_SkillsWindow *cuo_SkillsWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 94 ? ev->value : NULL; }
const cuo_SpellbookWindow *cuo_SpellbookWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 95 ? ev->value : NULL; }
const cuo_SplitMenuWindow *cuo_SplitMenuWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 96 ? ev->value : NULL; }
const cuo_TipNoticeWindow *cuo_TipNoticeWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 97 ? ev->value : NULL; }
const cuo_TradeWindow *cuo_TradeWindow_obs_value(const cuo_obs *ev) { return ev->value_kind == 98 ? ev->value : NULL; }
const cuo_ModMoveRequest *cuo_ModMoveRequest_obs_value(const cuo_obs *ev) { return ev->value_kind == 99 ? ev->value : NULL; }
const cuo_CharacterSelection *cuo_CharacterSelection_obs_value(const cuo_obs *ev) { return ev->value_kind == 100 ? ev->value : NULL; }
const cuo_LoginErrorsInfoEvent *cuo_LoginErrorsInfoEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 101 ? ev->value : NULL; }
const cuo_ServerSelectionInfoEvent *cuo_ServerSelectionInfoEvent_obs_value(const cuo_obs *ev) { return ev->value_kind == 102 ? ev->value : NULL; }
const cuo_GridPlacement *cuo_GridPlacement_obs_value(const cuo_obs *ev) { return ev->value_kind == 103 ? ev->value : NULL; }
const cuo_GridPlacementNames *cuo_GridPlacementNames_obs_value(const cuo_obs *ev) { return ev->value_kind == 104 ? ev->value : NULL; }
const cuo_GridTemplate *cuo_GridTemplate_obs_value(const cuo_obs *ev) { return ev->value_kind == 105 ? ev->value : NULL; }
const cuo_Clipboard *cuo_Clipboard_obs_value(const cuo_obs *ev) { return ev->value_kind == 106 ? ev->value : NULL; }
const cuo_WorldMapMarker *cuo_WorldMapMarker_obs_value(const cuo_obs *ev) { return ev->value_kind == 108 ? ev->value : NULL; }
