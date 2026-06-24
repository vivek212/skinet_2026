
using API.RequestHelpers;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseApiController : ControllerBase
{
    protected async Task<ActionResult> CreatePageResult<T>(IGenericRepository<T> repo, 
    ISpecification<T> spec, int PageIndex, int PageSize) where T : BaseEntities
    {
        var count = await repo.CountAsync(spec);
        var data = await repo.ListAsync(spec);

        var pagination = new Paginations<T>(PageIndex, 
        PageSize, count, data);
        
        return Ok(pagination);
    }
}
