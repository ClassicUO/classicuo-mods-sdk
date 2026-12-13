/* Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0. */
/* The observer value parameter kinds (exports.h CUO__KIND): one per record a trigger
 * crosses as. */
#ifndef CUO_TYPED_KINDS_H
#define CUO_TYPED_KINDS_H

#define CUO__K_TYPED 16

#define CUO__TYPED_KINDS \
        cuo_modding_types_hits_t *: 16, \
        cuo_modding_types_mana_t *: 17, \
        cuo_modding_types_stamina_t *: 18, \
        cuo_modding_types_player_data_t *: 19, \
        cuo_modding_types_serial_t *: 20, \
        cuo_modding_types_graphic_t *: 21, \
        cuo_modding_types_hue_t *: 22, \
        cuo_modding_types_world_position_t *: 23, \
        cuo_modding_types_notoriety_t *: 24, \
        cuo_modding_types_entity_name_t *: 25, \
        cuo_modding_types_amount_t *: 26, \
        cuo_modding_types_node_t *: 27, \
        cuo_modding_types_text_t *: 28, \
        cuo_modding_types_text_font_t *: 29, \
        cuo_modding_types_text_color_t *: 30, \
        cuo_modding_types_background_color_t *: 31, \
        cuo_modding_types_border_radius_t *: 32, \
        cuo_modding_types_child_of_t *: 33, \
        cuo_modding_types_global_z_index_t *: 34, \
        cuo_modding_types_interaction_t *: 35, \
        cuo_modding_types_chat_message_t *: 36, \
        cuo_modding_types_prompt_opened_event_t *: 37, \
        cuo_modding_types_equipment_slots_t *: 38, \
        cuo_modding_types_facing_t *: 39, \
        cuo_modding_types_entity_properties_t *: 40, \
        cuo_modding_types_server_flags_t *: 41, \
        cuo_modding_types_container_slot_position_t *: 42, \
        cuo_modding_types_container_window_t *: 43, \
        cuo_modding_types_container_event_t *: 44, \
        cuo_modding_types_top_bar_t *: 45, \
        cuo_modding_types_container_slot_event_t *: 46, \
        cuo_modding_types_container_gump_tag_t *: 47, \
        cuo_modding_types_context_menu_event_t *: 48, \
        cuo_modding_types_grid_container_window_t *: 49, \
        cuo_modding_types_grid_loot_window_t *: 50, \
        cuo_modding_types_health_bar_window_t *: 51, \
        cuo_modding_types_server_gump_t *: 52, \
        cuo_modding_types_input_consume_t *: 53, \
        cuo_modding_types_mod_hotkey_fired_t *: 54, \
        cuo_modding_types_item_drop_sent_t *: 55, \
        cuo_modding_types_item_move_result_t *: 56, \
        cuo_modding_types_stat_locks_t *: 57, \
        cuo_modding_types_local_target_result_event_t *: 58, \
        cuo_modding_types_ui_anchorable_t *: 59, \
        cuo_modding_types_border_color_t *: 60, \
        cuo_modding_types_uo_button_t *: 61, \
        cuo_modding_types_computed_node_t *: 62, \
        cuo_modding_types_container_item_ui_t *: 63, \
        cuo_modding_types_ui_custom_t *: 64, \
        cuo_modding_types_editable_text_t *: 65, \
        cuo_modding_types_ui_hover_t *: 66, \
        cuo_modding_types_ui_hover_tint_t *: 67, \
        cuo_modding_types_ui_name_t *: 68, \
        cuo_modding_types_ui_resizable_t *: 69, \
        cuo_modding_types_ui_right_click_t *: 70, \
        cuo_modding_types_scroll_position_t *: 71, \
        cuo_modding_types_ui_scrollbar_t *: 72, \
        cuo_modding_types_stat_lock_button_t *: 73, \
        cuo_modding_types_status_bar_window_t *: 74, \
        cuo_modding_types_mod_supersedes_t *: 75, \
        cuo_modding_types_text_hue_t *: 76, \
        cuo_modding_types_text_spans_t *: 77, \
        cuo_modding_types_text_wrap_t *: 78, \
        cuo_modding_types_ui_tooltip_t *: 79, \
        cuo_modding_types_mob_animation_t *: 80, \
        cuo_modding_types_mobile_steps_t *: 81, \
        cuo_modding_types_combat_book_window_t *: 82, \
        cuo_modding_types_house_design_window_t *: 83, \
        cuo_modding_types_journal_window_t *: 84, \
        cuo_modding_types_menu_gump_window_t *: 85, \
        cuo_modding_types_mini_map_window_t *: 86, \
        cuo_modding_types_paperdoll_window_t *: 87, \
        cuo_modding_types_party_invite_window_t *: 88, \
        cuo_modding_types_party_manifest_window_t *: 89, \
        cuo_modding_types_profile_window_t *: 90, \
        cuo_modding_types_racial_book_window_t *: 91, \
        cuo_modding_types_server_gump_closed_event_t *: 92, \
        cuo_modding_types_server_gump_opened_event_t *: 93, \
        cuo_modding_types_skills_window_t *: 94, \
        cuo_modding_types_spellbook_window_t *: 95, \
        cuo_modding_types_split_menu_window_t *: 96, \
        cuo_modding_types_tip_notice_window_t *: 97, \
        cuo_modding_types_trade_window_t *: 98, \
        cuo_modding_types_mod_move_request_t *: 99, \
        cuo_modding_types_character_selection_t *: 100, \
        cuo_modding_types_login_errors_info_event_t *: 101, \
        cuo_modding_types_server_selection_info_event_t *: 102, \
        cuo_modding_types_grid_placement_t *: 103, \
        cuo_modding_types_grid_placement_names_t *: 104, \
        cuo_modding_types_grid_template_t *: 105, \
        cuo_modding_types_clipboard_t *: 106, \
        cuo_modding_types_world_map_marker_t *: 108,

#endif
