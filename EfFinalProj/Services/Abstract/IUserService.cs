using EfFinalProj.Models;

namespace EfFinalProj.Services.Abstract;

public interface IUserService
{
    User? SignIn(string username, string password);
    void SignUp(User user, string plainPassword);
    bool SendResetCode(string email);
    bool ResetPassword(string email, string code, string newPassword);

    IEnumerable<User> GetAll();
    User? GetById(int id);
    void Update(User user);
    void Delete(int id);
}