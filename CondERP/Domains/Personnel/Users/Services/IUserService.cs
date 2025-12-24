using CondERP.Domains.Personnel.Users.Dtos;

namespace CondERP.Domains.Personnel.Users.Services
{
  public interface IUserService
  {
    // Http Post, Put and Delete methods.
    public Task<UserGetDto> AddUserAsync(UserPostDto userPostDto, CancellationToken cancellationToken);
    public Task UpdateUserByPublicIdAsync(string userPublicId, UserPutDto userPutDto, CancellationToken cancellationToken);
    public Task RemoveUserByPublicIdAsync(string userPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<UserGetDto> GetUserByPublicIdAsync(string userPublicId, CancellationToken cancellationToken);
    public Task<UserGetDto> GetUserByCpfAsync(string userCpf, CancellationToken cancellationToken);
    // List results.
    public Task<List<UserGetDto>> GetAllUsersAsync(CancellationToken cancellationToken);
  }
}
