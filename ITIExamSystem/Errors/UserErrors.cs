namespace ITIExamSystem.Errors
{
    public static class UserErrors
    {
        public static readonly Error InvalidCredentials =
           new("User.InvalidCredentials", "Invalid email or password", StatusCodes.Status401Unauthorized);

        public static readonly Error UserNotFound =
           new("User.User Is Not Found", "User Is Not Found", StatusCodes.Status404NotFound);

        public static readonly Error InvalidJwtToken =
            new("User.InvalidJwtToken", "Invalid Jwt Token", StatusCodes.Status401Unauthorized);
    }
}
