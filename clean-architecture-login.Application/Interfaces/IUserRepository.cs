using System;
using System.Collections.Generic;
using System.Text;
using clean_architecture_login.Domain.Entities;

namespace clean_architecture_login.Application.Interfaces;

public interface IUserRepository
{
    User? GetByEmail(string email);
    int GetNextId();
    void Add(User user);
}
