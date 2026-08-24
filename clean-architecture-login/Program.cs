//Console.WriteLine("Hello, World!");

using clean_architecture_login.Application.UseCases;
using clean_architecture_login.Infrastructure.Repositories;

Console.WriteLine("=== Login ===");
Console.WriteLine();

Console.Write("Email: ");
var email = Console.ReadLine();

Console.Write("Password: ");
var password = Console.ReadLine();

var userRepository = new InMemoryUserRepository();

var loginUseCase = new LoginUseCase(userRepository);

var success = loginUseCase.Execute(email!, password!);

Console.WriteLine();

if (success)
{
    Console.WriteLine("Login successful!");
}
else
{
    Console.WriteLine("Invalid email or password.");
}