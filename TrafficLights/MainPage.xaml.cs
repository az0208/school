using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using TrafficLights.Objects;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using static TrafficLights.Objects.TrafficLights;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace TrafficLights
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private TrafficLights.Objects.TrafficLights _trafficlights;
        private Character _dino;
        private Character _robot;

        public MainPage()
        {
            this.InitializeComponent();
            _trafficlights = new TrafficLights.Objects.TrafficLights(RedLight, YellowLight, GreenLight);
            _dino = new Dino(ImgDino);
            _robot = new Robot(ImgRobot);
        }

        private void AutoButton_Click(object sender, RoutedEventArgs e)
        {
            if (_trafficlights.Mode != ModeType.automatic)
            {
                _trafficlights.StartAuto();
                AutoButton.Content = "Stop";
                ManualButton.IsEnabled = false;
            }
            else
            {
                _trafficlights.StopAuto();
                AutoButton.Content = "Auto";
                ManualButton.IsEnabled = true;
            }
        }

        private void ManualButton_Click(object sender, RoutedEventArgs e)
        {
            _trafficlights.ChangeState();
        }
    }
}