namespace MVCLab.DIServices
{
    public class CounterService : ICounterService
    {
        public Guid Id { get; } = Guid.NewGuid();
        private int _count = 0;
        public int Increase() => ++_count;
    }
}
