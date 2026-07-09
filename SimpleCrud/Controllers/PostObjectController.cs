using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleCrud.Models.Responses;
using SimpleCrud.Services;

namespace SimpleCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostObjectController : ControllerBase
    {
        private readonly IPostService _titleService;

        public PostObjectController(IPostService titleService)
        {
            _titleService = titleService;
        }

        [HttpGet]
        public async Task<IEnumerable<PostObjectResponse>> Get() =>
            await _titleService.Get();
    }
}
