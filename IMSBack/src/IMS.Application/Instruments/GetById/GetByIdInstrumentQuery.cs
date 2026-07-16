using MediatR;

namespace IMS.Application.Instruments
{
    public class GetByIdInstrumentQuery : IRequest<GetByIdInstrumentResponse>
    {
        public Guid InstrumentId;
    }
}
