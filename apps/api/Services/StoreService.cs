using Comiclysm.Api.Data;
using Comiclysm.Api.DTOs;
using Comiclysm.Api.Models;
using Comiclysm.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Comiclysm.Api.Services;

public class StoreService: IStoreService
{
    private readonly ComiclysmDbContext _context;

    public StoreService(ComiclysmDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<StoreResponse>> GetAllAsync()
    {
        var stores = await _context.Stores
        .AsNoTracking()
        .Where(store => store.IsActive)
        .OrderBy(store => store.Name)
        .ToListAsync();

        return stores
        .Select(MapToResponse)
        .ToList();
    }

    public async Task<StoreResponse?> GetByIdAsync(int storeId)
    {
        var store = await _context.Stores
        .AsNoTracking()
        .FirstOrDefaultAsync(store => store.Id == storeId && store.IsActive);

        return store is null ? null : MapToResponse(store);
    }

    public async Task<StoreResponse?> GetBySlugAsync(string slug)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var store = await _context.Stores.AsNoTracking().FirstOrDefaultAsync(store => store.Slug == normalizedSlug && store.IsActive);

        return store is null ? null : MapToResponse(store);
    }

    private static StoreResponse MapToResponse(Store store)
    {
        return new StoreResponse
        {
            Id = store.Id,
            Name = store.Name,
            Slug = store.Slug,
            Description = store.Description,
            LogoUrl = store.LogoUrl
        };
    }
}