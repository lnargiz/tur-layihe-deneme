using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Repository.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public ITourRepository Tours { get; }
    public IBookingRepository Bookings { get; }
    public IUserRepository Users { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Tours = new TourRepository(context);
        Bookings = new BookingRepository(context);
        Users = new UserRepository(context);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }

    // Yer sayı yoxlanandan dəyişiklik saxlanana qədər eyni tranzaksiya işləyir.
    public void RunTransaction(Action operation)
    {
        // Form doldurularkən oxunan köhnə obyektləri yenidən bazadan alırıq.
        _context.ChangeTracker.Clear();
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        operation();
        SaveChanges();
        transaction.Commit();
    }
}
