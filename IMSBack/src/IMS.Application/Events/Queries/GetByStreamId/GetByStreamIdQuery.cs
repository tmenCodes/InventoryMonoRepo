using MediatR;

namespace IMS.Application.Events.Queries
{
    public readonly record struct GetByStreamIdQuery(Guid StreamId) : IRequest<GetByStreamIdResponse>;
}
