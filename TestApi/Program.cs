using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Service;
using Model;
using ViewModel;
namespace TestApi
{
    public class Program
    {
        static async Task Main(string[] args)
        {

            APInterface aPInterface = new APInterface();

            UsersList u = await aPInterface.GetUsers();
            foreach (Users users in u)
            {
                await Console.Out.WriteLineAsync(users.Name);
                await Console.Out.WriteLineAsync(users.Email);
                await Console.Out.WriteLineAsync(users.Pass);
                await Console.Out.WriteLineAsync(users.IsActive.ToString());
            }

            PlanesList p = await aPInterface.GetPlanes();
            foreach (Planes planes in p)
            {
                await Console.Out.WriteLineAsync(planes.Model.ToString());
                await Console.Out.WriteLineAsync(planes.TotalSeats.ToString());
            }

            ManagerList m = await aPInterface.GetManager();
            foreach (Manager manager in m)
            {
                await Console.Out.WriteLineAsync(manager.Id.ToString());
            }

            FlightList f = await aPInterface.GetFlights();
            foreach(Flight flight in f)
            {
                await Console.Out.WriteLineAsync(flight.OriginId.Id.ToString());
                await Console.Out.WriteLineAsync(flight.DestinationId.Id.ToString());
                await Console.Out.WriteLineAsync(flight.DepartureTime.ToString());
                await Console.Out.WriteLineAsync(flight.ArrivalTime.ToString());
                await Console.Out.WriteLineAsync(flight.PlaneId.Id.ToString());
                await Console.Out.WriteLineAsync(flight.IsCanceled.ToString());
                await Console.Out.WriteLineAsync(flight.PriceInDolar.ToString());
            }

            CountryList c = await aPInterface.GetCountry();
            foreach(Country country in c)
            {
                await Console.Out.WriteLineAsync(country.CountryName);
            }

            BookingsList b = await aPInterface.GetBookings();
            foreach(Bookings bookings in b)
            {
                await Console.Out.WriteLineAsync(bookings.UserId.Id.ToString());
                await Console.Out.WriteLineAsync(bookings.FlightId.Id.ToString());
                await Console.Out.WriteLineAsync(bookings.SeatNumber.ToString());
                await Console.Out.WriteLineAsync(bookings.Rating.ToString());
            }

            AirportsList ap = await aPInterface.GetAirports();
            foreach (Airports airports in ap)
            {
                await Console.Out.WriteLineAsync(airports.AirportName);
                await Console.Out.WriteLineAsync(airports.Country.ToString());
            }


            Users users1 = new Users() {Name ="אוהד כהן", Email ="ohadcohen@gmail.com", Pass="oc12456" , IsActive = true };
            await aPInterface.InsertUsers(users1);
        
            Planes planes1 = new Planes() {Model = 888 , TotalSeats = 60 };
            await aPInterface.InsertPlanes(planes1);

            Manager manager1 = new Manager() {Id = 3 ,Name = "אוהד כהן", Email = "ohadcohen@gmail.com", Pass = "oc12456", IsActive = true };
            await aPInterface.InsertManager(manager1);

            Flight flight1 = new Flight() {OriginId = ap.First() , DestinationId = ap.First(), ArrivalTime = DateTime.Now , DepartureTime=DateTime.Now , PlaneId =p.First() , IsCanceled =false , PriceInDolar = 1000 };
            await aPInterface.InsertFlights(flight1);

            Country country1 = new Country() { CountryName = "China" };
            await aPInterface.InsertCountry(country1);

            Bookings bookings1 = new Bookings() { UserId = u.First() , FlightId=f.First() , SeatNumber=34 , Rating =4 };
            await aPInterface.InsertBookings(bookings1);

            Airports airports1 = new Airports() {AirportName = "chinaAP" , Country =c.First() };
            await aPInterface.InsertAirports(airports1);



            //APInterface aPInterface1 = new();
            //UsersList users2 = await aPInterface.GetUsers();
            //Console.WriteLine(users2.Count);
            //int id = users2.Last().Id;
            //await aPInterface.DeleteUsers(id);
            //Console.WriteLine(users2.Count);
        }
    }
}
