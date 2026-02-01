namespace Core.Interface
{
    public interface IRepository<T> where T : class
    {
        bool Add(T item);
        bool Update(T item);
        bool Delete(int id);
        T Get(int id);
        List<T> GetAll();
    }
}