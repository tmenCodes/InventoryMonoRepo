using Ardalis.GuardClauses;

namespace IMS.Domain.ValueObjects
{
    public class ParVO
    {
        public int Warning { get; set;  }
        public int Critical { get; set;  }

        public ParVO(int warning, int critical)
        {
            Warning = Guard.Against.Negative(warning);
            Critical = Guard.Against.Negative(critical);
        }

        public override bool Equals(object? obj)
        {
            var other = obj as ParVO;
            if (other is null) return false;

            return Warning == other.Warning &&
                   Critical == other.Critical;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Warning.GetHashCode();
                hash = hash * 23 + Critical.GetHashCode();               

                return hash;
            }
        }

        public static bool operator ==(ParVO par, ParVO otherPar)
        {
            if (par is null && otherPar is null) return true;
            if (par is null || otherPar is null) return false;

            return par.Equals(otherPar);
        }

        public static bool operator !=(ParVO par, ParVO otherPar)
        {
            return !par.Equals(otherPar);
        }
    }
}
