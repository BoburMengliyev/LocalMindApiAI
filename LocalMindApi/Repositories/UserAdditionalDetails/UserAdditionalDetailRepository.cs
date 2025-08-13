using LocalMindApi.DataContext;
using LocalMindApi.Models.UserAdditionalDetails;
using System.Threading.Tasks;

namespace LocalMindApi.Repositories.UserAdditionalDetails
{
    public class UserAdditionalDetailsRepository : IUserAdditionalDetailRepository
    {
        private readonly ApplicationDbContext applicationDbContext;

        public UserAdditionalDetailsRepository(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public async ValueTask<UserAdditionalDetail> InsertUserAdditionalDetailAsync(
            UserAdditionalDetail userAdditionalDetail)
        {
            await this.applicationDbContext.UserAdditionalDetails.AddAsync(userAdditionalDetail);

            return userAdditionalDetail;
        }
    }
}
