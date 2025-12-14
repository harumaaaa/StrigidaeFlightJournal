using System;
using System.Collections.Generic;
using System.Text;

namespace StrigidaeFlightJournal.Models
{
    public class FlightEntry
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }
        public string AircraftType { get; set; } = string.Empty;
        public string Departure { get; set; } = string.Empty;
        public string Arrival { get; set; } = string.Empty;
        public double DurationHours { get; set; }

        public int PilotId { get; set; }
        public Pilot Pilot { get; set; }
    }
}

