namespace MVCLab.DIServices
{
    public interface ICounterService
    {
        Guid Id { get; }
        int Increase();
    }
}
