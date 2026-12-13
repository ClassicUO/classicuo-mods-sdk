# Writing a ClassicUO mod

A mod is a WebAssembly module the client loads at startup. It works like a small Bevy
plugin: in `setup` you add **systems**; the client runs them every frame with the
**parameters** they asked for. That is the whole model.

The contract is two files: [`wit/deps/tinyecs-mod/tinyecs-mod.wit`](../wit/deps/tinyecs-mod/tinyecs-mod.wit)
(the ECS) and [`wit/cuo-mod.wit`](../wit/cuo-mod.wit) (ClassicUO host functions). The
SDKs wrap them; you never have to read them.

## Your first mod

```rust
use cuo_mod_sdk::prelude::*;

fn setup(app: &mut App) {
    app.add_systems(Schedule::Update, low_hp_warning);
}

// The parameters ARE the declaration: the client sees the query + `Commands`
// and passes exactly those. `#[system]` makes the fn an export of the mod
// (`low-hp-warning`), which is what the client calls.
#[system]
fn low_hp_warning(player: Query<&Hits, (With<Player>, Changed<Hits>)>, mut cmds: Commands) {
    for (_, hits) in &player {
        if hits.value < hits.max_value / 4 {
            cmds.send(ChatMessage::system("Low HP!"));
        }
    }
}

export_mod!(setup);
```

Build it (`cargo build --release --target wasm32-wasip2`), drop the `.wasm` (as
`mod.wasm`) + `mod.json` in the client's `Data/Mods/<name>/` folder (next to the
exe; settings.json `mods_path`), start the client.
`rust/examples/low_hp` is this mod, ready to build.

## The seven ideas

| Idea | What it is | How you use it |
|---|---|---|
| **Type path** | The name of a piece of game data: `cuo:ent/graphic`, `cuo:player/hits`. | Every component, resource and event has one. See the [reference](modding-reference.md). |
| **System** | A function the client runs every frame (or once, in `Startup`). | Mark it `#[system]`, then `app.add_systems(Schedule::Update, my_fn)`; its parameters say what it gets. |
| **Query** | The entities that have some components. | `Query<(&Graphic, &mut Hue), (With<Item>, Changed<Amount>)>`, then `for (e, (g, h)) in &mut q` (`&q` to only read). Also `q.get(e)`, `q.contains(e)`, `q.single()`. Filters: `With`, `Without`, `Changed`, `Added`. `&mut` changes are written back when the system returns. |
| **Resource** | One global value (the mouse, the time, the game state). | `Res<Time>` to read, `ResMut<T>` to write. A system whose resource is missing is skipped; take `Option<Res<T>>` to run anyway. |
| **Event** | Something that happened (a message, a container opening). | `EventReader<T>` to read the ones since last run; `cmds.send(value)` to send your own. |
| **Commands** | Changes to the world: spawn, insert, remove, despawn. | `Commands`; applied after your system returns. |
| **Observer** | A system that runs the moment something happens, instead of every frame. | `#[system]` too, then `app.add_observer(my_fn)` where the first parameter is `On<Add, T>`, `On<Remove, T>` or `On<Event, T>`. |

Every type (`Hits`, `Graphic`, `ChatMessage`, ...) comes from the SDK and knows its own
type path, so you never write path strings in a typical mod. `Local<T>` is a system's
own state between runs (a counter, a timer, the window it spawned).

Schedules, in frame order: `Startup` (once), `First`, `PreUpdate`, `Update`,
`PostUpdate`, `Last`.

Every system and observer is its own export of the mod, named after the function in
kebab-case (`low_hp_warning` -> `low-hp-warning`), so names must be unique. Rust: mark
each one `#[system]` and write its parameter types out (no `type` alias in the
signature — the macro reads the type names); closures can't be systems. C#: a system's
name is its `.Label(...)` (kebab-cased), else `systemN` / `observerN` in registration
order; `Setup` must only register systems, the build runs it to generate the exports.
C: list the exports in the mod's `wit/world.wit` (which includes `cuo:c-sdk/mod@0.1.0`); the
build generates the bindings from it (needs `wit-bindgen` and `awk`).

