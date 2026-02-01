namespace MathMicroservice.Client
{
    public interface IMathClient
    {
        Task<int> AddAsync(int a, int b);
        Task<int> SubtractAsync(int a, int b);
        Task<int> MultiplyAsync(int a, int b);
    }
}
