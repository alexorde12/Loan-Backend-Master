using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;

namespace Loan_Backend_Services.Interfaces
{
    public interface ILenderService
    {
        Task<LenderResponseDto> AddLender(LenderRequestDto lenderRequest, string username);
    }
}
