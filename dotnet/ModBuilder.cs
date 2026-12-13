using System.Text.Json.Serialization;
using Ecs = ModWorld.wit.Imports.tinyecs.modding.v0_1_0.IEcsImports;

namespace CuoModSdk;

/// <summary>
/// What a mod's <see cref="Mod.Setup"/> populates: systems, observers (packet observers
/// included) and hotkeys.
///
/// <para>Systems and observers are LAMBDAS whose PARAMETER TYPES declare what they need
/// — the same shape as a host <c>TinyEcs.Bevy</c> plugin (and the Rust SDK):</para>
/// <code>
/// m.AddSystem((Query&lt;Data&lt;Hits&gt;, Filter&lt;With&lt;Player&gt;, Changed&lt;Hits&gt;&gt;&gt; q, Commands cmds) =&gt; …);
/// m.AddObserver((On&lt;ModClick&gt; click, Commands cmds) =&gt; …);
/// </code>
/// <para>Parameters: <see cref="Query{TData, TFilter}"/>, <see cref="Commands"/>,
/// <see cref="Res{T}"/>, <see cref="ResMut{T}"/>, <see cref="EventReader{T}"/>,
/// <see cref="Local{T}"/>, <see cref="Opt{P}"/>. A system whose <c>Res</c> is missing is
/// skipped. Host functions are plain calls: <see cref="Host"/>, <see cref="Assets"/>,
/// <see cref="Actions"/>, <see cref="Packets"/>.</para>
/// </summary>
public sealed class ModBuilder
{
    readonly ModHost _host;
    readonly List<Types.ModHotkeyBinding> _hotkeys = new();

    /// <summary>Systems and observers, in declaration order.</summary>
    internal readonly List<Entry> Entries = new();
    int _systems, _observers;

    internal ModBuilder(ModHost host) => _host = host;

    /// <summary>
    /// Register a source-generated JSON context for the types the mod keeps in
    /// <see cref="Storage"/> (host payload types cross typed and never touch JSON; a
    /// <c>CuoModSdk.Types</c> type stored in a blob needs a <c>[JsonSerializable]</c> too).
    /// Reflection-based STJ does not survive the wasi-wasm ILC publish, hence the context.
    /// </summary>
    public void UseJson(JsonSerializerContext context) => _host.UseJson(context);

    /// <summary>
    /// A key binding the host fires back as the <c>cuo:input/hotkey</c> event
    /// (<c>AddObserver((On&lt;ModHotkeyFired&gt; t, …) =&gt; …)</c>). All bindings are
    /// published as this mod's <c>cuo:input/mod-hotkeys</c> resource at startup.
    /// <para><paramref name="key"/> is the key's place (the same on every layout);
    /// <paramref name="mods"/> the modifiers held with it.</para>
    /// <para><paramref name="consume"/>: <c>true</c> = this mod owns the combo (the host's
    /// own binding for it does not fire), <c>false</c> = both fire.</para>
    /// </summary>
    public void Hotkey(string name, KeyCode key, bool consume = false, Types.KeyMods mods = default)
        => _hotkeys.Add(new Types.ModHotkeyBinding
        {
            Name = name, Key = new Types.Key { Code = key, Mods = mods }, Consume = consume,
        });

    /// <summary><see cref="Hotkey"/> on a mouse button (Middle / XButton1 / XButton2) or a wheel notch.</summary>
    public void HotkeyMouse(string name, MouseButton button, bool consume = false, Types.KeyMods mods = default)
        => _hotkeys.Add(new Types.ModHotkeyBinding
        {
            Name = name, Key = new Types.Key { Mods = mods }, Mouse = (int)button, Consume = consume,
        });

    // ── AddSystem ────────────────────────────────────────────────────────────────
    // One overload per arity (all the same shape).
    // Each parameter type describes itself once (here); the slot it was given is
    // captured, so nothing is re-derived per run.

    public SystemHandle AddSystem(Action body)
    {
        var d = Describer();
        return AddSystem(d, scope =>
        {
            body();
        });
    }

