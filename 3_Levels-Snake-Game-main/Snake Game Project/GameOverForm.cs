using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Snake_Game_Project
{
    public partial class GameOverForm : Form
    {
        public bool PlayAgain { get; private set; }
      private int finalScore;
        private Button btnPlayAgain;
        private Button btnMainMenu;
        private Timer animationTimer;
        private int animationCounter = 0;

        public GameOverForm(int score)
        {
      finalScore = score;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
   this.Text = "Super Snake Game - Game Over";
            this.FormBorderStyle = FormBorderStyle.None; // Remove borders for full screen
            this.WindowState = FormWindowState.Maximized; // Maximize to fill screen
  this.StartPosition = FormStartPosition.CenterScreen;
       this.BackColor = Color.FromArgb(20, 20, 20); // Dark background
            this.Bounds = Screen.PrimaryScreen.Bounds; // Fill entire screen

       // Enable double buffering for smooth graphics
      this.DoubleBuffered = true;
        this.Paint += GameOverForm_Paint;
      this.Load += GameOverForm_Load;
        this.Resize += GameOverForm_Resize;

            // Animation timer for subtle effects
        animationTimer = new Timer();
      animationTimer.Interval = 100;
      animationTimer.Tick += (s, e) =>
  {
    animationCounter++;
          this.Invalidate();
        };
animationTimer.Start();
        }

        private void GameOverForm_Load(object sender, EventArgs e)
 {
       PositionButtons();
        }

        private void GameOverForm_Resize(object sender, EventArgs e)
  {
       PositionButtons();
        }

 private void PositionButtons()
 {
        // Remove existing buttons if they exist
       if (btnPlayAgain != null)
{
                this.Controls.Remove(btnPlayAgain);
       btnPlayAgain.Dispose();
         }
      if (btnMainMenu != null)
   {
        this.Controls.Remove(btnMainMenu);
 btnMainMenu.Dispose();
          }

  int screenWidth = this.ClientSize.Width;
            int screenHeight = this.ClientSize.Height;
        int buttonWidth = 260;
         int buttonHeight = 80;
   int spacing = 60;
            int bottomMargin = screenHeight / 6; // Position buttons in bottom third

            // Calculate center positions
          int totalWidth = (buttonWidth * 2) + spacing;
     int startX = (screenWidth - totalWidth) / 2;
     int buttonY = screenHeight - bottomMargin;

            // Play Again Button (Cyan with pixel style)
            btnPlayAgain = CreatePixelButton(
         "PLAY AGAIN",
      new Point(startX, buttonY),
        Color.FromArgb(0, 255, 255), // Cyan
       Color.FromArgb(0, 200, 200)
     );
       btnPlayAgain.Click += (s, e) =>
      {
           PlayAgain = true;
          this.DialogResult = DialogResult.OK;
    this.Close();
          };
            this.Controls.Add(btnPlayAgain);

            // Main Menu Button (Cyan with pixel style)
      btnMainMenu = CreatePixelButton(
           "MAIN MENU",
           new Point(startX + buttonWidth + spacing, buttonY),
    Color.FromArgb(0, 255, 255), // Cyan
     Color.FromArgb(0, 200, 200)
      );
            btnMainMenu.Click += (s, e) =>
          {
       PlayAgain = false;
 this.DialogResult = DialogResult.OK;
    this.Close();
        };
   this.Controls.Add(btnMainMenu);
        }

        private void GameOverForm_Paint(object sender, PaintEventArgs e)
  {
     Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.None; // Pixel-perfect rendering
          g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
          g.InterpolationMode = InterpolationMode.NearestNeighbor;

   // Draw grid background
          DrawGridBackground(g);

            // Draw faint snake outline in background
   DrawBackgroundSnake(g);

            // Draw top title
  DrawTopTitle(g);

   // Draw "GAME OVER!" text
   DrawGameOverText(g);

      // Draw "FINAL SCORE" text
   DrawFinalScoreText(g);
        }

        private void DrawGridBackground(Graphics g)
        {
     int gridSize = 30;
            using (Pen gridPen = new Pen(Color.FromArgb(40, 40, 40), 1))
        {
    // Draw vertical lines
         for (int x = 0; x < this.Width; x += gridSize)
        {
        g.DrawLine(gridPen, x, 0, x, this.Height);
}

   // Draw horizontal lines
                for (int y = 0; y < this.Height; y += gridSize)
    {
            g.DrawLine(gridPen, 0, y, this.Width, y);
        }
         }
        }

private void DrawBackgroundSnake(Graphics g)
        {
            // Draw a faint snake outline in the background
  int centerX = this.Width / 2;
       int centerY = this.Height / 2 + 100;
        int blockSize = 30;

            using (Pen snakePen = new Pen(Color.FromArgb(30, 80, 80, 80), 2))
          {
  // S-shaped snake body
        Point[] snakePoints = new Point[]
         {
            new Point(centerX - 150, centerY),
       new Point(centerX - 120, centerY),
           new Point(centerX - 90, centerY),
         new Point(centerX - 60, centerY),
     new Point(centerX - 30, centerY),
    new Point(centerX, centerY),
 new Point(centerX + 30, centerY - 30),
          new Point(centerX + 60, centerY - 60),
            new Point(centerX + 90, centerY - 60),
   new Point(centerX + 120, centerY - 60),
   new Point(centerX + 150, centerY - 30),
           };

         foreach (Point p in snakePoints)
       {
     g.DrawRectangle(snakePen, p.X, p.Y, blockSize, blockSize);
    }
         }
        }

    private void DrawTopTitle(Graphics g)
        {
      string text = "Super Snake Game - Game Over";
         using (Font font = new Font("Consolas", 20, FontStyle.Bold))
      {
       SizeF textSize = g.MeasureString(text, font);
         float x = (this.Width - textSize.Width) / 2;
                float y = this.Height * 0.08f; // 8% from top

        // Draw text with pixel effect
     using (SolidBrush brush = new SolidBrush(Color.FromArgb(0, 255, 0))) // Bright green
                {
       g.DrawString(text, font, brush, x, y);
                }
            }
 }

        private void DrawGameOverText(Graphics g)
        {
            string text = "GAME OVER!";
            
  // Use a bold, blocky font for arcade style
          using (Font font = new Font("Arial Black", 72, FontStyle.Bold))
            {
    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
      
      SizeF textSize = g.MeasureString(text, font);
       float x = (this.Width - textSize.Width) / 2;
    float y = (this.Height - textSize.Height) / 2 - this.Height * 0.15f; // Slightly above center

        // Draw black shadow for depth
    using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
       {
            g.DrawString(text, font, shadowBrush, x + 6, y + 6);
      }

     // Draw red outline for distressed arcade effect
        using (GraphicsPath path = new GraphicsPath())
         {
     path.AddString(text, font.FontFamily, (int)font.Style, 
   g.DpiY * font.Size / 72, new PointF(x, y), StringFormat.GenericDefault);

           // Draw thick red outline
using (Pen outlinePen = new Pen(Color.FromArgb(180, 0, 0), 8))
      {
    outlinePen.LineJoin = LineJoin.Round;
         g.DrawPath(outlinePen, path);
        }

             // Fill with bright red
                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(255, 40, 40)))
             {
              g.FillPath(fillBrush, path);
         }

         // Add slight glow effect (pulsing)
           if (animationCounter % 2 == 0)
             {
     using (Pen glowPen = new Pen(Color.FromArgb(60, 255, 0, 0), 12))
         {
              glowPen.LineJoin = LineJoin.Round;
       g.DrawPath(glowPen, path);
              }
        }
    }

          g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
            }
    }

        private void DrawFinalScoreText(Graphics g)
        {
      string text = $"FINAL SCORE: {finalScore}";
   
            using (Font font = new Font("Consolas", 36, FontStyle.Bold))
       {
   g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
           
   SizeF textSize = g.MeasureString(text, font);
  float x = (this.Width - textSize.Width) / 2;
  float y = (this.Height - textSize.Height) / 2 + this.Height * 0.08f; // Below "GAME OVER!"

           // Draw shadow
 using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
        {
   g.DrawString(text, font, shadowBrush, x + 4, y + 4);
           }

    // Draw text with outline for pixel effect
         using (GraphicsPath path = new GraphicsPath())
             {
      path.AddString(text, font.FontFamily, (int)font.Style,
     g.DpiY * font.Size / 72, new PointF(x, y), StringFormat.GenericDefault);

      // Draw dark outline
 using (Pen outlinePen = new Pen(Color.FromArgb(180, 150, 0), 6))
      {
               outlinePen.LineJoin = LineJoin.Round;
     g.DrawPath(outlinePen, path);
           }

        // Fill with bright yellow
          using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(255, 255, 0)))
                 {
    g.FillPath(fillBrush, path);
         }

   // Add glow effect
       using (Pen glowPen = new Pen(Color.FromArgb(40, 255, 255, 0), 10))
         {
      glowPen.LineJoin = LineJoin.Round;
    g.DrawPath(glowPen, path);
 }
 }

              g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
       }
   }

  private Button CreatePixelButton(string text, Point location, Color topColor, Color bottomColor)
        {
    Button btn = new Button
      {
    Text = text,
         Location = location,
     Size = new Size(260, 80),
       Font = new Font("Consolas", 18, FontStyle.Bold),
        ForeColor = Color.Black,
  FlatStyle = FlatStyle.Flat,
     Cursor = Cursors.Hand,
       BackColor = topColor
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = topColor;
       btn.FlatAppearance.MouseDownBackColor = bottomColor;

            Point originalLocation = location;

            // Custom paint for pixel-style button
            btn.Paint += (s, e) =>
{
                Button b = s as Button;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.None;
   g.InterpolationMode = InterpolationMode.NearestNeighbor;

     Rectangle rect = b.ClientRectangle;

        // Draw button background
       using (SolidBrush bgBrush = new SolidBrush(b.BackColor))
  {
           g.FillRectangle(bgBrush, rect);
      }

         // Draw thick pixel border
     using (Pen borderPen = new Pen(Color.FromArgb(0, 150, 150), 4))
{
              g.DrawRectangle(borderPen, 4, 4, rect.Width - 8, rect.Height - 8);
      }

    // Draw inner highlight
            using (Pen highlightPen = new Pen(Color.FromArgb(100, 255, 255, 255), 2))
    {
    g.DrawRectangle(highlightPen, 8, 8, rect.Width - 16, rect.Height - 16);
       }

   // Draw text shadow
         using (StringFormat sf = new StringFormat())
   {
  sf.Alignment = StringAlignment.Center;
  sf.LineAlignment = StringAlignment.Center;

         using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
   g.DrawString(b.Text, b.Font, shadowBrush,
       new Rectangle(rect.X + 3, rect.Y + 3, rect.Width, rect.Height), sf);
         }

 // Draw main text
        using (SolidBrush textBrush = new SolidBrush(b.ForeColor))
    {
 g.DrawString(b.Text, b.Font, textBrush, rect, sf);
    }
    }
      };

            // Hover effects
  btn.MouseEnter += (s, e) =>
{
        btn.BackColor = Color.FromArgb(0, 255, 255); // Brighter cyan
         btn.Size = new Size(270, 85);
     btn.Location = new Point(originalLocation.X - 5, originalLocation.Y - 2);
            };

          btn.MouseLeave += (s, e) =>
        {
             btn.BackColor = topColor;
       btn.Size = new Size(260, 80);
      btn.Location = originalLocation;
            };

            return btn;
        }

      protected override void Dispose(bool disposing)
     {
            if (disposing)
            {
   if (animationTimer != null)
           {
          animationTimer.Stop();
        animationTimer.Dispose();
    }
            }
     base.Dispose(disposing);
    }
    }
}
