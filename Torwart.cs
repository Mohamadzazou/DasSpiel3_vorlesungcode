using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static DasSpiel.Parameters;

namespace DasSpiel
{
     class Torwart : Spieler
    {

        int changeDir = 10;
        Boolean dirSwitch = false;
        Direction dir = Direction.up; 
        public Torwart(Point location, Rectangle borders) : base(location, borders) {
           
        }


        public void Bewegen()
        {
            if (changeDir  > 20){
                changeDir = 0;
                if (dirSwitch == false)
                {
                    dir = Direction.down;
                    dirSwitch = true;
                }
                else
                {
                    dir = Direction.up;
                    dirSwitch = false;
                }
            }
            base.Bewegen(dir);
            changeDir++;
        }
    }
}
