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

        private static float _volume = 1.0f;
        private static object _lockVolume = new object();

        public static float Volume
        { 
            get
            {
                var res = _volume;
                lock (_lockVolume)
                {
                    res = _volume;
                }

                return res;
            }
        }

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

        public static void IncVolume()
        {
            lock (_lockVolume)
            {
                if (_volume < 1.0f) _volume += 0.1f;
            }
        }

        public static void DecVolume()
        {
            lock (_lockVolume)
            {
                if (_volume > 0.1f) _volume -= 0.1f;
            }
        }

        private static void PlaySound()
        {
            while(true)
            {
                if (SoundsToPlay.TryDequeue(out string filePath))
                {
                    var waveOut = new WaveOut();
                    var audioFile = new AudioFileReader(filePath);
                    waveOut.Volume = Volume;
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
