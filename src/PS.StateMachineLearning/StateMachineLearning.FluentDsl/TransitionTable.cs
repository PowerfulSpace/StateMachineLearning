using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.FluentDsl;

internal sealed record Edge(OrderState To, Func<Order, bool>? When, string? GuardMessage);

public sealed class TransitionTable
{
    private readonly Dictionary<(OrderState From, OrderEvent Evt), Edge> _edges;

    internal TransitionTable(Dictionary<(OrderState From, OrderEvent Evt), Edge> edges)
    {
        _edges = edges;
    }

    internal Edge? Find(OrderState from, OrderEvent evt) =>
        _edges.TryGetValue((from, evt), out var edge) ? edge : null;
}
