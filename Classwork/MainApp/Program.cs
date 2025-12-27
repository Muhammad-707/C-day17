using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;

IUserService userService = new UserService();

while (true)
{
    System.Console.WriteLine("Get all users: 1");
    System.Console.WriteLine("Get user by id: 2");
    System.Console.WriteLine("Add new user: 3");
    System.Console.WriteLine("Update user: 4");
    System.Console.WriteLine("Delete user: 5");
    System.Console.WriteLine("Exit: 0");
    System.Console.Write("Eneter your choice: ");
    var choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 0:
            return;
        case 1:
            GetUsers();
            break;
        case 2:
            GetUser();
            break;
        case 3:
            CreateUser();
            break;
        case 4:
            UpdateUser();
            break;
        case 5:
            DeleteUser();
            break;
        default:
            System.Console.WriteLine("Wrong input!");
            break;
    }
}


void GetUsers()
{
    var users = userService.GetUsers();
    System.Console.WriteLine("****************************************");
    foreach (var user in users)
    {
        System.Console.WriteLine($"{user.Id}\t{user.FirstName} {user.LastName}\t{user.BirthDate}");
    }
    System.Console.WriteLine("****************************************");
    System.Console.WriteLine();
}

void GetUser()
{
    Console.Write("Enter id:");
    var id = Convert.ToInt32(Console.ReadLine());

    var user = userService.GetUser(id);
    if (user == null)
    {
        System.Console.WriteLine("****************************************");
        System.Console.WriteLine("User not found.");
        System.Console.WriteLine("****************************************");
        System.Console.WriteLine();
        return;
    }
    Console.WriteLine($"{user.Id}\t{user.FirstName} {user.LastName}\t{user.BirthDate}");
}

void CreateUser()
{
    System.Console.Write("Eneter first name: ");
    var firstName = Console.ReadLine();

    System.Console.Write("Eneter last name: ");
    var lastName = Console.ReadLine();

    System.Console.Write("Eneter birthdate: ");
    var birthdate = Convert.ToDateTime(Console.ReadLine());

    System.Console.Write("Eneter email: ");
    var email = Console.ReadLine();

    var user = new User()
    {
        FirstName = firstName,
        LastName = lastName,
        BirthDate = birthdate,
        Email = email
    };

    userService.CreateUser(user);
}

void UpdateUser()
{
    System.Console.Write("Eneter id for update user: ");
    var id = Convert.ToInt32(Console.ReadLine());

    System.Console.Write("Eneter first name: ");
    var firstName = Console.ReadLine();

    System.Console.Write("Eneter last name: ");
    var lastName = Console.ReadLine();

    System.Console.Write("Eneter birthdate: ");
    var birthdate = Convert.ToDateTime(Console.ReadLine());

    System.Console.Write("Eneter email: ");
    var email = Console.ReadLine();

    var user = new User()
    {
        Id = id,
        FirstName = firstName,
        LastName = lastName,
        BirthDate = birthdate,
        Email = email
    };

    userService.UpdateUser(user);
}

void DeleteUser()
{
    System.Console.Write("Eneter id for delete user: ");
    var id = Convert.ToInt32(Console.ReadLine());

    var user = userService.GetUser(id);
    if (user == null)
    {
        System.Console.WriteLine("****************************************");
        System.Console.WriteLine("User not found.");
        System.Console.WriteLine("****************************************");
        System.Console.WriteLine();
        return;
    }

    userService.DeleteUser(user);
}