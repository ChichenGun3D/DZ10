using System;

namespace DZ10
{
    public class BookCollection
    {
        private Book[] _books;

        public BookCollection(int capacity = 10)
        {
            _books = new Book[capacity];
            Count = 0;
        }

        public int Count { get; private set; }

        // Добавление книги
        public void Add(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));

            if (Count == _books.Length)
            {
                Array.Resize(ref _books, _books.Length * 2);
            }

            _books[Count++] = book;
        }

        // Сортировка книг с помощью переданного делегата
        public void Sort(BookComparer comparer)
        {
            if (comparer == null)
                throw new ArgumentNullException(nameof(comparer), "Критерий сортировки не задан.");

            // Простая сортировка вставками (или можно Array.Sort с Comparison)
            for (int i = 1; i < Count; i++)
            {
                Book key = _books[i];
                int j = i - 1;

                while (j >= 0 && comparer(_books[j], key) > 0)
                {
                    _books[j + 1] = _books[j];
                    j--;
                }

                _books[j + 1] = key;
            }
        }

        // Вывод всех книг
        public void PrintAll()
        {
            if (Count == 0)
            {
                Console.WriteLine("  (список книг пуст)");
                return;
            }

            for (int i = 0; i < Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {_books[i]}");
            }
        }
    }
}