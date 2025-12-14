using System.Collections.Generic;
using System.Linq;
using StrigidaeFlightJournal.Data;
using StrigidaeFlightJournal.Models;

namespace StrigidaeFlightJournal.Services
{
    public class FlightService
    {
        public List<FlightEntry> GetFlightsForPilot(int pilotId)
        {
            using (var db = new AppDbContext())
            {
                return db.FlightEntries
                    .Where(f => f.PilotId == pilotId)
                    .OrderByDescending(f => f.Date)
                    .ToList();
            }
        }

        public void AddFlight(FlightEntry entry)
        {
            using (var db = new AppDbContext())
            {
                db.FlightEntries.Add(entry);
                db.SaveChanges();
            }
        }

        public void UpdateFlight(FlightEntry entry)
        {
            using (var db = new AppDbContext())
            {
                var existing = db.FlightEntries.FirstOrDefault(f => f.Id == entry.Id);
                if (existing == null) return;

                existing.Date = entry.Date;
                existing.AircraftType = entry.AircraftType;
                existing.Departure = entry.Departure;
                existing.Arrival = entry.Arrival;
                existing.DurationHours = entry.DurationHours;

                db.SaveChanges();
            }
        }

        public void DeleteFlight(int flightId)
        {
            using (var db = new AppDbContext())
            {
                var existing = db.FlightEntries.FirstOrDefault(f => f.Id == flightId);
                if (existing == null) return;

                db.FlightEntries.Remove(existing);
                db.SaveChanges();
            }
        }

        public double GetTotalHoursForPilot(int pilotId)
        {
            using (var db = new AppDbContext())
            {
                if (!db.FlightEntries.Any(f => f.PilotId == pilotId))
                    return 0;

                return db.FlightEntries
                    .Where(f => f.PilotId == pilotId)
                    .Sum(f => f.DurationHours);
            }
        }
    }
}
