using NAudio.Wave;
using System.Collections.Concurrent;

namespace Dota2Helper.WinFormApp.Sounds
{
    public static class Player
    {
        private static readonly string NewLotusWillBeCreatedSoon = "Sounds//New_lotus_will_be.wav";
        private static readonly string WisdomRuneWillBeActivatedSoon = "Sounds//Wisdom_Rune_will_be.wav";

        private static readonly object ThreadLock = new object();
        private static readonly ManualResetEventSlim StopSignal = new ManualResetEventSlim(false);

        private static Thread _thread;

        private static ConcurrentQueue<string> SoundsToPlay = new ConcurrentQueue<string>();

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

        public static void PlayNewLotusWillBeCreatedSoon()
        {
            SoundsToPlay.Enqueue(NewLotusWillBeCreatedSoon);
            EnsureThread();
        }

        public static void PlayWisdomRuneWillBeActivatedSoon()
        {
            SoundsToPlay.Enqueue(WisdomRuneWillBeActivatedSoon);
            EnsureThread();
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

        public static void Shutdown()
        {
            StopSignal.Set();

            Thread thread;
            lock (ThreadLock)
            {
                thread = _thread;
            }

            if (thread != null && thread.IsAlive)
            {
                thread.Join(1000);
            }
        }

        private static void EnsureThread()
        {
            lock (ThreadLock)
            {
                if (_thread != null) return;

                _thread = new Thread(PlaySound)
                {
                    IsBackground = true,
                    Name = "Dota2Helper sound player",
                };
                _thread.Start();
            }
        }

        private static void PlaySound()
        {
            while (!StopSignal.IsSet)
            {
                if (SoundsToPlay.TryDequeue(out string filePath))
                {
                    using (var audioFile = new AudioFileReader(filePath))
                    using (var waveOut = new WaveOut())
                    {
                        waveOut.Volume = Volume;
                        waveOut.Init(audioFile);
                        waveOut.Play();

                        while (waveOut.PlaybackState == PlaybackState.Playing && !StopSignal.IsSet)
                        {
                            Thread.Sleep(10);
                        }

                        if (StopSignal.IsSet)
                        {
                            waveOut.Stop();
                        }
                    }
                }

                if (StopSignal.Wait(500))
                {
                    break;
                }
            }
        }
    }
}
