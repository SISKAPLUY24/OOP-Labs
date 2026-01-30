using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

//////////////////////////////////////////////////////////
// 1. Класс "Книга"
//////////////////////////////////////////////////////////

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }

    public Book(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public override string ToString() => $"{Id}: {Title}";
}

//////////////////////////////////////////////////////////
// Класс-обертка, реализующий IDictionary<TKey, TValue>
// и использующий List<KeyValuePair<TKey,TValue>> внутри
//////////////////////////////////////////////////////////

public class BookDictionary : IDictionary<int, Book>
{
    private List<KeyValuePair<int, Book>> list = new List<KeyValuePair<int, Book>>();

    public Book this[int key]
    {
        get => list.Find(x => x.Key == key).Value;
        set
        {
            int index = list.FindIndex(x => x.Key == key);
            if (index >= 0) list[index] = new KeyValuePair<int, Book>(key, value);
            else list.Add(new KeyValuePair<int, Book>(key, value));
        }
    }

    public ICollection<int> Keys => list.ConvertAll(x => x.Key);
    public ICollection<Book> Values => list.ConvertAll(x => x.Value);

    public int Count => list.Count;
    public bool IsReadOnly => false;

    public void Add(int key, Book value)
    {
        list.Add(new KeyValuePair<int, Book>(key, value));
    }

    public void Add(KeyValuePair<int, Book> item)
    {
        list.Add(item);
    }

    public void Clear()
    {
        list.Clear();
    }

    public bool Contains(KeyValuePair<int, Book> item)
    {
        return list.Contains(item);
    }

    public bool ContainsKey(int key)
    {
        return list.Exists(x => x.Key == key);
    }

    public void CopyTo(KeyValuePair<int, Book>[] array, int index)
    {
        list.CopyTo(array, index);
    }

    public IEnumerator<KeyValuePair<int, Book>> GetEnumerator()
    {
        return list.GetEnumerator();
    }

    public bool Remove(int key)
    {
        return list.RemoveAll(x => x.Key == key) > 0;
    }

    public bool Remove(KeyValuePair<int, Book> item)
    {
        return list.Remove(item);
    }

    public bool TryGetValue(int key, out Book value)
    {
        foreach (var pair in list)
            if (pair.Key == key)
            {
                value = pair.Value;
                return true;
            }
        value = null;
        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return list.GetEnumerator();
    }
}

//////////////////////////////////////////////////////////
// 2. Вторая коллекция — выберем LinkedList<T>
//////////////////////////////////////////////////////////

//////////////////////////////////////////////////////////
// 3. ObservableCollection<Book>
//////////////////////////////////////////////////////////

public class Program
{
    public static void Main()
    {
        Console.WriteLine("========= 1. Работа с BookDictionary (IDictionary + List) =========");

        BookDictionary books = new BookDictionary();

        books.Add(1, new Book(1, "Война и мир"));
        books.Add(2, new Book(2, "Мастер и Маргарита"));
        books.Add(3, new Book(3, "Преступление и наказание"));
        books.Add(4, new Book(4, "Три мушкетёра"));

        Console.WriteLine("\nКоллекция книг:");
        foreach (var b in books)
            Console.WriteLine(b.Value);

        // Удаление n последовательных элементов
        int n = 2;
        Console.WriteLine($"\nУдаляем {n} элементов...");
        for (int i = 0; i < n; i++)
        {
            books.Remove(i + 1);
        }

        Console.WriteLine("\nПосле удаления:");
        foreach (var b in books)
            Console.WriteLine(b.Value);

        // Добавление другими способами
        books.Add(new KeyValuePair<int, Book>(10, new Book(10, "Новая книга 1")));
        books[20] = new Book(20, "Новая книга 2");

        Console.WriteLine("\nПосле добавления новых элементов:");
        foreach (var b in books)
            Console.WriteLine(b.Value);

        //////////////////////////////////////////////////////////
        // 2. Создаём вторую коллекцию — LinkedList<Book>
        //////////////////////////////////////////////////////////

        Console.WriteLine("\n========= 2. Вторая коллекция: LinkedList<Book> =========");

        LinkedList<Book> list2 = new LinkedList<Book>();

        foreach (var item in books.Values)
            list2.AddLast(item);

        Console.WriteLine("\nСодержимое второй коллекции:");
        foreach (var x in list2)
            Console.WriteLine(x);

        // Поиск значения
        string search = "Мастер и Маргарита";
        Console.WriteLine($"\nПоиск книги: {search}");

        foreach (var book in list2)
        {
            if (book.Title == search)
            {
                Console.WriteLine("Найдено!");
                Console.WriteLine(book);
            }
        }

        //////////////////////////////////////////////////////////
        // 3. ObservableCollection<T>
        //////////////////////////////////////////////////////////

        Console.WriteLine("\n========= 3. ObservableCollection<Book> =========");

        ObservableCollection<Book> observable = new ObservableCollection<Book>();
        observable.CollectionChanged += CollectionChangedHandler;

        observable.Add(new Book(100, "Сборник рассказов"));
        observable.Add(new Book(200, "Учебник C#"));
        observable.RemoveAt(0);
    }

    private static void CollectionChangedHandler(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        Console.WriteLine("\n=> Изменение коллекции ObservableCollection:");
        Console.WriteLine($"Действие: {e.Action}");

        if (e.NewItems != null)
            foreach (Book b in e.NewItems)
                Console.WriteLine($"Добавлено: {b}");

        if (e.OldItems != null)
            foreach (Book b in e.OldItems)
                Console.WriteLine($"Удалено: {b}");
    }
}
