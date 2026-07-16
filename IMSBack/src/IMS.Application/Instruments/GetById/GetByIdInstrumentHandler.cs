using IMS.Application.Contracts.Persistence;
using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Instruments
{
    internal class GetByIdInstrumentHandler : IRequestHandler<GetByIdInstrumentQuery, GetByIdInstrumentResponse>
    {
        private readonly IBaseCRUDRepository<Instrument> _repo;
        public GetByIdInstrumentHandler(IBaseCRUDRepository<Instrument> repo)
        {
            _repo = repo;
        }

        public async Task<GetByIdInstrumentResponse> Handle(GetByIdInstrumentQuery request, CancellationToken cancellationToken)
        {
            var instrument = await _repo.GetByIdAsync(request.InstrumentId);
            return new GetByIdInstrumentResponse { Instrument = instrument };
        }
    }
}
