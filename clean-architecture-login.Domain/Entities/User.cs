using System;
using System.Collections.Generic;
using System.Text;

namespace clean_architecture_login.Domain.Entities;

public class User
{
    public int Id { get; }
    public string Email { get; }
    public string Password { get; }

    public User(int id, string email, string password)
    {
        Id = id;
        Email = email;
        Password = password;
    }
}

//internal class User
//{
//}
