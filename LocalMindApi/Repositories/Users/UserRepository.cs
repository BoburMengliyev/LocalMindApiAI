using System.Linq;
using LocalMindApi.DataContext;
using LocalMindApi.Models.Users;
using System.Threading.Tasks;

namespace LocalMindApi.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async ValueTask<User> InsertUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public IQueryable<User> SelectAllUsers() =>
            this._context.Users;
    }
}
