namespace Estoque.Domain.Interfaces
{
    public interface IDbo
    {
        Task Save<T>(T parameter);
        Task<T> Load<T>(T parameter);
        Task Delete<T>(T parameter);
        Task <T> UpdateAsync <T>(T parameter);
        Task <List<T>> GetAll<T> (T parameter);

    }
}
