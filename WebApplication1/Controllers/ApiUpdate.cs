using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;
namespace WebApplication1.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ApiUpdate : ControllerBase
    {
        [HttpPut]
        public int UpdateUsers(Users users)
        {
            UsersDB db = new UsersDB();
            db.Update(users);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdatePlanes(Planes planes)
        {
            PlanesDB db = new PlanesDB();
            db.Update(planes);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdateManager(Manager manager)
        {
            ManagerDB db = new ManagerDB();
            db.Update(manager);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdateFlight(Flight flight)
        {
            FlightDB db = new FlightDB();
            db.Update(flight);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdateCountry(Country country)
        {
            CountryDB db = new CountryDB();
            db.Update(country);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdateBookings(Bookings bookings)
        {
            BookingsDB db = new BookingsDB();
            db.Update(bookings);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdateAirports(Airports airports)
        {
            AirportsDB db = new AirportsDB();
            db.Update(airports);
            int x = db.SaveChanges();
            return x;
        }
    }
}
