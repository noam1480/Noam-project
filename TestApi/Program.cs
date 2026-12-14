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
            //foreach (Users users in u)
            //{
            //    await Console.Out.WriteLineAsync(users.Name);
            //    await Console.Out.WriteLineAsync(users.Email);
            //    await Console.Out.WriteLineAsync(users.Pass);
            //    await Console.Out.WriteLineAsync(users.IsActive.ToString());
            //}

            PlanesList p = await aPInterface.GetPlanes();
            //foreach (Planes planes in p)
            //{
            //    await Console.Out.WriteLineAsync(planes.Model.ToString());
            //    await Console.Out.WriteLineAsync(planes.TotalSeats.ToString());
            //}

            ManagerList m = await aPInterface.GetManager();
            //foreach (Manager manager in m)
            //{
            //    await Console.Out.WriteLineAsync(manager.Id.ToString());
            //}

            FlightList f = await aPInterface.GetFlights();
            //foreach(Flight flight in f)
            //{
            //    await Console.Out.WriteLineAsync(flight.OriginId.Id.ToString());
            //    await Console.Out.WriteLineAsync(flight.DestinationId.Id.ToString());
            //    await Console.Out.WriteLineAsync(flight.DepartureTime.ToString());
            //    await Console.Out.WriteLineAsync(flight.ArrivalTime.ToString());
            //    await Console.Out.WriteLineAsync(flight.PlaneId.Id.ToString());
            //    await Console.Out.WriteLineAsync(flight.IsCanceled.ToString());
            //    await Console.Out.WriteLineAsync(flight.PriceInDolar.ToString());
            //}

            CountryList c = await aPInterface.GetCountry();
            //foreach(Country country in c)
            //{
            //    await Console.Out.WriteLineAsync(country.CountryName);
            //}

            BookingsList b = await aPInterface.GetBookings();
            //foreach(Bookings bookings in b)
            //{
            //    await Console.Out.WriteLineAsync(bookings.UserId.Id.ToString());
            //    await Console.Out.WriteLineAsync(bookings.FlightId.Id.ToString());
            //    await Console.Out.WriteLineAsync(bookings.SeatNumber.ToString());
            //    await Console.Out.WriteLineAsync(bookings.Rating.ToString());
            //}

            AirportsList ap = await aPInterface.GetAirports();
            //foreach (Airports airports in ap)
            //{
            //    await Console.Out.WriteLineAsync(airports.AirportName);
            //    await Console.Out.WriteLineAsync(airports.Country.ToString());
            //}


            //Users users1 = new Users() { Name = "אוהד כהן", Email = "ohadcohen@gmail.com", Pass = "oc12456", IsActive = true };
            //await aPInterface.InsertUsers(users1);

            //Planes planes1 = new Planes() { Model = 888, TotalSeats = 60 };
            //await aPInterface.InsertPlanes(planes1);

            //Manager manager1 = new Manager() { Id = 3, Name = "אוהד כהן", Email = "ohadcohen@gmail.com", Pass = "oc12456", IsActive = true };
            //await aPInterface.InsertManager(manager1);

            //Flight flight1 = new Flight() { OriginId = ap.First(), DestinationId = ap.First(), ArrivalTime = DateTime.Now, DepartureTime = DateTime.Now, PlaneId = p.First(), IsCanceled = false, PriceInDolar = 1000 };
            //await aPInterface.InsertFlights(flight1);

            //Country country1 = new Country() { CountryName = "China" };
            //await aPInterface.InsertCountry(country1);

            //Bookings bookings1 = new Bookings() { UserId = u.First(), FlightId = f.First(), SeatNumber = 34, Rating = 4 };
            //await aPInterface.InsertBookings(bookings1);

            //Airports airports1 = new Airports() { AirportName = "chinaAP", Country = c.First() };
            //await aPInterface.InsertAirports(airports1);
            //Console.WriteLine("the information has been inserted");
            //int x = 0;


            APInterface aPInterface1 = new();
            UsersList users2 = await aPInterface1.GetUsers();
            //Console.WriteLine(users2.Count);
            //int id1 = users2.Last().Id;
            //await aPInterface1.DeleteUsers(id1);
            //Console.WriteLine(users2.Count);

            APInterface aPInterface2 = new();
            PlanesList planes2 = await aPInterface2.GetPlanes();
            //Console.WriteLine(planes2.Count);
            //int id2 = planes2.Last().Id;
            //await aPInterface2.DeletePlanes(id2);
            //Console.WriteLine(planes2.Count);

            APInterface aPInterface4 = new();
            ManagerList manager2 = await aPInterface4.GetManager();
            //Console.WriteLine(manager2.Count);
            //int id4 = manager2.Last().Id;
            //await aPInterface4.DeleteManager(id4);
            //Console.WriteLine(manager2.Count);

            APInterface aPInterface3 = new();
            ManagerList manager3 = await aPInterface3.GetManager();
            //Console.WriteLine(manager3.Count);
            //int id3 = manager3.Last().Id;
            //await aPInterface3.DeleteManagerAndUser(id3);
            //Console.WriteLine(manager3.Count);

            APInterface aPInterface5 = new();
            FlightList flights2 = await aPInterface5.GetFlights();
            //Console.WriteLine(flights2.Count);
            //int id5 = flights2.Last().Id;
            //await aPInterface5.DeleteFlights(id5);
            //Console.WriteLine(flights2.Count);

            APInterface aPInterface6 = new();
            CountryList country2 = await aPInterface6.GetCountry();
            //Console.WriteLine(country2.Count);
            //int id6 = country2.Last().Id;
            //await aPInterface6.DeleteCountry(id6);
            //Console.WriteLine(country2.Count);

            APInterface aPInterface7 = new();
            BookingsList bookings2 = await aPInterface7.GetBookings();
            //Console.WriteLine(bookings2.Count);
            //int id7 = bookings2.Last().Id;
            //await aPInterface7.DeleteBookings(id7);
            //Console.WriteLine(bookings2.Count);

            APInterface aPInterface8 = new();
            AirportsList airports2 = await aPInterface8.GetAirports();
            //Console.WriteLine(airports2.Count);
            //int id8 = airports2.Last().Id;
            //await aPInterface8.DeleteAirports(id8);
            //Console.WriteLine(airports2.Count);

            //Console.WriteLine("the information has been deleted");

            Users users3 = users2.First();
            users3.Name += "";
            users3.Email += "";
            users3.Pass += "";
            users3.IsActive = true;
            await aPInterface1.UpdateUsers(users3);

            Planes planes3 = planes2.First();
            planes3.Model += 0;
            planes3.TotalSeats += 0;
            await aPInterface2.UpdatePlanes(planes3);

            Flight flights3 = flights2.First();
            flights3.OriginId.Id += 0;
            flights3.DestinationId.Id += 0;
            flights3.DepartureTime = DateTime.Now;
            flights3.ArrivalTime = DateTime.Now;
            flights3.PlaneId.Id += 0;
            flights3.IsCanceled = false;
            flights3.PriceInDolar += 0;
            await aPInterface5.UpdateFlights(flights3);

            Country country3 = country2.First();
            country3.CountryName += "";
            await aPInterface6.UpdateCountry(country3);

            Bookings bookings3 = bookings2.First();
            bookings3.UserId.Id += 0;
            bookings3.FlightId.Id += 0;
            bookings3.SeatNumber += 0;
            bookings3.Rating += 0;
            await aPInterface7.UpdateBookings(bookings3);

            Airports airports3 = airports2.First();
            airports3.AirportName += "א";
            airports3.Country = country2.Last();
            await aPInterface8.UpdateAirports(airports3);

            Console.WriteLine("the information has been updated");

            int x = 0;

        }
    }
}
