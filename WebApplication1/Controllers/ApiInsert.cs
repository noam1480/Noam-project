using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;
namespace WebApplication1.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ApiInsert : ControllerBase
    {
        [HttpPost]
        public int InsertUsers(Users users)
        {
            UsersDB db = new UsersDB();
            db.Insert(users);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertPlanes(Planes planes)
        {
            PlanesDB db = new PlanesDB();
            db.Insert(planes);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertManager(Manager manager)
        {
            ManagerDB db = new ManagerDB();
            db.Insert(manager);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertFlight(Flight flight)
        {
            FlightDB db = new FlightDB();
            db.Insert(flight);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertCounry(Country country)
        {
            CountryDB db = new CountryDB();
            db.Insert(country);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertBookings(Bookings bookings)
        {
            BookingsDB db = new BookingsDB();
            db.Insert(bookings);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertAirports(Airports airports)
        {
            AirportsDB db = new AirportsDB();
            db.Insert(airports);
            int x = db.SaveChanges();
            return x;
        }
    }
}
