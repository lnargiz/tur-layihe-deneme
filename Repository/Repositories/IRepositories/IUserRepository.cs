using Repository.Data;
using Domain.Models;
using Domain.Enums;
using Domain.Filters;
using Domain.Results;

namespace Repository.Repositories.IRepositories;

public interface IUserRepository : IBaseRepository<User>
{
    User? FindByEmail(string email);
}
