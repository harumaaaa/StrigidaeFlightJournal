using System.Windows;
using StrigidaeFlightJournal.Data;

namespace StrigidaeFlightJournal
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new AppDbContext())
            {

            }
        }
    }
}
