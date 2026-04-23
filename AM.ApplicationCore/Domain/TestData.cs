using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Domain
{
    public static class TestData
    {
        // Planes
        public static Plane boeing = new Plane { PlaneType = PlaneType.Boeing, Capacity = 150, ManufactureDate = new DateTime(2015, 02, 03) };
        public static Plane airbus = new Plane { PlaneType = PlaneType.Airbus, Capacity = 250, ManufactureDate = new DateTime(2020, 11, 11) };

        // Staff
        public static Staff captain = new Staff { FirstName = "captain", LastName = "captain", EmailAddress = "Captain.captain@gmail.com", BirthDate = new DateTime(1965, 01, 01), EmploymentDate = new DateTime(1999, 01, 01), Salary = 99999 };
        public static Staff hostess1 = new Staff { FirstName = "hostess1", LastName = "hostess1", EmailAddress = "hostess1.hostess1@gmail.com", BirthDate = new DateTime(1995, 01, 01), EmploymentDate = new DateTime(2020, 01, 01), Salary = 999 };
        public static Staff hostess2 = new Staff { FirstName = "hostess2", LastName = "hostess2", EmailAddress = "hostess2.hostess2@gmail.com", BirthDate = new DateTime(1996, 01, 01), EmploymentDate = new DateTime(2020, 01, 01), Salary = 999 };

        // Travellers
        public static Traveller t1 = new Traveller { FirstName = "Traveller1", LastName = "Traveller1", EmailAddress = "Traveller1.Traveller1@gmail.com", BirthDate = new DateTime(1980, 01, 01), HealthInformation = "No troubles", Nationality = "American" };
        public static Traveller t2 = new Traveller { FirstName = "Traveller2", LastName = "Traveller2", EmailAddress = "Traveller2.Traveller2@gmail.com", BirthDate = new DateTime(1981, 01, 01), HealthInformation = "Some troubles", Nationality = "French" };
        public static Traveller t3 = new Traveller { FirstName = "Traveller3", LastName = "Traveller3", EmailAddress = "Traveller3.Traveller3@gmail.com", BirthDate = new DateTime(1982, 01, 01), HealthInformation = "No troubles", Nationality = "Tunisian" };
        public static Traveller t4 = new Traveller { FirstName = "Traveller4", LastName = "Traveller4", EmailAddress = "Traveller4.Traveller4@gmail.com", BirthDate = new DateTime(1983, 01, 01), HealthInformation = "Some troubles", Nationality = "American" };
        public static Traveller t5 = new Traveller { FirstName = "Traveller5", LastName = "Traveller5", EmailAddress = "Traveller5.Traveller5@gmail.com", BirthDate = new DateTime(1984, 01, 01), HealthInformation = "Some troubles", Nationality = "Spanish" };

        // Flights
        public static List<Flight> listFlights = new List<Flight>
        {
            new Flight { FlightDate = new DateTime(2022, 01, 01, 15, 10, 10), Destination = "Paris", EffectiveArrival = new DateTime(2022, 01, 01, 17, 10, 10), Plane = airbus, EstimatedDuration = 110, Passengers = new List<Passenger> { t1, t2, t3, t4, t5 } },
            new Flight { FlightDate = new DateTime(2022, 02, 01, 21, 10, 10), Destination = "Paris", EffectiveArrival = new DateTime(2022, 02, 01, 23, 10, 10), Plane = boeing, EstimatedDuration = 105 },
            new Flight { FlightDate = new DateTime(2022, 03, 01, 5, 10, 10),  Destination = "Paris", EffectiveArrival = new DateTime(2022, 03, 01, 6, 40, 10),  Plane = boeing, EstimatedDuration = 100 },
            new Flight { FlightDate = new DateTime(2022, 04, 01, 6, 10, 10),  Destination = "Madrid", EffectiveArrival = new DateTime(2022, 04, 01, 8, 10, 10), Plane = boeing, EstimatedDuration = 130 },
            new Flight { FlightDate = new DateTime(2022, 05, 01, 17, 10, 10), Destination = "Madrid", EffectiveArrival = new DateTime(2022, 05, 01, 18, 50, 10), Plane = boeing, EstimatedDuration = 105 },
            new Flight { FlightDate = new DateTime(2022, 06, 01, 20, 10, 10), Destination = "Lisbonne", EffectiveArrival = new DateTime(2022, 06, 01, 22, 30, 10), Plane = airbus, EstimatedDuration = 200 }
        };
    }
}