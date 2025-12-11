using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CZU_AUTOMAT
{
    [Serializable]
    public class GameState
    {
        private GameManager gameManager;

        // main variables
        public double Kredity { get; set; }
        public double Exp { get; set; }
        public int Level { get; set; }
        public double Buff { get; set; }

        // themes
        public int CurrentMotiv { get; set; }
        public int[] UnlockedMotivy { get; set; }

        // titles
        public bool Bc { get; set; }
        public bool Ing { get; set; }
        public bool Phd { get; set; }

        // music 
        public int[] Music { get; set; }
        public int CurrentMusic { get; set; }

        // current bet
        public int CurrentBet { get; set; }

        public GameState()
        {
            // initialize with default values
            UnlockedMotivy = new int[] { 1, 0, 0, 0, 0, 0, 0 }; // First theme unlocked by default
            Music = new int[] { 1, 0, 0 };
            CurrentMotiv = 0;
            Level = 1;
            Buff = 1.0;
        }
        // exp scaling
        public int GetExpRequired()
        {
            return 100 * Level * Level;
        }
        //if can buy ccheck
        public bool CanAfford(double amount)
        {
            if (Kredity >= amount)
            {
                return true;
            }
            else
            {
                MessageBox.Show("Nemáte dostatek Kreditů!");
                return false;
            }
        }
        // add kretidy
        public void AddKredity(double amount)
        {
            Kredity += amount;
        }


        public void SpendKredity(double amount)
        {
            Kredity -= amount;
        }

        public void AddExp(double amount)
        {
            Exp += amount;
        }
        // check if enough exp
        public bool TryLevelUp()
        {
            if (Exp >= GetExpRequired())
            {
                LevelUp();
                return true;
            }
            return false;
        }

        private void LevelUp()
        {
            Exp -= GetExpRequired();
            Level++;
            Buff += 0.01; // 1% buff per level
        }

        public bool UnlockMotiv(int motivIndex, int cost = 50)
        {
        ;

            if (UnlockedMotivy[motivIndex] == 1)
            {
                // already unlocked, just switch to it
                CurrentMotiv = motivIndex;
                return true;
            }

            if (CanAfford(cost)) //buy
            {
                SpendKredity(cost);
                UnlockedMotivy[motivIndex] = 1;
                CurrentMotiv = motivIndex;
                Buff += 0.05; // 5% buff for unlocking theme
                gameManager.UpdateCornerText("", "-" + cost);

                return true;
            }

            return false;
        }
    }
}