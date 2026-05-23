using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WindowsFormsApp3
{
    public partial class SnakeGame : Form
    {
        private const int CELL_SIZE_PIXELS = 22;
        private const int ROWS_NUMBER = 15;
        private const int COLS_NUMBER = 15;
        private const int FIELD_LEFT_OFFSET_PIXELS = 45;
        private const int FIELD_TOP_OFFSET_PIXELS = 15;
        private const int INITIAL_SNAKE_SPEED_INTERVAL = 200;
        private const int SPEED_INCREMENT_BY = 5;
        private enum SnakeDirections
        {
            LEFT,
            RIGHT,
            UP, DOWN,
        }
        private SnakeDirections snakeDirections = SnakeDirections.UP;
        private LinkedList<Point> snake = new LinkedList<Point>();
        private Point food; //food generation in random place
        private bool isGameEnded;
        private Random rand = new Random();
        public SnakeGame()
        {
            InitializeComponent();
            this.KeyDown += SnakeGame_KeyDown;  // Register the event handler
            this.KeyPreview = true;  // Ensure the form receives key events before controls
        }

        private void InitializeSnake()
        {
            snakeDirections = SnakeDirections.UP;
            snake.Clear();
            // Start snake in the middle-bottom of the grid
            snake.AddFirst(new Point(ROWS_NUMBER - 2, COLS_NUMBER / 2));
        }

        private void StartGame()
        {
            GenerateFood();
            InitializeSnake();
            isGameEnded = false;
            timer1.Start();
            timer1.Interval = INITIAL_SNAKE_SPEED_INTERVAL;
        }
        private void GenerateFood()
        {
            bool isFoodClashWithSnake;
            do
            {
                food = new Point(rand.Next(0, ROWS_NUMBER), rand.Next(0, COLS_NUMBER));
                isFoodClashWithSnake = false;
                foreach (Point p in snake)
                {
                    if (p.X == food.X && p.Y == food.Y)
                    {
                        isFoodClashWithSnake = true; break;
                    }
                }
            } while (isFoodClashWithSnake);

            timer1.Interval -= SPEED_INCREMENT_BY;
        }

        private void SnakeGame_Load(object sender, EventArgs e)
        {

            DoubleBuffered = true;
            BackColor = Color.LightPink;
            StartGame();
        }

        private void SnakeGame_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            DrawFood(g);
            DrawGrid(g);
            DrawSnake(g);
        }
        private void DrawGrid(Graphics g)
        {
            // Horizontal lines
            for (int row = 0; row <= ROWS_NUMBER; row++)
            {
                g.DrawLine(Pens.DeepPink,
                    new Point(FIELD_LEFT_OFFSET_PIXELS, FIELD_TOP_OFFSET_PIXELS + row * CELL_SIZE_PIXELS),
                    new Point(FIELD_LEFT_OFFSET_PIXELS + CELL_SIZE_PIXELS * COLS_NUMBER, FIELD_TOP_OFFSET_PIXELS + row * CELL_SIZE_PIXELS));
            }

            // Vertical lines
            for (int col = 0; col <= COLS_NUMBER; col++)
            {
                g.DrawLine(Pens.DeepPink,
                    new Point(FIELD_LEFT_OFFSET_PIXELS + col * CELL_SIZE_PIXELS, FIELD_TOP_OFFSET_PIXELS),
                    new Point(FIELD_LEFT_OFFSET_PIXELS + col * CELL_SIZE_PIXELS, FIELD_TOP_OFFSET_PIXELS + CELL_SIZE_PIXELS * ROWS_NUMBER));
            }
        }
            
        
        private void DrawSnake(Graphics g)
        {
            foreach (Point p in snake)
            {
                g.FillRectangle(Brushes.GhostWhite, new Rectangle(
                    FIELD_LEFT_OFFSET_PIXELS + p.Y * CELL_SIZE_PIXELS + 1,
                    FIELD_TOP_OFFSET_PIXELS + p.X * CELL_SIZE_PIXELS + 1,
                    CELL_SIZE_PIXELS - 1,
                    CELL_SIZE_PIXELS - 1));

            }
        }
   private void DrawFood(Graphics g)
        {
            g.FillRectangle(Brushes.Red, new Rectangle(
                FIELD_LEFT_OFFSET_PIXELS + food.Y * CELL_SIZE_PIXELS + 1,
                FIELD_TOP_OFFSET_PIXELS + food.X * CELL_SIZE_PIXELS + 1,
                CELL_SIZE_PIXELS - 1,
                CELL_SIZE_PIXELS - 1));
        }
        private void GameOver()
        {
            isGameEnded = true;
            timer1.Stop();
            if(MessageBox.Show("Game Over! Start again?", "Game Over", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                StartGame();
            }
        }
        private void MoveSnake()
        {
            LinkedListNode<Point> head = snake.First;
            Point newHead = new Point(0, 0);
            switch (snakeDirections)
            {
                case SnakeDirections.LEFT:
                    newHead = new Point(head.Value.X, head.Value.Y - 1);
                    break;
                case SnakeDirections.RIGHT:
                    newHead = new Point(head.Value.X, head.Value.Y + 1);
                    break;
                case SnakeDirections.UP:
                    newHead = new Point(head.Value.X - 1, head.Value.Y);  // Fixed
                    break;
                case SnakeDirections.DOWN:
                    newHead = new Point(head.Value.X + 1, head.Value.Y);  // Fixed
                    break;
            }

            if (snake.Any(point => point.X == newHead.X && point.Y == newHead.Y))
            {
                GameOver();
                return;
            }

            snake.AddFirst(newHead);
            if (newHead.X == food.X && newHead.Y == food.Y)
            {
                GenerateFood();
                if (timer1.Interval > SPEED_INCREMENT_BY)
                    timer1.Interval -= SPEED_INCREMENT_BY;
            }
            else
            {
                snake.RemoveLast();
            }
        }
        private bool isGameOver()
        {
            LinkedListNode<Point> head = snake.First;
            switch (snakeDirections)
            {
                case SnakeDirections.LEFT:
                    return head.Value.Y - 1 < 0;
                case SnakeDirections.RIGHT:
                    return head.Value.Y + 1 >= COLS_NUMBER;
                case SnakeDirections.UP:
                    return head.Value.X - 1 < 0; // Исправлено: проверяем выход вверх
                case SnakeDirections.DOWN:
                    return head.Value.X + 1 >= ROWS_NUMBER; // Исправлено: проверяем выход вниз
            }
            return false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isGameOver())
            {
                GameOver();
            }
            else
            {
                MoveSnake();
                Invalidate();
            }
        }
        private void ChangeSnakeDirections(SnakeDirections restrictedDirection, SnakeDirections newDirection)
        {
            if(snakeDirections != restrictedDirection)
            {
                snakeDirections = newDirection;
            }
        }
        private void SnakeGame_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.A:
                    ChangeSnakeDirections(SnakeDirections.RIGHT, SnakeDirections.LEFT);
                    break;
                case Keys.Right:
                case Keys.D:
                    ChangeSnakeDirections(SnakeDirections.LEFT, SnakeDirections.RIGHT);
                    break;
                case Keys.Up:
                case Keys.W:
                    ChangeSnakeDirections(SnakeDirections.DOWN, SnakeDirections.UP);  // Fixed: restrict DOWN, change to UP
                    break;
                case Keys.Down:
                case Keys.S:
                    ChangeSnakeDirections(SnakeDirections.UP, SnakeDirections.DOWN);  // Fixed: restrict UP, change to DOWN
                    break;
                case Keys.Escape:
                    timer1.Stop();
                    Close();
                    break;
                case Keys.Space:
                    if (isGameEnded)
                    {
                        StartGame();
                    }
                    break;
            }
        }

    }
 
}

