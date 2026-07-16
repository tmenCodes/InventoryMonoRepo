using IMS.Application.Contracts.Persistence;
using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Instruments.Queries
{
    internal class GetAllInstrumentsHandler : IRequestHandler<GetAllInstrumentsQuery, GetAllInstrumentsResponse>
    {
        private readonly IBaseCRUDRepository<Instrument> _repo;        

        public GetAllInstrumentsHandler(IBaseCRUDRepository<Instrument> repo)
        {
            _repo = repo;            
        }

        public async Task<GetAllInstrumentsResponse> Handle(GetAllInstrumentsQuery request, CancellationToken cancellationToken)
        {
            var instruments = await _repo.GetAllAsync();
            return new GetAllInstrumentsResponse { Instruments = instruments };
        }
    }
}
