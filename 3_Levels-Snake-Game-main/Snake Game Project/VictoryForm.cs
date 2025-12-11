using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Snake_Game_Project
{
    public partial class VictoryForm : Form
    {
  public bool PlayAgain { get; private set; }
        private int finalScore;
      private Button btnPlayAgain;
        private Button btnMainMenu;
        private int sparkleCounter = 0;
        private Timer animationTimer;
    private Random rnd = new Random();

     public VictoryForm(int score)
      {
         finalScore = score;
 InitializeComponent();
        }

private void InitializeComponent()
        {
         this.Text = "Super Snake Game - Victory!";
  this.FormBorderStyle = FormBorderStyle.None; // Remove borders for full screen
            this.WindowState = FormWindowState.Maximized; // Maximize to fill screen
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(146, 208, 80); // Lime green background
 this.Bounds = Screen.PrimaryScreen.Bounds; // Fill entire screen

   // Enable double buffering for smooth graphics
   this.DoubleBuffered = true;
     this.Paint += VictoryForm_Paint;
   this.Load += VictoryForm_Load;
   this.Resize += VictoryForm_Resize;

 // Animation timer for sparkles and confetti
     animationTimer = new Timer();
   animationTimer.Interval = 50;
       animationTimer.Tick += (s, e) =>
            {
        sparkleCounter++;
 this.Invalidate();
         };
    animationTimer.Start();
        }

        private void VictoryForm_Load(object sender, EventArgs e)
        {
   PositionButtons();
}

      private void VictoryForm_Resize(object sender, EventArgs e)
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
          int buttonWidth = 280;
            int buttonHeight = 90;
            int spacing = 70;
      int bottomMargin = screenHeight / 6; // Position buttons in bottom third

    // Calculate center positions
 int totalWidth = (buttonWidth * 2) + spacing;
            int startX = (screenWidth - totalWidth) / 2;
            int buttonY = screenHeight - bottomMargin;

         // Play Again Button (Green)
    btnPlayAgain = CreateStyledButton(
   "PLAY AGAIN",
     new Point(startX, buttonY),
Color.FromArgb(76, 175, 80),
          Color.FromArgb(56, 142, 60)
            );
btnPlayAgain.Click += (s, e) =>
      {
       PlayAgain = true;
        this.DialogResult = DialogResult.OK;
    this.Close();
            };
       this.Controls.Add(btnPlayAgain);

  // Main Menu Button (Blue)
            btnMainMenu = CreateStyledButton(
      "MAIN MENU",
     new Point(startX + buttonWidth + spacing, buttonY),
         Color.FromArgb(33, 150, 243),
   Color.FromArgb(21, 101, 192)
          );
   btnMainMenu.Click += (s, e) =>
       {
  PlayAgain = false;
           this.DialogResult = DialogResult.OK;
    this.Close();
   };
this.Controls.Add(btnMainMenu);
        }

   private void VictoryForm_Paint(object sender, PaintEventArgs e)
        {
  Graphics g = e.Graphics;
       g.SmoothingMode = SmoothingMode.AntiAlias;
          g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

// Draw grid background
    DrawGridBackground(g);

    // Draw sparkles
          DrawSparkles(g);

      // Draw "YOU WIN!" text
            DrawYouWinText(g);

     // Draw "FINAL SCORE" text
   DrawFinalScoreText(g);

       // Draw victory snake
 DrawVictorySnake(g);

        // Draw confetti
   DrawConfetti(g);
    }

      private void DrawGridBackground(Graphics g)
        {
            int gridSize = 50;
     using (Pen gridPen = new Pen(Color.FromArgb(50, 0, 0, 0), 2))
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

     private void DrawYouWinText(Graphics g)
    {
            string text = "YOU WIN!";
 using (Font font = new Font("Comic Sans MS", 72, FontStyle.Bold))
    {
SizeF textSize = g.MeasureString(text, font);
   float x = (this.Width - textSize.Width) / 2;
 float y = this.Height * 0.12f; // 12% from top

 // Draw shadow
       using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(150, 139, 69, 19)))
   {
           g.DrawString(text, font, shadowBrush, x + 6, y + 6);
            }

   // Draw brown outline
             using (GraphicsPath path = new GraphicsPath())
           {
          path.AddString(text, font.FontFamily, (int)font.Style, font.Size * 1.33f, new PointF(x, y), StringFormat.GenericDefault);

 using (Pen outlinePen = new Pen(Color.FromArgb(139, 69, 19), 8))
  {
            outlinePen.LineJoin = LineJoin.Round;
   g.DrawPath(outlinePen, path);
  }

      // Draw gradient fill
       using (LinearGradientBrush brush = new LinearGradientBrush(
    new RectangleF(x, y, textSize.Width, textSize.Height),
       Color.FromArgb(255, 235, 59),
    Color.FromArgb(255, 193, 7),
           LinearGradientMode.Vertical))
        {
       g.FillPath(brush, path);
       }

   // Draw highlight
   using (LinearGradientBrush highlightBrush = new LinearGradientBrush(
    new RectangleF(x, y, textSize.Width, textSize.Height / 3),
         Color.FromArgb(100, 255, 255, 255),
        Color.FromArgb(0, 255, 255, 255),
   LinearGradientMode.Vertical))
   {
        g.FillPath(highlightBrush, path);
  }
  }
   }
     }

        private void DrawFinalScoreText(Graphics g)
        {
        string text = $"FINAL SCORE: {finalScore}";
using (Font font = new Font("Comic Sans MS", 36, FontStyle.Bold))
        {
          SizeF textSize = g.MeasureString(text, font);
             float x = (this.Width - textSize.Width) / 2;
  float y = this.Height * 0.25f; // 25% from top

   // Draw shadow
        using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(150, 139, 69, 19)))
     {
        g.DrawString(text, font, shadowBrush, x + 4, y + 4);
           }

   // Draw text with outline
      using (GraphicsPath path = new GraphicsPath())
       {
  path.AddString(text, font.FontFamily, (int)font.Style, font.Size * 1.33f, new PointF(x, y), StringFormat.GenericDefault);

      using (Pen outlinePen = new Pen(Color.FromArgb(139, 69, 19), 6))
     {
                outlinePen.LineJoin = LineJoin.Round;
     g.DrawPath(outlinePen, path);
    }

        using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 235, 59)))
 {
  g.FillPath(brush, path);
         }
 }
      }
 }

