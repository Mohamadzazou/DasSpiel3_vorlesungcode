using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static DasSpiel.Parameters;

namespace DasSpiel
{
    class Spiel
    {

        
        Rectangle borders;
        Ball ball;
        Point ballLocation;

        Stuermer stuermaer;
        private List<Spieler> spieler;  
        public List<Spieler> Spieler { get => spieler; set
            {

            }
}






        public Point BallLocation { get => ball.Location; set => ball.Location = value; }
        
        private Stuermer stuermer;
        private Point spielerLocation;
        public Point SpielerLocation { get { return stuermer.Location; } }
        public Direction SpielerDirection { get => spieler[0].SpielerDirection; set { spieler[0].SpielerDirection = value; } }  // Statt Stuermer . spieler 0


        public Spiel(Rectangle borders)
        {
            this.borders = borders;
            ballLocation = new Point(0, 0); //Hier eine beliebige Position der Ball setzen
            ball = new Ball(ballLocation, this.borders);

            spielerLocation = new Point(350, 300);
            // stuermer = new Stuermer(spielerLocation, this.borders);
            spieler = new List<Spieler> ();
            spieler.Add (new Stuermer(new Point (350,300) , borders));
            spieler.Add(new Torwart(new Point(25, 300), borders));
        }
        public void ballBewegen() { 
            ball.Bewegen(); 
        }
        public void spielerBewegen() {
            foreach (Spieler sp in spieler)
            {
                if ( sp is Stuermer)
                {
                    Stuermer st = sp as Stuermer;
                    st.Bewegen();
                }
                else if (sp is Torwart)
                {
                    Torwart tor = sp as Torwart;
                    tor.Bewegen();
                }
            }
            
        }
    }
}
