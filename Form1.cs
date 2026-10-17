using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace OOP_Laba_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    public abstract class Shape
    {
        public Point Position { get; protected set; }
        public Size Size { get; protected set; }
        public Color Color { get; set; }
        public bool IsSelected { get; set; }
        protected Shape(Point position, Size size, Color color)
        {
            Position = position;
            Size = size;
            this.Color = color;
        }
        public abstract void Draw(Graphics g);
        public abstract bool Contains(Point point);
        public virtual void Move(int dx, int dy, Size canvasSize)
        {
            int newX = Position.X + dx;
            int newY = Position.Y + dy;

            if (CanFit(newX, newY, Size, canvasSize))
            {
                Position = new Point(newX, newY);
            }
        }
        public virtual void Resize(int width, int height, Size canvasSize)
        {
            if (width <= 0 || height <= 0)
                return;

            if (CanFit(Position.X, Position.Y,
                new Size(width, height), canvasSize))
            {
                Size = new Size(width, height);
            }
        }

        protected bool CanFit(
            int x,
            int y,
            Size size,
            Size canvasSize)
        {
            return
                x >= 0 &&
                y >= 0 &&
                x + size.Width <= canvasSize.Width &&
                y + size.Height <= canvasSize.Height;
        }
        protected void DrawSelectionFrame(Graphics g)
        {
            if (!IsSelected) return;

            using (Pen pen = new Pen(Color, 2))
            {
                pen.DashStyle = DashStyle.Dash;

                g.DrawRectangle(
                    pen,
                    Position.X - 3,
                    Position.Y - 3,
                    Size.Width + 6,
                    Size.Height + 6);
            }
        }
    }

    public class RectangleShape : Shape
    {
        public RectangleShape(
            Point position,
            Size size,
            Color color) : base(position, size, color) { }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawRectangle(
                    pen,
                    new Rectangle(Position, Size));
            }
            DrawSelectionFrame(g);
        }
        public override bool Contains(Point point)
        {
            Rectangle rectangle = new Rectangle(Position, Size);
            return rectangle.Contains(point);
        }
    }
    public class EllipseShape : Shape
    {
        public EllipseShape(
            Point position,
            Size size,
            Color color) : base(position, size, color) { }
        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawEllipse(
                    pen,
                    new Rectangle(Position, Size));
            }
            DrawSelectionFrame(g);
        }
        public override bool Contains(Point point)
        {
            double centerX = Position.X + Size.Width / 2.0;
            double centerY = Position.Y + Size.Height / 2.0;

            double radiusX = Size.Width / 2.0;
            double radiusY = Size.Height / 2.0;
            
            double dx = point.X - centerX;
            double dy = point.Y - centerY;

            return (dx * dx) / (radiusX * radiusX) + (dy * dy) / (radiusY * radiusY) <= 1;
        }
    }
    public class TriangleShape : Shape
    {
        public TriangleShape(
            Point position,
            Size size,
            Color color) : base(position, size, color) { }
        private Point[] GetPoints()
        {
            return new Point[]
            {
                new Point(
                    Position.X + Size.Width / 2,
                    Position.Y),
                new Point(
                    Position.X,
                    Position.Y + Size.Height),
                new Point(
                    Position.X + Size.Width,
                    Position.Y + Size.Height)
            };
        }
        public override void Draw(Graphics g)
        {
            Point[] points = GetPoints();

            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawPolygon(pen, points);
            }

            DrawSelectionFrame(g);
        }

        public override bool Contains(Point point)
        {
            Point[] points = GetPoints();

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(points);

                return path.IsVisible(point);
            }
        }
    }
    public class LineShape : Shape
    {
        public LineShape(
            Point position,
            Size size,
            Color color) : base (position, size, color) { }
        private Point GetStartPoint()
        {
            return Position;
        }
        private Point GetEndPoint()
        {
            return new Point(
                Position.X + Size.Width,
                Position.Y + Size.Height);
        }
        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawLine(pen, GetStartPoint(), GetEndPoint());
            }

            DrawSelectionFrame(g);
        }
        public override bool Contains(Point point)
        {
            Point start = GetStartPoint();
            Point end = GetEndPoint();

            const double tolerance = 5.0;

            double dx = end.X - start.X;
            double dy = end.Y - start.Y;

            double lengthSquared = dx * dx + dy * dy;

            if (lengthSquared == 0)
                return false;

            double t = 
                ((point.X - start.X) * dx + 
                (point.Y - start.Y) * dy) / lengthSquared;

            if (t < 0)
                t = 0;

            if (t > 1)
                t = 1;

            double closestX = start.X + t * dx;
            double closestY = start.Y + t * dy;

            double distanceX = point.X - closestX;
            double distanceY = point.Y - closestY;
            
            double distance = Math.Sqrt( distanceX * distanceX + distanceY * distanceY );

            return distance <= tolerance;
        }
    }
    public class SquareShape : RectangleShape
    {
        public SquareShape(
            Point position,
            int side,
            Color color)
            : base(position, new Size(side, side), color) { }
        public override void Resize(int width, int height, Size canvasSize)
        {
            if (width <= 0 || height <= 0)
                return;

            int side = Math.Min(width, height); 

            Size newSize = new Size(side, side);
            
            if (CanFit(Position.X, Position.Y, newSize, canvasSize))
                Size = newSize;
        }
    }
    public class CircleShape : EllipseShape
    {
        public CircleShape(
            Point position,
            int radius,
            Color color)
            : base(position, new Size(radius * 2, radius * 2), color) { }
        public override void Resize(int width, int height, Size canvasSize)
        {
            int diameter = Math.Min(width, height);

            base.Resize(diameter, diameter, canvasSize);
        }
    }
}
