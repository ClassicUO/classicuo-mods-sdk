//! Windows virtual-key codes <-> key places ([`KeyCode`]), for a mod that stores keys as
//! virtual-keys (a profile format it shares with a Windows program). The host itself never
//! uses virtual-keys.
//!
//! The virtual-key of a place is the one a US keyboard has there. Windows gives some
//! punctuation keys other virtual-keys on other layouts, so a stored code from such a
//! layout may name the US key at that code.

use crate::types::{key_code as k, KeyCode};

const VK: &[(u8, KeyCode)] = &[
    (0x08, k::BACKSPACE), (0x09, k::TAB), (0x0d, k::ENTER), (0x13, k::PAUSE), (0x14, k::CAPS_LOCK),
    (0x15, k::KANA_MODE), (0x1b, k::ESCAPE), (0x1c, k::CONVERT), (0x1d, k::NON_CONVERT), (0x20, k::SPACE),
    (0x21, k::PAGE_UP), (0x22, k::PAGE_DOWN), (0x23, k::END), (0x24, k::HOME),
    (0x25, k::ARROW_LEFT), (0x26, k::ARROW_UP), (0x27, k::ARROW_RIGHT), (0x28, k::ARROW_DOWN),
    (0x2c, k::PRINT_SCREEN), (0x2d, k::INSERT), (0x2e, k::DELETE), (0x2f, k::HELP),
    (0x30, k::DIGIT0), (0x31, k::DIGIT1), (0x32, k::DIGIT2), (0x33, k::DIGIT3), (0x34, k::DIGIT4),
    (0x35, k::DIGIT5), (0x36, k::DIGIT6), (0x37, k::DIGIT7), (0x38, k::DIGIT8), (0x39, k::DIGIT9),
    (0x41, k::KEY_A), (0x42, k::KEY_B), (0x43, k::KEY_C), (0x44, k::KEY_D), (0x45, k::KEY_E), (0x46, k::KEY_F),
    (0x47, k::KEY_G), (0x48, k::KEY_H), (0x49, k::KEY_I), (0x4a, k::KEY_J), (0x4b, k::KEY_K), (0x4c, k::KEY_L),
    (0x4d, k::KEY_M), (0x4e, k::KEY_N), (0x4f, k::KEY_O), (0x50, k::KEY_P), (0x51, k::KEY_Q), (0x52, k::KEY_R),
    (0x53, k::KEY_S), (0x54, k::KEY_T), (0x55, k::KEY_U), (0x56, k::KEY_V), (0x57, k::KEY_W), (0x58, k::KEY_X),
    (0x59, k::KEY_Y), (0x5a, k::KEY_Z),
    (0x5b, k::SUPER_LEFT), (0x5c, k::SUPER_RIGHT), (0x5d, k::CONTEXT_MENU), (0x5f, k::SLEEP),
    (0x60, k::NUMPAD0), (0x61, k::NUMPAD1), (0x62, k::NUMPAD2), (0x63, k::NUMPAD3), (0x64, k::NUMPAD4),
    (0x65, k::NUMPAD5), (0x66, k::NUMPAD6), (0x67, k::NUMPAD7), (0x68, k::NUMPAD8), (0x69, k::NUMPAD9),
    (0x6a, k::NUMPAD_MULTIPLY), (0x6b, k::NUMPAD_ADD), (0x6d, k::NUMPAD_SUBTRACT), (0x6e, k::NUMPAD_DECIMAL),
    (0x6f, k::NUMPAD_DIVIDE),
    (0x70, k::F1), (0x71, k::F2), (0x72, k::F3), (0x73, k::F4), (0x74, k::F5), (0x75, k::F6), (0x76, k::F7),
    (0x77, k::F8), (0x78, k::F9), (0x79, k::F10), (0x7a, k::F11), (0x7b, k::F12), (0x7c, k::F13), (0x7d, k::F14),
    (0x7e, k::F15), (0x7f, k::F16), (0x80, k::F17), (0x81, k::F18), (0x82, k::F19), (0x83, k::F20), (0x84, k::F21),
    (0x85, k::F22), (0x86, k::F23), (0x87, k::F24),
    (0x90, k::NUM_LOCK), (0x91, k::SCROLL_LOCK),
    (0xa6, k::BROWSER_BACK), (0xa7, k::BROWSER_FORWARD), (0xa8, k::BROWSER_REFRESH), (0xa9, k::BROWSER_STOP),
    (0xaa, k::BROWSER_SEARCH), (0xab, k::BROWSER_FAVORITES), (0xac, k::BROWSER_HOME),
    (0xad, k::AUDIO_VOLUME_MUTE), (0xae, k::AUDIO_VOLUME_DOWN), (0xaf, k::AUDIO_VOLUME_UP),
    (0xb0, k::MEDIA_TRACK_NEXT), (0xb1, k::MEDIA_TRACK_PREVIOUS), (0xb2, k::MEDIA_STOP), (0xb3, k::MEDIA_PLAY_PAUSE),
    (0xb4, k::LAUNCH_MAIL), (0xb5, k::MEDIA_SELECT), (0xb6, k::LAUNCH_APP1), (0xb7, k::LAUNCH_APP2),
    (0xba, k::SEMICOLON), (0xbb, k::EQUAL), (0xbc, k::COMMA), (0xbd, k::MINUS), (0xbe, k::PERIOD), (0xbf, k::SLASH),
    (0xc0, k::BACKQUOTE), (0xdb, k::BRACKET_LEFT), (0xdc, k::BACKSLASH), (0xdd, k::BRACKET_RIGHT), (0xde, k::QUOTE),
    (0xe2, k::INTL_BACKSLASH),
];

/// The place of a virtual-key (None for one with no place: modifiers, mouse buttons...).
pub fn to_key_code(vk: u8) -> Option<KeyCode> {
    VK.iter().find(|(v, _)| *v == vk).map(|(_, c)| *c)
}

/// The virtual-key of a place.
pub fn from_key_code(code: KeyCode) -> Option<u8> {
    VK.iter().find(|(_, c)| *c == code).map(|(v, _)| *v)
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn every_place_has_one_virtual_key() {
        for (vk, code) in VK {
            assert_eq!((to_key_code(*vk), from_key_code(*code)), (Some(*code), Some(*vk)));
        }
        assert_eq!(to_key_code(0xa2), None, "Ctrl is a modifier");
    }
}
