namespace SimpleCrud.Models.Requests.Users
{
    public class UserUpdateRequest
    {

        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserUpdateRequest() { }
    }
}
