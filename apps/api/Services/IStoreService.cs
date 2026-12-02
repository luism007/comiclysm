using Comiclysm.Api.DTOs;
namespace Comiclysm.Api.Services;

public interface IStoreService
{
    Task<IReadOnlyCollection<StoreResponse>> GetAllAsync();
    Task<StoreResponse?> GetByIdAsync(int storeId);
    Task<StoreResponse?> GetBySlugAsync(string slug);
}