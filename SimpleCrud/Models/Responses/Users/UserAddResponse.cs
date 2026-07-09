namespace SimpleCrud.Models.Responses.Users
{
    public class UserAddResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public UserAddResponse() { }  
    }
}
