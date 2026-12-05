using StateMachineLearning.Shared.Domain;

namespace StateMachineLearning.Reducer;

public static class OrderReducer
{
    public static TransitionResult Reduce(OrderState state, OrderEvent evt, decimal amount)
    {
        switch (state)
        {
            case OrderState.Created:
                switch (evt)
                {
                    case OrderEvent.Pay:
                        return amount > 0
                            ? new TransitionResult(true, OrderState.Paid, null)
                            : new TransitionResult(false, OrderState.Created, "Amount must be positive");

                    case OrderEvent.Cancel:
                        return new TransitionResult(true, OrderState.Cancelled, null);
                }

                break;

            case OrderState.Paid:
                switch (evt)
                {
                    case OrderEvent.Ship:
                        return new TransitionResult(true, OrderState.Shipped, null);

                    case OrderEvent.Cancel:
                        return new TransitionResult(true, OrderState.Cancelled, null);
                }

                break;

            case OrderState.Shipped:
                switch (evt)
                {
                    case OrderEvent.Deliver:
                        return new TransitionResult(true, OrderState.Delivered, null);

                    case OrderEvent.Cancel:
                        return new TransitionResult(true, OrderState.Cancelled, null);
                }

                break;

            case OrderState.Delivered:
                if (evt == OrderEvent.Cancel)
                {
                    return new TransitionResult(true, OrderState.Cancelled, null);
                }

                break;

            case OrderState.Cancelled:
                break;
        }

        return new TransitionResult(false, state, $"Invalid transition: {evt} from {state}");
    }
}
