using System;
using System.Collections.Generic;
using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Domain
{
    public class Flight
    {
        internal Plane? MyPlane;

        public string? Departure { get; set; }
        public string? Destination { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public double EstimatedDuration { get; set; }
        public DateTime FlightDate { get; set; }
        public int FlightId { get; set; }
        public Plane? Plane { get; set; }
        public ICollection<Passenger> Passengers { get; set; }

        public Flight()
        {
            Passengers = new List<Passenger>();
        }

        public override string ToString()
        {
            return $"Flight [Id={FlightId}, From={Departure}, To={Destination}]";
        }
    }
}