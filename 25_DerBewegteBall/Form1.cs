using Timer = System.Windows.Forms.Timer;

namespace _25_DerBewegteBall;

public partial class Form1 : Form
{
    const int FormWidth = 600;
    const int FormHeight = 600;
    const int BallSize = 15;
    const int PlankWidth = 100;
    const int PlankHeight = 20;
    const int plankSpeed = 10;
    readonly static Random random = new Random();

    int xMovingPixel = -1;
    int yMovingPixel = -1;

    Panel ball = new Panel() { BackColor = Color.Blue, Size = new Size(BallSize, BallSize) };
    Panel plank = new Panel() { BackColor = Color.Red, Size = new Size(PlankWidth, PlankHeight) };

    Timer timer = new Timer() { Interval = 10, Enabled = true };    // Enabled - startet den Timer automatisch

    public Form1()
    {
        // Designer gelöscht, weil wir UI programmatisch erstellen
        Text = "Der bewegte Ball";
        Size = new Size(FormWidth, FormHeight);

        // Ball mittig im Spielfeld positionieren - dazu ist ClienSize.Width / ClienSize.Height notwendig
        InitGame();

        // Spielobjekte der Ansicht hinzufügen
        Controls.Add(ball);
        Controls.Add(plank);

        // EventHandling festlegen
        timer.Tick += Timer_Tick;
        KeyDown += Form1_KeyDown;
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        // Jedes Mal, wenn eine Taste gedrückt wird, wird diese Methode aufgerufen - e.KeyCode ist die Gaste hinterlegt
        if (e.KeyCode == Keys.Left)
        {
            plank.Left -= plankSpeed;
            if (plank.Left < 0)
                plank.Left = 0;
        }
        else if (e.KeyCode == Keys.Right)
        {
            plank.Left += plankSpeed;
            if (plank.Right > ClientSize.Width)
                plank.Left = ClientSize.Width - plank.Width;
            
        }
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        // Bewegung des Balles
        ball.Left += xMovingPixel;
        ball.Top += yMovingPixel;

        // GameOver prüfen
        if (ball.Bottom > ClientSize.Height)
        {
            // timer.Stop();
            timer.Enabled = false;
            DialogResult result = MessageBox.Show("Wollen Sie nochmals spielen?", "Game Over", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                InitGame();
                timer.Enabled = true;
            }
            else
                Close();
        }

        // Reflektion des Balles prüfen
        if (ball.Left < 0 || ball.Right > ClientSize.Width)
            xMovingPixel *= -1;
        if (ball.Top < 0)
            yMovingPixel *= -1;

        if (ball.Bottom > plank.Top && ball.Bottom < plank.Bottom &&
            ball.Right > plank.Left && ball.Left < plank.Right && yMovingPixel > 0)
            yMovingPixel *= -1;
        
    }

    private void InitGame()
    {
        // Ball mittig im Spielfeld politioneren - dazu 
        ball.Location = new Point((ClientSize.Width - ball.Width) / 2, (ClientSize.Height) / 2);
        plank.Location = new Point((ClientSize.Width - plank.Width) / 2, ClientSize.Height - 2 * plank.Height);

        xMovingPixel = random.Next(1, 5);   // rechts
        if (random.Next(2) == 0)    // Ball soll nach rechts ODER links gehen
        {
            xMovingPixel *= -1;   // rechts
        }
        
        yMovingPixel = -random.Next(1, 4); 
    }
}
