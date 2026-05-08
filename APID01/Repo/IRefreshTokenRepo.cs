using APID01.DTOS.Account;

namespace APID01.Repo
{
    public interface IRefreshTokenRepo
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken> GetByTokenAsync(string token);
        Task SaveAsync();   
    }
}
