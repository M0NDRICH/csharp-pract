using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventAndDelegate
{
    internal class Alarm
    {
        public event Action? AlarmTriggered;
        public Action ActionTriggered;

        public Alarm() { }
        public void TriggerAlarm()
        {
            AlarmTriggered?.Invoke();
        }

        public void TriggerAction()
        {
            ActionTriggered?.Invoke();
        }
    }
}
