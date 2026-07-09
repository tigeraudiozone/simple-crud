using SimpleCrud.Models.Requests;
using SimpleCrud.Models.Responses;
using System.Reflection;

namespace SimpleCrud.Mappers.PostObjectMappers
{
    public static class PostObjectMapper
    {
        public static PostObjectResponse toResponse(PostObjectRequest request)
        {
            return new PostObjectResponse
            {
                Title = request.Title,
                Body = request.Body
            };
        }

    }
}
