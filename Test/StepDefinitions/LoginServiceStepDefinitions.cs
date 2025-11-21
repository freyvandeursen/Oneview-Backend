using BusinessLogic.Interface;
using DTO.Authentication;
using FluentAssertions;

namespace Test.StepDefinitions
{
    [Binding]
    public class LoginServiceStepDefinitions
    {
        private readonly ILoginService _loginService;
        private DTOLoginResponse loginResponse;

        public LoginServiceStepDefinitions(ILoginService? loginService)
        {
            loginResponse = null!;
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
        }

        [Given("I log in with a valid username {string} and password {string}")]
        public void GivenILogInWithAValidUsernameAndPassword(string user, string pass)
        {
            loginResponse = _loginService.Authenticate(new DTOLoginRequest {
                Username = user,
                Password = pass
            });
        }

        [Then("I should receive a valid authentication token")]
        public void ThenIShouldReceiveAValidAuthenticationToken()
        {
            loginResponse.Should().NotBeNull();
            loginResponse.Token.Should().NotBeNullOrEmpty();
            loginResponse.Token.Length.Should().BeGreaterThan(10);

        }

        [Given("I log in with an invalid username {string} and password {string}")]
        public void GivenILogInWithAnInvalidUsernameAndPassword(string nonuser, string nopass)
        {
            loginResponse = _loginService.Authenticate(new DTOLoginRequest {
                Username = nonuser,
                Password = nopass
            });
        }

        [Then("I should not receive an authentication token")]
        public void ThenIShouldNotReceiveAnAuthenticationToken()
        {
            loginResponse.Should().BeNull();
        }
    }
}
