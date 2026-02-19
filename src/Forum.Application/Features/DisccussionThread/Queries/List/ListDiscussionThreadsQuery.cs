using Forum.Application.Features.DisccussionThread.DTOs;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Queries.List;

public record ListDiscussionThreadsQuery(Guid? CategoryId = null) : IRequest<List<DiscussionThreadDto>>;