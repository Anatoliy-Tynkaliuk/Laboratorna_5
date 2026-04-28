using System;

namespace LabArraysTiming
{
    public class Person
    {
        private string _name;
        private string _surname;
        private DateTime _birthDate;

        public Person(string name, string surname, DateTime birthDate)
        {
            Name = name;
            Surname = surname;
            BirthDate = birthDate;
        }

        public Person() : this("Сергій", "Шарабуряк", new DateTime(2000, 1, 1))
        {
        }

        public string Name
        {
            get => _name;
            set => _name = value ?? "";
        }

        public string Surname
        {
            get => _surname;
            set => _surname = value ?? "";
        }

        public DateTime BirthDate
        {
            get => _birthDate;
            set => _birthDate = value;
        }

        public int BirthYear
        {
            get => _birthDate.Year;
            set
            {
                int month = _birthDate.Month;
                int day = _birthDate.Day;

                int daysInMonth = DateTime.DaysInMonth(value, month);
                if (day > daysInMonth)
                    day = daysInMonth;

                _birthDate = new DateTime(value, month, day);
            }
        }

        public virtual object DeepCopy()
        {
            return new Person(_name, _surname, _birthDate);
        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;

            if (obj is not Person other)
                return false;

            return Name == other.Name &&
                   Surname == other.Surname &&
                   BirthDate == other.BirthDate;
        }

        public static bool operator ==(Person? left, Person? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(Person? left, Person? right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Surname, BirthDate);
        }

        public override string ToString()
        {
            return $"Name: {Name}, Surname: {Surname}, BirthDate: {BirthDate:yyyy-MM-dd}";
        }

        public virtual string ToShortString()
        {
            return $"{Surname} {Name}";
        }
    }
}