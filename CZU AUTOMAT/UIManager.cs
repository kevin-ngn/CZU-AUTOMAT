using System;
using System.Drawing;
using System.Windows.Forms;

namespace CZU_AUTOMAT
{
    public class UIManager
    {
      
        public void UpdateUI(Label balanceLabel, Label levelLabel, GameState gameState)
        {
            if (balanceLabel != null)
                balanceLabel.Text = "Kredity: " + Math.Round(gameState.Kredity, 2).ToString();

            if (levelLabel != null)
                levelLabel.Text = "Level: " + gameState.Level + " | Exp: " + Math.Round(gameState.Exp, 2) + "/" + gameState.GetExpRequired();
        }

       

        public void ApplyTheme(Form form, int motiv, Control[] controlsToColor)
        {


            form.BackgroundImage = GetBackgroundImage(motiv);
            ApplyColorToControls(controlsToColor, GetThemeColor(motiv));
        }

        public void UnlockUIElements(GameState gameState, Control[] allControls)
        {
            foreach (Control control in allControls)
            {
                if (control is Button button)
                {
                    // theme buttons - remove prices
                    switch (button.Name)
                    {
                        case "pef_button": if (gameState.UnlockedMotivy[1] == 1) button.Text = "PEF"; break;
                        case "fappz_button": if (gameState.UnlockedMotivy[2] == 1) button.Text = "FAPPZ"; break;
                        case "tf_button": if (gameState.UnlockedMotivy[3] == 1) button.Text = "TF"; break;
                        case "fžp_button": if (gameState.UnlockedMotivy[4] == 1) button.Text = "FŽP"; break;
                        case "fld_button": if (gameState.UnlockedMotivy[5] == 1) button.Text = "FLD"; break;
                        case "ftz_button": if (gameState.UnlockedMotivy[6] == 1) button.Text = "FTZ"; break;

                        // title buttons - remove prices
                        case "bc_button": if (gameState.Bc) button.Text = "Bc"; break;
                        case "ing_button": if (gameState.Ing) button.Text = "Ing"; break;
                        case "phd_button": if (gameState.Phd) button.Text = "Phd"; break;

                        // music buttons - remove prices
                        case "music_button2": if (gameState.Music[1] == 1) button.Text = "Casual Bongos"; break;
                        case "music_button3": if (gameState.Music[2]==1) button.Text = "Funtime Flute"; break;
                    }

                    // show betting buttons based on titles
                    if (gameState.Bc && (button.Name == "toč_25_button" || button.Name == "toč_50_button" || button.Name == "toč_100_button"))
                        button.Visible = true;
                    else if (gameState.Ing && (button.Name == "toč_500_button" || button.Name == "toč_1000_button" || button.Name == "toč_10000_button"))
                        button.Visible = true;
                    else if (gameState.Phd && (button.Name == "toč_100000_button" || button.Name == "toč_1000000_button" || button.Name == "toč_10000000_button" || button.Name == "exp_button"))
                        button.Visible = true;
                }
            }
        }

        private Color GetThemeColor(int motiv) // returns color code
        {
            switch (motiv)
            {
                case 0: return Color.FromArgb(255, 115, 190, 70);
                case 1: return Color.FromArgb(255, 200, 12, 15);
                case 2: return Color.FromArgb(255, 247, 160, 0);
                case 3: return Color.FromArgb(255, 65, 60, 145);
                case 4: return Color.FromArgb(255, 0, 170, 160);
                case 5: return Color.FromArgb(255, 40, 155, 55);
                case 6: return Color.FromArgb(255, 235, 100, 8);
                default: return Color.FromArgb(255, 115, 190, 70);
            }
        }

        private Image GetBackgroundImage(int motiv)
        {
            switch (motiv)
            {
                case 0: return Properties.Resources.areal_czu;
                case 1: return Properties.Resources.B_PEF;
                case 2: return Properties.Resources.B_FAPPZ;
                case 3: return Properties.Resources.B_TF;
                case 4: return Properties.Resources.B_FZP;
                case 5: return Properties.Resources.B_FLD;
                case 6: return Properties.Resources.B_FTZ;
                default: return Properties.Resources.areal_czu;
            }
        }

        private void ApplyColorToControls(Control[] controls, Color color) // apply color to labels and buttons in Contro[]
        {
            foreach (Control control in controls)
            {
                if (control != null)
                    control.BackColor = color;
            }
        }
    }
}