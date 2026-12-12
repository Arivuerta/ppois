using System;
using System.Globalization;

namespace Lab4.Sorting
{
    /// <summary>Пользовательский класс для демонстрации сортировки объектов.</summary>
    public sealed class Student : IComparable<Student>, IEquatable<Student>
    {
        public Student(int id, string name, double gpa)
        {
            Id = id;
            Name = name;
            Gpa = gpa;
        }

        public int Id { get; }
        public string Name { get; }
        public double Gpa { get; }

        /// <summary>Естественный порядок: по имени, затем по номеру.</summary>
        public int CompareTo(Student other)
        {
            if (other == null) return 1;
            int c = string.CompareOrdinal(Name, other.Name);
            return c != 0 ? c : Id.CompareTo(other.Id);
        }

        public bool Equals(Student other)
            => other != null && Id == other.Id && Name == other.Name && Gpa.Equals(other.Gpa);

        public override bool Equals(object obj) => Equals(obj as Student);

        public override int GetHashCode() => HashCode.Combine(Id, Name, Gpa);

        public override string ToString()
            => "#" + Id + " " + Name + " (" + Gpa.ToString("0.00", CultureInfo.InvariantCulture) + ")";
    }
}

