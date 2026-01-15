namespace ITIExamSystem.Contracts
{
    public class LoginResponse
    {
        public int Id { get; set; }
        public required string Username { get; set; }

        public required string Role { get; set; }

        public required string Token { get; set; }

    }
}
