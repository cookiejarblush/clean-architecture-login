using clean_architecture_login.Application.Interfaces;
using clean_architecture_login.Domain.Entities;

namespace clean_architecture_login.Application.UseCases;

public class RegisterUseCase
{
    private readonly IUserRepository _userRepository;

    public RegisterUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Execute(string email, string password)
    {
        var existingUser = _userRepository.GetByEmail(email);

        if (existingUser is not null)
        {
            return false;
        }

        var user = new User(
            _userRepository.GetNextId(),
            email,
            password
        );

        _userRepository.Add(user);

        return true;
    }
}
