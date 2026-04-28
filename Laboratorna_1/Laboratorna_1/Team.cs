using System;

namespace LabArraysTiming
{
    public class Team : INameAndCopy, IComparable
    {
        protected string _organizationName;
        protected int _registrationNumber;

        public Team(string organizationName, int registrationNumber)
        {
            Name = organizationName;
            RegistrationNumber = registrationNumber;
        }

        public Team() : this("Data Science", 1001)
        {
        }

        public string Name
        {
            get => _organizationName;
            set => _organizationName = value ?? "";
        }

        public int RegistrationNumber
        {
            get => _registrationNumber;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Реєстраційний номер повинен бути більше нуля");
                _registrationNumber = value;
            }
        }

        public virtual object DeepCopy()
        {
            return new Team(Name, RegistrationNumber);
        }

        public int CompareTo(object? obj)
        {
            if (obj == null)
                return 1;

            if (obj is not Team other)
                throw new ArgumentException("Об'єкт не є екземпляром класу Team");

            return RegistrationNumber.CompareTo(other.RegistrationNumber);
        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;

            if (obj is not Team other)
                return false;

            return Name == other.Name &&
                   RegistrationNumber == other.RegistrationNumber;
        }

        public static bool operator ==(Team? left, Team? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(Team? left, Team? right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, RegistrationNumber);
        }

        public override string ToString()
        {
            return $"OrganizationName: {Name}, RegistrationNumber: {RegistrationNumber}";
        }

        public virtual string ToShortString()
        {
            return ToString();
        }
    }
}