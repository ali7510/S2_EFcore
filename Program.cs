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


            #region S3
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
            #endregion

            #region Section A
            #region Q1
            //var egyptAir = context.Airlines.Where(A => A.Name == "Egypt Air").Include(A => A.Aircraft).ThenInclude(C => C.aircraftroute).ThenInclude(R => R.Route);
            //foreach (var airline in egyptAir)
            //{
            //    Console.WriteLine($"Airline: {airline.Name}");
            //    foreach (var aircraft in airline.Aircraft)
            //    {
            //        Console.WriteLine($"\tAircraft Model: {aircraft.Model}");
            //        foreach (var aircraftRoute in aircraft.aircraftroute)
            //        {
            //            Console.WriteLine($"\t\tRoute: {aircraftRoute.Route.Origin} to {aircraftRoute.Route.Destination}, Price: {aircraftRoute.Price}, Duration: {aircraftRoute.Duration}");
            //        }
            //    }
            //}
            #endregion

            #region Q2
            //var airlines = context.Airlines.Include(A=>A.employees).ThenInclude(A=>A.Qualifications);
            //foreach(var airline in airlines)
            //{
            //    Console.WriteLine($"Aitline : {airline.Name}");
            //    foreach(var emp in airline.employees)
            //    {
            //        Console.WriteLine($"\tEmployee : {emp.Name} qualified as :-");
            //        foreach(var qual in emp.Qualifications)
            //        {
            //            Console.WriteLine($"\t\t{qual.Qualification}");
            //        }
            //    }
            //}
            #endregion

            #region Q3
            //var airlines = context.Airlines.Include(A => A.transactions).Where(A => !A.transactions.Any(T => T.Amount > 10000));
            //foreach (var airline in airlines)
            //{
            //    Console.WriteLine($"Airline : {airline.Name}");
            //    foreach (var item in airline.transactions)
            //    {
            //        Console.WriteLine($"\tTransaction Id: {item.Id}");
            //        Console.WriteLine($"\tTransaction Description: {item.Description}");
            //    }
            //}
            #endregion

            #region Q4
            //var routes = context.Routes.Include(R => R.aircraftRoutes).ThenInclude(AR => AR.Aircraft);
            //foreach (var route in routes)
            //{
            //    Console.WriteLine($"Route id ({route.Id}) has Aircraft of models:-");
            //    foreach (var aircraft in route.aircraftRoutes)
            //    {
            //        Console.WriteLine($"\t{aircraft.Aircraft.Model}");
            //    }
            //}
            #endregion

            #region Q5
            //var aircrafts = context.Aircrafts.Include(A=>A.Airline).ThenInclude(C=>C.Phones);
            //foreach (var a in aircrafts)
            //{
            //    Console.WriteLine($"Aircraft Model: {a.Model}, Airline: {a.Airline.Name}");
            //    foreach (var phone in a.Airline.Phones)
            //    {
            //        Console.WriteLine($"\tPhone: {phone.Phones}");
            //    }
            //}
            #endregion
            #endregion

            #region Section B
            #region Q1
            //var empAirline = context.Employees.Join(context.Airlines,
            //    e => e.AirlineId,
            //    a => a.Id,
            //    (e, a) => new
            //    {
            //        EmployeeName = e.Name,
            //        AirlineName = a.Name
            //    });
            //foreach(var item in empAirline)
            //{
            //    Console.WriteLine($"Employee: {item.EmployeeName} ===> Airline: {item.AirlineName}");
            //}
            #endregion

            #region Q2
            //var routes = from r in context.Routes
            //             join ar in context.AircraftRoutes
            //                on r.Id equals ar.RouteId
            //             join a in context.Aircrafts
            //                on ar.AircraftId equals a.Id
            //             join al in context.Airlines
            //             on a.Airline_Id equals al.Id
            //             select new
            //             {
            //                 RouteId = r.Id,
            //                 Origin = r.Origin,
            //                 Destination = r.Destination,
            //                 AircraftModel = a.Model,
            //                 AirlineName = al.Name
            //             };
            //foreach(var route in routes)
            //{
            //    Console.WriteLine(route);
            //}
            #endregion

            #region Q3
            //var airlines = context.Airlines.GroupJoin(context.Aircrafts, al=>al.Id, ac => ac.Airline_Id,
            //    (al, ac) => new
            //    {
            //        AirlineName = al.Name,
            //        Aircrafts = ac
            //    });
            //foreach (var airline in airlines)
            //{
            //    if (airline.Aircrafts.Any())
            //    {
            //        Console.WriteLine($"Airline: {airline.AirlineName}");
            //        foreach (var aircraft in airline.Aircrafts)
            //        {
            //            Console.WriteLine($"\tAircraft Model: {aircraft.Model}");
            //        }
            //    }
            //}
            #endregion

            #region Q4
            //var transactions = from t in context.Transactions
            //                   join a in context.Airlines
            //                   on t.Trans_Id equals a.Id
            //                   where t.Amount > 20000
            //                   select new
            //                   {
            //                       Id = t.Id,
            //                       Amount = t.Amount,
            //                       Description = t.Description,
            //                   };
            //foreach (var txn in transactions)
            //{
            //    Console.WriteLine(txn);
            //}
            #endregion
            #endregion
        }
    }
}
