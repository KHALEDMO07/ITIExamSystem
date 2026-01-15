namespace ITIExamSystem.Errors
{
    public static class BranchErrors
    {
        public static readonly Error BranchNotFound =
           new("Branch.Branch Is Not Found", "Branch Is Not Found", StatusCodes.Status404NotFound);
    }
}
