using System;
using System.IO;
using System.Media;
using WMPLib;

namespace CZU_AUTOMAT
{
    public class AudioManager
    {
        private WindowsMediaPlayer player;
        private int volume = 10;
        public string CurrentMusicName { get; private set; } = "";
        
        public void PlaySpinSound()
        {
            PlaySound(Properties.Resources.toc);
        }

        public void PlayWinSound()
        {
            PlaySound(Properties.Resources.profit);
        }

        public void PlayBackgroundMusic(GameState gameState)
        {
            switch (gameState.CurrentMusic)
            {
                case 0 when gameState.Music[0] == 1:
                    PlayMusic(Properties.Resources.Elevator, "Elevator Music");
                    break;
                case 1 when gameState.Music[1]==1:
                    PlayMusic(Properties.Resources.Casual_Bongos, "Casual Bongos");
                    break;
                case 2 when gameState.Music[2] == 1:
                    PlayMusic(Properties.Resources.Funtime_Flute, "Funtime Flute");
                    break;
                default:
                    PlayMusic(Properties.Resources.Elevator, "Elevator Music");
                    break;
            }
        }

        private void PlaySound(byte[] soundData)
        {
            using (var soundStream = new MemoryStream(soundData))
            {
                new SoundPlayer(soundStream).Play();
            }
        }

        private void PlayMusic(byte[] musicData, string musicName)
        {
            StopMusic(); // old music stop so new can play

            player = new WindowsMediaPlayer();
            string tempFilePath = Path.GetTempFileName();
            File.WriteAllBytes(tempFilePath, musicData);

            player.settings.volume = volume;
            player.URL = tempFilePath;
            player.settings.setMode("loop", true);
            player.controls.play();

            CurrentMusicName = musicName;
        }

        public void StopMusic()
        {
            if (player != null)
            {
                player.controls.stop();
                player.close();
                player = null;
            }
        }

     
    }
}