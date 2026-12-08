namespace Lab6
{
    /// <summary>
    /// Книга: название, автор и год издания.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Год издания книги.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Создаёт пустую книгу.
        /// </summary>
        public Book() : this("", "", 0)
        {
        }

        /// <summary>
        /// Создаёт книгу с указанными данными.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        /// <summary>
        /// Возвращает строковое представление книги.
        /// </summary>
        /// <returns>Название, автор и год издания.</returns>
        public override string ToString()
        {
            return Title + " — " + Author + ", " + Year;
        }
    }
}