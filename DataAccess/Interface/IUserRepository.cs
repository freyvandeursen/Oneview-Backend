
using DataAccess.Repository;

namespace DataAccess.Interface {

    public interface IUserRepository {
        User? GetUser(string username, string password);
    }

}