using Ardalis.GuardClauses;

namespace IMS.Domain.ValueObjects
{
    public class NameVO
    {
        public string Technical { get; }
        public string Display { get; }

        public NameVO(string technical, string display)
        {
            Technical = Guard.Against.NullOrWhiteSpace(technical);
            Display = Guard.Against.NullOrWhiteSpace(display);
        }

        public override bool Equals(object? obj)
        {
            var other = obj as NameVO;
            if (other is null) return false;

            return Technical == other.Technical && Display == other.Display;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Technical.GetHashCode();
                hash = hash * 23 + Display.GetHashCode();

                return hash;
            }
        }

        public static bool operator ==(NameVO name, NameVO otherName)
        {
            if (name is null && otherName is null) return true;
            if (name is null || otherName is null) return false;

            return name.Equals(otherName);
        }

        public static bool operator !=(NameVO name, NameVO otherName)
        {
            return !name.Equals(otherName);
        }
    }
}
