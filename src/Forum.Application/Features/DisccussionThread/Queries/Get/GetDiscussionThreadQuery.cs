using Forum.Application.Features.DisccussionThread.DTOs;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Queries.Get;

public record GetDiscussionThreadQuery(Guid ThreadId) : IRequest<DiscussionThreadDto?>;