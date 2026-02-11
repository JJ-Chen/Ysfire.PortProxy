using System;
using System.Collections.Generic;
using System.IO;
using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.Repositories;

public class BaseJsonFileRepository<T> : IBaseRepository<T> where T : class
{
    private static string _path;
    private static FileWatcher<List<T>> _fileWatcher;

    public BaseJsonFileRepository(string fileName)
    {
        string path = Path.Combine(SystemConsts.REPOSITORY_BASE_DIRECTORY, $"{fileName}.json");
        _path = Util.PathOf(path, true, true, true);
        _fileWatcher = new(_path, FileWatcher.SourceType.Json);
        _fileWatcher.Changed += Watcher_OnChanged;
        _fileWatcher.OnError += Watcher_OnError;
        _fileWatcher.Trigger();
    }

    public List<T> Instance => _fileWatcher.Current ?? new List<T>();

    public List<T> GetList() => Instance;

    public T Add(T entity)
    {
        var list = new List<T>(Instance)
            {
                entity
            };
        _fileWatcher.Save(list);
        return entity;
    }

    public void AddRange(IEnumerable<T> collection)
    {
        var list = new List<T>(Instance);
        list.AddRange(collection);
        _fileWatcher.Save(list);
    }

    public void Update()
    {
        Save(Instance);
    }

    public void Save(List<T> list)
    {
        _fileWatcher.Save(list);
    }

    public void Remove(T entity)
    {
        Instance.Remove(entity);
        _fileWatcher.Save(Instance);
    }

    protected virtual void Watcher_OnChanged(FileWatcher<List<T>> monitor)
    {
    }

    protected virtual void Watcher_OnError(Exception exception)
    {
    }
}