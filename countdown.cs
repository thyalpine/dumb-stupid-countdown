using System;
using System.Drawing;
using System.Windows.Forms;

public partial class CountdownForm : Form
{
    private Label countdownLabel;
    private Timer timer;
    private DateTime targetDate = new DateTime(2031, 6, 1);

    public CountdownForm()
    {
        InitializeComponent();
        SetupUI();
        SetupTimer();
    }

    private void InitializeComponent()
    {
    }

    private void SetupUI()
    {
        this.Text = "Countdown to June 1st, 2031";
        this.Width = 400;
        this.Height = 200;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.Black;

        countdownLabel = new Label();
        countdownLabel.AutoSize = false;
        countdownLabel.TextAlign = ContentAlignment.MiddleCenter;
        countdownLabel.Dock = DockStyle.Fill;
        countdownLabel.Font = new Font("Arial", 28, FontStyle.Bold);
        countdownLabel.ForeColor = Color.Lime;

        this.Controls.Add(countdownLabel);
    }

    private void SetupTimer()
    {
        timer = new Timer();
        timer.Interval = 1000;
        timer.Tick += Timer_Tick;
        timer.Start();
        UpdateCountdown();
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        UpdateCountdown();
    }

    private void UpdateCountdown()
    {
        TimeSpan timeLeft = targetDate - DateTime.Now;

        if (timeLeft.TotalSeconds <= 0)
        {
            countdownLabel.Text = "boom yeah its time";
            countdownLabel.Font = new Font("Arial", 32, FontStyle.Bold);
            countdownLabel.ForeColor = Color.Red;
            timer.Stop();
        }
        else
        {
            countdownLabel.Text = string.Format("{0}d {1}h {2}m {3}s",
                timeLeft.Days, timeLeft.Hours, timeLeft.Minutes, timeLeft.Seconds);
        }
    }
}

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new CountdownForm());
    }
}
