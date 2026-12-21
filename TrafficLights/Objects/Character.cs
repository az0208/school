using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;

namespace TrafficLights.Objects
{
    public abstract class Character
    {
        public enum StateType
        {
            Idle, Jump, Run
        }
        protected Image _image;
        protected StateType _state = StateType.Idle;

        protected Character(Image image)
        {
            _image = image;
            View();
            Events.OnChangeState += ChangeState;
        }
        protected virtual void View()
        {

        }
        
        public void ChangeState(TrafficLights.StateType trafficlightsState)
        {
            switch (trafficlightsState)
            {
                case TrafficLights.StateType.red:
                    _state = StateType.Idle; break;
                case TrafficLights.StateType.yellow:
                    _state = StateType.Jump; break;
                case TrafficLights.StateType.green:
                    _state = StateType.Run; break;
            }
            View();
        }
    }
}
