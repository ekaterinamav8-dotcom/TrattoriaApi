
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrattoriaApi.Data;
using TrattoriaApi.Models;
using System.ComponentModel.DataAnnotations;

namespace TrattoriaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TrattoriaBDContext _context;
    private readonly IPasswordHasher<Employee> _passwordHasher;

    public AuthController(
        TrattoriaBDContext context,
        IPasswordHasher<Employee> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register-admin")]
    public async Task<IActionResult> RegisterAdmin(
        [FromBody] RegisterAdminDto request)
    {
        string login = request.Login.Trim();
        string email = request.Email.Trim().ToLowerInvariant();

        bool loginExists = await _context.Employees
            .AnyAsync(e => e.Login == login);

        if (loginExists)
        {
            return BadRequest(new
            {
                message = "Пользователь с таким логином уже существует."
            });
        }

        bool emailExists = await _context.Employees
            .AnyAsync(e => e.Email == email);

        if (emailExists)
        {
            return BadRequest(new
            {
                message = "Пользователь с такой почтой уже существует."
            });
        }

        var employee = new Employee
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Login = login,
            Email = email,
            Role = "Admin"
        };

        employee.PasswordHash = _passwordHasher.HashPassword(
            employee,
            request.Password
        );

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Администратор успешно зарегистрирован.",
            employeeId = employee.EmployeeId,
            firstName = employee.FirstName,
            lastName = employee.LastName,
            login = employee.Login,
            role = employee.Role
        });
    }


    [HttpPost("register-waiter")]
    public async Task<IActionResult> RegisterWaiter(
        [FromBody] RegisterWaiterDto request)
    {
        string login = request.Login.Trim();
        string email = request.Email.Trim().ToLowerInvariant();

        bool loginExists = await _context.Employees
            .AnyAsync(e => e.Login == login);

        if (loginExists)
        {
            return BadRequest(new
            {
                message = "Пользователь с таким логином уже существует."
            });
        }

        bool emailExists = await _context.Employees
            .AnyAsync(e => e.Email == email);

        if (emailExists)
        {
            return BadRequest(new
            {
                message = "Пользователь с такой почтой уже существует."
            });
        }

        var employee = new Employee
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Login = login,
            Email = email,
            Role = "Waiter"
        };

        employee.PasswordHash = _passwordHasher.HashPassword(
            employee,
            request.Password
        );

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Официант успешно зарегистрирован.",
            employeeId = employee.EmployeeId,
            firstName = employee.FirstName,
            lastName = employee.LastName,
            login = employee.Login,
            role = employee.Role
        });
    }



    [HttpPost("login-admin")]
    public async Task<IActionResult> LoginAdmin(
    [FromBody] LoginAdminDto request)
    {
        string login = request.Login.Trim();

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Login == login);

        if (employee == null)
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        if (employee.Role != "Admin")
        {
            return Unauthorized(new
            {
                message = "У вас нет доступа для входа администратора."
            });
        }

        var result = _passwordHasher.VerifyHashedPassword(
            employee,
            employee.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        return Ok(new
        {
            message = "Вход выполнен успешно.",
            employeeId = employee.EmployeeId,
            firstName = employee.FirstName,
            lastName = employee.LastName,
            login = employee.Login,
            role = employee.Role
        });
    }

    [HttpPost("login-waiter")]
    public async Task<IActionResult> LoginWaiter(
        [FromBody] LoginWaiterDto request)
    {
        string login = request.Login.Trim();

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Login == login);

        if (employee == null || employee.Role != "Waiter")
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        var result = _passwordHasher.VerifyHashedPassword(
            employee,
            employee.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        return Ok(new
        {
            message = "Вход выполнен успешно.",
            employeeId = employee.EmployeeId,
            firstName = employee.FirstName,
            lastName = employee.LastName,
            login = employee.Login,
            role = employee.Role
        });
    }

}

public class RegisterAdminDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
        ErrorMessage = "Пароль должен содержать заглавную и строчную буквы и цифру."
    )]
    public string Password { get; set; } = string.Empty;
}
public class LoginAdminDto
{
    [Required]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RegisterWaiterDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
        ErrorMessage = "Пароль должен содержать заглавную и строчную буквы и цифру."
    )]
    public string Password { get; set; } = string.Empty;
}

public class LoginWaiterDto
{
    [Required]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