    public SystemHandle AddSystem<P1>(Action<P1> body)
        where P1 : ISystemParam<P1>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            body(p1);
        });
    }

    public SystemHandle AddSystem<P1, P2>(Action<P1, P2> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            body(p1, p2);
        });
    }

    public SystemHandle AddSystem<P1, P2, P3>(Action<P1, P2, P3> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            body(p1, p2, p3);
        });
    }

    public SystemHandle AddSystem<P1, P2, P3, P4>(Action<P1, P2, P3, P4> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            body(p1, p2, p3, p4);
        });
    }

    public SystemHandle AddSystem<P1, P2, P3, P4, P5>(Action<P1, P2, P3, P4, P5> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            body(p1, p2, p3, p4, p5);
        });
    }

    public SystemHandle AddSystem<P1, P2, P3, P4, P5, P6>(Action<P1, P2, P3, P4, P5, P6> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
        where P6 : ISystemParam<P6>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        P6.Describe(d); var s6 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            if (!P6.TryCreate(new ParamContext(scope, s6), out var p6)) return;
            body(p1, p2, p3, p4, p5, p6);
        });
    }

    public SystemHandle AddSystem<P1, P2, P3, P4, P5, P6, P7>(Action<P1, P2, P3, P4, P5, P6, P7> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
        where P6 : ISystemParam<P6>
        where P7 : ISystemParam<P7>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        P6.Describe(d); var s6 = d.Take();
        P7.Describe(d); var s7 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            if (!P6.TryCreate(new ParamContext(scope, s6), out var p6)) return;
            if (!P7.TryCreate(new ParamContext(scope, s7), out var p7)) return;
            body(p1, p2, p3, p4, p5, p6, p7);
        });
    }

    public SystemHandle AddSystem<P1, P2, P3, P4, P5, P6, P7, P8>(Action<P1, P2, P3, P4, P5, P6, P7, P8> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
        where P6 : ISystemParam<P6>
        where P7 : ISystemParam<P7>
        where P8 : ISystemParam<P8>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        P6.Describe(d); var s6 = d.Take();
        P7.Describe(d); var s7 = d.Take();
        P8.Describe(d); var s8 = d.Take();
        return AddSystem(d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            if (!P6.TryCreate(new ParamContext(scope, s6), out var p6)) return;
            if (!P7.TryCreate(new ParamContext(scope, s7), out var p7)) return;
            if (!P8.TryCreate(new ParamContext(scope, s8), out var p8)) return;
            body(p1, p2, p3, p4, p5, p6, p7, p8);
        });
    }

    // ── AddObserver ──────────────────────────────────────────────────────────────
    // The trigger is always the first parameter, like TinyEcs.Bevy's AddObserver.

    public void AddObserver<TTrigger>(Action<TTrigger> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            body(t);
        });
    }

    public void AddObserver<TTrigger, P1>(Action<TTrigger, P1> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
        where P1 : ISystemParam<P1>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        P1.Describe(d); var s1 = d.Take();
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            body(t, p1);
        });
    }

    public void AddObserver<TTrigger, P1, P2>(Action<TTrigger, P1, P2> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            body(t, p1, p2);
        });
    }

    public void AddObserver<TTrigger, P1, P2, P3>(Action<TTrigger, P1, P2, P3> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            body(t, p1, p2, p3);
        });
    }

    public void AddObserver<TTrigger, P1, P2, P3, P4>(Action<TTrigger, P1, P2, P3, P4> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            body(t, p1, p2, p3, p4);
        });
    }

    public void AddObserver<TTrigger, P1, P2, P3, P4, P5>(Action<TTrigger, P1, P2, P3, P4, P5> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            body(t, p1, p2, p3, p4, p5);
        });
    }

    public void AddObserver<TTrigger, P1, P2, P3, P4, P5, P6>(Action<TTrigger, P1, P2, P3, P4, P5, P6> body)
        where TTrigger : struct, IObserverTrigger<TTrigger>
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
        where P6 : ISystemParam<P6>
    {
        var d = Describer();
        var decl = TTrigger.Describe(d);
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        P6.Describe(d); var s6 = d.Take();
        AddObserver(decl, d, scope =>
        {
            if (!TTrigger.TryCreate(new ParamContext(scope, -1), out var t)) return;
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            if (!P6.TryCreate(new ParamContext(scope, s6), out var p6)) return;
            body(t, p1, p2, p3, p4, p5, p6);
        });
    }

    // ── AddPacketObserver ────────────────────────────────────────────────────────
    // The tinyecs-mod `on-packet` trigger: runs synchronously before the client handles
    // (incoming) or sends (outgoing) a packet whose id is in `ids` (empty = every id).
    // Mods run in load order, a mod's packet observers in declaration order; each sees
    // the previous replacement, Block stops the chain. Packets this mod sent skip them.
    // A run skipped for a missing parameter passes.

    public void AddPacketObserver(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, Verdict> body)
    {
        var d = Describer();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            scope.Verdict = body(scope.Packet);
        });
    }

    public void AddPacketObserver<P1>(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, P1, Verdict> body)
        where P1 : ISystemParam<P1>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            scope.Verdict = body(scope.Packet, p1);
        });
    }

    public void AddPacketObserver<P1, P2>(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, P1, P2, Verdict> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            scope.Verdict = body(scope.Packet, p1, p2);
        });
    }

    public void AddPacketObserver<P1, P2, P3>(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, P1, P2, P3, Verdict> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            scope.Verdict = body(scope.Packet, p1, p2, p3);
        });
    }

    public void AddPacketObserver<P1, P2, P3, P4>(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, P1, P2, P3, P4, Verdict> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            scope.Verdict = body(scope.Packet, p1, p2, p3, p4);
        });
    }

    public void AddPacketObserver<P1, P2, P3, P4, P5>(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, P1, P2, P3, P4, P5, Verdict> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            scope.Verdict = body(scope.Packet, p1, p2, p3, p4, p5);
        });
    }

    public void AddPacketObserver<P1, P2, P3, P4, P5, P6>(PacketDirection direction, ReadOnlySpan<byte> ids, Func<Packet, P1, P2, P3, P4, P5, P6, Verdict> body)
        where P1 : ISystemParam<P1>
        where P2 : ISystemParam<P2>
        where P3 : ISystemParam<P3>
        where P4 : ISystemParam<P4>
        where P5 : ISystemParam<P5>
        where P6 : ISystemParam<P6>
    {
        var d = Describer();
        P1.Describe(d); var s1 = d.Take();
        P2.Describe(d); var s2 = d.Take();
        P3.Describe(d); var s3 = d.Take();
        P4.Describe(d); var s4 = d.Take();
        P5.Describe(d); var s5 = d.Take();
        P6.Describe(d); var s6 = d.Take();
        AddObserver(PacketDecl(direction, ids), d, scope =>
        {
            if (!P1.TryCreate(new ParamContext(scope, s1), out var p1)) return;
            if (!P2.TryCreate(new ParamContext(scope, s2), out var p2)) return;
            if (!P3.TryCreate(new ParamContext(scope, s3), out var p3)) return;
            if (!P4.TryCreate(new ParamContext(scope, s4), out var p4)) return;
            if (!P5.TryCreate(new ParamContext(scope, s5), out var p5)) return;
            if (!P6.TryCreate(new ParamContext(scope, s6), out var p6)) return;
            scope.Verdict = body(scope.Packet, p1, p2, p3, p4, p5, p6);
        });
    }

    // ── declaration plumbing ─────────────────────────────────────────────────────

    ParamDescriber Describer() => new(_host);

    static ObserverTrigger PacketDecl(PacketDirection direction, ReadOnlySpan<byte> ids) =>
        new(direction, ids.ToArray());

    SystemHandle AddSystem(ParamDescriber d, Action<RunScope> run)
    {
        // The name of the system's export (and what host diagnostics show); unique within the mod.
        var entry = new Entry(run, $"system{_systems++}", d.Params) { Schedule = Stage.Update };
        Entries.Add(entry);
        return new SystemHandle(entry);
    }

    void AddObserver(ObserverTrigger trigger, ParamDescriber d, Action<RunScope> run) =>
        Entries.Add(new Entry(run, $"observer{_observers++}", d.Params) { Trigger = trigger });

    /// <summary>Declarations the collected hotkeys imply. Called once, after the mod's Setup returned.</summary>
    internal void Finish()
    {
        AddHotkeys();
        var seen = new Dictionary<string, Entry>(StringComparer.Ordinal);
        foreach (var e in Entries)
        {
            if (Entry.Reserved.Contains(e.Name))
                throw new InvalidOperationException($"system name '{e.Name}' is reserved (it names a world import / export); Label it differently");
            if (!seen.TryAdd(e.Name, e))
                throw new InvalidOperationException(
                    $"two systems are named '{e.Name}' ({seen[e.Name].Signature()} and {e.Signature()}): every system is an " +
                    "export of the mod named like the system, so names (Label) must be unique within the mod");
        }
    }

    void AddHotkeys()
    {
        if (_hotkeys.Count == 0)
            return;
        // The binding set is this mod's slice of cuo:input/mod-hotkeys, written once at startup.
        var bindings = new Types.ModHotkeyBindings { Bindings = _hotkeys.ToArray() };
        var d = Describer();
        d.Add(new ParamDecl { Kind = ParamKind.Commands });
        AddSystem(d, scope => scope.Commands.SetResource(bindings)).InStage(Stage.Startup).Label("sdk-hotkeys");
    }

    /// <summary>Declares every entry on the host (called once, after <see cref="Finish"/>).</summary>
    internal void Declare(Ecs.App app)
    {
        // Every handle first: `after` / `before` borrow the other system.
        var systems = new Ecs.System[Entries.Count];
        for (var i = 0; i < systems.Length; i++)
            systems[i] = new Ecs.System(Entries[i].Name);
        try
        {
            for (var i = 0; i < systems.Length; i++)
            {
                var e = Entries[i];
                var sys = systems[i];
                foreach (var other in e.After)
                    sys.After(systems[Entries.IndexOf(other)]);
                foreach (var other in e.Before)
                    sys.Before(systems[Entries.IndexOf(other)]);
                if (e.RunOnChange)
                    sys.RunOnChange();
                foreach (var p in e.Params)
                {
                    switch (p.Kind)
                    {
                        case ParamKind.Commands: sys.AddCommands(); break;
                        case ParamKind.Query: sys.AddQuery(p.Terms!.ConvertAll(Term)); break;
                        case ParamKind.Res: sys.AddRes(p.Path); break;
                        case ParamKind.ResMut: sys.AddResMut(p.Path); break;
                        case ParamKind.Events: sys.AddEvents(p.Path); break;
                    }
                }
                if (e.Trigger is { } t)
                    app.AddObserver(Trigger(t), sys);
                else
                    app.AddSystems((Ecs.Schedule)(byte)e.Schedule, [sys]);
            }
        }
        finally
        {
            foreach (var sys in systems)
                sys.Dispose();
        }
    }

    static Ecs.Term Term(QueryTerm t) => t.Kind switch
    {
        TermKind.Ref => Ecs.Term.@ref(t.Path),
        TermKind.Mut => Ecs.Term.Mut(t.Path),
        TermKind.With => Ecs.Term.With(t.Path),
        TermKind.Without => Ecs.Term.Without(t.Path),
        TermKind.Changed => Ecs.Term.Changed(t.Path),
        _ => Ecs.Term.Added(t.Path),
    };

    static Ecs.Trigger Trigger(ObserverTrigger t) => t.Kind switch
    {
        ObserverKind.OnAdd => Ecs.Trigger.OnAdd(t.Path),
        ObserverKind.OnRemove => Ecs.Trigger.OnRemove(t.Path),
        ObserverKind.OnEvent => Ecs.Trigger.OnEvent(t.Path),
        _ => Ecs.Trigger.OnPacket(new Ecs.PacketFilter((Ecs.PacketDirection)(byte)t.Direction, t.Ids)),
    };
}

