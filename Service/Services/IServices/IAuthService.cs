using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using Service.Helpers.Validators;
using Repository.UnitOfWork;
using Domain.Models;
using Domain.Filters;
using Domain.Enums;
using Domain.Results;
using Service.DTOs.User;

namespace Service.Services.IServices;

public interface IAuthService
{
    string AvailableEmail(string email);
    void Register(RegisterDto dto);
    UserDto Login(LoginDto dto);
}
