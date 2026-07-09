using SimpleCrud.Models.Responses;

namespace SimpleCrud.Services
{
    public interface IPostService
    {
        public Task<IEnumerable<PostObjectResponse>> Get();
    }
}
