using IMS.Domain.Shared;
using IMS.Domain.ValueObjects;
using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;

namespace IMS.Domain.Entities
{
    public class Item : BaseEntity
    {
        public int Quantity { get; set; }
        public NameVO Name{ get; }
        public string Description { get; }
        public LotNumberVO LotNumber { get; private set; }
        public ParVO Par { get;  }
        public int CountPerShippingBox { get; set;  }
        public DateTime? ExpirationDate { get; }
        // TODO - BS - EFCore was not recognizing the backing field. Eventually remove this DataAnnotation
        //             and figure out how to get it to work with FluentAPI.
        [BackingField(nameof(_instruments))]
        public IReadOnlyList<Instrument> Instruments => _instruments;
        private List<Instrument> _instruments { get; set; }
        public Department Department { get; set; }
        public Guid DepartmentId { get; set; }

        
        public Item() 
        {
            _instruments = new List<Instrument>();
            Quantity = 0;
        }
        
  
        public LotNumberVO CreateLotNumberVo(string lotNumber, bool isCurrent, bool isNew)
        {
               LotNumber = new LotNumberVO(lotNumber, isCurrent, isNew);
              return LotNumber; 
        }
        
        public Item( NameVO name,
                     string description,
                     LotNumberVO lotNumber,
                     ParVO par,
                     int countPerShippingBox,
                     DateTime? expirationDate,
                     List<Instrument> instruments,
                     Department department )
        {
            DateTime? guardedExpirationDate = expirationDate is not null 
                                              ? Guard.Against.OutOfSQLDateRange(expirationDate.Value) 
                                              : null;

            Name = name;
            Description = Guard.Against.NullOrWhiteSpace(description);
            LotNumber = lotNumber;
            Par = par;
            CountPerShippingBox = Guard.Against.NegativeOrZero(countPerShippingBox);
            ExpirationDate = guardedExpirationDate;
            _instruments = instruments.Count > 0 ? instruments : new List<Instrument>();
            Department = department;
            Quantity = 0;
        }

        public Item( Guid id, 
                     NameVO name,
                     string description,
                     LotNumberVO lotNumber,
                     ParVO par,
                     int countPerShippingBox,
                     DateTime? expirationDate,
                     List<Instrument> instruments,
                     Department department ) : base(id)
        {
            DateTime? guardedExpirationDate = expirationDate is not null
                                              ? Guard.Against.OutOfSQLDateRange(expirationDate.Value)
                                              : null;
            Name = name;
            Description = Guard.Against.NullOrWhiteSpace(description);
            LotNumber = lotNumber;
            Par = par;
            CountPerShippingBox = Guard.Against.NegativeOrZero(countPerShippingBox);
            ExpirationDate = guardedExpirationDate;
            _instruments = instruments.Count > 0 ? instruments : new List<Instrument>();
            Department = department;
            Quantity = 0;
        }
    }
}
