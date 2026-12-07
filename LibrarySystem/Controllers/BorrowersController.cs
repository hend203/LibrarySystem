using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class BorrowersController(IBorrowerService service) : ApiControllerBase
    {
        // GET: api/borrowers?pageNumber=1&pageSize=10&searchTerm=Ali
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);
            return FromResult(result);
        }

        // GET: api/borrowers/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return FromResult(result);
        }

        // POST: api/borrowers
        [HttpPost]
        public async Task<IActionResult> Create(CreateBorrowerRequest request)
        {
            var result = await service.CreateAsync(request);
            return FromResult(result, StatusCodes.Status201Created);
        }

        // PUT: api/borrowers/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateBorrowerRequest request)
        {
            if (id != request.Id)
                return BadRequest(Results.GenericResult<string>.Failure("Id in the route does not match the Id in the body."));

            var result = await service.UpdateAsync(request);
            return FromResult(result);
        }

        // DELETE: api/borrowers/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return FromResult(result);
        }
    }
}
