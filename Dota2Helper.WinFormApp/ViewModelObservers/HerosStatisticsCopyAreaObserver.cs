using Dota2Helper.Core;
using Dota2Helper.WinFormApp.Controls;
using Dota2Helper.WinFormApp.Models;
using Dota2Helper.WinFormApp.ui_images;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Dota2Helper.WinFormApp.ViewModelObservers
{
    public class HerosStatisticsCopyAreaObserver : IViewModelObserver
    {
        public const string ChromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";

        private readonly Dictionary<(int, int), PrimaryAttrEnum> _drawnAttr = new Dictionary<(int, int), PrimaryAttrEnum>();

        private readonly HerosStatisticsModel _model;
        private readonly Form _form;
        private readonly Panel _targetDrawPanel;
        private readonly Label _lastScreenshotCreatedAtValue;
        private readonly RichTextBox[] _heroTextBoxNames;
        private readonly Label[] _heroStatLabels;
        private readonly Label[] _heroAbilityLabels;
        private readonly Label[] _heroProTrackerLinks;
        private readonly Label[] _heroDota2Links;

        private static readonly Color MagicDamageColor = Color.FromArgb(100, 170, 255);
        private static readonly Color PhysicalDamageColor = Color.FromArgb(255, 90, 90);
        private static readonly Color PureDamageColor = Color.White;

        public HerosStatisticsCopyAreaObserver(
            HerosStatisticsModel model,
            Form form,
            Panel targetDrawPanel,
            Label lastScreenshotCreatedAtValue,
            RichTextBox[] heroTextBoxNames,
            Label[] heroStatLabels,
            Label[] heroAbilityLabels,
            Label[] heroProTrackerLinks,
            Label[] heroDota2Links)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _form = form ?? throw new ArgumentNullException(nameof(form));
            _targetDrawPanel = targetDrawPanel ?? throw new ArgumentNullException(nameof(targetDrawPanel));
            _lastScreenshotCreatedAtValue = lastScreenshotCreatedAtValue ?? throw new ArgumentNullException(nameof(lastScreenshotCreatedAtValue));
            _heroTextBoxNames = heroTextBoxNames ?? throw new ArgumentNullException(nameof(heroTextBoxNames));
            _heroStatLabels = heroStatLabels ?? throw new ArgumentNullException(nameof(heroStatLabels));
            _heroAbilityLabels = heroAbilityLabels ?? throw new ArgumentNullException(nameof(heroAbilityLabels));
            _heroProTrackerLinks = heroProTrackerLinks ?? throw new ArgumentNullException(nameof(heroProTrackerLinks));
            _heroDota2Links = heroDota2Links ?? throw new ArgumentNullException(nameof(heroDota2Links));

            for (int i = 0; i < 10; ++i)
            {
                var captured_i = i;
                _heroProTrackerLinks[i].Click += (sender, e) => { OpenProTracherLinkForHero(captured_i); };
                _heroDota2Links[i].Click += (sender, e) => { OpenDota2LinkForHero(captured_i); };
            }
        }
        public void UpdateView()
        {
            UpdateHeroesScreenshot();
            UpdateDelayTime(); 
            UpdateHeroStats();
        }

        private void UpdateDelayTime()
        {
            var delay = DateTimeOffset.UtcNow.Subtract(_model.LastScreenshotCreatedAt);

            _lastScreenshotCreatedAtValue.Text = $"-{delay.ToString(@"mm\:ss")}";
        }

        private void UpdateHeroesScreenshot()
        {
            if (!_model.CanUpdateScreenshot) return;

            _model.LastScreenshotCreatedAt = DateTimeOffset.UtcNow;

            Rectangle bounds = new Rectangle(
                0,
                44,
                590,
                640);


            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(
                        bounds.Left,
                        bounds.Top,
                        0,
                        0, bounds.Size);
                }

                using (Graphics g = _targetDrawPanel.CreateGraphics())
                {
                    g.DrawImage(bitmap,
                        new Rectangle(
                        0,
                        0,
                        250,
                        _targetDrawPanel.Height),
                        new Rectangle(
                        0,
                        0,
                        250,
                        bounds.Height),
                        GraphicsUnit.Pixel);


                    g.DrawImage(bitmap,
                        new Rectangle(
                        250,
                        0,
                        40,
                        _targetDrawPanel.Height),
                        new Rectangle(
                        330,
                        0,
                        40,
                        bounds.Height),
                        GraphicsUnit.Pixel);


                    g.DrawImage(bitmap,
                        new Rectangle(
                        290,
                        0,
                        90,
                        _targetDrawPanel.Height),
                        new Rectangle(
                        460,
                        0,
                        90,
                        bounds.Height),
                        GraphicsUnit.Pixel);
                }
            }
        }

        private void UpdateHeroStats()
        {
            for(int i = 0; i < _model.Heroes.Length; ++i)
            {
                var hero = _model.Heroes[i];

                if (hero == null)
                {
                    SetText(_heroTextBoxNames[i], "NONE");
                    DrawAttr(PrimaryAttrEnum.Unknown, _heroTextBoxNames[i].Left - 70, _heroTextBoxNames[i].Top);
                    SetText(_heroStatLabels[i], "");
                    SetAbilityText(_heroAbilityLabels[i], null);
                    continue;
                }

                SetText(_heroTextBoxNames[i], $"{hero.Name}");
                DrawAttr(hero.PrimaryAttr, _heroTextBoxNames[i].Left - 70, _heroTextBoxNames[i].Top);

                SetText(
                    _heroStatLabels[i], 
                    $"hl {hero.HealthStatus.Trunc()} ~ {hero.HealthMax.Trunc()} movsp: {hero.MovementSpeed} roles: {string.Join("", hero.GetRoleIndexes())}\n" +
                    $"at {hero.AttackDamageMax.Trunc()}  ~ {hero.AttackDamageLvl30Max.Trunc()}  range: {hero.AttackRange} speed: {hero.AttackSpeed.Trunc()}");
                SetAbilityText(_heroAbilityLabels[i], hero);
            }
        }

        private static void SetAbilityText(Label label, HeroSettings hero)
        {
            if (label is AbilityLabel abilityLabel)
            {
                abilityLabel.SetRuns(hero == null ? null : BuildAbilityRuns(hero));
                return;
            }

            label.Text = hero == null ? string.Empty : BuildAbilityText(hero);
        }

        private static string BuildAbilityText(HeroSettings hero)
        {
            return string.Concat(BuildAbilityRuns(hero).Select(run => run.Text));
        }

        private static List<AbilityTextRun> BuildAbilityRuns(HeroSettings hero)
        {
            var abilities = new[] { hero.Ability1, hero.Ability2, hero.Ability3, hero.Ability4, hero.Ability5, hero.Ultimate };
            var cells = new List<List<AbilityTextRun>>();

            for (int i = 0; i < abilities.Length; ++i)
            {
                var ability = abilities[i];
                if (ability == null) continue;

                var key = i == abilities.Length - 1 ? "ULT" : $"  {i + 1}";
                var hardControl = ability.IsHardControlAbility ? " HC" : "   ";
                var damageType = ability.DamageType ?? "none";
                var damageTypeText = FixStringLength(damageType, 4);
                var damageColor = GetDamageTypeColor(damageType);
                var abilityName = FixStringLength(ability.Name, 15);

                cells.Add(new List<AbilityTextRun>
                {
                    new AbilityTextRun(key, Color.Empty),
                    new AbilityTextRun(" ", Color.Empty),
                    new AbilityTextRun(" [", Color.Empty),
                    new AbilityTextRun(damageTypeText, damageColor),
                    new AbilityTextRun($" {FixStringLength(ability.DamageCount.ToString(), 3)}{hardControl}] ", Color.Empty),
                    new AbilityTextRun(abilityName, Color.Empty),
                });
            }

            var runs = new List<AbilityTextRun>();
            for (int i = 0; i < cells.Count; i += 2)
            {
                if (i > 0)
                {
                    runs.Add(new AbilityTextRun("\n", Color.Empty));
                }

                runs.AddRange(cells[i]);

                if (i + 1 < cells.Count)
                {
                    runs.Add(new AbilityTextRun(" | ", Color.Empty));
                    runs.AddRange(cells[i + 1]);
                }
            }

            return runs;
        }

        private static Color GetDamageTypeColor(string damageType)
        {
            switch ((damageType ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "magic":
                case "magical":
                case "magi":
                    return MagicDamageColor;
                case "physical":
                case "phys":
                    return PhysicalDamageColor;
                case "pure":
                    return PureDamageColor;
                default:
                    return Color.Empty;
            }
        }

        private static string FixStringLength(string arg, int destLength)
        {
            if (arg == null) return arg;

            if (arg.Length > destLength) arg = arg.Substring(0, destLength);

            if(arg.Length < destLength) arg = arg.PadRight(destLength, ' ');
            return arg;
        }

        private void DrawAttr(PrimaryAttrEnum primaryAttrEnum, int left, int top)
        {
            if (_drawnAttr.TryGetValue((left, top), out var prev)
                && primaryAttrEnum == prev)
            {
                return;
            }

            _drawnAttr[(left, top)] = primaryAttrEnum;

            var uiImage = UiImages.GetFor(primaryAttrEnum);

            using (Graphics g = _form.CreateGraphics())
            {
                var rect = new Rectangle(left, top, 16, 16);
                g.FillEllipse(new SolidBrush(_form.BackColor), rect);
                g.DrawImage(uiImage.Bitmap, rect);
            }
        }

        private void SetText(RichTextBox richTextBox, string newText)
        {
            if (richTextBox.Focused) return;
            if (richTextBox.Text == newText) return;
            richTextBox.Text = newText;
        }

        private void SetText(Label label, string newText)
        {
            if (label.Text == newText) return;
            label.Text = newText;
        }

        private void OpenProTracherLinkForHero(int i)
        {
            var hero = _model.Heroes[i];
            var url = hero?.GetProTrackerUrl();
            Process.Start(ChromePath, url);
        }

        private void OpenDota2LinkForHero(int i)
        {
            var hero = _model.Heroes[i];
            var url = hero?.GetDota2Url();
            Process.Start(ChromePath, url);
        }
    }
}
