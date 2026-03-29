using HotelApp.Data;
using HotelApp.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace HotelApp.Services.Services
{
    public class RoomService
    {
        private readonly AppDbContext _context;
        public RoomService(AppDbContext context) => _context = context;

        public List<Room> GetAllRooms() => _context.Rooms.ToList();
        public Room GetRoomById(int id) => _context.Rooms.Find(id);

        public void AddRoom(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }

        public void UpdateRoom(Room room)
        {
            _context.Rooms.Update(room);
            _context.SaveChanges();
        }

        public void DeleteRoom(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                _context.SaveChanges();
            }
        }
    }
}