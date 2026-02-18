using Dota2Helper.WinFormApp.Models;
using Dota2Helper.WinFormApp.Sounds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dota2Helper.WinFormApp.ViewModelObservers
{
    public class PlayerVolumeObserver : IViewModelObserver
    {
        private readonly Label _volumeLabel;
        public PlayerVolumeObserver(
            Label volumeLabel)
        {
            _volumeLabel = volumeLabel ?? throw new ArgumentNullException(nameof(volumeLabel));
        }

        public void UpdateView()
        {
            var newText = $"Volume: {Player.Volume.ToString("F1")}";

            if (_volumeLabel.Text != newText)
            {
                _volumeLabel.Text = newText;
            }
        }
    }
}
