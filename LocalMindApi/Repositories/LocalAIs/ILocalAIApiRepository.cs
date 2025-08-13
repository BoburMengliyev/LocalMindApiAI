using LocalMindApi.Models.LocalAIs;
using System.Threading.Tasks;

namespace LocalMindApi.Repositories.LocalAIs
{
    public interface ILocalAIApiRepository
    {
        ValueTask<LocalAIResponse> PostLocalAIRequestAsync(LocalAIRequest localAIRequest);
    }
}
