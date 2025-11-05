using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static DasSpiel.Parameters;
using System.IO;
using System.Windows.Threading;

namespace DasSpiel
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Spiel spiel;
        System.Drawing.Rectangle borders;
        private TranslateTransform transformBall;
        TranslateTransform[] transformSpieler;
        DispatcherTimer timer;
        public MainWindow()
        {
            InitializeComponent();

            transformBall = new TranslateTransform();
            transformSpieler = new TranslateTransform[] { 
            new TranslateTransform(), new TranslateTransform()
            };

            int x1 = (int)(canvasSpiel.Width - (2*ballSquare.Width));
            int y1 = (int)(canvasSpiel.Height - (3*ballSquare.Height));
            borders = new System.Drawing.Rectangle( 0, 0, x1, y1);
            spiel = new Spiel(borders);
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(0.025);
            timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object sender, EventArgs e) {
            spiel.ballBewegen();
            spiel.spielerBewegen();
            updateSpiel();
        }
        private void UpButton_Click(object sender, RoutedEventArgs e) {
            spiel.SpielerDirection = Parameters.Direction.up;
            updateSpiel();
        }

        private void LeftButton_Click(object sender, RoutedEventArgs e) {
            spiel.SpielerDirection = Parameters.Direction.left;
            updateSpiel();

        }

        private void DownButton_Click(object sender, RoutedEventArgs e)
        {
            spiel.SpielerDirection = Parameters.Direction.down;
            updateSpiel();
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            spiel.SpielerDirection = Parameters.Direction.right;
            updateSpiel();
        }

        void updateSpiel()
        {
            transformBall.X = spiel.BallLocation.X;
            transformBall.Y = spiel.BallLocation.Y;
            ballSquare.RenderTransform = transformBall;


            transformSpieler[0].X = (spiel.Spieler[0].Location.X);
            transformSpieler[0].Y = (spiel.Spieler[0].Location.Y);
            forwardSquare.RenderTransform = transformSpieler[0];

            transformSpieler[1].X = (spiel.Spieler[1].Location.X);
            transformSpieler[1].Y = (spiel.Spieler[1].Location.Y);
            keepersqueer.RenderTransform = transformSpieler[1];


        }

        private void startButton_Click(object sender, RoutedEventArgs e) {
            timer.Start();
        }

        private void stopButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }
    }
}
