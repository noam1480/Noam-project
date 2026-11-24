using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;
namespace WebApplication1.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ApiDelete : ControllerBase
    {
        [HttpDelete]
        public int DeleteUsers(Users users)
        {
            UsersDB db = new UsersDB();
            db.Delete(users);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeletePlanes(Planes planes)
        {
            PlanesDB db = new PlanesDB();
            db.Delete(planes);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeleteManagerAndUser(Manager manager)
        {
            ManagerDB db = new ManagerDB();
            db.DeleteFromManager(manager);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeleteManager(Manager manager)
        {
            ManagerDB db = new ManagerDB();
            db.Delete(manager);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeleteFlight(Flight flight)
        {
            FlightDB db = new FlightDB();
            db.Delete(flight);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeleteCounry(Country country)
        {
            CountryDB db = new CountryDB();
            db.Delete(country);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeleteBookings(Bookings bookings)
        {
            BookingsDB db = new BookingsDB();
            db.Delete(bookings);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete]
        public int DeleteAirports(Airports airports)
        {
            AirportsDB db = new AirportsDB();
            db.Delete(airports);
            int x = db.SaveChanges();
            return x;
        }
    }
}
