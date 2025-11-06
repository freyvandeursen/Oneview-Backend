using OneView_API.DLA;

namespace DataAccess.Interface
{

    public interface IUserRepository
    {
        public User? GetUser(string username, string password);
    }

}