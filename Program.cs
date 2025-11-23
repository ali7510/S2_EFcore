using Microsoft.EntityFrameworkCore;
using S2_EFcore.DatabaseContexts;
using S2_EFcore.Models;

namespace S2_EFcore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AirlineContext context = new AirlineContext();

            //Airline airline = new Airline()
            //{

            //    Name = "Egypt Air",
            //    Contact_Person = "Ahmed Ali",
            //    Address = "Cairo"
            //};
            //context.Add(airline);
            //context.SaveChanges();

            //var line = context.Airlines.FirstOrDefault(a => a.Name == "Egypt Air");
            //if (line == null)
            //{
            //    throw new Exception("Airline not found");
            //}

            //Airline_Phones ap1 = new Airline_Phones()
            //{
            //    Airline_Id = line.Id,
            //    Phones = "0123456789"
            //};
            //context.Add(ap1);
            //context.SaveChanges();
            //Airline_Phones ap2 = new Airline_Phones()
            //{
            //    Airline_Id = line.Id,
            //    Phones = "0113654789"
            //};
            //context.Add(ap2);
            //context.SaveChanges();
            //Aircraft aircraft = new Aircraft()
            //{

            //    Model = "model01",
            //    Capacity = 180,
            //    Airline_Id = 1
            //};
            //context.Add(aircraft);
            //context.SaveChanges();


            //Transaction trans = new Transaction()
            //{
            //    Amount = 50000,
            //    Description = "Tickets",
            //    Trans_Id = line.Id
            //};
            //context.Add(trans);
            //context.SaveChanges();

            //Employee emp = new Employee()
            //{
            //    Name = "Ali",
            //    Year = 2000,
            //    Month = 5,
            //    Day = 6,
            //    AirlineId = 1,

            //};
            //context.Employees.Add(emp);
            //context.SaveChanges();

            //var employees = context.Employees.Where(E => E.Airline.Name == "Egypt Air");
            //foreach (var employee in employees)
            //{
            //    Console.WriteLine(employee.Name);
            //}

            //var transactions = context.Transactions.Where(T => T.Trans_Id == line.Id).Select(T => new
            //{
            //    T.Id,
            //    T.Description,
            //    T.Amount,
            //});

            //foreach (var trans in transactions)
            //{
            //    Console.WriteLine($"ID: {trans.Id}, Description: {trans.Description}, Amount: {trans.Amount}");
            //}

            //var result = from E in context.Employees
            //             group E by E.AirlineId
            //             into groups
            //             select groups;

            //foreach( var group in result)
            //{
            //    Console.WriteLine(group.Count());
            //}

            //var arcrft = context.Aircrafts.FirstOrDefault(A => A.Model == "model01");
            //if(arcrft is not null)
            //{
            //    arcrft.Capacity = 200;
            //    context.SaveChanges();
            //}

            //var txns = context.Transactions.Where(T => T.Date.Value.Year > 2020).ToList();
            //context.Transactions.RemoveRange(txns);

            //Route route = new Route()
            //{
            //    Origin = "Cairo",
            //    Destination = "Dubai",
            //    Classification = "International",
            //    Distance = 2400
            //};
            //context.Add(route);
            //context.SaveChanges();

            //var craft = context.Aircrafts.FirstOrDefault(C => C.Model == "model01");
            //int cid = 0;
            //if(craft != null)
            //{
            //    cid = craft.Id;
            //}
            //var rout = context.Routes.FirstOrDefault(R => (R.Origin == "Cairo" && R.Destination == "Dubai"));
            //int rid = 0;
            //if (rout != null)
            //{
            //    rid = rout.Id;
            //}
            //AircraftRoute Aroute = new AircraftRoute()
            //{
            //    AircraftId = cid,
            //    RouteId = rid,
            //    Duration = new TimeSpan(4, 0, 0),
            //    Price = 3000
            //};
            //context.Add(Aroute);
            //context.SaveChanges();
        }
    }
}
