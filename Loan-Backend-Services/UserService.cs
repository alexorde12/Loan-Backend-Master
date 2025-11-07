using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Models.Schema.Auth;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.AspNetCore.Identity;

namespace Loan_Backend_Services
{
    public class UserService(IUserRepository userRepository,
        IPasswordHasher<UserRequestDto> passwordHasher,
        IRolRepository roleRepository) : IUserService
    {
        public async Task<UserResponseDto> AddUser(UserRequestDto request)
        {
            UserResponseDto response = null!;

            var roleEntity = await roleRepository.GetById(SystemParameters.BaseUserRoleId);
            string hashedPassword = passwordHasher.HashPassword(request, request.Password);
            request.Password = hashedPassword;
            var userEntity = request.ToUserDbModel(roleEntity ?? null!);

            var userSavedEntity = await userRepository.Add(userEntity);
            if (userSavedEntity != null)
            {
                response = new UserResponseDto
                {
                    Username = userSavedEntity.Username,
                    Role = userSavedEntity.Rol?.Name!
                };
            }
            return response;
        }

        public async Task<User?> GetUser(string username)
        {
            return await userRepository.Get(username);
        }

        public async Task<bool> IsUserActiveAsync(string usernameFromToken)
        {
            var user = await userRepository.GetUserStatus(usernameFromToken);

            return user?.Status == "Active";
        }
    }
}
