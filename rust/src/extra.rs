//! Hand-written conveniences on the generated types (constructors, constants) — the
//! data shapes themselves all come from `cuo-rs/tools/mod-typegen-rs/gen.py` (types.rs).

use crate::ecs::Entity;
use crate::types::{chat_kind, interaction_state, BorderRadius, ChatMessage, ChildOf, Color, InputConsume, Interaction, Key, KeyCode, KeyMods, ModOptionsValues, Node, UiRect, Val};

impl ChildOf {
    pub fn new(parent: Entity) -> ChildOf {
        ChildOf { parent }
    }
}

impl Interaction {
    /// Clickable, idle. Insert this to make a node receive `UiClick` / `UiHover`.
    pub const NONE: Interaction = Interaction { state: interaction_state::NONE };
}

impl ModOptionsValues {
    /// The value of option `key` of the mod's Options section; None when it isn't declared.
    pub fn get(&self, key: &str) -> Option<i32> {
        self.values.iter().find(|o| o.key == key).map(|o| o.value)
    }
}

impl InputConsume {
    /// Eat this frame's `button` (a `mouse_button` constant).
    pub fn mouse(button: u8) -> InputConsume {
        InputConsume { mouse: button, key: 0 }
    }
    /// Eat this frame's `key` (a `key_code` constant: the key's place).
    pub fn key(key: KeyCode) -> InputConsume {
        InputConsume { mouse: 0, key }
    }
}

impl Key {
    /// A key with modifiers, for a binding (the host fills `name`).
    pub fn new(code: KeyCode, mods: KeyMods) -> Key {
        Key { code, name: String::new(), mods }
    }
}

impl ChatMessage {
    /// A system line in the journal / chat.
    pub fn system(text: impl Into<String>) -> ChatMessage {
        ChatMessage {
            text: text.into(),
            name: "System".into(),
            hue: 0x03B2,
            font: 3,
            is_unicode: true,
            // Overhead would be speech on serial 0.
            kind: chat_kind::SYSTEM,
            ..Default::default()
        }
    }
}

// UI payload constructors. Enum values live with their types (`types::val_type::PX`).

impl Val {
    pub fn auto() -> Val {
        Val { type_: crate::types::val_type::AUTO, value: 0.0, is_auto: true }
    }
    pub fn px(v: f32) -> Val {
        Val { type_: crate::types::val_type::PX, value: v, is_auto: false }
    }
    pub fn percent(v: f32) -> Val {
        Val { type_: crate::types::val_type::PERCENT, value: v, is_auto: false }
    }
    /// Takes the free space left on the parent's main axis (flex-grow).
    pub fn grow() -> Val {
        Val { type_: crate::types::val_type::GROW, value: 0.0, is_auto: false }
    }
}

impl UiRect {
    pub fn splat(v: Val) -> UiRect {
        UiRect { left: v.clone(), right: v.clone(), top: v.clone(), bottom: v }
    }
    pub fn zero() -> UiRect {
        UiRect::splat(Val::px(0.0))
    }
}

impl Node {
    /// The default the mods start from: Flex / Relative / Visible / Row / Start /
    /// Start, every `Val` Auto, padding + border zero (Px 0), gap Px 0.
    pub fn base() -> Node {
        Node {
            width: Val::auto(),
            height: Val::auto(),
            min_width: Val::auto(),
            min_height: Val::auto(),
            max_width: Val::auto(),
            max_height: Val::auto(),
            left: Val::auto(),
            top: Val::auto(),
            right: Val::auto(),
            bottom: Val::auto(),
            padding: UiRect::zero(),
            border: UiRect::zero(),
            gap: Val::px(0.0),
            ..Default::default()
        }
    }

    /// Absolutely positioned, fixed-size node — the shape of every UO gump element.
    pub fn abs(left: f32, top: f32, width: f32, height: f32) -> Node {
        Node {
            position_type: crate::types::position_type::ABSOLUTE,
            left: Val::px(left),
            top: Val::px(top),
            width: Val::px(width),
            height: Val::px(height),
            ..Node::base()
        }
    }
}

impl BorderRadius {
    pub const fn all(r: f32) -> Self {
        Self { top_left: r, top_right: r, bottom_left: r, bottom_right: r }
    }
}

impl Color {
    /// Channels are 0..=255 (the host's Clay convention), not 0..=1.
    pub fn rgba(r: u8, g: u8, b: u8, a: u8) -> Color {
        Color {
            r: r as f32,
            g: g as f32,
            b: b as f32,
            a: a as f32,
            // IsVisible is `A > 0` on the host (a getter-only property STJ never writes
            // back); filled only so the payload is self-consistent.
            is_visible: a > 0,
        }
    }
    pub fn rgb(r: u8, g: u8, b: u8) -> Color {
        Color::rgba(r, g, b, 255)
    }
}
