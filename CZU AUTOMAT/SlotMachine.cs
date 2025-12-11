using System;
using System.Drawing;
using System.Windows.Forms;

namespace CZU_AUTOMAT
{
    public class SlotMachine
    {
        private Random random = new Random();
        private Image[] symbolImages;
            public SlotMachine()
        {
            symbolImages = new Image[]
            {
                Properties.Resources.iFTZ,
                Properties.Resources.iFLD,
                Properties.Resources.iFZP,
                Properties.Resources.iTF,
                Properties.Resources.iFAPPZ,
                Properties.Resources.iPEF
            };
        }

    

        public void AnimateSpin(PictureBox reel1, PictureBox reel2, PictureBox reel3)
        {
            reel1.Image = symbolImages[random.Next(symbolImages.Length)];
            reel2.Image = symbolImages[random.Next(symbolImages.Length)];
            reel3.Image = symbolImages[random.Next(symbolImages.Length)];
        }

        public SpinResult CalculateSpinResult(double betAmount, double buffMultiplier, Image reel1, Image reel2, Image reel3)
        {
            int multiplier = 0;

            if (reel1 == reel2 && reel2 == reel3)
            {
                multiplier = 5;
            }
            else if (reel1 == reel2 || reel2 == reel3)
            {
                multiplier = 3;
            }
            else if (reel1 == reel3)
            {
                multiplier = 2;
            }

            double winAmount = 0;
            if (multiplier > 0)
            {
                winAmount = multiplier * betAmount * buffMultiplier;
            }

            return new SpinResult
            {
                IsWin = multiplier > 0,
                WinAmount = winAmount,
                Multiplier = multiplier
            };
        }
    }

    public class SpinResult
    {
        public bool IsWin { get; set; }
        public double WinAmount { get; set; }
        public int Multiplier { get; set; }
    }
}