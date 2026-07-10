namespace LarpProject.Requests.CreationRequests
{
    public class PersonCreateRequest
    {
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Nickname { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
