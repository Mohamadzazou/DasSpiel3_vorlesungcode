using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Threading.Tasks;
using static DasSpiel.Parameters;

namespace DasSpiel
{
    class Ball : Beweger
    {
        bool changeDir = false;
        Direction dir = Direction.down;
       
        public Direction Dir { get => dir; set => dir = value; }
        public Ball(Point location, Rectangle borders) : base(location, borders)
        { }

        public void Bewegen() {
            Point locationChange = new Point(Location.X, Location.Y);

            if (changeDir == true) {
                changeDir = false;
                Random rand = new Random();
                dir = (Direction)rand.Next(1, 9);
            }
            base.Bewegen(dir);
            if ((locationChange.X == Location.X) && (locationChange.Y == Location.Y))
                changeDir = true;
        }
    }
}
