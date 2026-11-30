namespace StateMachineLearning.Shared.Domain
{
    public sealed record Order(decimal Amount, List<string> Journal)
    {
        public OrderState CurrentState { get; private set; } = OrderState.Created;

        public static Order Create(decimal amount) => new(amount, new List<string>());

        public void SetState(OrderState state) => CurrentState = state;

        public void AddJournalEntry(string entry) => Journal.Add(entry);
    }

}
