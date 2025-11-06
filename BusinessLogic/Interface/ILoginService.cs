using OneView_API.DTO;

namespace BusinessLogic.Interface
{

    public interface ILoginService
    {
        LoginResponse Authenticate(LoginRequest request);
    }

}