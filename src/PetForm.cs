using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MikanWindows;

internal sealed class PetForm : Form
{
    private readonly Bitmap _atlas;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 60 };
    private readonly Random _random = new();
    private readonly PetSettings _settings;
    private readonly NotifyIcon _trayIcon;

    private PetState _state = PetState.Idle;
    private int _frameIndex;
    private int? _idleBlinkStep;
    private int? _lookIndex;
    private bool _pressed;
    private bool _isDragging;
    private Point _pressScreen;
    private Point _windowOrigin;
    private Point _lastDragScreen;
    private DateTime _lastDragMotionAt = DateTime.MinValue;
    private DateTime _lastPointerMoveAt = DateTime.MinValue;
    private DateTime _nextFrameAt = DateTime.UtcNow;
    private DateTime _nextIdleBlinkAt;
    private DateTime _nextAutoActionAt;
    private DateTime? _temporaryStateUntil;

    public PetForm(Bitmap atlas, PetSettings settings)
    {
        _atlas = atlas;
        _settings = settings;
        _nextIdleBlinkAt = NextBlinkTime();
        _nextAutoActionAt = DateTime.UtcNow.AddSeconds(_random.Next(10, 19));

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = Color.Fuchsia;
        TransparencyKey = Color.Fuchsia;
        ClientSize = new Size(300, 325);
        StartPosition = FormStartPosition.Manual;
        Location = RestoreLocation();

        _trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Mikan",
            Visible = true,
            ContextMenuStrip = BuildTrayMenu(),
        };
        _trayIcon.DoubleClick += (_, _) => ShowPet();

        _timer.Tick += (_, _) => Advance();
        _timer.Start();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            const int WsExToolWindow = 0x00000080;
            var parameters = base.CreateParams;
            parameters.ExStyle |= WsExToolWindow;
            return parameters;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackColor);
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        e.Graphics.CompositingQuality = CompositingQuality.HighQuality;

        var source = _lookIndex is int direction ? Atlas.LookCell(direction) : Atlas.Cell(_state, _frameIndex);
        e.Graphics.DrawImage(_atlas, new Rectangle(10, 10, ClientSize.Width - 20, ClientSize.Height - 20), source, GraphicsUnit.Pixel);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_pressed)
        {
            DragPet(e.Location);
            return;
        }

        _lastPointerMoveAt = DateTime.UtcNow;
        UpdateLook(e.Location);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (!_isDragging) _lookIndex = null;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Right)
        {
            BuildPetMenu().Show(this, e.Location);
            return;
        }
        if (e.Button != MouseButtons.Left) return;

        _pressed = true;
        _isDragging = false;
        _pressScreen = PointToScreen(e.Location);
        _windowOrigin = Location;
        _lastDragScreen = _pressScreen;
        _lastDragMotionAt = DateTime.MinValue;
        Capture = true;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;

        Capture = false;
        _pressed = false;
        if (_isDragging)
        {
            _settings.Save(Location);
            EnterIdle();
        }
        else
        {
            Play(PetState.Waving, 1.8);
        }
        _isDragging = false;
        Invalidate();
    }

    private void DragPet(Point clientLocation)
    {
        var current = PointToScreen(clientLocation);
        var delta = new Point(current.X - _pressScreen.X, current.Y - _pressScreen.Y);
        if (!_isDragging && Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y) <= 3) return;

        _isDragging = true;
        Location = new Point(_windowOrigin.X + delta.X, _windowOrigin.Y + delta.Y);
        var stepX = current.X - _lastDragScreen.X;
        _lastDragScreen = current;
        _lastDragMotionAt = DateTime.UtcNow;
        _lookIndex = null;

        var runningState = Math.Abs(stepX) > 1
            ? (stepX > 0 ? PetState.RunningRight : PetState.RunningLeft)
            : _state is PetState.RunningLeft or PetState.RunningRight ? _state : PetState.RunningRight;
        if (_state != runningState || _temporaryStateUntil is not null)
        {
            _state = runningState;
            _frameIndex = 0;
            _temporaryStateUntil = null;
            _nextFrameAt = DateTime.UtcNow.AddSeconds(FrameDuration(runningState));
        }
    }

    private void Advance()
    {
        var now = DateTime.UtcNow;
        if (_temporaryStateUntil is DateTime until && now >= until)
        {
            _temporaryStateUntil = null;
            EnterIdle();
        }

        if (_isDragging && _state != PetState.Idle && (now - _lastDragMotionAt).TotalSeconds > 0.22)
        {
            EnterIdle();
        }

        if (_isDragging && _state != PetState.Idle)
        {
            AdvanceStateFrame(now);
        }
        else if (_state == PetState.Idle && _temporaryStateUntil is null && !_isDragging)
        {
            AdvanceIdle(now);
        }
        else if (_lookIndex is null)
        {
            AdvanceStateFrame(now);
        }

        if (!_isDragging && _temporaryStateUntil is null && _settings.AutoActions && now >= _nextAutoActionAt)
        {
            Play(_random.Next(2) == 0 ? PetState.Waving : PetState.Jumping, 2.2);
            _nextAutoActionAt = now.AddSeconds(_random.Next(10, 19));
        }

        if (!_isDragging && (now - _lastPointerMoveAt).TotalSeconds > 0.8) _lookIndex = null;
        Invalidate();
    }

    private void AdvanceIdle(DateTime now)
    {
        if (_idleBlinkStep is int step)
        {
            if (now < _nextFrameAt) return;
            var nextStep = step + 1;
            if (nextStep >= Atlas.IdleBlinkFrames.Length)
            {
                _idleBlinkStep = null;
                _frameIndex = 0;
                _nextIdleBlinkAt = NextBlinkTime();
                return;
            }
            _idleBlinkStep = nextStep;
            _frameIndex = Atlas.IdleBlinkFrames[nextStep];
            _nextFrameAt = now.AddSeconds(nextStep == 1 ? 0.12 : 0.18);
            return;
        }

        if (now < _nextIdleBlinkAt) return;
        _idleBlinkStep = 0;
        _frameIndex = Atlas.IdleBlinkFrames[0];
        _nextFrameAt = now.AddSeconds(0.16);
    }

    private void AdvanceStateFrame(DateTime now)
    {
        if (now < _nextFrameAt) return;
        _frameIndex = (_frameIndex + 1) % Atlas.FrameCount(_state);
        _nextFrameAt = now.AddSeconds(FrameDuration(_state));
    }

    private void UpdateLook(Point point)
    {
        if (_temporaryStateUntil is not null) return;
        var dx = point.X - ClientSize.Width / 2.0;
        var dy = point.Y - ClientSize.Height / 2.0;
        var distance = Math.Sqrt(dx * dx + dy * dy);
        _lookIndex = distance is > 80 and < 650 ? Atlas.LookDirectionIndex(dx, dy) : null;
    }

    private void Play(PetState state, double seconds)
    {
        _state = state;
        _frameIndex = 0;
        _idleBlinkStep = null;
        _lookIndex = null;
        _temporaryStateUntil = DateTime.UtcNow.AddSeconds(seconds);
        _nextFrameAt = DateTime.UtcNow.AddSeconds(FrameDuration(state));
    }

    private void EnterIdle()
    {
        _state = PetState.Idle;
        _frameIndex = 0;
        _idleBlinkStep = null;
        _nextIdleBlinkAt = NextBlinkTime();
    }

    private DateTime NextBlinkTime() => DateTime.UtcNow.AddSeconds(4.5 + _random.NextDouble() * 3.5);

    private static double FrameDuration(PetState state) => state switch
    {
        PetState.RunningLeft or PetState.RunningRight => 0.09,
        PetState.Waving => 0.17,
        PetState.Jumping => 0.14,
        _ => 0.18,
    };

    private Point RestoreLocation()
    {
        if (_settings.WindowX is int x && _settings.WindowY is int y) return new Point(x, y);
        var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 800);
        return new Point(workingArea.Right - ClientSize.Width - 32, workingArea.Bottom - ClientSize.Height - 32);
    }

    private ContextMenuStrip BuildPetMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("待机", null, (_, _) => EnterIdle());
        menu.Items.Add("挥爪", null, (_, _) => Play(PetState.Waving, 1.8));
        menu.Items.Add("跳跃", null, (_, _) => Play(PetState.Jumping, 1.4));
        menu.Items.Add(new ToolStripSeparator());
        var automatic = new ToolStripMenuItem("自动小动作") { Checked = _settings.AutoActions, CheckOnClick = true };
        automatic.CheckedChanged += (_, _) => { _settings.AutoActions = automatic.Checked; _settings.Save(Location); };
        menu.Items.Add(automatic);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出 Mikan", null, (_, _) => Close());
        return menu;
    }

    private ContextMenuStrip BuildTrayMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("显示 Mikan", null, (_, _) => ShowPet());
        menu.Items.Add("隐藏 Mikan", null, (_, _) => Hide());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出", null, (_, _) => Close());
        return menu;
    }

    private void ShowPet()
    {
        Show();
        TopMost = true;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _settings.Save(Location);
        _timer.Stop();
        _trayIcon.Dispose();
        _atlas.Dispose();
        base.OnFormClosed(e);
    }
}
