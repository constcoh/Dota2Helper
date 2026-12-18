using Dota2Helper.WinFormApp.InputControllers;
using Dota2Helper.WinFormApp.Sounds;
using Dota2Helper.WinFormApp.ViewModelObservers;
using SharpHook;
using System.Diagnostics;
using System.Drawing.Imaging;

namespace Dota2Helper.WinFormApp
{
    public partial class MainForm : Form
    {
        private TaskPoolGlobalHook _hook = new TaskPoolGlobalHook();

        public MainForm()
        {
            InitializeComponent();
        }

        private void tmrScreenUpdate_Tick(object sender, EventArgs e)
        {
            ////Rectangle bounds = Screen.GetBounds(Point.Empty);
            ////using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            ////{
            ////    using (Graphics g = Graphics.FromImage(bitmap))
            ////    {
            ////        g.CopyFromScreen(Point.Empty, Point.Empty, bounds.Size);
            ////    }

            ////    using (Graphics g = pnlDisplay.CreateGraphics())
            ////    {
            ////        g.DrawImage(bitmap, Point.Empty);
            ////    }
            ////}
        }

        private void lblTop_Click(object sender, EventArgs e)
        {

        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            RootViewModel.Init();

            RootViewModel.Instance.AddRange(new List<IViewModelObserver>
            {
                new HerosStatisticsCopyAreaObserver(
                    RootViewModel.Instance.HerosStatisticsModel,
                    this,
                    pnlPlayers,
                    lblScreenDelayValue,
                    new[]
                    {
                        richTextBoxInputHero0,
                        richTextBoxInputHero1,
                        richTextBoxInputHero2,
                        richTextBoxInputHero3,
                        richTextBoxInputHero4,
                        richTextBoxInputHero5,
                        richTextBoxInputHero6,
                        richTextBoxInputHero7,
                        richTextBoxInputHero8,
                        richTextBoxInputHero9
                    },
                    new[]
                    {
                        lblHeroStat0,
                        lblHeroStat1,
                        lblHeroStat2,
                        lblHeroStat3,
                        lblHeroStat4,
                        lblHeroStat5,
                        lblHeroStat6,
                        lblHeroStat7,
                        lblHeroStat8,
                        lblHeroStat9,
                    },
                    new[]
                    {
                        lblAbilityStat0,
                        lblAbilityStat1,
                        lblAbilityStat2,
                        lblAbilityStat3,
                        lblAbilityStat4,
                        lblAbilityStat5,
                        lblAbilityStat6,
                        lblAbilityStat7,
                        lblAbilityStat8,
                        lblAbilityStat9,
                    },
                    new[]
                    {
                        lblLinkPT_0,
                        lblLinkPT_1,
                        lblLinkPT_2,
                        lblLinkPT_3,
                        lblLinkPT_4,
                        lblLinkPT_5,
                        lblLinkPT_6,
                        lblLinkPT_7,
                        lblLinkPT_8,
                        lblLinkPT_9
                    },
                    new[]
                    {
                        lblLinkD2_0,
                        lblLinkD2_1,
                        lblLinkD2_2,
                        lblLinkD2_3,
                        lblLinkD2_4,
                        lblLinkD2_5,
                        lblLinkD2_6,
                        lblLinkD2_7,
                        lblLinkD2_8,
                        lblLinkD2_9
                    }),
                new GameTimeEventModelObserver(
                    RootViewModel.Instance.GameTimeEventModel,
                    lblGameTime),
                new PlayerVolumeObserver(
                    lblVolume)
            });

            RootViewModel.Instance.AddRange(new List<IInputController>
            {
                new HerosStatisticsController(
                    RootViewModel.Instance.HerosStatisticsModel,
                    _hook),
                new KeyboardGameTimeController(
                    RootViewModel.Instance.GameTimeEventModel,
                    _hook)
            });

            RootViewModel.Instance.AddRange(new List<ITimerInputController>
            {
                new TimerGameTimeController(
                    RootViewModel.Instance.GameTimeEventModel)
            });

            await _hook.RunAsync();
        }

        private void tmrUI_Tick(object sender, EventArgs e)
        {
            RootViewModel.Instance.UpdateView();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _hook.Dispose();
            Player.Shutdown();
        }

        private void richTextBoxInputHero0_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(0, richTextBoxInputHero0.Text);
        }

        private void richTextBoxInputHero1_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(1, richTextBoxInputHero1.Text);
        }

        private void richTextBoxInputHero2_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(2, richTextBoxInputHero2.Text);
        }

        private void richTextBoxInputHero3_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(3, richTextBoxInputHero3.Text);
        }

        private void richTextBoxInputHero4_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(4, richTextBoxInputHero4.Text);
        }

        private void richTextBoxInputHero5_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(5, richTextBoxInputHero5.Text);
        }

        private void richTextBoxInputHero6_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(6, richTextBoxInputHero6.Text);
        }

        private void richTextBoxInputHero7_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(7, richTextBoxInputHero7.Text);
        }

        private void richTextBoxInputHero8_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(8, richTextBoxInputHero8.Text);
        }

        private void richTextBoxInputHero9_Leave(object sender, EventArgs e)
        {
            RootViewModel.Instance.HerosStatisticsModel.SetHero(9, richTextBoxInputHero9.Text);
        }

        private void tmrOnSecond_Tick(object sender, EventArgs e)
        {
            RootViewModel.Instance.OnTimer();
        }
    }
}
