using Domain.Entities;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class UserService : IUserService
{
    private List<User> _users = new List<User>();

    public List<User> GetUsers()
    {
        return _users;
    }

    public User? GetUser(int id)
    {
        var user = _users.Find(user => user.Id == id);
        return user;
    }

    public void CreateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine("First name is required.");
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine();
            return;
        }
        if (!user.Email.Contains('@'))
        {
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine("Email is not in valid format.");
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine();
            return;
        }
        user.Id = _users.Count + 1;
        _users.Add(user);
    }

    public void UpdateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine("First name is required.");
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine();
            return;
        }

        if (!user.Email.Contains('@'))
        {
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine("Email is not in valid format.");
            System.Console.WriteLine("****************************************");
            System.Console.WriteLine();
            return;
        }

        var existingUser = _users.Find(user => user.Id == user.Id);
        if (existingUser == null)
        {
            return;
        }

        existingUser.FirstName = user.FirstName;
        existingUser.LastName = user.LastName;
        existingUser.BirthDate = user.BirthDate;
        existingUser.Email = user.Email;
    }

    public void DeleteUser(User user)
    {
        _users.Remove(user);
    }
}
