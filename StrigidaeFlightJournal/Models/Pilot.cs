using System;
using System.Collections.Generic;
using System.Text;

namespace StrigidaeFlightJournal.Models
{
    public class Pilot
    {
        public int Id { get; set; }

        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public ICollection<FlightEntry> Flights { get; set; } = new List<FlightEntry>();
    }
}
