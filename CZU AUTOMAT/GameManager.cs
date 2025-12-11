using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CZU_AUTOMAT
{
    public class GameManager
    {
        private Form1 mainForm;
        private GameState gameState;
        // managers
        private AudioManager audioManager;
        private ProfileManager profileManager;
        private SlotMachine slotMachine;
        private Discord discordManager;
        private UIManager uiManager;
        private MotivManager MotivManager;
        //timers
        private Timer spinTimer = new Timer();
        private Timer autosave = new Timer();
        private Timer incomeTimer = new Timer();
        private int spinDuration;

        private Control[] allControls;

        public GameManager(Form1 form, Control[] controls)
        {
            mainForm = form;
            allControls = controls;
            InitializeManagers();
           
        }

        private void InitializeManagers()
        {
            profileManager = new ProfileManager();
            gameState = profileManager.LoadProfile();
            audioManager = new AudioManager();
            slotMachine = new SlotMachine();
            uiManager = new UIManager();
            MotivManager = new MotivManager();
            discordManager = new Discord();
            discordManager.Initialize();
        }



        public void InitializeGame()
        {
            SetupTimers();
            LoadGameState();
        }

        private void SetupTimers()
        {
            spinTimer.Interval = 100;
            spinTimer.Tick += SpinTimer_Tick;

            autosave.Interval = 1000;
            autosave.Tick += Autosave_Tick;
            autosave.Start();

            incomeTimer.Interval = 60000;
            incomeTimer.Tick += IncomeTimer_Tick;
            incomeTimer.Start();
        }

        private void LoadGameState()
        {
            UpdateUI();
            ApplyTheme();
            UnlockUIElements();
            UpdateCornerText("", "");
            audioManager.PlayBackgroundMusic(gameState);
        }

        public void PlaceBet(int betAmount)
        {
            if (!gameState.CanAfford(betAmount))
            {
                return;
            }
            UpdateCornerText("","-"+betAmount);
            audioManager.PlaySpinSound();
            gameState.CurrentBet = betAmount;
            gameState.SpendKredity(betAmount);

            UpdateUI();
            SetBettingButtonsEnabled(false);

            spinDuration = 20;
            spinTimer.Start();
        }

    

        public void BuyTitle(string titleType, int cost)
        {
           
            if (MotivManager.UnlockTitle(gameState, titleType, cost))
            {
            
                ApplyTheme();
                UnlockUIElements();
                UpdateUI();
                profileManager.SaveProfile(gameState);
                UpdateCornerText("","-"+cost);
            }
        
        }
        public void SwitchOrBuyMusic(int musicIndex, int cost)
        {
           

            if (gameState.Music[musicIndex-1]==1) // if music owned
            {
                // already owned 
                gameState.CurrentMusic = musicIndex-1; // select different music to play
                audioManager.PlayBackgroundMusic(gameState); //play music
                profileManager.SaveProfile(gameState);
            }
            else if (gameState.CanAfford(cost)) //if can afford
            {
                // purchase, unlock, select, play, update label, save
                gameState.SpendKredity(cost);
                gameState.Music[musicIndex - 1] = 1;

                UpdateCornerText("", "-" + cost);
                gameState.CurrentMusic = musicIndex-1;
                audioManager.PlayBackgroundMusic(gameState);
                UnlockUIElements();
                UpdateUI();
                profileManager.SaveProfile(gameState);
            }
          
        }

    

        public void BuyExp(int cost)// buy exp
        {
            if (gameState.CanAfford(cost))
            {
                gameState.SpendKredity(cost);
                UpdateCornerText("", "-" + cost);

                gameState.AddExp(cost);
                UpdateUI();
                profileManager.SaveProfile(gameState);
            }
            else
            {
                MessageBox.Show("Nemáte dostatek Kreditů");
            }
        }

        public void Shutdown()
        {
            discordManager.Shutdown();
            audioManager.StopMusic();
            profileManager.SaveProfile(gameState);
        }

        public void UpdateUI() 
        {
            Label balanceLabel = FindControl<Label>("kredity_label");
            Label levelLabel = FindControl<Label>("level_label");
            uiManager.UpdateUI(balanceLabel, levelLabel, gameState);
        }

        private void ApplyTheme()
        {
            uiManager.ApplyTheme(mainForm, gameState.CurrentMotiv, allControls);
        }

        private void UnlockUIElements()
        {
            uiManager.UnlockUIElements(gameState, allControls);
        }

        public void UpdateCornerText(string topText, string bottomText)// shows current kredit earning and spending
        {
            Label corner1 = FindControl<Label>("kredity_corner1");
            Label corner2 = FindControl<Label>("kredity_corner2");

            if (corner1 != null) corner1.Text = topText;
            if (corner2 != null) corner2.Text = bottomText;
        }
        public void SwitchOrBuyTheme(int themeIndex, int cost)
        {
            if (gameState.UnlockedMotivy[themeIndex] == 1) 
            {
                gameState.CurrentMotiv = themeIndex;
                ApplyTheme();
                UnlockUIElements();
                UpdateUI();
                profileManager.SaveProfile(gameState);

            }
            else
            {     
                if (MotivManager.PurchaseMotiv(gameState, themeIndex, cost))
                {
                    gameState.CurrentMotiv = themeIndex;
                    UpdateCornerText("", "-" + cost);
                    ApplyTheme();
                    UnlockUIElements();
                    UpdateUI();
                    profileManager.SaveProfile(gameState);
                }
            }
               

        }
        private void SetBettingButtonsEnabled(bool enabled)//enables betting buttons
        {
            foreach (Control control in allControls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text.StartsWith("Toč"))
                    {
                        button.Enabled = enabled;
                    }
                }
            }
        }



        private void SpinTimer_Tick(object sender, EventArgs e)
        {
 
            PictureBox reel1 = FindControl<PictureBox>("fakulta_pictureBox1");
            PictureBox reel2 = FindControl<PictureBox>("fakulta_pictureBox2");
            PictureBox reel3 = FindControl<PictureBox>("fakulta_pictureBox3");

            if (reel1 != null && reel2 != null && reel3 != null)
            {
                slotMachine.AnimateSpin(reel1, reel2, reel3);
            }

            spinDuration--;
            if (spinDuration <= 0)
            {
                spinTimer.Stop();
                ProcessSpinResult();
            }
        }

        private void ProcessSpinResult()//plays sound, adds earned kredits and exp, saves
        {
            PictureBox reel1 = FindControl<PictureBox>("fakulta_pictureBox1");
            PictureBox reel2 = FindControl<PictureBox>("fakulta_pictureBox2");
            PictureBox reel3 = FindControl<PictureBox>("fakulta_pictureBox3");

          
                var spinResult = slotMachine.CalculateSpinResult(
                    gameState.CurrentBet,
                    gameState.Buff,
                    reel1.Image,
                    reel2.Image,
                    reel3.Image);

                if (spinResult.IsWin)
                {
                    audioManager.PlayWinSound();
                    gameState.AddKredity(spinResult.WinAmount);
                    gameState.AddExp(spinResult.WinAmount);
                    UpdateCornerText("+" + Math.Round(spinResult.WinAmount, 2) + "!", "");
                }
               
            

            SetBettingButtonsEnabled(true);
            UpdateUI();
            profileManager.SaveProfile(gameState);
        }

        private T FindControl<T>(string name) where T : Control
        {
            foreach (Control control in allControls)
            {
                if (control.Name == name && control is T)
                {
                    return (T)control;
                }
            }
            return null;
        }

        private void Autosave_Tick(object sender, EventArgs e)
        {
            discordManager.UpdatePresence(gameState, audioManager.CurrentMusicName);
            UpdateUI();
            UnlockUIElements();
            profileManager.SaveProfile(gameState);
            gameState.TryLevelUp();
        }

        private void IncomeTimer_Tick(object sender, EventArgs e)//passive income, just in case the player runs out of kredits
        {
            int income = CalculatePassiveIncome();
            if (income > 0)
            {
                gameState.AddKredity(income);
                UpdateUI();
            }
        }

        private int CalculatePassiveIncome()// if won and how much
        {
            int income = 0;

            for (int i = 0; i < gameState.UnlockedMotivy.Length; i++)
            {
                if (gameState.UnlockedMotivy[i] == 1)
                {
                    income++;
                    gameState.AddExp(1);
                }
            }

            if (gameState.Bc)
            {
                income += 5;
                gameState.AddExp(5);
            }
            if (gameState.Ing)
            {
                income += 10;
                gameState.AddExp(10);
            }
            if (gameState.Phd)
            {
                income += 15;
                gameState.AddExp(15);
            }

            return income;
        }
    }
}