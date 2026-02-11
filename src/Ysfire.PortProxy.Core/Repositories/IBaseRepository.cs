using System.Collections.Generic;

namespace Ysfire.PortProxy.Repositories;

public interface IBaseRepository<T> where T : class
{
    List<T> GetList();

    T Add(T entity);

    void AddRange(IEnumerable<T> collection);

    void Update();

    void Save(List<T> list);

    void Remove(T entity);
}