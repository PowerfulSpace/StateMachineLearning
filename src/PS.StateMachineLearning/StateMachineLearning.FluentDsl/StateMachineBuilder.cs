using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.FluentDsl;

public sealed class StateMachineBuilder
{
    private readonly Dictionary<(OrderState From, OrderEvent Evt), Edge> _edges = new();

    public StateConfig Configure(OrderState state) => new(this, state);

    public TransitionTable Build() => new(_edges);

    internal void Add(OrderState from, OrderEvent evt, Edge edge)
    {
        if (!_edges.TryAdd((from, evt), edge))
        {
            throw new InvalidOperationException($"Duplicate transition for {evt} from {from}.");
        }
    }
}

public sealed class StateConfig
{
    private readonly StateMachineBuilder _builder;
    private readonly OrderState _state;

    internal StateConfig(StateMachineBuilder builder, OrderState state)
    {
        _builder = builder;
        _state = state;
    }

    public StateConfig Permit(OrderEvent evt, OrderState to)
    {
        _builder.Add(_state, evt, new Edge(to, null, null));
        return this;
    }

    public StateConfig PermitIf(OrderEvent evt, OrderState to, Func<Order, bool> when, string guardMessage)
    {
        _builder.Add(_state, evt, new Edge(to, when, guardMessage));
        return this;
    }
}
