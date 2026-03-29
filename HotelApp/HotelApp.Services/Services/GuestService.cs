using HotelApp.Data;
using HotelApp.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace HotelApp.Services.Services
{
    public class GuestService
    {
        private readonly AppDbContext _context;
        public GuestService(AppDbContext context) => _context = context;

        public List<Guest> GetAllGuests() => _context.Guests.ToList();
        public Guest GetGuestById(int id) => _context.Guests.Find(id);

        public void AddGuest(Guest guest)
        {
            _context.Guests.Add(guest);
            _context.SaveChanges();
        }

        public void UpdateGuest(Guest guest)
        {
            _context.Guests.Update(guest);
            _context.SaveChanges();
        }

        public void DeleteGuest(int id)
        {
            var guest = _context.Guests.Find(id);
            if (guest != null)
            {
                _context.Guests.Remove(guest);
                _context.SaveChanges();
            }
        }
    }
}