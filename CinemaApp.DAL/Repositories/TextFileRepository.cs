using System.Globalization;

namespace CinemaApp.DAL.Repositories;

public abstract class TextFileRepository<T> : IRepository<T>
{
    private readonly string _filePath;

    protected TextFileRepository(string fileName)
    {
        string folderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments),
            "CinemaApp");

        Directory.CreateDirectory(folderPath);
        _filePath = Path.Combine(folderPath, fileName);
    }

    protected abstract int GetId(T item);
    protected abstract void SetId(T item, int id);
    protected abstract string Serialize(T item);
    protected abstract T Deserialize(string line);

    public List<T> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        List<T> items = new();

        foreach (string line in File.ReadAllLines(_filePath))
        {
            if (!string.IsNullOrWhiteSpace(line))
                items.Add(Deserialize(line));
        }

        return items;
    }

    public T? GetById(int id)
    {
        return GetAll().FirstOrDefault(item => GetId(item) == id);
    }

    public void Add(T item)
    {
        List<T> items = GetAll();

        int nextId = items.Count == 0
            ? 1
            : items.Max(GetId) + 1;

        SetId(item, nextId);

        using StreamWriter writer = new(_filePath, append: true);
        writer.WriteLine(Serialize(item));
    }

    public void Update(T item)
    {
        List<T> items = GetAll();
        int index = items.FindIndex(
            existingItem => GetId(existingItem) == GetId(item));

        if (index < 0)
            return;

        items[index] = item;
        Save(items);
    }

    public void Delete(int id)
    {
        List<T> items = GetAll();
        items.RemoveAll(item => GetId(item) == id);
        Save(items);
    }

    private void Save(List<T> items)
    {
        File.WriteAllLines(
            _filePath,
            items.Select(Serialize));
    }
}