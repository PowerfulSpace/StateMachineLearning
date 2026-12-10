using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.Stateless
{
    public sealed class StatelessOrderStateMachine : IOrderStateMachine
    {
        public OrderState CurrentState => throw new NotImplementedException();

        public bool CanFire(OrderEvent evt)
        {
            throw new NotImplementedException();
        }

        public Task<TransitionResult> FireAsync(OrderEvent evt, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
