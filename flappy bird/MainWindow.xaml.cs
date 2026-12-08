using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace flappy_bird
{
    public partial class MainWindow : Window
    {
        private readonly Random random = new Random();
        private List<Rectangle> pipes = new List<Rectangle>();
        private List<Rectangle> rains = new List<Rectangle>();
        private List<double> rainVelocities = new List<double>();

        private readonly BitmapImage pipeImage = new BitmapImage(new Uri("pack://application:,,,/Images/Pipe.png"));
        private readonly BitmapImage rainImage = new BitmapImage(new Uri("pack://application:,,,/Images/Rain.png"));

        private double birdY = 100;
        private double velocity = 0;
        private double pipeTimer = 0;
        private double rainTimer = 0;
        private int score = 0;
        private int rainHits = 0;
        private bool hasScored = false;

        public MainWindow()
        {
            InitializeComponent();
            CompositionTarget.Rendering += OnRendering;
            SpawnPipe();
        }

        public void OnRendering(object? sender, EventArgs e)
        {
            UpdateBird();
            UpdatePipes();
            UpdateRain();
            CheckScore();

            if (HitsPipe())
            {
                MessageBox.Show($"Game Over! Final Score: {score}");
                ResetGame();
            }
        }

        private void UpdateBird()
        {
            if (Keyboard.IsKeyDown(Key.Space))
            {
                velocity = rainHits switch
                {
                    < 10 => -5,
                    < 30 => -4,
                    _ => -3
                };
            }

            velocity += 0.5;
            birdY += velocity;

            if (birdY < 0)
            {
                birdY = 0;
                velocity = 0;
            }

            else if (birdY > 550)
            {
                birdY = 550;
                velocity = 0;
            }

            Canvas.SetTop(Bird, birdY);
        }

        private void UpdatePipes()
        {
            pipeTimer++;
            if (pipeTimer >= 100)
            {
                pipeTimer = 0;
                SpawnPipe();
            }

            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                Rectangle pipe = pipes[i];
                double newLeft = Canvas.GetLeft(pipe) -3;
                Canvas.SetLeft(pipe, newLeft);

                if (newLeft + pipe.Width < 0)
                {
                    MainCanvas.Children.Remove(pipe);
                    pipes.RemoveAt(i);
                }
            }
        }

        private void UpdateRain()
        {
            rainTimer++;
            if (rainTimer >= 20)
            {
                rainTimer = 0;
                SpawnRain();
            }

            Rect birdBox = GetBirdHitbox();

            for (int i = rains.Count - 1; i >= 0; i--)
            {
                Rectangle rain = rains[i];
                rainVelocities[i] += 0.05;
                double newTop = Canvas.GetTop(rain) + rainVelocities[i];
                Canvas.SetTop(rain, newTop);

                Rect rainBox = new Rect(Canvas.GetLeft(rain), newTop, rain.Width, rain.Height);

                if (birdBox.IntersectsWith(rainBox))
                {
                    rainHits++;
                    MainCanvas.Children.Remove(rain);
                    rains.RemoveAt(i);
                    rainVelocities.RemoveAt(i);
                }
                else if (newTop >= MainCanvas.Height)
                {
                    MainCanvas.Children.Remove(rain);
                    rains.RemoveAt(i);
                    rainVelocities.RemoveAt(i);
                }
            }
        }

        private void SpawnPipe()
        {
            int topHeight = random.Next(100, 350);
            int gap = random.Next(75, 200);
            double bottomHeight = MainCanvas.Height - (topHeight + gap);

            Rectangle topPipe = CreatePipe(topHeight, 0);
            Rectangle bottomPipe = CreatePipe(bottomHeight, topHeight + gap);

            MainCanvas.Children.Add(topPipe);
            MainCanvas.Children.Add(bottomPipe);
            pipes.Add(topPipe);
            pipes.Add(bottomPipe);

            hasScored = false;
        }

        private Rectangle CreatePipe(double height, double topPosition)
        {
            Rectangle pipe = new Rectangle()
            {
                Width = 50,
                Height = height,
                Fill = new ImageBrush(pipeImage) { Stretch = Stretch.Fill }
            };
            
            Canvas.SetLeft(pipe, MainCanvas.Width);
            Canvas.SetTop(pipe, topPosition);
            Panel.SetZIndex(pipe, 0);
            return pipe;
        }

        private void SpawnRain()
        {
            Rectangle rain = new Rectangle()
            {
                Width = 50,
                Height = 50,
                Fill = new ImageBrush(rainImage) { Stretch = Stretch.Fill }
            };
            
            Canvas.SetLeft(rain, random.Next(0, (int)MainCanvas.Width - 50));
            Canvas.SetTop(rain, 0);

            MainCanvas.Children.Add(rain);
            rains.Add(rain);
            rainVelocities.Add(0);
        }
        
        private bool HitsPipe()
        {
            Rect birdBox = GetBirdHitbox();
            foreach (Rectangle pipe in pipes)
            {
                Rect pipeBox = new Rect(Canvas.GetLeft(pipe), Canvas.GetTop(pipe), pipe.Width, pipe.Height);
                if (birdBox.IntersectsWith(pipeBox))
                    return true;
            }
            return false;
        }
        
        private Rect GetBirdHitbox()
        {
            double shrink = 4;
            return new Rect(
                Canvas.GetLeft(Bird) + shrink,
                birdY + shrink,
                Bird.Width -shrink * 2,
                Bird.Height -shrink *2
            );

        }

        private void CheckScore()
        {
            if (pipes.Count > 0 && !hasScored)
            {
                Rectangle firstPipe = pipes[0];
                if (Canvas.GetLeft(firstPipe) + firstPipe.Width < Canvas.GetLeft(Bird))
                {
                    score++;
                    txtBox.Text = $"Score: {score}";
                    hasScored = true;
                }
            }
        }

        private void ResetGame()
        {
            foreach (Rectangle pipe in pipes) MainCanvas.Children.Remove(pipe);
            foreach (Rectangle drop in rains) MainCanvas.Children.Remove(drop);
            
            pipes.Clear();
            rains.Clear();
            rainVelocities.Clear();

            rainHits = 0;
            velocity = 0;
            birdY = 100;
            pipeTimer = 0;
            rainTimer = 0;
            score = 0;
            hasScored = false;

            txtBox.Text = "Score: 0";
            Canvas.SetTop(Bird, birdY);
        }
    }
}