using NAudio.Wave;
using System.Collections.Concurrent;

namespace Dota2Helper.WinFormApp.Sounds
{
    public static class Player
    {
        private static readonly string NewLotusWillBeCreatedSoon = "Sounds//New_lotus_will_be.wav";
        private static readonly string WisdomRuneWillBeActivatedSoon = "Sounds//Wisdom_Rune_will_be.wav";

        private static readonly Thread Thread;

        private static ConcurrentQueue<string> SoundsToPlay;

        static Player()
        {
            SoundsToPlay = new ConcurrentQueue<string>();

            Thread = new Thread(new ThreadStart(PlaySound), 1024);
            Thread.Start();
        }

        public static void PlayNewLotusWillBeCreatedSoon()
        {
            SoundsToPlay.Enqueue(NewLotusWillBeCreatedSoon);
        }

        public static void PlayWisdomRuneWillBeActivatedSoon()
        {
            SoundsToPlay.Enqueue(WisdomRuneWillBeActivatedSoon);
        }

        private static void PlaySound()
        {
            while(true)
            {
                if (SoundsToPlay.TryDequeue(out string filePath))
                {
                    var waveOut = new WaveOut();
                    var audioFile = new AudioFileReader(filePath);
                    waveOut.Volume = 0.5f;
                    waveOut.Init(audioFile);
                    waveOut.Play();

                    while (waveOut.PlaybackState == PlaybackState.Playing)
                    {
                        Thread.Sleep(10);
                    }
                }

                Thread.Sleep(500);
            }
        }
    }
}