/// <summary>A registered system / observer: its body, declaration and <see cref="Local{T}"/> slots.</summary>
internal sealed class Entry(Action<RunScope> run, string name, List<ParamDecl> @params)
{
    // A system name may not shadow the world's own items.
    internal static readonly HashSet<string> Reserved =
        ["setup", "host", "assets", "actions", "packets", "types", "components", "ecs", "app", "commands", "query", "res", "events", "entity", "packet-direction", "verdict"];

    internal readonly Action<RunScope> Run = run;
    internal readonly List<object> Locals = new();
    internal readonly List<ParamDecl> Params = @params;
    internal string Name = name;
    internal Stage Schedule;
    internal bool RunOnChange;
    internal ObserverTrigger? Trigger;
    // Per host-param slot: the Res / ResMut parse kept across runs (see ResCell).
    internal object?[] ResCells = [];
    // Params' ABI kinds, what each run hands RunScope.Begin.
    internal byte[]? Kinds;
    // Typed query columns per [query param slot][term index]: see RunScope.Column.
    internal TypedColumnBase?[]?[]? Columns;
    internal readonly List<Entry> After = new();
    internal readonly List<Entry> Before = new();

    internal bool IsPacket => Trigger is { Kind: ObserverKind.OnPacket };

    /// <summary>
    /// The export's shape, e.g. <c>observer on-click(trigger, commands)</c>: what the build
    /// exported and what setup must register again (ModRuntime.Setup compares the two).
    /// </summary>
    internal string Signature()
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(Trigger == null ? "system " : IsPacket ? "packet-observer " : "observer ").Append(Name).Append('(');
        var first = true;
        void Arg(string a)
        {
            if (!first)
                sb.Append(", ");
            sb.Append(a);
            first = false;
        }
        if (IsPacket)
        {
            Arg("direction");
            Arg("packet");
        }
        else if (Trigger is { Typed: { } typed })
        {
            Arg("entity");
            if (typed.Record != null)
                Arg("value: " + typed.Record);
        }
        foreach (var p in Params)
            Arg(WitType(p.Kind));
        return sb.Append(')').ToString();
    }

    internal static string WitType(ParamKind kind) => kind switch
    {
        ParamKind.Commands => "commands",
        ParamKind.Query => "query",
        ParamKind.Events => "events",
        _ => "res",
    };

    /// <summary>
    /// A <see cref="SystemHandle.Label"/> as a WIT export name: lower-case, '.', '_' and
    /// spaces become '-' ("assistant.load" -> "assistant-load"). Each '-'-separated word
    /// must start with a letter.
    /// </summary>
    internal static string ExportName(string label)
    {
        var sb = new System.Text.StringBuilder(label.Length);
        foreach (var ch in label)
        {
            var c = char.ToLowerInvariant(ch);
            if (c is >= 'a' and <= 'z' or >= '0' and <= '9')
                sb.Append(c);
            else if (c is '-' or '.' or '_' or ' ' && sb.Length > 0 && sb[^1] != '-')
                sb.Append('-');
            else
                throw new ArgumentException($"system label '{label}': only letters, digits and '-', '.', '_', ' ' separators are allowed (it becomes the export name)");
        }
        var name = sb.ToString().TrimEnd('-');
        foreach (var word in name.Split('-'))
            if (word.Length == 0 || word[0] is < 'a' or > 'z')
                throw new ArgumentException($"system label '{label}' -> '{name}': every '-'-separated word must start with a letter (WIT export name)");
        return name;
    }
}

