using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Services;

// ─────────────────────────────────────────
// PARTIE 2 — déjà fait, on garde
// ─────────────────────────────────────────

Plane plane1 = new Plane();
plane1.PlaneId = 1;
plane1.Capacity = 200;
plane1.PlaneType = PlaneType.Boeing;
plane1.ManufactureDate = new DateTime(2020, 1, 1);
Console.WriteLine(plane1);

Plane plane2 = new Plane()
{
    PlaneId = 2,
    Capacity = 150,
    PlaneType = PlaneType.Airbus,
    ManufactureDate = new DateTime(2019, 5, 10)
};
Console.WriteLine(plane2);

Passenger p = new Passenger();
Staff s = new Staff();
Traveller t = new Traveller();

p.PassengerType();
Console.WriteLine("---");
s.PassengerType();
Console.WriteLine("---");
t.PassengerType();
Console.WriteLine("Hello, World!");

FlightMethods flightMethods = new FlightMethods();
flightMethods.Flights = TestData.listFlights;

Console.WriteLine("\n=== Dates des vols vers Paris (for) ===");
foreach (var date in flightMethods.GetFlightDates("Paris"))
    Console.WriteLine(date);

Console.WriteLine("\n=== Dates des vols vers Paris (foreach) ===");
foreach (var date in flightMethods.GetFlightDatesForEach("Paris"))
    Console.WriteLine(date);

Console.WriteLine("\n=== Vols vers Madrid ===");
foreach (var f in flightMethods.GetFlights("Destination", "Madrid"))
    Console.WriteLine($"{f.FlightDate} → {f.Destination}");

Console.WriteLine("\n=== Vols vers Lisbonne ===");
foreach (var f in flightMethods.GetFlights("Destination", "Lisbonne"))
    Console.WriteLine($"{f.FlightDate} → {f.Destination}");

Console.WriteLine("\n-----Test de ShowFlightDetails----");
flightMethods.ShowFlightDetails(TestData.airbus);

// ─────────────────────────────────────────
// PARTIE 3 — Tests LINQ
// ─────────────────────────────────────────

Console.WriteLine("\n=== ProgrammedFlightNumber (à partir du 01/01/2022) ===");
Console.WriteLine(flightMethods.ProgrammedFlightNumber(new DateTime(2022, 01, 01)));

Console.WriteLine("\n=== DurationAverage Paris ===");
Console.WriteLine(flightMethods.DurationAverage("Paris"));

Console.WriteLine("\n=== OrderedDurationFlights ===");
foreach (var f in flightMethods.OrderedDurationFlights())
    Console.WriteLine($"{f.Destination} - {f.EstimatedDuration} min");

Console.WriteLine("\n=== LongestFlight ===");
Console.WriteLine(flightMethods.LongestFlight());

Console.WriteLine("\n=== SeniorTravellers (vol 1) ===");
foreach (var tr in flightMethods.SeniorTravellers(TestData.listFlights[0]))
    Console.WriteLine(tr);

Console.WriteLine("\n=== DestinationGroupedFlights ===");
flightMethods.DestinationGroupedFlights();

Console.WriteLine("\n=== FlightCountByDestination ===");
flightMethods.FlightCountByDestination();

Console.WriteLine("\n=== MostOccupiedFlight ===");
Console.WriteLine(flightMethods.MostOccupiedFlight());

Console.WriteLine("\n=== GetDestinations ===");
foreach (var dest in flightMethods.GetDestinations())
    Console.WriteLine(dest);

Console.WriteLine("\n=== ExistsParisFlight ===");
Console.WriteLine(flightMethods.ExistsParisFlight());

// ─────────────────────────────────────────
// PARTIE 3 — Tests Lambda
// ─────────────────────────────────────────

Console.WriteLine("\n=== [LAMBDA] DurationAverage Paris ===");
Console.WriteLine(flightMethods.DurationAverageLambda("Paris"));

Console.WriteLine("\n=== [LAMBDA] LongestFlight ===");
Console.WriteLine(flightMethods.LongestFlightLambda());

Console.WriteLine("\n=== [LAMBDA] DestinationGroupedFlights ===");
flightMethods.DestinationGroupedFlightsLambda();

Console.WriteLine("\n=== [LAMBDA] ExistsParisFlight ===");
Console.WriteLine(flightMethods.ExistsParisFlightLambda());

// ─────────────────────────────────────────
// PARTIE 3 — Test méthode d'extension
// ─────────────────────────────────────────

Console.WriteLine("\n=== UpperFullName (extension) ===");
Console.WriteLine(TestData.t1.UpperFullName());
Console.WriteLine(TestData.captain.UpperFullName());
Console.ReadKey();