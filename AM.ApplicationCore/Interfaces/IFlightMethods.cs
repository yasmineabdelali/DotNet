using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Interfaces
{
    public interface IFlightMethods
    {
        List<Flight> Flights { get; set; }

        // Partie 2
        List<DateTime> GetFlightDates(string destination);
        List<DateTime> GetFlightDatesForEach(string destination);
        List<Flight> GetFlights(string filterType, string filterValue);

        // Partie 3 - LINQ query syntax
        void ShowFlightDetails(Plane plane);
        int ProgrammedFlightNumber(DateTime startDate);
        double DurationAverage(string destination);
        List<Flight> OrderedDurationFlights();
        Flight LongestFlight();
        List<Traveller> SeniorTravellers(Flight flight);
        void DestinationGroupedFlights();
        void FlightCountByDestination();
        Flight MostOccupiedFlight();
        List<string> GetDestinations();
        bool ExistsParisFlight();

        // Partie 3 - Lambda
        List<DateTime> GetFlightDatesLambda(string destination);
        void ShowFlightDetailsLambda(Plane plane);
        int ProgrammedFlightNumberLambda(DateTime startDate);
        double DurationAverageLambda(string destination);
        List<Flight> OrderedDurationFlightsLambda();
        Flight LongestFlightLambda();
        List<Traveller> SeniorTravellersLambda(Flight flight);
        void DestinationGroupedFlightsLambda();
        void FlightCountByDestinationLambda();
        Flight MostOccupiedFlightLambda();
        List<string> GetDestinationsLambda();
        bool ExistsParisFlightLambda();
    }
}