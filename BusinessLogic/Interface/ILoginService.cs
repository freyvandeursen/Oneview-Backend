using DTO.Authentication;

namespace BusinessLogic.Interface {

    public interface ILoginService {
        LoginResponse Authenticate(LoginRequest request);
    }

}