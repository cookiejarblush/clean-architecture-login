//Console.WriteLine("Hello, World!");

using clean_architecture_login.Application.UseCases;
using clean_architecture_login.Infrastructure.Repositories;

var userRepository = new InMemoryUserRepository();
var loginUseCase = new LoginUseCase(userRepository);
var registerUseCase = new RegisterUseCase(userRepository);

while (true)
{
    Console.WriteLine("=== User Account ===");
    Console.WriteLine("1. Login");
    Console.WriteLine("2. Register");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");

    var option = Console.ReadLine();
    Console.WriteLine();

    if (option == "3")
    {
        break;
    }

    if (option != "1" && option != "2")
    {
        Console.WriteLine("Invalid option.");
        Console.WriteLine();
        continue;
    }

    Console.Write("Email: ");
    var email = Console.ReadLine() ?? string.Empty;

    Console.Write("Password: ");
    var password = Console.ReadLine() ?? string.Empty;

    Console.WriteLine();

    if (option == "1")
    {
        var success = loginUseCase.Execute(email, password);

        Console.WriteLine(
            success
                ? "Login successful!"
                : "Invalid email or password."
        );
    }
    else
    {
        var success = registerUseCase.Execute(email, password);

        Console.WriteLine(
            success
                ? "Registration successful!"
                : "A user with that email already exists."
        );
    }

    Console.WriteLine();
}
