namespace Scribo.Core.Interfaces
{
    public interface IRepositoryBase<T> : ICreateRepository<T> , IReadRepository<T>, IUpdateRepository<T>
    {
        
    }
}
