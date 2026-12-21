using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrafficLights
{
    public static class Events
    {
        public static Action<TrafficLights.Objects.TrafficLights.StateType> OnChangeState;
    }
}
