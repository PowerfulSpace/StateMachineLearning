namespace StateMachineLearning.Shared.Domain
{
    public interface IOrderStateMachine
    {
        OrderState CurrentState { get; }

        Task<TransitionResult> FireAsync(OrderEvent evt, CancellationToken ct = default);

        bool CanFire(OrderEvent evt);
    }

}
