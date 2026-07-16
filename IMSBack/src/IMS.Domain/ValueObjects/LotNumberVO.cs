using Ardalis.GuardClauses;
using IMS.Domain.Shared;

namespace IMS.Domain.ValueObjects
{
    public class LotNumberVO : IDeactivatable
    {
        public string LotNumber { get;  }
        public bool IsCurrent { get;   }
        public bool IsNew { get;   }
        public bool IsDeactive => IsCurrent == false && IsNew == false;


        // public LotNumberVO()
        // {
        //     
        // }   

        public LotNumberVO(string lotNumber, bool isCurrent, bool isNew)
        {
            LotNumber = Guard.Against.NullOrWhiteSpace(lotNumber);
            IsCurrent = isCurrent;
            IsNew = isNew;
        }

        public override bool Equals(object? obj)
        {
            var other = obj as LotNumberVO;
            if (other is null) return false;

            return LotNumber == other.LotNumber && 
                   IsCurrent == other.IsCurrent && 
                   IsNew == other.IsNew;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + LotNumber.GetHashCode();
                hash = hash * 23 + IsCurrent.GetHashCode();
                hash = hash * 23 + IsNew.GetHashCode();

                return hash;
            }
        }

        public static bool operator ==(LotNumberVO lotNumber, LotNumberVO otherLotNumber)
        {
            if (lotNumber is null && otherLotNumber is null) return true;
            if (lotNumber is null || otherLotNumber is null) return false;

            return lotNumber.Equals(otherLotNumber);
        }

        public static bool operator !=(LotNumberVO lotNumber, LotNumberVO otherLotNumber)
        {
            return !lotNumber.Equals(otherLotNumber);
        }
    }
}
