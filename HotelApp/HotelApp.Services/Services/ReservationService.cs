using HotelApp.Data;
using HotelApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HotelApp.Services.Services
{
    public class ReservationService
    {
        private readonly AppDbContext _context;
        public ReservationService(AppDbContext context) => _context = context;

        public List<Reservation> GetAllReservations()
            => _context.Reservations.Include(r => r.Rooms).ToList();

        public Reservation GetReservationById(int id)
            => _context.Reservations.Include(r => r.Rooms).FirstOrDefault(r => r.reservation_id == id);

        public void AddReservation(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
        }

        public void UpdateReservation(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            _context.SaveChanges();
        }

        public void DeleteReservation(int id)
        {
            var res = _context.Reservations.Include(r => r.Rooms)
                                           .FirstOrDefault(r => r.reservation_id == id);
            if (res != null)
            {
                _context.Reservations.Remove(res);
                _context.SaveChanges();
            }
        }
    }
}