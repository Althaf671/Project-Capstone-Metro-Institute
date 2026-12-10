namespace Handcraft.Api.Modules.Catalog.Contracts;

public sealed record ProductCategoryDetailResponse
{
    
}

public sealed record ProductCategoryPublicDetailResponse
{
    
}

public sealed record ProductCategoryLookupResponse
{
    
}

public sealed record ProductCategoryLookupListResponse
{
    public IReadOnlyList<ProductCategoryLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}