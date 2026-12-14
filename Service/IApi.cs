using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Service
{
        public interface IApi
        {
            public Task<UsersList> GetUsers();
            public Task<int> UpdateUsers(Users u);
            public Task<int> InsertUsers(Users u);
            public Task<int> DeleteUsers(int id);

            public Task<PlanesList> GetPlanes();
            public Task<int> UpdatePlanes(Planes p);
            public Task<int> InsertPlanes(Planes p);
            public Task<int> DeletePlanes(int id);

            public Task<ManagerList> GetManager();
            public Task<int> InsertManager(Manager m);
            public Task<int> DeleteManager(int id);
            public Task<int> DeleteManagerAndUser(int id);

            public Task<FlightList> GetFlights();
            public Task<int> UpdateFlights(Flight f);
            public Task<int> InsertFlights(Flight f);
            public Task<int> DeleteFlights(int id);

            public Task<CountryList> GetCountry();
            public Task<int> UpdateCountry(Country c);
            public Task<int> InsertCountry(Country c);
            public Task<int> DeleteCountry(int id);

            public Task<BookingsList> GetBookings();
            public Task<int> UpdateBookings(Bookings b);
            public Task<int> InsertBookings(Bookings b);
            public Task<int> DeleteBookings(int id);

            public Task<AirportsList> GetAirports();
            public Task<int> UpdateAirports(Airports ap);
            public Task<int> InsertAirports(Airports ap);
            public Task<int> DeleteAirports(int id);
        }
}