/// <summary>
/// A registered system. Configure it in place — there is no <c>Build()</c>. Default
/// stage is <see cref="Stage.Update"/>.
/// </summary>
public readonly struct SystemHandle
{
    readonly Entry _entry;

    internal SystemHandle(Entry entry) => _entry = entry;

    /// <summary>Run in a host stage.</summary>
    public SystemHandle InStage(Stage stage)
    {
        _entry.Schedule = stage;
        return this;
    }

    public SystemHandle After(SystemHandle system)
    {
        _entry.After.Add(system._entry);
        return this;
    }

    public SystemHandle Before(SystemHandle system)
    {
        _entry.Before.Add(system._entry);
        return this;
    }

    /// <summary>
    /// Skip a run when nothing it reads changed: every <see cref="Res{T}"/> /
    /// <see cref="ResMut{T}"/> unchanged since its previous run, no new event for its
    /// <see cref="EventReader{T}"/>s, and every query matched no rows (only queries with
    /// <c>Changed</c> / <c>Added</c> filters can be empty while idle; a plain query that
    /// matches keeps it running). A system without parameters always runs. Do NOT use it
    /// for timers or state machines driven by <see cref="Local{T}"/> / the clock.
    /// </summary>
    public SystemHandle RunOnChange()
    {
        _entry.RunOnChange = true;
        return this;
    }

    /// <summary>
    /// Name the system (default <c>systemN</c>, N = registration order). The name is the
    /// mod's export for this system, kebab-cased ("assistant.load" -> <c>assistant-load</c>),
    /// and what host diagnostics show. Must stay unique within the mod.
    /// </summary>
    public SystemHandle Label(string name)
    {
        _entry.Name = Entry.ExportName(name);
        return this;
    }
}
