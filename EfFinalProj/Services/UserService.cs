using EfFinalProj.Context;
using EfFinalProj.Exceptions;
using EfFinalProj.Helper;
using EfFinalProj.Models;
using EfFinalProj.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EfFinalProj.Services;

public class UserService : IUserService
{
    private readonly HospitalDbContext _db;

    public UserService(HospitalDbContext db)
    {
        _db = db;
    }

    public User? SignIn(string username, string password)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == username);
        if (user == null) return null;

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }

    public void SignUp(User user, string plainPassword)
    {
        if (_db.Users.Any(u => u.Username == user.Username))
            throw new UsingUsernameException();
        if (_db.Users.Any(u => u.Email == user.Email))
            throw new UsingEmailException();
        if (_db.Users.Any(u => u.Telephone == user.Telephone))
            throw new UsingPhoneException();

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
        _db.Users.Add(user);
        _db.SaveChanges();
    }

    public bool SendResetCode(string email)
    {
        var user = _db.Users.FirstOrDefault(u => u.Email == email);
        if (user == null) return false;

        var code = OtpGenerator.GenerateCode();
        user.ResetCode = code;
        _db.SaveChanges();

        EmailSender.SendCode(email, code);
        return true;
    }

    public bool ResetPassword(string email, string code, string newPassword)
    {
        var user = _db.Users.FirstOrDefault(u => u.Email == email && u.ResetCode == code);
        if (user == null) return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.ResetCode = null;
        _db.SaveChanges();
        return true;
    }

    public IEnumerable<User> GetAll() => _db.Users.AsNoTracking().ToList();
    public User? GetById(int id) => _db.Users.Find(id);
    public void Update(User user)
    {
        var existing = _db.Users.Find(user.Id);
        if (existing == null) return;
        existing.Name = user.Name;
        existing.Surname = user.Surname;
        existing.Email = user.Email;
        existing.Telephone = user.Telephone;
        _db.SaveChanges();
    }
    public void Delete(int id)
    {
        var u = _db.Users.Find(id);
        if (u == null) return;
        _db.Users.Remove(u);
        _db.SaveChanges();
    }
}