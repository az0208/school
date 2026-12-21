using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Shapes;

namespace TrafficLights.Objects
{
    public class TrafficLights
    {
        public enum StateType
        {
            red, yellow, green
        }
        public enum ModeType
        {
            automatic, manual
        }
        private Ellipse _red;
        private Ellipse _yellow;
        private Ellipse _green;

        private StateType _state = StateType.red;
        private ModeType _mode = ModeType.manual;

        public ModeType Mode => _mode;

        private DispatcherTimer _ChangeStateAutoTimer;

        public TrafficLights(Ellipse red, Ellipse yellow, Ellipse green)
        {
            _red = red;
            _yellow = yellow;
            _green = green;

            _ChangeStateAutoTimer = new DispatcherTimer();
            _ChangeStateAutoTimer.Stop();
            _ChangeStateAutoTimer.Interval = TimeSpan.FromSeconds(2);
            _ChangeStateAutoTimer.Tick += _ChangeStateAutoTimer_Tick;
        }

        public void StartAuto()
        {
            _mode = ModeType.automatic;
            _ChangeStateAutoTimer.Start();
        } 

        public void StopAuto()
        {
            _mode = ModeType.manual;
            _ChangeStateAutoTimer.Stop();
        }

        private void _ChangeStateAutoTimer_Tick(object sender, object e)
        {
            ChangeState();
        }

        private void View()
        {
            switch (_state)
            {
                case StateType.red:
                    _red.Fill = new SolidColorBrush(Colors.Red);
                    _yellow.Fill = new SolidColorBrush(Colors.Black);
                    _green.Fill = new SolidColorBrush(Colors.Black);
                    break;
                case StateType.yellow:
                    _red.Fill = new SolidColorBrush(Colors.Black);
                    _yellow.Fill = new SolidColorBrush(Colors.Yellow);
                    _green.Fill = new SolidColorBrush(Colors.Black);
                    break;
                case StateType.green:
                    _red.Fill = new SolidColorBrush(Colors.Black);
                    _yellow.Fill = new SolidColorBrush(Colors.Black);
                    _green.Fill = new SolidColorBrush(Colors.Green);
                    break;
            }
        }

        public void ChangeState()
        {
            switch (_state)
            {
                case StateType.red: _state = StateType.yellow; break;
                case StateType.yellow: _state = StateType.green; break;
                case StateType.green: _state = StateType.red; break;
            }
            View();
            Events.OnChangeState?.Invoke(_state);
        }
    }
}