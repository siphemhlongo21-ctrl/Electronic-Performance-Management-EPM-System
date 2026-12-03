using IMU.EPM.System.Data;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.EntityFramework;
using Repository.Pattern.Ef6;
using IMU.EPM.System.BE;
using Repository.Pattern.Repositories;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.Data.Repositories;
using System.Security.Cryptography;
using System.Security.Principal;
using Dto = IMU.EPM.System.DTO;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web;

namespace IMU.EPM.System.Service
{
    public class SecurityService : Contracts.ISecurityService
    {


        private readonly IDrlRepositoryAsync<DrlEmployee> _drlEmployeeRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewDelegation> _delegationRepository;
        private readonly IEpmRepositoryAsync<BE.EpmUser> _userRepository;
        private readonly IEpmRepositoryAsync<BE.EpmUserRole> _userRoleRepository;
        private readonly IEpmRepositoryAsync<BE.EpmUserPasswordHistory> _passwordHistoryRepository;
        private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
        private readonly MailerService _mailerService;
        private readonly string _fromEmailAddress;
        private readonly string _epmBaseUrl;
        public SecurityService(IEpmRepositoryAsync<BE.ReviewDelegation> delegationRepository
          , IDrlRepositoryAsync<DrlEmployee> drlEmployeeRepository
          , IEpmRepositoryAsync<BE.EpmUser> userRepository
          , IEpmRepositoryAsync<BE.EpmUserPasswordHistory> passwordHistoryRepository
          , IEpmRepositoryAsync<BE.EpmUserRole> userRoleRepository
          , IUnitOfWorkEpmAsync epmUnitOfWork
          , MailerService mailerService)
        {

            _drlEmployeeRepository = drlEmployeeRepository;
            _delegationRepository = delegationRepository;
            _userRepository = userRepository;
            _passwordHistoryRepository = passwordHistoryRepository;
            _userRoleRepository = userRoleRepository;
            _epmUnitOfWork = epmUnitOfWork;
            _mailerService = mailerService;
            _fromEmailAddress = ConfigurationManager.AppSettings["FromEmailAddress"];
            _epmBaseUrl = ConfigurationManager.AppSettings["EpmClientBaseUrl"];
        }

        public string DomainUser
        {
            get
            {
                WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
                if (windowsIdentity != null) return windowsIdentity.Name;

                return String.Empty;
            }
        }

        public string GenerateSHA512String(string inputString)
        {
            SHA512 sha512 = SHA512Managed.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(inputString);
            byte[] hash = sha512.ComputeHash(bytes);
            return GetStringFromHash(hash);
        }

