using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media.Imaging;

namespace TrafficLights.Objects
{
    public class Robot : Character
    {
        public Robot(Image image) : base(image)
        {
        }
        protected override void View()
        {
            switch (_state)
            {
                case StateType.Idle:
                    _image.Source = new BitmapImage(new Uri("ms-appx:///Assets/Characters/Robot/RobotIdleLeftSide.gif")); break;
                case StateType.Jump:
                    _image.Source = new BitmapImage(new Uri("ms-appx:///Assets/Characters/Robot/RobotJumpLeftSide.gif")); break;
                case StateType.Run:
                    _image.Source = new BitmapImage(new Uri("ms-appx:///Assets/Characters/Robot/RobotRunLeftSide.gif")); break;
            }
        }
    }
}