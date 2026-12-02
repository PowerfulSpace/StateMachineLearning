using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.FluentDsl;

public sealed class FluentDslOrderStateMachine : IOrderStateMachine
{
    private static readonly TransitionTable Table = BuildTable();

    private readonly Order _order;

    public FluentDslOrderStateMachine(Order order)
    {
        _order = order;
    }

    public OrderState CurrentState => _order.CurrentState;

    public bool CanFire(OrderEvent evt)
    {
        var edge = Table.Find(_order.CurrentState, evt);
        return edge is not null && (edge.When is null || edge.When(_order));
    }

    public Task<TransitionResult> FireAsync(OrderEvent evt, CancellationToken ct = default)
    {
        var from = _order.CurrentState;
        var edge = Table.Find(from, evt);

        if (edge is null)
        {
            return Task.FromResult(new TransitionResult(
                false, from, $"Invalid transition: {evt} from {from}"));
        }

        if (edge.When is not null && !edge.When(_order))
        {
            return Task.FromResult(new TransitionResult(
                false, from, edge.GuardMessage ?? "Guard condition not met"));
        }

        _order.SetState(edge.To);
        _order.AddJournalEntry($"{from} --{evt}--> {edge.To}");
        return Task.FromResult(new TransitionResult(true, edge.To, null));
    }

    private static TransitionTable BuildTable()
    {
        var builder = new StateMachineBuilder();

        builder.Configure(OrderState.Created)
            .PermitIf(OrderEvent.Pay, OrderState.Paid, order => order.Amount > 0, "Amount must be positive")
            .Permit(OrderEvent.Cancel, OrderState.Cancelled);

        builder.Configure(OrderState.Paid)
            .Permit(OrderEvent.Ship, OrderState.Shipped)
            .Permit(OrderEvent.Cancel, OrderState.Cancelled);

        builder.Configure(OrderState.Shipped)
            .Permit(OrderEvent.Deliver, OrderState.Delivered)
            .Permit(OrderEvent.Cancel, OrderState.Cancelled);

        builder.Configure(OrderState.Delivered)
            .Permit(OrderEvent.Cancel, OrderState.Cancelled);

        return builder.Build();
    }
}
