using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace CZU_AUTOMAT
{
    public class ProfileManager
    {
        private string filePath;

        public ProfileManager()
        {
            filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Profil.xml");
        }

        public void SaveProfile(GameState gameState) // save profile
        {
            try
            {
                var profile = new Profile
                {
                    Kredity = gameState.Kredity,
                    Motiv = gameState.CurrentMotiv,
                    Phd = gameState.Phd,
                    Bc = gameState.Bc,
                    Ing = gameState.Ing,
                    Motives = gameState.UnlockedMotivy,
                    Level = gameState.Level,
                    Exp = gameState.Exp,
                    Buff = gameState.Buff,
                    Music = gameState.Music,
                    CurrentMusic = gameState.CurrentMusic
                };

                XmlSerializer serializer = new XmlSerializer(typeof(Profile));
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    serializer.Serialize(stream, profile);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving profile: {ex.Message}");
            }
        }

        public GameState LoadProfile()
        {
            var gameState = new GameState();

            if (!File.Exists(filePath))
            {
                // new game - random starting credits
                Random random = new Random();
                gameState.Kredity = random.Next(10, 310);
                return gameState;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Profile));
                using (FileStream stream = new FileStream(filePath, FileMode.Open))
                {
                    Profile profile = (Profile)serializer.Deserialize(stream);

                    // load data saved data
                    gameState.Kredity = profile.Kredity;
                    gameState.CurrentMotiv = profile.Motiv;
                    gameState.Phd = profile.Phd;
                    gameState.Bc = profile.Bc;
                    gameState.Ing = profile.Ing;
                    gameState.UnlockedMotivy = profile.Motives;
                    gameState.Level = profile.Level;
                    gameState.Exp = profile.Exp;
                    gameState.Buff = profile.Buff;
                    gameState.Music = profile.Music;
                    gameState.CurrentMusic = profile.CurrentMusic;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile: {ex.Message}");
            }

            return gameState;
        }

      
    }

    // serializable class for XML serialization
    [Serializable]
    public class Profile
    {
        public string Name { get; set; }
        public double Kredity { get; set; }
        public int Motiv { get; set; }
        public bool Phd { get; set; }
        public bool Bc { get; set; }
        public bool Ing { get; set; }
        public int[] Motives { get; set; }
        public int Level { get; set; }
        public double Exp { get; set; }
        public double Buff { get; set; }
        public int[] Music { get; set; }
        public int CurrentMusic { get; set; }
    }
}