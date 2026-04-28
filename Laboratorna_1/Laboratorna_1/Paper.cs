using System;

namespace LabArraysTiming
{
    public class Paper
    {
        public string Title { get; set; }
        public Person Author { get; set; }
        public DateTime PublishDate { get; set; }

        public Paper(string title, Person author, DateTime publishDate)
        {
            Title = title;
            Author = author;
            PublishDate = publishDate;
        }

        public Paper() : this("Наукова стаття", new Person(), new DateTime(2025, 1, 15))
        {
        }

        public virtual object DeepCopy()
        {
            return new Paper(Title, (Person)Author.DeepCopy(), PublishDate);
        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;

            if (obj is not Paper other)
                return false;

            return Title == other.Title &&
                   Equals(Author, other.Author) &&
                   PublishDate == other.PublishDate;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Title, Author, PublishDate);
        }

        public override string ToString()
        {
            return $"Title: {Title}, Author: {Author.ToShortString()}, PublishDate: {PublishDate:yyyy-MM-dd}";
        }
    }
}