namespace Dota2Helper.WinFormApp.Models
{
    public class GameTimeEventModel
    {
        private const int ManualTimeDeltaInSeconds = 10;
        private List<KeyValuePair<int, GameTimeEvent>> _remainedGameEvents;

        private List<GameTimeEvent> _events { get; set; } = new List<GameTimeEvent>();

        public GameTimeEventModel()
        {
        }

        public int GameTimeInSeconds { get; private set; } = 0;

        public GameCounterState State { get; private set; } = GameCounterState.None;

        public void Start()
        {
            Flush();
            State = GameCounterState.Running;
        }

        public void OnTimer()
        {
            if (State != GameCounterState.Running) return;

            ++GameTimeInSeconds;

            var eventsToRaise = _remainedGameEvents
                .Where(x => x.Key <= GameTimeInSeconds)
                .ToList();

            eventsToRaise.ForEach(x => {
                _events.Add(x.Value);
                _remainedGameEvents.Remove(x);
            });
        }

        public IEnumerable<GameTimeEvent> GetNewGameTimeEvents()
        {
            var result = _events.ToArray();
            _events.Clear();
            return result;
        }

        public void Pause()
        {
            var state = State;
            switch (state)
            {
                case GameCounterState.Running:
                    State = GameCounterState.Paused; 
                    break;
                case GameCounterState.Paused:
                    State = GameCounterState.Running;
                    break;
                default:
                    break;  
            }

        }

        public void Stop()
        {
            State = GameCounterState.Stopped;
        }

        public void Plus()
        {
            if (CanChangeTimeMaually())
            {
                GameTimeInSeconds += ManualTimeDeltaInSeconds;
            }
        }

        public void Minus()
        {
            if (CanChangeTimeMaually())
            {
                GameTimeInSeconds -= ManualTimeDeltaInSeconds;
            }
        }

        private bool CanChangeTimeMaually()
        {
            return State == GameCounterState.Running
                || State == GameCounterState.Paused;
        }

        private void Flush()
        {
            GameTimeInSeconds = -30;
            _events = new List<GameTimeEvent>();
            ReinitializeRemainedEvents();
        }

        public enum GameCounterState
        {
            None,
            Running,
            Stopped,
            Paused
        }

        public enum GameTimeEvent
        {
            WisdomRuneWillBeActivatedSoon,
            NewLotusWillBeCreatedSoon
        }

        private void ReinitializeRemainedEvents()
        {
            var GetSecondsWithDelay = (int minutes) => (60 * minutes - 15);

            _remainedGameEvents = new List<KeyValuePair<int, GameTimeEvent>>()
            {
                new (GetSecondsWithDelay(3), GameTimeEvent.NewLotusWillBeCreatedSoon),
                new (GetSecondsWithDelay(6), GameTimeEvent.NewLotusWillBeCreatedSoon),
                new (GetSecondsWithDelay(9), GameTimeEvent.NewLotusWillBeCreatedSoon),
                new (GetSecondsWithDelay(12), GameTimeEvent.NewLotusWillBeCreatedSoon),
                new (GetSecondsWithDelay(15), GameTimeEvent.NewLotusWillBeCreatedSoon),
                new (GetSecondsWithDelay(18), GameTimeEvent.NewLotusWillBeCreatedSoon),

                new (GetSecondsWithDelay(7), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(14), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(21), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(28), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(35), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(42), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(49), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(56), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(63), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(70), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(77), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(84), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(91), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(98), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(105), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(112), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(119), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(126), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(133), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
                new (GetSecondsWithDelay(140), GameTimeEvent.WisdomRuneWillBeActivatedSoon),
            };
        }
    }
}