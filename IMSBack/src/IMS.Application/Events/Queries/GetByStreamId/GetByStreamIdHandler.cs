using IMS.Application.Contracts.Persistence;
using MediatR;

namespace IMS.Application.Events.Queries
{
    internal class GetByStreamIdHandler : IRequestHandler<GetByStreamIdQuery, GetByStreamIdResponse>
    {
        private readonly IEventsRepository _repo;
        public GetByStreamIdHandler(IEventsRepository repo)
        {
            _repo = repo;
        }
        public async Task<GetByStreamIdResponse> Handle(GetByStreamIdQuery request, CancellationToken cancellationToken)
        {
            var events = await _repo.GetByStreamId(request.StreamId);
            return new GetByStreamIdResponse { Events = events };
        }
    }
}
