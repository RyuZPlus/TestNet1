using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test1_N1.Alerts.Interfaces;

namespace Test1_N1.Alerts.Classes
{
    public class AlertService
    {
        private readonly IAlertDAO storage;

        public AlertService(IAlertDAO storage)
        {
            this.storage = storage;
        }
        public Guid RaiseAlert()
        {
            return storage.AddAlert(DateTime.Now);
        }

        public DateTime GetAlertTime(Guid id) 
        {
            return storage.GetAlert(id);
        }
    }
}
