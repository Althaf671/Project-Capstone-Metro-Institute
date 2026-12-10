namespace Handcraft.Api.Modules.Catalog.Contracts;

public sealed record ProductItemDetailResponse
{
    
}

public sealed record ProductItemPublicDetailResponse
{
    
}

public sealed record ProductItemLookupResponse
{
    
}

public sealed record ProductItemLookupListResponse
{
    public IReadOnlyList<ProductItemLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}