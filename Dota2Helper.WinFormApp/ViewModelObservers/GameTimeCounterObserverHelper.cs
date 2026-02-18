using Dota2Helper.WinFormApp.Models;

namespace Dota2Helper.WinFormApp.ViewModelObservers
{
    public static class GameTimeCounterObserverHelper
    {
        public static Color GetLabelForeColor(
            this GameTimeEventModel.GameCounterState state)
        {
            switch (state)
            {
                case GameTimeEventModel.GameCounterState.Running:
                    return Color.LightBlue;

                case GameTimeEventModel.GameCounterState.Paused:
                    return Color.Gray;

                case GameTimeEventModel.GameCounterState.None:
                case GameTimeEventModel.GameCounterState.Stopped:
                default:
                    return Color.Gold;
            }
        }
    }
}
