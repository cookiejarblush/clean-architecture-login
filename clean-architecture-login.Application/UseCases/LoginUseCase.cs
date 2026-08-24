using System;
using System.Collections.Generic;
using System.Text;
using clean_architecture_login.Application.Interfaces;

namespace clean_architecture_login.Application.UseCases;

public class LoginUseCase
{
    private readonly IUserRepository _userRepository;

    public LoginUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Execute(string email, string password)
    {
        var user = _userRepository.GetByEmail(email);

        if (user is null)
        {
            return false;
        }

        return user.Password == password;
    }
}