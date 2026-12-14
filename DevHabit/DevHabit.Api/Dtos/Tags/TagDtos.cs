namespace DevHabit.Api.Dtos.Tags;

public sealed record TagDto(
    string Id,
    string Name,
    string? Description,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record TagsCollectionDto(List<TagDto> Data);