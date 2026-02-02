using Dota2Helper.WinFormApp.Models;

namespace Dota2Helper.WinFormApp.InputControllers
{
    public class TimerGameTimeController : ITimerInputController
    {
        private readonly GameTimeEventModel _model;

        public TimerGameTimeController(GameTimeEventModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model)); 
        }

        public void OnTimer()
        {
            _model.OnTimer();
        }
    }
}
