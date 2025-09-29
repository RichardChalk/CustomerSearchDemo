using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSearchDemo
{
    public class Data
    {
        public List<(string Id, string Name, string Email, string City, string Notes)> Customers { get; } = new()
        {
            ("1","Anna Andersson","anna@example.com","Stockholm","VIP kund, gillar RPG"),
            ("2","Björn Berg","bjorn@example.com","Göteborg","Föredrar strategi"),
            ("3","Cecilia Carlsson","cecilia@example.com","Malmö","Letar indiespel"),
            ("4","David Dahl","david@example.com","Uppsala","Storköpare"),
            ("5","Elin Ek","elin@example.com","Västerås","Följer kampanjer"),
            ("6","Fredrik Fors","fredrik@example.com","Örebro","Intresserad av co-op"),
            ("7","Greta Gustafsson","greta@example.com","Linköping","Mobilspel"),
            ("8","Hanna Holm","hanna@example.com","Helsingborg","Sportspel"),
            ("9","Isak Isaksson","isak@example.com","Jönköping","Simulatorspel"),
            ("10","Jonas Johansson","jonas@example.com","Lund","Action och FPS")
        };
    }
}
