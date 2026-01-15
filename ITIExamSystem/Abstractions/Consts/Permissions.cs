namespace APICourse.Abstractions.Consts
{
    public static class Permissions
    {
        public static string Type { get; } = "permissions";
        //polls
        public const string GetPolls = "polls:read";
        public const string AddPolls = "polls:add";
        public const string UpdatePolls = "polls:update";
        public const string DeletePolls = "polls:delete";

        //Question 
        public const string GetQuestions = "Questions:read";
        public const string AddQuestions = "Questions:add";
        public const string UpdateQuestions = "Questions:update";

        //Users
        public const string GetUsers = "Users:read";
        public const string AddUsers = "Users:add";
        public const string UpdateUsers = "Users:update";

        //Roles 

        public const string GetRoles = "Roles:read";
        public const string AddRoles = "Roles:add";
        public const string UpdateRoles = "Roles:update";

        //Result 
        public const string GetResults = "Results:read";


        //public static IList<string?> GetAllPermissions() =>
        //    typeof(Permissions).GetFields().Select(x => x.GetValue(x) as string).ToList();
        public static readonly List<string> GetAllPermissions = new()
        {
            GetPolls, AddPolls, UpdatePolls, DeletePolls,
            GetQuestions, AddQuestions, UpdateQuestions,
            GetUsers, AddUsers, UpdateUsers,
            GetRoles, AddRoles, UpdateRoles,
            GetResults
        };

    }
}