private void DrawVictorySnake(Graphics g)
 {
     int centerX = this.Width / 2;
     int centerY = (int)(this.Height * 0.5f); // Center vertically

 // Draw snake body (curved S-shape)
        using (GraphicsPath bodyPath = new GraphicsPath())
      {
        Point[] bodyPoints = new Point[]
   {
          new Point(centerX - 30, centerY + 80),
          new Point(centerX - 40, centerY + 40),
    new Point(centerX - 20, centerY),
     new Point(centerX, centerY - 20),
     new Point(centerX + 20, centerY - 10)
   };

      for (int i = 0; i < bodyPoints.Length; i++)
    {
    using (LinearGradientBrush bodyBrush = new LinearGradientBrush(
       new Rectangle(bodyPoints[i].X - 35, bodyPoints[i].Y - 35, 70, 70),
     Color.FromArgb(100, 181, 246),
  Color.FromArgb(66, 165, 245),
 LinearGradientMode.Vertical))
   {
    g.FillEllipse(bodyBrush, bodyPoints[i].X - 35, bodyPoints[i].Y - 35, 70, 70);
   }

 using (Pen outlinePen = new Pen(Color.FromArgb(21, 101, 192), 3))
       {
      g.DrawEllipse(outlinePen, bodyPoints[i].X - 35, bodyPoints[i].Y - 35, 70, 70);
       }
                }
      }

            // Draw snake head
      using (LinearGradientBrush headBrush = new LinearGradientBrush(
    new Rectangle(centerX - 50, centerY - 50, 100, 100),
   Color.FromArgb(100, 181, 246),
    Color.FromArgb(33, 150, 243),
       LinearGradientMode.Vertical))
    {
      g.FillEllipse(headBrush, centerX - 50, centerY - 50, 100, 100);
 }

     using (Pen headOutline = new Pen(Color.FromArgb(21, 101, 192), 4))
  {
   g.DrawEllipse(headOutline, centerX - 50, centerY - 50, 100, 100);
  }

            // Draw crown
DrawCrown(g, centerX, centerY - 60);

      // Draw happy eyes
    g.FillEllipse(Brushes.White, centerX - 30, centerY - 20, 20, 25);
       g.FillEllipse(Brushes.White, centerX + 10, centerY - 20, 20, 25);
g.FillEllipse(Brushes.Black, centerX - 25, centerY - 10, 10, 15);
  g.FillEllipse(Brushes.Black, centerX + 15, centerY - 10, 10, 15);

    // Draw happy smile
     using (Pen smilePen = new Pen(Color.Black, 3))
         {
   smilePen.StartCap = LineCap.Round;
   smilePen.EndCap = LineCap.Round;
      g.DrawArc(smilePen, centerX - 30, centerY - 10, 60, 40, 0, 180);
   }

      // Draw tongue
    using (SolidBrush tongueBrush = new SolidBrush(Color.FromArgb(244, 67, 54)))
            {
      Point[] tonguePoints = new Point[]
   {
        new Point(centerX, centerY + 30),
   new Point(centerX - 8, centerY + 45),
    new Point(centerX - 5, centerY + 35),
      new Point(centerX, centerY + 30),
        new Point(centerX + 5, centerY + 35),
      new Point(centerX + 8, centerY + 45)
     };
     g.FillPolygon(tongueBrush, tonguePoints);
   }
        }

        private void DrawCrown(Graphics g, int x, int y)
  {
          // Crown base
     using (LinearGradientBrush crownBrush = new LinearGradientBrush(
   new Rectangle(x - 40, y, 80, 30),
  Color.FromArgb(255, 215, 0),
      Color.FromArgb(255, 193, 7),
       LinearGradientMode.Vertical))
    {
        Point[] crownPoints = new Point[]
  {
          new Point(x - 40, y + 20),
      new Point(x - 30, y),
     new Point(x - 20, y + 15),
    new Point(x, y - 5),
       new Point(x + 20, y + 15),
new Point(x + 30, y),
   new Point(x + 40, y + 20)
        };
     g.FillPolygon(crownBrush, crownPoints);
 }

 using (Pen crownOutline = new Pen(Color.FromArgb(191, 144, 0), 2))
            {
   Point[] crownPoints = new Point[]
  {
  new Point(x - 40, y + 20),
     new Point(x - 30, y),
           new Point(x - 20, y + 15),
  new Point(x, y - 5),
   new Point(x + 20, y + 15),
new Point(x + 30, y),
          new Point(x + 40, y + 20)
             };
     g.DrawPolygon(crownOutline, crownPoints);
     }

    // Crown jewels
  g.FillEllipse(Brushes.Red, x - 25, y + 5, 8, 8);
        g.FillEllipse(Brushes.Blue, x - 5, y + 5, 8, 8);
            g.FillEllipse(Brushes.Red, x + 15, y + 5, 8, 8);
  }

     private void DrawSparkles(Graphics g)
   {
        // Sparkles near "YOU WIN!" text
    int topY = (int)(this.Height * 0.12f);
   DrawSparkle(g, 100 + (sparkleCounter * 2 % 50), topY, 1 + sparkleCounter % 10);
   DrawSparkle(g, this.Width - 150 - (sparkleCounter * 2 % 50), topY + 20, 1 + (sparkleCounter + 5) % 10);
     DrawSparkle(g, 80, topY + 80 + (int)(Math.Sin(sparkleCounter * 0.1) * 10), 1 + (sparkleCounter + 3) % 10);
  DrawSparkle(g, this.Width - 100, topY + 60 + (int)(Math.Sin(sparkleCounter * 0.15) * 10), 1 + (sparkleCounter + 7) % 10);
    }

        private void DrawSparkle(Graphics g, int x, int y, int size)
  {
 using (Pen sparklePen = new Pen(Color.White, 3))
     {
     sparklePen.StartCap = LineCap.Round;
     sparklePen.EndCap = LineCap.Round;

          g.DrawLine(sparklePen, x - size * 2, y, x + size * 2, y);
  g.DrawLine(sparklePen, x, y - size * 2, x, y + size * 2);
    g.DrawLine(sparklePen, x - size, y - size, x + size, y + size);
              g.DrawLine(sparklePen, x - size, y + size, x + size, y - size);
     }
        }

 private void DrawConfetti(Graphics g)
      {
Color[] confettiColors = new Color[]
 {
     Color.FromArgb(244, 67, 54),
  Color.FromArgb(33, 150, 243),
          Color.FromArgb(255, 235, 59),
     Color.FromArgb(156, 39, 176),
      Color.FromArgb(76, 175, 80),
     Color.FromArgb(255, 152, 0)
    };

    for (int i = 0; i < 30; i++)
   {
   int seed = sparkleCounter + i * 100;
      int x = 100 + (seed * 37) % (this.Width - 200);
        int y = (int)(this.Height * 0.3f) + ((seed * 13) % (int)(this.Height * 0.4f));
       int colorIndex = i % confettiColors.Length;
       int rotation = (sparkleCounter * 5 + i * 30) % 360;

     using (SolidBrush confettiBrush = new SolidBrush(confettiColors[colorIndex]))
    {
 g.TranslateTransform(x, y);
  g.RotateTransform(rotation);
        g.FillRectangle(confettiBrush, -5, -2, 10, 4);
 g.ResetTransform();
  }
     }
        }

     private Button CreateStyledButton(string text, Point location, Color topColor, Color bottomColor)
        {
            Button btn = new Button
   {
    Text = text,
           Location = location,
   Size = new Size(280, 90),
    Font = new Font("Comic Sans MS", 20, FontStyle.Bold),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat,
  Cursor = Cursors.Hand,
          BackColor = topColor
   };

   btn.FlatAppearance.BorderSize = 4;
            btn.FlatAppearance.BorderColor = Color.FromArgb(40, 40, 40);

          Point originalLocation = location;

       // Add gradient effect
    btn.Paint += (s, e) =>
    {
    Button b = s as Button;
     Graphics g = e.Graphics;
   g.SmoothingMode = SmoothingMode.AntiAlias;

           Rectangle rect = b.ClientRectangle;

       // Draw gradient background
    using (LinearGradientBrush brush = new LinearGradientBrush(
         rect, topColor, bottomColor, LinearGradientMode.Vertical))
          {
     g.FillRectangle(brush, rect);
   }

      // Draw glossy highlight
          Rectangle highlightRect = new Rectangle(rect.X + 10, rect.Y + 10, rect.Width - 20, rect.Height / 3);
    using (LinearGradientBrush highlightBrush = new LinearGradientBrush(
   highlightRect,
     Color.FromArgb(100, 255, 255, 255),
   Color.FromArgb(0, 255, 255, 255),
  LinearGradientMode.Vertical))
     {
           using (GraphicsPath path = GetRoundedRectangle(highlightRect, 15))
     {
     g.FillPath(highlightBrush, path);
         }
       }

       // Draw border
     using (Pen borderPen = new Pen(Color.FromArgb(40, 40, 40), 4))
     {
     g.DrawRectangle(borderPen, 2, 2, rect.Width - 4, rect.Height - 4);
          }

// Draw text
             using (StringFormat sf = new StringFormat())
       {
       sf.Alignment = StringAlignment.Center;
         sf.LineAlignment = StringAlignment.Center;

        // Draw text shadow
    using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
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

    // Hover effect
       btn.MouseEnter += (s, e) =>
            {
     btn.Size = new Size(290, 95);
    btn.Location = new Point(originalLocation.X - 5, originalLocation.Y - 2);
   };

       btn.MouseLeave += (s, e) =>
          {
      btn.Size = new Size(280, 90);
btn.Location = originalLocation;
            };

       return btn;
    }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
GraphicsPath path = new GraphicsPath();
          path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
     path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
   path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
       path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
 path.CloseFigure();
            return path;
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
