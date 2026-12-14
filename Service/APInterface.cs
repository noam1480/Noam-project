using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Model;

namespace Service
{
    public class APInterface : IApi
    {
        string uri;
        public HttpClient client;
        public APInterface() 
        {
            uri = "https://q0vr51mw-5183.euw.devtunnels.ms";
            //uri = "http://localhost:5183";
            client = new HttpClient();
        }

        public async Task<UsersList> GetUsers()
        {
            return await client.GetFromJsonAsync<UsersList>(uri + "/api/ApiSelect/SelectAllUsers");
        }

        public async Task<int> UpdateUsers(Users u)
        {
            return (await client.PutAsJsonAsync<Users>(uri + "/api/ApiUpdate/UpdateUsers", u)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertUsers(Users u)
        {
            return (await client.PostAsJsonAsync<Users>(uri + "/api/ApiInsert/InsertUsers", u)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteUsers(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteUsers/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<PlanesList> GetPlanes()
        {
            return await client.GetFromJsonAsync<PlanesList>(uri + "/api/ApiSelect/SelectAllPlanes");
        }

        public async Task<int> UpdatePlanes(Planes p)
        {
            return (await client.PutAsJsonAsync<Planes>(uri + "/api/ApiUpdate/UpdatePlanes", p)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertPlanes(Planes p)
        {
            return (await client.PostAsJsonAsync<Planes>(uri + "/api/ApiInsert/InsertPlanes", p)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeletePlanes(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeletePlanes/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<ManagerList> GetManager()
        {
            return await client.GetFromJsonAsync<ManagerList>(uri + "/api/ApiSelect/SelectAllManager");
        }

        public async Task<int> InsertManager(Manager m)
        {
            return (await client.PostAsJsonAsync<Manager>(uri + "/api/ApiInsert/InsertManager", m)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteManager(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteManager/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteManagerAndUser(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteManagerAndUser/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<FlightList> GetFlights()
        {
            return await client.GetFromJsonAsync<FlightList>(uri + "/api/ApiSelect/SelectAllFlight");
        }

        public async Task<int> UpdateFlights(Flight f)
        {
            return (await client.PutAsJsonAsync<Flight>(uri + "/api/ApiUpdate/UpdateFlight", f)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertFlights(Flight f)
        {
            return (await client.PostAsJsonAsync<Flight>(uri + "/api/ApiInsert/InsertFlight", f)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteFlights(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteFlight/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<CountryList> GetCountry()
        {
            return await client.GetFromJsonAsync<CountryList>(uri + "/api/ApiSelect/SelectAllCountry");
        }

        public async Task<int> UpdateCountry(Country c)
        {
            return (await client.PutAsJsonAsync<Country>(uri + "/api/ApiUpdate/UpdateCountry", c)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertCountry(Country c)
        {
            return (await client.PostAsJsonAsync<Country>(uri + "/api/ApiInsert/InsertCountry", c)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteCountry(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCountry/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<BookingsList> GetBookings()
        {
            return await client.GetFromJsonAsync<BookingsList>(uri + "/api/ApiSelect/SelectAllBookings");
        }

        public async Task<int> UpdateBookings(Bookings b)
        {
            return (await client.PutAsJsonAsync<Bookings>(uri + "/api/ApiUpdate/UpdateBookings", b)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertBookings(Bookings b)
        {
            return (await client.PostAsJsonAsync<Bookings>(uri + "/api/ApiInsert/InsertBookings", b)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteBookings(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteBookings/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<AirportsList> GetAirports()
        {
            return await client.GetFromJsonAsync<AirportsList>(uri + "/api/ApiSelect/SelectAllAirPorts");
        }

        public async Task<int> UpdateAirports(Airports ap)
        {
            return (await client.PutAsJsonAsync<Airports>(uri + "/api/ApiUpdate/UpdateAirports", ap)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAirports(Airports ap)
        {
            return (await client.PostAsJsonAsync<Airports>(uri + "/api/ApiInsert/InsertAirports", ap)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAirports(int id)
        {
            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteAirports/" + id)).IsSuccessStatusCode ? 1 : 0;
        }



     
    }
}
