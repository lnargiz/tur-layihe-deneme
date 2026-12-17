using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using Service.Helpers.Validators;
using Repository.UnitOfWork;
using Domain.Models;
using Domain.Filters;
using Domain.Enums;
using Domain.Results;
using Service.DTOs.Booking;

namespace Service.Services.IServices;

public interface IBookingService
{
    BookingDto GetById(int id);
    List<BookingDto> GetAll();
    List<BookingDto> SearchBookings(string word);
    List<BookingDto> FilterBookings(BookingFilter filter);
    BookingReceipt Create(BookingCreateDto dto);
    void Update(int id, BookingUpdateDto dto);
    void Delete(int id);
    bool CancelBooking(int bookingId);
    List<BookingDto> GetBookingsByTour(int tourId);
}