        private string GetStringFromHash(byte[] hash)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                result.Append(hash[i].ToString("X2"));
            }
            return result.ToString();
        }

        public bool IsDomainUser(string fqUsername)
        {
            if (String.IsNullOrWhiteSpace(fqUsername)) return false;
            string[] domainAndUsername = fqUsername.Split('\\');

            if (!domainAndUsername.Any()) return false;

            if (domainAndUsername[0].ToLower() != "martin_west") return false;

            return true;
        }

        public string GetEncryptedUsername(string serviceNumber)
        {
            if(string.IsNullOrWhiteSpace(serviceNumber)) return null;
            return StringCipher.Encrypt(serviceNumber);
        }

        public string GetDecryptedUsername(string serviceNumber)
        {
            return StringCipher.Decrypt(serviceNumber);
        }

        public IEnumerable<string> GetUserRoles(string serviceNumber)
        {
            var roles = new List<string>();
            BE.EpmUser user = _userRepository.Include(u => u.EpmUserRoles).FirstOrDefault(u => u.ServiceNumber == serviceNumber);
            if (user == null) return new List<string>();
            roles = _userRoleRepository.GetUserRoles(user.UserId).Select(x => x.EpmRole).Select(r => r.EnumDescription).ToList();
            return roles;
        }
        public bool IsAdministrator(string serviceNumber)
        {
            IEnumerable<string> roles = GetUserRoles(serviceNumber);
            return roles.Any(r => string.Compare(r, "Admin") == 0); //something smells fishy here "magic strings"
        }
        public async Task<bool> AuthenticateAsync(string serviceNumber, string password)
        {
            if (String.IsNullOrWhiteSpace(serviceNumber)) throw new ArgumentNullException(nameof(serviceNumber));
            if (String.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
            string hashedPassword = GenerateSHA512String(password);
            DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(serviceNumber);
            if (employee == null || String.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) != 0) return false;
            BE.EpmUser epmUser = _userRepository.Authenticate(serviceNumber, hashedPassword);
            if (epmUser != null && !epmUser.IsActive)
            {
                await SendUserActivationEmailAsync(employee);
                throw new BusinessRuleViolation("Account not active. An activation email has been sent to your email address to complete registration.");
            }

            if (epmUser != null)
            {
                TimeSpan daysBeforeExpiry = (epmUser.PasswordChangeDate - DateTime.Today);
                if (daysBeforeExpiry.Days >= 35) throw new BusinessRuleViolation("Password has expired.");
            }

            return epmUser != null;
        }

        public bool HasPasswordExpired(string serviceNumber, string passwordHash)
        {
            BE.EpmUser user = _userRepository.Queryable().OrderByDescending(c => c.PasswordChangeDate).FirstOrDefault(u => u.ServiceNumber == serviceNumber);
            if (user == null) throw new BusinessRuleViolation("Invalid user details.");
            BE.EpmUserPasswordHistory history = _passwordHistoryRepository.Queryable().FirstOrDefault(p => p.UserId == user.UserId && p.PasswordHash == passwordHash);
            if (history == null) return false;
            return DateTime.Now > history.DateAdded.AddDays(31);
        }

        public Task<Dto.EpmUser> GetUserAsync(string serviceNumber, string password)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) throw new ArgumentNullException(nameof(serviceNumber));
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
            string hashedPassword = GenerateSHA512String(password);
            DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(serviceNumber);
            if (employee == null || string.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) != 0) return null;
            BE.EpmUser epmUser = _userRepository.Authenticate(serviceNumber, hashedPassword);
            if (epmUser == null) return Task.FromResult<Dto.EpmUser>(null);
            var user = new Dto.EpmUser
            {
                ServiceNumber = employee.ServiceNumber,
                IsManager = employee.IsManager ?? false,
                Token = GetEncryptedUsername(employee.ServiceNumber),
                ManagerToken = GetEncryptedUsername(employee.ManagerServiceNumber),
                IsDelegated = IsDelegated(employee.ServiceNumber),
                Email = Helper.ValidEmail(employee.Email) ? employee.Email : null,
                Password = password,
                IsActive = epmUser.IsActive
            };
            IEnumerable<string> roles = GetUserRoles(epmUser.ServiceNumber);
            user.Claims = roles != null && roles.Any() ? string.Join(",", roles) : string.Empty;
            return Task.FromResult(user);
        }

        public async Task<BE.EpmUser> RegisterAsync(System.DTO.EpmUser user, bool requireActivation)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            DrlEmployee hrEmployee = GetEmployee(user.ServiceNumber);
            if (hrEmployee == null || String.Compare(hrEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) != 0) throw new BusinessRuleViolation("Employee is not on the HC system.");
            if (String.IsNullOrWhiteSpace(hrEmployee.Email)) throw new BusinessRuleViolation("Your email address is not captured on DRL. Please request HC Systems team to capture it.");
            if (String.Compare(hrEmployee.Email, user.Email, StringComparison.InvariantCultureIgnoreCase) != 0) throw new BusinessRuleViolation("The email address you entered does not match the one on DRL. Please request HC Systems team to capture it correctly.");
            var epmUser = new BE.EpmUser
            {
                ServiceNumber = user.ServiceNumber,
                PasswordHash = GenerateSHA512String(user.Password),
                IsActive = requireActivation ? false : true,
                PasswordChangeDate = DateTime.Now
            };
            if (!epmUser.IsValid) throw new BusinessRuleViolation(epmUser.Errors);
            if (!IsValidPassword(user.Password)) throw new BusinessRuleViolation("Password does not meet minimum password requirements. 8 <= charecters, 1 UPPERCASE, 1 number.");
            ValidateUserForRegistration(epmUser);            
            _userRepository.Insert(epmUser);
            await _epmUnitOfWork.SaveChangesAsync();
            var passwordHistory = new EpmUserPasswordHistory
            {
                UserId = epmUser.UserId,
                PasswordHash = epmUser.PasswordHash,
                DateAdded = DateTime.Now
            };
            _passwordHistoryRepository.Insert(passwordHistory);
            await _epmUnitOfWork.SaveChangesAsync();
            if (requireActivation) await SendUserActivationEmailAsync(hrEmployee);
            return epmUser;
        }

        public async Task ActivateAccountAsync(string serviceNumber)
        {
            if (String.IsNullOrWhiteSpace(serviceNumber)) throw new ArgumentNullException(nameof(serviceNumber));
            DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(serviceNumber);
            if (employee == null || String.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) != 0) throw new BusinessRuleViolation("Employee is not on the HR system.");

            BE.EpmUser user = _userRepository.GetUser(serviceNumber);
            if (user == null) throw new BusinessRuleViolation("User not found.");

            user.IsActive = true;
            user.PasswordChangeDate = DateTime.Now;
            _userRepository.Update(user);
            await _epmUnitOfWork.SaveChangesAsync();
        }
        private async Task SendUserActivationEmailAsync(DrlEmployee employee)
        {
            string encodedServiceNumber = HttpUtility.UrlEncode(GetEncryptedUsername(employee.ServiceNumber));
            var activationLink = _epmBaseUrl + $"account/activation?token={encodedServiceNumber}";
            var emailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { employee.Email },
                    From = _fromEmailAddress,
                    Subject = NotificationMessage.ActivateUserEmailSubject,
                    Body = String.Format(NotificationMessage.ActivateUserEmailBody
                , Helper.ToPascalCase(employee.FirstName)
                , Helper.ToPascalCase(employee.Surname)
                , activationLink)
                }
            };
            await _mailerService.SendAsync(emailDto);
        }
        public DrlEmployee GetEmployeeByActiveDirectoryUsername(string adUsername)
        {
            DrlEmployee drlEmployee = _drlEmployeeRepository.GetEmployeeByActiveDirectoryUsername(adUsername);
            if (drlEmployee != null) drlEmployee.Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null;
            return drlEmployee;
        }

        private bool IsValidPassword(string password)
        {
            if (String.IsNullOrEmpty(password)) return false;

            var hasNumber = new Regex(@"[0-9]+");
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasMinimum8Chars = new Regex(@".{8,}");

            return hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasMinimum8Chars.IsMatch(password);
        }

        public Dto.EpmUser GetUserByActiveDirectoryUsername(string activeDirectoryUsername)
        {           
            DrlEmployee employee = GetEmployeeByActiveDirectoryUsername(activeDirectoryUsername);
            if (employee == null) return null;
            if (string.IsNullOrWhiteSpace(employee.ManagerServiceNumber)) throw new BusinessRuleViolation("You do not have a manager/supervisor assigned to you on the system. Please contact HR Support Desk to update this information.");
            BE.EpmUser epmUser = _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == employee.ServiceNumber);
            IEnumerable<string> roles = GetUserRoles(employee.ServiceNumber);
            string claims = string.Join(",", roles);
            var user = new DTO.EpmUser
            {
                ServiceNumber = employee.ServiceNumber,
                FirstName = employee.FirstName,
                Surname = employee.Surname,
                IsManager = employee.IsManager ?? false,
                Token = GetEncryptedUsername(employee.ServiceNumber),
                ManagerToken = GetEncryptedUsername(employee.ManagerServiceNumber),
                IsActive = epmUser != null ? epmUser.IsActive : true,
                IsDelegated = IsDelegated(employee.ServiceNumber),
                Email = Helper.ValidEmail(employee.Email) ? employee.Email : null,
                Claims = String.IsNullOrWhiteSpace(claims) ? string.Empty
              : GetEncryptedUsername(claims)
            };
            return user;
        }

        public Dto.EpmUser GetUserByServiceNumber(string serviceNumber)
        {
            Dto.EpmUser user = null;
            DrlEmployee employee = GetEmployee(serviceNumber);
            if (employee != null)
            {
                if (String.IsNullOrWhiteSpace(employee.ManagerServiceNumber)) throw new BusinessRuleViolation("You do not have a manager/supervisor assigned to you on the system. Please contact HR Support Desk to update this information.");
                BE.EpmUser epmUser = _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == employee.ServiceNumber);
                string claims = null;
                if (epmUser != null)
                {
                    IEnumerable<string> roles = GetUserRoles(epmUser.ServiceNumber);
                    claims = String.Join(",", roles);
                }
                user = new Dto.EpmUser
                {
                    ServiceNumber = employee.ServiceNumber,
                    FirstName = employee.FirstName,
                    Surname = employee.Surname,
                    Email = Helper.ValidEmail(employee.Email) ? employee.Email : null,
                    IsManager = employee.IsManager.HasValue ? employee.IsManager.Value : false,
                    Token = GetEncryptedUsername(employee.ServiceNumber),
                    IsActive = epmUser != null ? epmUser.IsActive : true,
                    ManagerToken = GetEncryptedUsername(employee.ManagerServiceNumber),
                    IsDelegated = IsDelegated(employee.ServiceNumber),
                    Claims = string.IsNullOrWhiteSpace(claims) ? string.Empty
                  : claims
                };
            }
            return user;
        }

        public DrlEmployee GetEmployee(string serviceNumber)
        {
            return _drlEmployeeRepository.GetByServiceNumber(serviceNumber);
        }

        public async Task AddUserToAdministratorsAsync(DTO.UserRoleRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.AdminServiceNumber)) throw new BusinessRuleViolation("Administrator service number is required.");
            if (string.IsNullOrWhiteSpace(request.UserServiceNumber)) throw new BusinessRuleViolation("Service number of the person you are adding to administrators is required.");
            BE.EpmUser epmAdmin = _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == request.AdminServiceNumber);
            if (epmAdmin == null) throw new BusinessRuleViolation("You are not authorized to action this request.");
            IEnumerable<EpmUserRole> adminRoles = _userRoleRepository.GetUserRoles(epmAdmin.UserId);
            if (!adminRoles.Any(r => r.EpmRoleId == EpmRoleEnum.Admin)) throw new BusinessRuleViolation("You are not authorized to action this request.");
            DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(request.UserServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("User is not on PaySpace.");
            if (string.IsNullOrWhiteSpace(employee.Email)) throw new BusinessRuleViolation("User missing an email address on PaySpace. Please request HC Systems team to add user's email address on PaySpace before you proceed.");
            BE.EpmUser epmUser = _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == employee.ServiceNumber);
            string password = GeneratePasword();
            if (epmUser == null)
            {
                var dtoUser = new DTO.EpmUser
                {
                    ServiceNumber = employee.ServiceNumber,
                    Password = password,
                    Email = employee.Email,
                    IsActive = true
                };
                epmUser = await RegisterAsync(dtoUser, false);
            }
            IEnumerable<EpmUserRole> userRoles = _userRoleRepository.GetUserRoles(epmUser.UserId);
            if (userRoles.Any(r => r.EpmRoleId == EpmRoleEnum.Admin)) throw new BusinessRuleViolation("Employee is already an administrator.");
            var userRole = new BE.EpmUserRole
            {
                EpmRoleId = EpmRoleEnum.Admin,
                UserId = epmUser.UserId
            };
            _userRoleRepository.Insert(userRole);
            await _epmUnitOfWork.SaveChangesAsync();
        }

        public async Task RemoveUserFromAdministrators(DTO.UserRoleRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (String.IsNullOrWhiteSpace(request.AdminServiceNumber)) throw new BusinessRuleViolation("Administrator service number is required.");
            if (String.IsNullOrWhiteSpace(request.UserServiceNumber)) throw new BusinessRuleViolation("Service number of the person you are removing administrators is required.");

            if (String.Compare(request.AdminServiceNumber, request.UserServiceNumber, StringComparison.InvariantCultureIgnoreCase) == 0) throw new BusinessRuleViolation("You cannot remove yourself from administrators");

            BE.EpmUser adminUser = _userRepository.GetUser(request.AdminServiceNumber);
            if (adminUser == null) throw new BusinessRuleViolation("You are not authorized to perform this request.");

            if (!adminUser.EpmUserRoles.Any(r => r.EpmRoleId == EpmRoleEnum.Admin)) throw new BusinessRuleViolation("You are not authorized to perform this request.");

            BE.EpmUser userToRemove = _userRepository.GetUser(request.UserServiceNumber);
            if (userToRemove == null) return;

            BE.EpmUserRole adminUserRole = userToRemove.EpmUserRoles.FirstOrDefault(r => r.EpmRoleId == EpmRoleEnum.Admin);
            if (adminUserRole != null)
            {
                _userRoleRepository.Delete(adminUserRole);
                await _epmUnitOfWork.SaveChangesAsync();
            }
        }

        public IEnumerable<DTO.Employee> GetAdministrators()
        {
            List<string> administratorServiceNumbers = _userRepository
              .Include(u => u.EpmUserRoles)
              .Where(r => r.EpmUserRoles.Select(u => u.EpmRoleId).Contains(EpmRoleEnum.Admin))
              .Select(r => r.ServiceNumber).ToList();

            return _drlEmployeeRepository
              .Queryable()
              .Where(e => administratorServiceNumbers.Contains(e.ServiceNumber))
              .OrderBy(e => e.FirstName)
              .AsEnumerable()
              .Select(drlEmployee => new DTO.Employee
              {
                  ServiceNumber = drlEmployee.ServiceNumber,
                  FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                  Surname = Helper.ToPascalCase(drlEmployee.Surname),
                  Designation = drlEmployee.Designation,
                  Department = drlEmployee.Department,
                  TaskGrade = drlEmployee.TaskGrade,
                  ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                  Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                  DateEngaged = drlEmployee.DateEngaged,
                  IsManager = drlEmployee.IsManager ?? false
              }).ToList();
        }

        public IEnumerable<string> GetRoles(string encryptedClaims)
        {
            if (String.IsNullOrWhiteSpace(encryptedClaims)) return null;

            string decryptedClaims = StringCipher.Decrypt(encryptedClaims);

            return decryptedClaims.Split(',');
        }

        private bool IsDelegated(string serviceNumber)
        {
            IQueryable<ReviewDelegation> delegators = _delegationRepository.GetMyDelegators(serviceNumber);

            return delegators.Any();
        }

        public async Task ChangePasswordAsync(DTO.ChangePasswordRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            BE.EpmUser user = _userRepository.Authenticate(request.ServiceNumber, GenerateSHA512String(request.OldPassword));
            if (user == null) throw new BusinessRuleViolation("Incorrect service number or password.");

            if (!IsValidPassword(request.NewPassword)) throw new BusinessRuleViolation("New password does not meet minimum password requirements. 8 <= charecters, 1 UPPERCASE, 1 number.");

            user.PasswordHash = GenerateSHA512String(request.NewPassword);

            if (_passwordHistoryRepository.Queryable().Any(h => h.UserId == user.UserId && h.PasswordHash == user.PasswordHash)) throw new BusinessRuleViolation("You are not allowed to use a password you have used before.");

            user.PasswordChangeDate = DateTime.Now;
            _userRepository.Update(user);
            await _epmUnitOfWork.SaveChangesAsync();

            var passwordHistory = new EpmUserPasswordHistory
            {
                UserId = user.UserId,
                PasswordHash = user.PasswordHash,
                DateAdded = DateTime.Now
            };
            _passwordHistoryRepository.Insert(passwordHistory);
            await _epmUnitOfWork.SaveChangesAsync();
        }
        public async Task ForgotPasswordAsync(DTO.ForgotPasswordRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(request.ServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("Incorrect email or service number.");
            if(string.Compare(employee.Email, request.Email, StringComparison.InvariantCultureIgnoreCase) != 0) throw new BusinessRuleViolation("Incorrect email or service number.");
            BE.EpmUser user = _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == request.ServiceNumber);
            if (user == null) throw new BusinessRuleViolation("Incorrect email or service number.");
            string newPassword = GeneratePasword();
            user.PasswordHash = GenerateSHA512String(newPassword);
            _userRepository.Update(user);
            await _epmUnitOfWork.SaveChangesAsync();
            try
            {
                await SendForgottenPasswordAsync(employee, newPassword);
            }
            catch
            {
                throw new ApplicationException("Unable to send new password. The EPM email service might not be working. Please contact HC Systems.");
            }            
        }
        private async Task SendForgottenPasswordAsync(DrlEmployee employee, string password)
        {
            var emailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { employee.Email },
                    From = _fromEmailAddress,
                    Subject = NotificationMessage.ForgotPasswordSubject,
                    Body = String.Format(NotificationMessage.ForgotPasswordBody
                , Helper.ToPascalCase(employee.FirstName)
                , Helper.ToPascalCase(employee.Surname)
                , password)
                }
            };
            await _mailerService.SendAsync(emailDto);
        }
        private string GeneratePasword()
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.Append(RandomString(4, true));
            stringBuilder.Append(RandomNumber());
            stringBuilder.Append(RandomString(4, false));
            return stringBuilder.ToString();
        }

        private string RandomString(int size, bool lowerCase)
        {
            var stringBuilder = new StringBuilder();
            var random = new Random();
            char charecter;
            for (int i = 0; i < size; i++)
            {
                charecter = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                stringBuilder.Append(charecter);
            }

            if (lowerCase) return stringBuilder.ToString().ToLower();

            return stringBuilder.ToString();
        }
        private int RandomNumber()
        {
            var random = new Random();
            return random.Next();
        }
        public bool UserExist(string serviceNumber)
        {
            return _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == serviceNumber) != null;
        }

        public void ValidateUserForRegistration(BE.EpmUser user)
        {
            BE.EpmUser epmUser = _userRepository.Queryable().FirstOrDefault(u => u.ServiceNumber == user.ServiceNumber);
            if (epmUser != null) throw new BusinessRuleViolation("Service number is already registered.");
        }

    }
}
