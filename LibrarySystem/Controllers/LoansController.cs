using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class LoansController(ILoanService service) : ApiControllerBase
    {
        // GET: api/loans?pageNumber=1&pageSize=10&searchTerm=Palace
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);
            return FromResult(result);
        }

        // GET: api/loans/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return FromResult(result);
        }

        // GET: api/loans/1/1/2026-09-01  (نفس الراوت القديم بالمفتاح المركّب)
        [HttpGet("{bookId:int}/{borrowerId:int}/{loanDate:datetime}")]
        public async Task<IActionResult> GetByKey(int bookId, int borrowerId, DateTime loanDate)
        {
            var result = await service.GetByKeyAsync(bookId, borrowerId, loanDate);
            return FromResult(result);
        }

        // POST: api/loans
        [HttpPost]
        public async Task<IActionResult> Create(CreateLoanRequest request)
        {
            var result = await service.CreateAsync(request);
            return FromResult(result, StatusCodes.Status201Created);
        }

        // PUT: api/loans/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateLoanRequest request)
        {
            var result = await service.UpdateAsync(id, request);
            return FromResult(result);
        }

        // DELETE: api/loans/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return FromResult(result);
        }
    }
}
