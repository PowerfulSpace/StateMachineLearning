using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.Stateless
{
    public sealed class StatelessOrderStateMachine : IOrderStateMachine
    {
        private readonly Order _order;
        private readonly StateMachine<OrderState, OrderEvent> _machine;

        public StatelessOrderStateMachine(Order order)
        {
            _order = order;
            _machine = new StateMachine<OrderState, OrderEvent>(order.CurrentState);

            _machine.Configure(OrderState.Created)
                .PermitIf(OrderEvent.Pay, OrderState.Paid, () => _order.Amount > 0, "Amount must be positive")
                .Permit(OrderEvent.Cancel, OrderState.Cancelled);

            _machine.Configure(OrderState.Paid)
                .Permit(OrderEvent.Ship, OrderState.Shipped)
                .Permit(OrderEvent.Cancel, OrderState.Cancelled);

            _machine.Configure(OrderState.Shipped)
                .Permit(OrderEvent.Deliver, OrderState.Delivered)
                .Permit(OrderEvent.Cancel, OrderState.Cancelled);

            _machine.Configure(OrderState.Delivered)
                .Permit(OrderEvent.Cancel, OrderState.Cancelled);

            _machine.OnTransitioned(transition =>
                _order.AddJournalEntry($"{transition.Source} --{transition.Trigger}--> {transition.Destination}"));
        }

        public OrderState CurrentState => _order.CurrentState;

        public bool CanFire(OrderEvent evt) => _machine.CanFire(evt);

        public Task<TransitionResult> FireAsync(OrderEvent evt, CancellationToken ct = default)
        {
            var from = _order.CurrentState;

            if (!_machine.CanFire(evt, out var unmetGuards))
            {
                var reason = unmetGuards is { Count: > 0 }
                    ? unmetGuards.First()
                    : $"Invalid transition: {evt} from {from}";

                return Task.FromResult(new TransitionResult(false, from, reason));
            }

            _machine.Fire(evt);
            _order.SetState(_machine.State);
            return Task.FromResult(new TransitionResult(true, _machine.State, null));
        }
    }
}
