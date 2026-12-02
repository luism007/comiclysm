using Comiclysm.Api.DTOs;
using Comiclysm.Api.Models;
using Comiclysm.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Comiclysm.Api.Controllers;

[ApiController]
[Route("api/stores")]
public class StoresController : ControllerBase
{
    private readonly IStoreService _storeService;

    public StoresController(IStoreService storeService)
    {
        _storeService = storeService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<StoreResponse>>> GetAll()
    {
        var stores = await _storeService.GetAllAsync();
        return Ok(stores);
    }

    [HttpGet("{storeId:int}")]
    public async Task<ActionResult<StoreResponse>> GetById(int storeId)
    {
        var store = await _storeService.GetByIdAsync(storeId);

        return store is null ? NotFound() : Ok(store);
    }

    [HttpGet("by-slug/{slug}")]
    public async Task<ActionResult<StoreResponse>> GetBySlug(string slug)
    {
        var store = await _storeService.GetBySlugAsync(slug);

        return store is null ? NotFound() : Ok(store);
    }
}