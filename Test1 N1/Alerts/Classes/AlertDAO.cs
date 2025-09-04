using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test1_N1.Alerts.Interfaces;

namespace Test1_N1.Alerts.Classes
{
    public class AlertDAO : IAlertDAO
    {
        private readonly Dictionary<Guid, DateTime> alerts = new Dictionary<Guid, DateTime>();

        public Guid AddAlert(DateTime time)
        {
            Guid id = Guid.NewGuid();
            alerts.Add(id, time);
            return id;
        }

        public DateTime GetAlert(Guid id)
        {
            return alerts[id];
        }
    }
}
