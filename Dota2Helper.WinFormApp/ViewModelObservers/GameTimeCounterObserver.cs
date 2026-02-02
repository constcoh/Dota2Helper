using Dota2Helper.WinFormApp.Models;
using Dota2Helper.WinFormApp.Sounds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Dota2Helper.WinFormApp.ViewModelObservers
{
    public class GameTimeEventModelObserver : IViewModelObserver
    {
        private readonly GameTimeEventModel _model;
        private readonly Label _gameTimeLabel;
        public GameTimeEventModelObserver(
            GameTimeEventModel model,
            Label gameTimeLabel)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _gameTimeLabel = gameTimeLabel ?? throw new ArgumentNullException(nameof(gameTimeLabel));
        }

        public void UpdateView()
        {
            UpdateGameTimeLabel();
            SignMapEvents();
        }

        private void UpdateGameTimeLabel()
        {
            var minutes = (int)(_model.GameTimeInSeconds / 60);
            var minutesText = minutes < 10 ? $"0{minutes}" : minutes.ToString();
            var seconds = Math.Abs((int)(_model.GameTimeInSeconds % 60));
            var secondsTest = seconds < 10 ? $"0{seconds}" : seconds.ToString();

            _gameTimeLabel.Text = minutesText + ":" + secondsTest;

            _gameTimeLabel.ForeColor = _model.State.GetLabelForeColor();
        }

        private void SignMapEvents()
        {
            var mapEvents = _model.GetNewGameTimeEvents();

            foreach (var @event in mapEvents)
            {
                switch (@event)
                {
                    case GameTimeEventModel.GameTimeEvent.NewLotusWillBeCreatedSoon:
                        Player.PlayNewLotusWillBeCreatedSoon();
                        break;
                    case GameTimeEventModel.GameTimeEvent.WisdomRuneWillBeActivatedSoon:
                        Player.PlayWisdomRuneWillBeActivatedSoon();
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
