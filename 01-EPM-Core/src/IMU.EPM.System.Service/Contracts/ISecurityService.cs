using IMU.EPM.System.BE.Drl;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dto = IMU.EPM.System.DTO;

namespace IMU.EPM.System.Service.Contracts
{
    public interface ISecurityService
    {

        string DomainUser { get; }
        bool IsDomainUser(string fqUsername);
        string GetEncryptedUsername(string serviceNumber);
        string GetDecryptedUsername(string serviceNumber);
        Task<bool> AuthenticateAsync(string serviceNumber, string password);
        Task<BE.EpmUser> RegisterAsync(System.DTO.EpmUser user, bool requireActivation);
        DrlEmployee GetEmployee(string serviceNumber);
        DrlEmployee GetEmployeeByActiveDirectoryUsername(string adUsername);
        bool UserExist(string serviceNumber);
        Dto.EpmUser GetUserByActiveDirectoryUsername(string value);
        Dto.EpmUser GetUserByServiceNumber(string serviceNumber);
        IEnumerable<string> GetUserRoles(string serviceNumber);
        bool IsAdministrator(string serviceNumber);
        Task AddUserToAdministratorsAsync(DTO.UserRoleRequest request);
        IEnumerable<DTO.Employee> GetAdministrators();
        Task RemoveUserFromAdministrators(DTO.UserRoleRequest request);
        Task ForgotPasswordAsync(DTO.ForgotPasswordRequest request);
        Task ChangePasswordAsync(DTO.ChangePasswordRequest request);
        Task ActivateAccountAsync(string serviceNumber);
        Task<Dto.EpmUser> GetUserAsync(string serviceNumber, string password);
        string GenerateSHA512String(string inputString);
        bool HasPasswordExpired(string serviceNumber, string passwordHash);
    }
}
