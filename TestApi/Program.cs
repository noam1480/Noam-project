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
            foreach(Users users in u)
            {
                await Console.Out.WriteLineAsync(users.Name);
                await Console.Out.WriteLineAsync(users.Email);
                await Console.Out.WriteLineAsync(users.Pass);
                await Console.Out.WriteLineAsync(users.IsActive.ToString());   
            }

            PlanesList p = await aPInterface.GetPlanes();
            foreach(Planes planes in p)
            {
                await Console.Out.WriteLineAsync(planes.Model.ToString());
                await Console.Out.WriteLineAsync(planes.TotalSeats.ToString());
            }

            
        }
    }
}
