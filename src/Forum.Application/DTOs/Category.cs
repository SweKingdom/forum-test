namespace Forum.Application.DTOs;

public record CreateCategoryDto(
    string Name,
    string? Description
);

public record UpdateCategoryDto(
    int CategoryId,
    string Name,
    string? Description
);

public record CategoryListItemDto(
    int CategoryId,
    string Name
);

public record CategoryDetailsDto(
    int CategoryId,
    string Name,
    string? Description
);