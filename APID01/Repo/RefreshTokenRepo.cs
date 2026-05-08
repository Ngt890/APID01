using APID01.DTOS.Account;
using APID01.Model;
using Microsoft.EntityFrameworkCore;

namespace APID01.Repo
{
    public class RefreshTokenRepo : IRefreshTokenRepo
    {
        private readonly AppDBContext _context;

        public RefreshTokenRepo(AppDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken token)
        {
            await _context.RefreshTokens.AddAsync(token);
        }

        public async Task<RefreshToken> GetByTokenAsync(string token)
        {
            return await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == token);

        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    
}
}
