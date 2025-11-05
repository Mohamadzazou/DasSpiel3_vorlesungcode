using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static DasSpiel.Parameters;

namespace DasSpiel
{
   abstract class Spieler : Beweger
    {
        Direction spielerDirection = Direction.right;

        public Direction SpielerDirection { get => spielerDirection; set => spielerDirection = value; }
        public Spieler(Point location, Rectangle borders) : base(location, borders) { }
        public Spieler(Point location) : base(location) { }

        public void Bewegen()
        {
            base.Bewegen(spielerDirection);
        }
    }
}
