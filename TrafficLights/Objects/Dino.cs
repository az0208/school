using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media.Imaging;

namespace TrafficLights.Objects
{
    public class Dino : Character
    {
        public Dino(Image image) : base(image)
        {
        }
        protected override void View()
        {
            switch (_state)
            {
                case StateType.Idle:
                    _image.Source = new BitmapImage(new Uri("ms-appx:///Assets/Characters/Dino/DinoIdleRightSide.gif")); break;
                case StateType.Jump:
                    _image.Source = new BitmapImage(new Uri("ms-appx:///Assets/Characters/Dino/DinoJumpRightSide.gif")); break;
                case StateType.Run:
                    _image.Source = new BitmapImage(new Uri("ms-appx:///Assets/Characters/Dino/DinoRunRightSide.gif")); break;
            }
        }
    }
}