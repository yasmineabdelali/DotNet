using System;
using System.Collections.Generic;
using System.Text;
namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        public DateTime BirthDate { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PassportNumber { get; set; }
        public string TelNumber { get; set; }

        public virtual void PassengerType()
        {
            Console.WriteLine("I am a passenger");
        }

        public bool CheckProfile(string lastName, string firstName)
        {
            return LastName == lastName && FirstName == firstName;
        }

        public bool CheckProfile(string lastName, string firstName, string email)
        {
            return LastName == lastName && FirstName == firstName && EmailAddress == email;
        }

        public override string ToString()
        {
            return $"Passenger [Name={FirstName} {LastName}, Email={EmailAddress}]";
        }
    }
}