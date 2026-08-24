using System;
using System.Collections.Generic;
using System.Text;
using clean_architecture_login.Application.Interfaces;
using clean_architecture_login.Domain.Entities;

namespace clean_architecture_login.Infrastructure.Repositories;
public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users =
    [
        new User(
            1,
            "adlil@sabio.com",
            "password123"
        )
    ];

    public User? GetByEmail(string email)
    {
        return _users.FirstOrDefault(
            user => user.Email.Equals(
                email,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public int GetNextId()
    {
        return _users.Count + 1;
    }

    public void Add(User user)
    {
        _users.Add(user);
    }
}
