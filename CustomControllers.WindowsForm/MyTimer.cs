using System.ComponentModel;
using System.Timers;

namespace CustomControllers.WindowsForm;

[System.Drawing.ToolboxBitmap(typeof(System.Windows.Forms.Timer))]
public class MyTimer : Component
{
    private System.Timers.Timer timer = new System.Timers.Timer();
    internal ElapsedEventHandler onTimer;

    public event EventHandler Tick
    {
        add => timer.Elapsed += onTimer;
        remove => timer.Elapsed -= onTimer;
    }


    [DefaultValue(true)]
    public bool AutoReset
    {
        get => timer.AutoReset;
        set => timer.AutoReset = value;
    }

    [DefaultValue(false)]
    public bool Enabled
    {
        get => timer.Enabled;
        set => timer.Enabled = value;
    }

    [DefaultValue(100d)]
    public double Interval
    {
        get => timer.Interval;
        set => timer.Interval = value;
    }

    public void Start() => timer.Start();
    public void Stop() => timer.Stop();
}