using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.Reducer;

public sealed class ReducerOrderStateMachine : IOrderStateMachine
{
    private readonly Order _order;

    public ReducerOrderStateMachine(Order order)
    {
        _order = order;
    }

    public OrderState CurrentState => _order.CurrentState;

    public bool CanFire(OrderEvent evt) =>
        OrderReducer.Reduce(_order.CurrentState, evt, _order.Amount).Success;

    public Task<TransitionResult> FireAsync(OrderEvent evt, CancellationToken ct = default)
    {
        var from = _order.CurrentState;
        var result = OrderReducer.Reduce(from, evt, _order.Amount);

        if (!result.Success)
        {
            return Task.FromResult(result);
        }

        _order.SetState(result.State);
        _order.AddJournalEntry($"{from} --{evt}--> {result.State}");
        return Task.FromResult(result);
    }
}
