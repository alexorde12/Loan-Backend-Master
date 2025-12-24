using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Services.Interfaces;
using Loan_Backend_Services.Interfaces.Auth;

namespace Loan_Backend_Services
{
    public class LenderService(ILenderRepository lenderRepository,
        IUserService userService,
        IRolRepository roleRepository,
        IUserRepository userRepository) : ILenderService
    {
        public async Task<LenderResponseDto> AddLender(LenderRequestDto lenderRequest, string username)
        {
            LenderResponseDto response = null!;

            var userRelated = await userService.GetUser(username);
            var rolUpdatedEntity = await roleRepository.GetById(SystemParameters.CompanyRoleId);
            userRelated!.Rol = rolUpdatedEntity;
            await userRepository.Update(userRelated);

            if (userRelated == null)
                return response;

            var lenderEntity = lenderRequest.ToLenderDbModel(userRelated, username);
            var lenderSavedEntity = await lenderRepository.Add(lenderEntity);

            if (lenderSavedEntity != null)
            {
                response = new LenderResponseDto
                {
                    Username = userRelated.Username!,
                    Message = "Lender created successfully"
                };
            }
            return response;
        }
    }
}
