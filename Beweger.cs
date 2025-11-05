using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static DasSpiel.Parameters;

namespace DasSpiel
{
    class Beweger
    {
        private Point location;
        Rectangle borders;
        public Beweger() { }
        public Beweger(Point location) {
            this.location.X = location.X;
            this.location.Y = location.Y;
        }
        public Beweger(Point location, Rectangle borders) {
            this.location.X = location.X;
            this.location.Y = location.Y;
            this.borders = borders;
        }
        public Point Location { get => location; set => location = value; }
        public void Bewegen(Parameters.Direction dir)
        {
            int step = Parameters.step;

            switch (dir)
            {
                case Parameters.Direction.up:
                    if (location.Y - (step) >= borders.Top)
                        location.Y -= step;
                    break;
                case Parameters.Direction.down:
                    if (location.Y + (step) <= borders.Bottom)
                        location.Y += step;
                    break;
                case Parameters.Direction.left:
                    if (location.X - (step) >= borders.Left)
                        location.X -= step;
                    break;
                case Parameters.Direction.right:
                    if (location.X + (step) <= borders.Right)
                        location.X += step;
                    break;
                default: break;
            }
        }
    }
}
