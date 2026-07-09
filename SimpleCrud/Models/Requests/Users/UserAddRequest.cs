namespace SimpleCrud.Models.Requests.Users
{
    public class UserAddRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public UserAddRequest() { }
    }
}
