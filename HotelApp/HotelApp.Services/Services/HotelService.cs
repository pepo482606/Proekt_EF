using HotelApp.Data;
using HotelApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HotelApp.Services.Services
{
    public class HotelService
    {
        private readonly AppDbContext _context;
        public HotelService(AppDbContext context) => _context = context;

        public List<Hotel> GetAllHotels() => _context.Hotels.ToList();
        public Hotel GetHotelById(int id) => _context.Hotels.Find(id);

        public void AddHotel(Hotel hotel)
        {
            _context.Hotels.Add(hotel);
            _context.SaveChanges();
        }

        public void UpdateHotel(Hotel hotel)
        {
            _context.Hotels.Update(hotel);
            _context.SaveChanges();
        }

        public void DeleteHotel(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
                _context.SaveChanges();
            }
        }
    }
}