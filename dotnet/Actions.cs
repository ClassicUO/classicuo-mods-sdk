// Kept by hand since 0.2.0, in step with wit/cuo-mod.wit. Do not run tools/mod-typegen: it only knows 0.1.0.

using CuoModSdk.Types;

namespace CuoModSdk;

/// <summary>Typed game actions, reached as <c>cmds.Actions</c>: ask the HOST to perform a
/// player action — it does the client-side state change AND sends the packet, so nothing
/// desyncs. Fire-and-forget: the command buffer applies it after the callback returns.
/// For anything not listed here, build the bytes yourself and call <c>ctx.Net.Send</c>
/// (<c>ModContext.Net</c>).</summary>
public readonly partial struct ActionsApi
{
    readonly Commands _commands;

    internal ActionsApi(Commands commands) => _commands = commands;
}
