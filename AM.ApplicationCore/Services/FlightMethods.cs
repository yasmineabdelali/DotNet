using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;

namespace AM.ApplicationCore.Services
{
    public class FlightMethods : IFlightMethods
    {
        public List<Flight> Flights { get; set; } = new List<Flight>();

        // ─────────────────────────────────────────
        // PARTIE 2
        // ─────────────────────────────────────────

        public List<DateTime> GetFlightDates(string destination)
        {
            var req = from f in Flights
                      where f.Destination == destination
                      select f.FlightDate;
            return req.ToList();
        }

        public List<DateTime> GetFlightDatesForEach(string destination)
        {
            List<DateTime> dates = new List<DateTime>();
            foreach (Flight flight in Flights)
            {
                if (flight.Destination == destination)
                    dates.Add(flight.FlightDate);
            }
            return dates;
        }

        public List<Flight> GetFlights(string filterType, string filterValue)
        {
            List<Flight> result = new List<Flight>();
            foreach (Flight flight in Flights)
            {
                var property = flight.GetType().GetProperty(filterType);
                if (property != null)
                {
                    var value = property.GetValue(flight);
                    if (value != null && value.ToString() == filterValue)
                        result.Add(flight);
                }
            }
            return result;
        }

        // ─────────────────────────────────────────
        // PARTIE 3 — LINQ query syntax
        // ─────────────────────────────────────────

        public void ShowFlightDetails(Plane plane)
        {
            var result = from f in Flights
                         where f.Plane == plane
                         select f;

            foreach (var f in result)
                Console.WriteLine($"Date: {f.FlightDate}, Destination: {f.Destination}");
        }

        public int ProgrammedFlightNumber(DateTime startDate)
        {
            var result = from f in Flights
                         where f.FlightDate >= startDate && f.FlightDate <= startDate.AddDays(7)
                         select f;

            return result.Count();
        }

        public double DurationAverage(string destination)
        {
            var result = from f in Flights
                         where f.Destination == destination
                         select f.EstimatedDuration;

            return result.Average();
        }

        public List<Flight> OrderedDurationFlights()
        {
            var result = from f in Flights
                         orderby f.EstimatedDuration descending
                         select f;

            return result.ToList();
        }

        public Flight LongestFlight()
        {
            var result = from f in Flights
                         orderby f.EstimatedDuration descending
                         select f;

            return result.First();
        }

        public List<Traveller> SeniorTravellers(Flight flight)
        {
            var result = from p in flight.Passengers
                         where p is Traveller
                         orderby p.BirthDate ascending
                         select (Traveller)p;

            return result.Take(3).ToList();
        }

        public void DestinationGroupedFlights()
        {
            var result = from f in Flights
                         group f by f.Destination;

            foreach (var group in result)
            {
                Console.WriteLine($"Destination {group.Key}");
                foreach (var f in group)
                    Console.WriteLine($"  Décollage : {f.FlightDate}");
            }
        }

        public void FlightCountByDestination()
        {
            var result = from f in Flights
                         group f by f.Destination;

            foreach (var group in result)
                Console.WriteLine($"Destination {group.Key} : {group.Count()} vols");
        }

        public Flight MostOccupiedFlight()
        {
            var result = from f in Flights
                         orderby f.Passengers.Count descending
                         select f;

            return result.First();
        }

        public List<string> GetDestinations()
        {
            var result = (from f in Flights
                          select f.Destination).Distinct();

            return result.ToList()!;
        }

        public bool ExistsParisFlight()
        {
            var result = from f in Flights
                         where f.Destination == "Paris"
                         select f;

            return result.Any();
        }

        // ─────────────────────────────────────────
        // PARTIE 3 — Lambda
        // ─────────────────────────────────────────

        public List<DateTime> GetFlightDatesLambda(string destination)
        {
            return Flights.Where(f => f.Destination == destination)
                          .Select(f => f.FlightDate)
                          .ToList();
        }

        public void ShowFlightDetailsLambda(Plane plane)
        {
            Flights.Where(f => f.Plane == plane)
                   .ToList()
                   .ForEach(f => Console.WriteLine($"Date: {f.FlightDate}, Destination: {f.Destination}"));
        }

        public int ProgrammedFlightNumberLambda(DateTime startDate)
        {
            return Flights.Where(f => f.FlightDate >= startDate && f.FlightDate <= startDate.AddDays(7))
                          .Count();
        }

        public double DurationAverageLambda(string destination)
        {
            return Flights.Where(f => f.Destination == destination)
                          .Average(f => f.EstimatedDuration);
        }

        public List<Flight> OrderedDurationFlightsLambda()
        {
            return Flights.OrderByDescending(f => f.EstimatedDuration).ToList();
        }

        public Flight LongestFlightLambda()
        {
            return Flights.OrderByDescending(f => f.EstimatedDuration).First();
        }

        public List<Traveller> SeniorTravellersLambda(Flight flight)
        {
            return flight.Passengers
                         .Where(p => p is Traveller)
                         .OrderBy(p => p.BirthDate)
                         .Take(3)
                         .Select(p => (Traveller)p)
                         .ToList();
        }

        public void DestinationGroupedFlightsLambda()
        {
            var result = Flights.GroupBy(f => f.Destination);

            foreach (var group in result)
            {
                Console.WriteLine($"Destination {group.Key}");
                foreach (var f in group)
                    Console.WriteLine($"  Décollage : {f.FlightDate}");
            }
        }

        public void FlightCountByDestinationLambda()
        {
            Flights.GroupBy(f => f.Destination)
                   .ToList()
                   .ForEach(g => Console.WriteLine($"Destination {g.Key} : {g.Count()} vols"));
        }

        public Flight MostOccupiedFlightLambda()
        {
            return Flights.OrderByDescending(f => f.Passengers.Count).First();
        }

        public List<string> GetDestinationsLambda()
        {
            return Flights.Select(f => f.Destination)
                          .Distinct()
                          .ToList()!;
        }

        public bool ExistsParisFlightLambda()
        {
            return Flights.Any(f => f.Destination == "Paris");
        }
    }
}