### Writing through a query

A `&mut T` term (C#: `Mut<T>` in `Data<..>`, then `row.Value.Field = x`) is written back
when the system or observer **returns**, after its own commands — so it wins over a
`cmds.insert` of the same component on the same entity in that run. It is written only
when the value actually changed: assigning the same value sends nothing, so it never
fires `Changed<T>` (or a UI relayout) on its own. Read-only types — marked *(ro)* in the
[reference](modding-reference.md), like `cuo:player/hits` or `cuo:ui/computed` — can't
be `&mut` / `Mut`: the client refuses to load the mod and names the system and the path.

### Parents and children

Hierarchy is a component, `cuo:ecs/child-of { parent }` (`ChildOf`). To put an entity
under another, insert it; to find an entity's children, query it. Items in a bag are the
bag's children, UI nodes are their panel's children — same rule.

```rust,ignore
let root = cmds.spawn((Node::abs(30.0, 120.0, 200.0, 100.0), UiMovable {})).id();
cmds.spawn((Text { value: "Hello".into() }, ChildOf::new(root)));
```

### Building UI

UI is entities too: spawn a `cuo:ui/node` (layout), add `cuo:ui/text`,
`cuo:ui/bg-color`, ... and parent them with `child-of`. Add `cuo:ui/movable` to a window
root and it drags and right-click-closes like every client window. Clicks arrive as the
`cuo:ui/click` event: `app.add_observer(on_click)` with
`fn on_click(click: On<Event, UiClick>, ...)`; `click.entity()` is what was clicked.

`cuo:ui/node` is the whole layout of an element. Next to the box (`width` ... `border`, `gap`,
`aspect-ratio`) and the flex basics it has `margin`, `flex-grow` / `flex-shrink` / `flex-basis` /
`flex-wrap`, `align-self`, `box-sizing`, `row-gap` / `column-gap` (none: `gap`), `align-content`,
`justify-items` / `justify-self`, `overflow-x` / `overflow-y` (none: from `overflow`),
`scrollbar-width`, `relative-insets`, `border-in-layout`, `float`, `clear` and `direction`.
`display` adds `block` and `grid`, `flex-direction` the reverses, `justify-content` and
`align-items` the space-*, stretch, baseline and logical cases. Unset fields keep the
defaults, and a read-modify-write of a node keeps every field. For a `display: grid` node:

- `cuo:ui/grid-template`: `columns` and `rows` (each a `grid-template-track`: one `track`, or a
  `repeat` with a count, auto-fill or auto-fit, its tracks and line names), `auto-rows`,
  `auto-columns`, `auto-flow`, `areas`, `column-names` and `row-names`. A `grid-track` is a `kind`
  (auto, px, percent, fr, min-content, max-content, min-max, fit-content) and the fields that kind
  uses: `value`, `min` + `max`, or `fit-limit`.
- `cuo:ui/grid-placement` on an item: 1-based start lines (0: auto-placed, negative: from the end),
  spans (0: 1) and end lines (0: use the span).
- `cuo:ui/grid-placement-names`: the same by name: a named line or an area, where an empty string
  means none and a name wins over the number of that side.

The contract is `cuo:modding@0.3.0`. A mod built against an older one fails to load with an
error naming its import: rebuild it against this SDK.

### Functions: assets, actions, host

Things that are not world data are plain functions, in four groups:

- **`assets`** — the UO data files: image size + pixels (land, art, gumps, texmaps,
  lights), animation frames, tiledata, hue ramps, clilocs, map cells and areas (see
  [Reading the map](#reading-the-map)), multis, skills.
- **`actions`** — what the player can do: `double_click`, `move_item`, `walk`,
  `cast_spell`, `target_object`, `say`, `invoke_virtue`, `gump_reply`, `vendor_buy`,
  ... They go through the client's own code, so last target / held item / war mode
  stay right.
- **`packets`** — raw packets both ways. `send_to_server` / `send_to_client` inject
  your own. To see them, add a packet observer for a direction and a set of ids (none
  = every id): it gets each one first and returns `Pass`, `Block` or
  `Replace(bytes)`. Like any observer it can take `Commands`, queries, resources.
- **`host`** — `log`, `measure_text`, `resolve_serial`, `storage_get` /
  `storage_set` (global or per character; `storage::load::<T>(scope)` /
  `storage::save(scope, &value)` do the JSON for you).
  `game_viewport`, `world_to_screen(x, y, z)` and `entity_screen_position(e)` turn
  world positions into UI coordinates (the space a node's `left` / `top` are in) for
  overlays that follow the world: nameplates, HP labels, markers. Re-query them every
  frame you draw; they are none off the game screen.
- **Files** — the mod's own folder (`Data/Mods/<mod>/`) is its filesystem, read-write
  at `/`: plain `std::fs` / `System.IO` with relative paths (`std::fs::write("cache.bin",
  ..)`). Nothing outside it is reachable. In the browser the folder is the OPFS directory
  `mods/<mod>/`. Don't overwrite `mod.json` / your wasm: an update replaces them.

```rust,ignore
fn setup(app: &mut App) {
    app.add_packet_observer(PacketDirection::Incoming, &[0x1C], block_spam); // ASCII speech
}

#[system]
fn block_spam(p: Packet) -> Verdict {
    if is_spam(&p) { Verdict::Block } else { Verdict::Pass }
}

export_mod!(setup);
```

### Reading the map

`assets` reads the map files by facet index (`map`). It is file data only: no items, no
house customisation. Map patches and overrides are included.

- **Is the facet there?** `map_size(map)` gives its size in tiles, or none when it isn't
  loaded. `map_load(map)` loads a facet nobody needed yet and returns its size; none when
  the files have no such facet. A loaded facet stays in memory (tens of MB) and the load can
  stall its frame, so call it when the player asks for that facet, not to probe them all.
- **One tile:** `map_land(map, x, y)` is the land cell (graphic, z); `map_statics(map, x, y)`
  the statics on it (graphic, z, hue).
- **A rectangle:** `map_land_area(map, area)` and `map_statics_area(map, area)` read a
  `MapArea { x, y, width, height }` in one call. The area is clipped to the facet and to
  512x512 tiles, and the result's `area` is what was read. Land comes back row by row:
  `graphics` and `z` are indexed by `(y - area.y) * area.width + (x - area.x)`, and a
  block the files lack reads as graphic 0. Statics come back in no particular order, with
  world `x` / `y`. Use these for anything bigger than a few tiles: one call per tile is slow.
- **Colours:** `land_radar_color(id)` and `static_radar_color(graphic, hue)` give the radar
  colour as `0xAARRGGBB` (`hue` 0 = none). None means the tile has no colour: skip it.
- **Changes:** `map_revision()` goes up each time map data changes in memory (a server's map
  patch, an override). It is one counter for all facets and only comparable within a session:
  keep the last value and redraw what you cached when it differs.
- **Raw blocks:** `map_block(map, block)` is one 8x8 block's file bytes, for tools that
  want the file layout.

```rust,ignore
// A radar image of one rectangle, land only.
fn radar(map: u8, area: MapArea) -> Option<(MapArea, Vec<u32>)> {
    let land = assets::map_land_area(map, area)?;
    let pixels = land.graphics.iter().map(|&id| assets::land_radar_color(id).unwrap_or(0)).collect();
    Some((land.area, pixels)) // land.area: what was actually read
}
```

### Idle cost

By default every system runs every frame, and each run ships its resources across the
wasm boundary. A system that only reacts to input can opt out of idle frames:

```rust,ignore
app.add_systems(Schedule::Update, refresh_window.run_on_change());
```

(C#: `m.AddSystem(...).RunOnChange()`; C: `cuo_system_run_on_change(m, sys)`.) The
system is skipped on a frame when every `Res` / `ResMut` it takes is unchanged since its
previous run, no new event arrived for its `EventReader`s, and every query matched no
rows. Only queries with `Changed` / `Added` filters can be empty while idle — a plain
query that matches keeps the system running — and a system with no parameters always
runs. `Commands` doesn't count as an input.

Don't use it for anything driven by its own state or the clock: timers, cooldowns,
macro / state machines stepping through `Local`s, retries. With nothing new to read
they would never wake up. There is no periodic safety-net run.

To write a resource without reading it, use `cmds.set_resource(value)` (C#:
`cmds.SetResource(value)`; C: `cuo_X_set_resource(cmds, &value)`): no `ResMut`
parameter, applied with the run's other commands. The client refuses a read-only path.

Resource reads are cached for you: while the client reports a resource unchanged since
the system's previous run, the SDK reuses the value it read then instead of fetching it
again. Treat a `Res` value as read-only — the same object comes back next run.

### Values are typed WIT records

Every component, resource and event a mod reads or writes crosses the wasm boundary as a
typed WIT record (`cuo:modding/types`) — there is no JSON. With an SDK this is invisible:
`Query<&Hits>`, `&mut Node`, `insert(Text{..})`, `Res<..>`, `ResMut<..>`, `send(..)` and
observers all use it. Only the SDK's types can be components / resources / events (a
mod's own struct can't be inserted into the world; keep your own state in `Local`s or
storage). Read-only host types can be read, never written.

Without an SDK, `tinyecs:modding/ecs` gives you the handles and structure only
(`commands.spawn` / `remove` / `despawn`, `query.entities`, `res.unchanged`,
`events.len`), and `cuo:modding/components` the values: columns aligned with
`query.entities()` (`column-hits(q, term)`), writes through a `mut` term (`set-node`), a
chainable builder (`spawn(&cmds).node(&n).text(&t).child-of(&c).id()`, `entity-of(&cmds,
e)` for an existing entity), resource reads (`get-mouse`), resource writes through an
`add-res-mut` parameter (`put-<x>`, immediate) or commands (`set-resource-<x>`, deferred),
and events (`send-<x>` / `read-<x>`). A value the game sends that an enum has no case for
reads as case 0.

Enumerated fields carry a name, never a bare number. A field with a fixed set of values
0..n (a skill `lock`, a chat `kind`, the `game-state-kind`, a `layer`, ...) is a WIT
`enum`; one whose values have gaps or a bit mask (`direction`, `message-type`,
`spell-book-type`, `flags`) crosses as the integer, with named constants in every SDK
(Rust `direction::SOUTH`, C# `Direction.South`, C `CUO_DIRECTION_SOUTH`). Mouse buttons
have the same: Rust `mouse_button::MIDDLE`, C# `MouseButton.Middle`, C `CUO_MOUSE_MIDDLE`
(wheel notches are `WHEEL_UP` / `WHEEL_DOWN`).

A key is a `key { code, name, mods }`. `code` is the key's place on the keyboard (the
`key-code` enum, W3C `KeyboardEvent.code` names: Rust `key_code::F8` / `key_code::KEY_A`,
C# `KeyCode.F8` / `KeyCode.KeyA`, C `CUO_KEY_F8` / `CUO_KEY_KEY_A`), so a binding stays on
the same key whatever the layout. `name` is what the key types on the player's layout (`ò`,
`a`) or its name (`F8`); the host fills it, a mod writing a key leaves it empty
(`key-name(code)` reads it on demand). Ctrl/Shift/Alt are never keys: they are the `mods`
of every key, and `keyboard-input.mods` holds them also with no other key down. A mouse
binding has code `unidentified` and its modifiers in `mods`.

### Settings

Declare your options once (`cuo:options/schema`) and they appear in the client's
Options window under **Mods**, saved per character. Read them back from
`cuo:options/values`.

## Targets

A mod is a `wasm32-wasip2` WebAssembly component. Any language with WIT bindings works;
with the Rust SDK: `cargo build --release --target wasm32-wasip2`. The client rejects
core-wasm (`wasm32-wasip1`) modules.

Without an SDK, a mod is a component of its **own world**, which includes
`cuo:modding/mod` (the `setup` export plus the host imports) and exports one function per
system it declares in `setup`, named like the system (wasvy-style):

```wit
package example:hello;

world hello {
    use tinyecs:modding/ecs@0.1.0.{commands, query, entity, packet-direction, verdict};
    use cuo:modding/types@0.3.0.{chat-message};

    export show-hits: func(hits: query, commands: commands);       // a scheduled system
    export on-click: func(entity: entity);                         // an observer (a tag event)
    export on-chat: func(entity: entity, value: chat-message);     // an observer with a value
    export filter: func(direction: packet-direction, packet: list<u8>) -> verdict; // on-packet

    include cuo:modding/mod@0.3.0;
}
```

`setup` declares `System::new("show-hits")`, adds its params (`add-query`, then
`add-commands`) and schedules it; the client then calls `show-hits` with those params as
typed arguments, in the order they were added. Observers get the entity first, then the
trigger's value record (none for a tag); on-packet observers the direction and the
packet. A declared system without a matching
export fails the mod's load. A complete example: `src/Mods/ecs-hello-raw` in the client
repo.

## HTML/CSS windows

A mod can draw a window from an HTML/CSS page instead of spawning nodes (Rust SDK; the `host` interface in the WIT):

```rust,ignore
const HTML: &str = include_str!("panel.html"); // links panel.css
const CSS: &str = include_str!("panel.css");

// Opens the window, or returns the one already open under this name.
let Some(page) = host::page_open("panel", HTML, CSS, None) else { return };

// Elements are named by their HTML id. Safe every frame, and also before the page has loaded.
use host::{PageChange, PageTarget::Id};
host::page_edit(page, &Id("hp".into()), &PageChange::Text(format!("{hp} / {max}")));
host::page_edit(page, &Id("bar".into()), &PageChange::Style(("width".into(), format!("{pct}%"))));

// Poll from a system: the data-arg of each clicked button, {id} filled in.
for click in host::page_clicks(page) {
    if let Some(amount) = click.strip_prefix("heal:") { /* ... */ }
}
```

```html
<input id="amount" value="5">
<button data-action="mod" data-arg="heal:{amount}">Heal</button>
<button data-action="close">Close</button>
```

Also `page-value`, `page-is-open` (false once the player closed it) and `page-close`.

The files are exported once to `Data/Mods/<mod>/ui/<name>.html` and `.css`, then the player's copy
wins and reloads on save. Changes from `page-edit` are re-applied after each reload. Every other
page feature works here too: other `data-action` verbs, UO art, fonts, images, hover styles. An
exported page does not update when the mod does, and removing the mod leaves `ui/` behind, like its
`storage.json`.

A page with a window per thing, and rows the mod fills:

```rust,ignore
let Some(page) = host::page_open("container", HTML, CSS, Some((x, y))) else { return }; // always a new window
let root = Entity::from_bits(page); // the window root: size it, put components on it

let Some(row) = host::page_clone(page, "list", "row") else { return }; // <template id="row">, into #list
let name = host::page_part(page, row, "name"); // <span data-part="name"> inside the clone
host::page_edit(page, &host::PageTarget::Element(row), &host::PageChange::AddClass("pinned".into()));
host::page_clear(page, "list");
```

For a window whose whole content is generated, `PageChange::Html` replaces an element's contents
with markup in one call, and the ids in it work with `page-element`. `data-rclick="arg"` on an
element reports a right-click through `page-clicks` as `rclick:<x>:<y>:arg`.

`page-element` gives an element's entity. A reload of the page makes new elements, and clones and
anything on the old ones are gone, so compare it each frame and rebuild when it changes.
`grid-containers-mod` is the worked example.
