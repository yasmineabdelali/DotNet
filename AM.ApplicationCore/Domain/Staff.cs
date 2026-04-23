using System;
using System.Collections.Generic;
using System.Text;


namespace AM.ApplicationCore.Domain
{
    public class Staff : Passenger
    {
        public DateTime EmploymentDate { get; set; }
        public string Function { get; set; }
        public double Salary { get; set; }

        public override void PassengerType()
        {
            base.PassengerType();
            Console.WriteLine("I am a Staff Member");
        }

        public override string ToString()
        {
            return $"Staff [Name={FirstName} {LastName}, Function={Function}, Salary={Salary}]";
        }
    }
}
