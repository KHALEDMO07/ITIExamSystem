using ITIExamSystem.Contracts;

namespace ITIExamSystem.Services
{
    public interface IAuthService
    {
        Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
    }
}
