namespace StateMachineLearning.Shared.Domain
{
    public sealed record TransitionResult(bool Success, OrderState State, string? Reason);

}
