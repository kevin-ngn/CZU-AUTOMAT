using System;
using System.Drawing;
using System.Windows.Forms;

namespace CZU_AUTOMAT
{
    public partial class Form1 : Form
    {
        private GameManager gameManager;

        public Form1()
        {
            InitializeComponent();

            Control[] allControls = new Control[]
            {
                toč_1_button, toč_5_button, toč_10_button, toč_25_button, toč_50_button, toč_100_button,
                toč_500_button, toč_1000_button, toč_10000_button, toč_100000_button, toč_1000000_button, toč_10000000_button,
                kredity_label, kredity_corner2, kredity_corner1, motivy_label, label6, tituly_button, level_label,
                pef_button, fappz_button, tf_button, fžp_button, fld_button, ftz_button,
                bc_button, ing_button, phd_button,
                music_button, music_button2, music_button3,
                pozadní_hudba_label, exp_button, fakulta_pictureBox1, fakulta_pictureBox2, fakulta_pictureBox3
            };

            gameManager = new GameManager(this, allControls);
            gameManager.InitializeGame();
        }

        // betting buttons
        private void toč_1_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(1); }
        private void toč_5_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(5); }
        private void toč_10_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(10); }
        private void toč_25_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(25); }
        private void toč_50_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(50); }
        private void toč_100_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(100); }
        private void toč_500_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(500); }
        private void toč_1000_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(1000); }
        private void toč_10000_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(10000); }
        private void toč_100000_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(100000); }
        private void toč_1000000_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(1000000); }
        private void toč_10000000_button_Click(object sender, EventArgs e) { gameManager.PlaceBet(10000000); }

        // theme buttons
        private void pef_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(1, 50); }
      
        private void fappz_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(2, 50); }
        private void tf_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(3, 50); }
        private void fžp_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(4, 50); }
        private void fld_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(5, 50); }
        private void ftz_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(6, 50); }
        private void motivy_label_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyTheme(0,0); }

        // title buttons
        private void bc_button_Click(object sender, EventArgs e) { gameManager.BuyTitle("Bc", 180); }
        private void ing_button_Click(object sender, EventArgs e) { gameManager.BuyTitle("Ing", 300); }
        private void phd_button_Click(object sender, EventArgs e) { gameManager.BuyTitle("Phd", 500); }

        // music buttons
        private void music_button_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyMusic(1,0); }
        private void music_button2_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyMusic(2,10); }
        private void music_button3_Click(object sender, EventArgs e) { gameManager.SwitchOrBuyMusic(3,10); }

        // exp purchase
        private void exp_button_Click(object sender, EventArgs e) { gameManager.BuyExp(100000000); }

        // form closing
        private void da_FormClosing(object sender, FormClosingEventArgs e) { gameManager.Shutdown(); }

       

     

    }
}