using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace OOP_Laba_4
{
    public partial class Form1 : Form
    {
        private ShapeContainer shapeContainer = new ShapeContainer();
        private string selectedShapeType;
        public Form1()
        {
            InitializeComponent();

            ContextMenuStrip colorMenu = new ContextMenuStrip();
            ToolStripMenuItem changeColorItem = new ToolStripMenuItem("Изменить цвет");

            changeColorItem.Click += ChangeColorItem_Click;

            colorMenu.Items.Add(changeColorItem);
            drawingPanel.ContextMenuStrip = colorMenu;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void ChangeColorItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    shapeContainer.ChangeSelectedColor(colorDialog.Color);
                    drawingPanel.Invalidate();
                }
            }
        }
        private void squareBtn_Click(object sender, EventArgs e)
        {
            selectedShapeType = "Square";
        }

        private void circleBtn_Click(object sender, EventArgs e)
        {
            selectedShapeType = "Circle";
        }

        private void rectangleBtn_Click(object sender, EventArgs e)
        {
            selectedShapeType = "Rectangle";
        }

        private void ellipseBtn_Click(object sender, EventArgs e)
        {
            selectedShapeType = "Ellipse";
        }

        private void triangleBtn_Click(object sender, EventArgs e)
        {
            selectedShapeType = "Triangle";
        }

        private void lineBtn_Click(object sender, EventArgs e)
        {
            selectedShapeType = "Line";
        }

        private void drawingPanel_Paint(object sender, PaintEventArgs e)
        {
            shapeContainer.DrawAll(e.Graphics);
        }

        private void drawingPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (selectedShapeType != null)
                {
                    int width = 100;
                    int height = 70;

                    Shape shape = null;

                    switch (selectedShapeType)
                    {
                        case "Rectangle":
                            shape = new RectangleShape(
                                e.Location,
                                new Size(width, height),
                                Color.Black);
                            break;
                        case "Square":
                            shape = new SquareShape(
                                e.Location,
                                80,
                                Color.Black);
                            break;
                        case "Ellipse":
                            shape = new EllipseShape(
                                e.Location,
                                new Size(width, height),
                                Color.Black);
                            break;
                        case "Circle":
                            shape = new CircleShape(
                                e.Location,
                                40,
                                Color.Black);
                            break;
                        case "Triangle":
                            shape = new TriangleShape(
                                e.Location,
                                new Size(width, height),
                                Color.Black);
                            break;
                        case "Line":
                            shape = new LineShape(
                                e.Location,
                                new Size(width, height),
                                Color.Black);
                            break;
                    }
                    selectedShapeType = null;
                    if (shape != null)
                    {
                        shape.KeepInsideCanvas(drawingPanel.ClientSize);
                        shapeContainer.Add(shape);
                    }
                }
            }

            drawingPanel.Invalidate();
        }

        private void drawingPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && selectedShapeType == null)
            {
                bool multiSelect = (ModifierKeys & Keys.Control) == Keys.Control;

                shapeContainer.SelectAt(e.Location, multiSelect);
            }
            
            drawingPanel.Invalidate();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                shapeContainer.RemoveSelected();
                drawingPanel.Invalidate();

                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            int step = e.Shift ? 10 : 1;
            int dx = 0;
            int dy = 0;

            switch (e.KeyCode)
            {
                case Keys.Left:
                    dx = -step;
                    break;
                case Keys.Right:
                    dx = step;
                    break;
                case Keys.Up:
                    dy = -step;
                    break;
                case Keys.Down:
                    dy = step;
                    break;

                default:
                    return;
            }
            if (e.Control)
            {
                shapeContainer.ResizeSelectedBy(
                    dx, dy, drawingPanel.ClientSize);
            }
            else
            {
                shapeContainer.MoveSelected(
                    dx,
                    dy,
                    drawingPanel.ClientSize);
            }

            drawingPanel.Invalidate();

            e.Handled = true;
            e.SuppressKeyPress = true;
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
        public void KeepInsideCanvas(Size canvasSize)
        {
            int startX = Position.X;
            int startY = Position.Y;
            int endX = Position.X + Size.Width;
            int endY = Position.Y + Size.Height;

            int left = Math.Min(startX, endX);
            int right = Math.Max(startX, endX);
            int top = Math.Min(startY, endY);
            int bottom = Math.Max(startY, endY);

            int dx = 0;
            int dy = 0;

            if (left < 0)
                dx = -left;
            else if (right > canvasSize.Width)
                dx = canvasSize.Width - right;

            if (top < 0)
                dy = -top;
            else if (bottom > canvasSize.Height)
                dy = canvasSize.Height - bottom;

            Position = new Point(
                Position.X + dx,
                Position.Y + dy);
        }
        public virtual void Resize(int width, int height, Size canvasSize)
        {
            if (width < 4 || height < 4)
                return;

            Size newSize = new Size(width, height);

            if (CanFit(Position.X, Position.Y, newSize, canvasSize))
                Size = newSize;
        }
        public virtual void ResizeBy(int dx, int dy, Size canvasSize)
        {
            Resize(
                Size.Width + dx,
                Size.Height + dy,
                canvasSize);
        }
        public virtual bool CanResizeBy(int dx, int dy, Size canvasSize)
        {
            int width = Size.Width + dx;
            int height = Size.Height + dy;

            if (width < 4 || height < 4)
                return false;

            return CanFit(
                Position.X,
                Position.Y,
                new Size(width, height),
                canvasSize);
        }
        protected virtual bool CanFit(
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
        public bool CanMove(int dx, int dy, Size canvasSize)
        {
            return CanFit(
                Position.X + dx,
                Position.Y + dy,
                Size,
                canvasSize);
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

            if (IsSelected)
            {
                Point start = GetStartPoint();
                Point end = GetEndPoint();

                int left = Math.Min(start.X, end.X);
                int top = Math.Min(start.Y, end.Y);
                int width = Math.Abs(end.X - start.X);
                int height = Math.Abs(end.Y - start.Y);

                Rectangle frame = new Rectangle(
                    left - 3,
                    top - 3,
                    Math.Max(width + 6, 6),
                    Math.Max(height + 6, 6));

                using (Pen selectionPen = new Pen(Color.Gray, 1))
                {
                    selectionPen.DashStyle =
                        System.Drawing.Drawing2D.DashStyle.Dash;

                    g.DrawRectangle(selectionPen, frame);
                }
            }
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
        protected override bool CanFit(int x, int y, Size size, Size canvasSize)
        {
            int endX = x + size.Width;
            int endY = y + size.Height;

            return x >= 0 && x <= canvasSize.Width &&
                   y >= 0 && y <= canvasSize.Height &&
                   endX >= 0 && endX <= canvasSize.Width &&
                   endY >= 0 && endY <= canvasSize.Height;
        }
        public override void ResizeBy(int dx, int dy, Size canvasSize)
        {
            int newDx = Size.Width + dx;
            int newDy = Size.Height + dy;

            double length = Math.Sqrt(
                (double)newDx * newDx +
                (double)newDy * newDy);

            if (length < 4)
                return;

            Size newSize = new Size(newDx, newDy);

            if (CanFit(Position.X, Position.Y, newSize, canvasSize))
                Size = newSize;
        }
        public override bool CanResizeBy(int dx, int dy, Size canvasSize)
        {
            int newDx = Size.Width + dx;
            int newDy = Size.Height + dy;

            double length = Math.Sqrt(
                (double)newDx * newDx +
                (double)newDy * newDy);

            if (length < 4)
                return false;

            return CanFit(
                Position.X,
                Position.Y,
                new Size(newDx, newDy),
                canvasSize);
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
            int side = Math.Min(width, height);

            if (side < 4)
                return;

            Size newSize = new Size(side, side);

            if (CanFit(Position.X, Position.Y, newSize, canvasSize))
                Size = newSize;
        }
        public override void ResizeBy(int dx, int dy, Size canvasSize)
        {
            int change = dx != 0 ? dx : dy;
            Resize(
                Size.Width + change,
                Size.Height + change,
                canvasSize);
        }
        public override bool CanResizeBy(int dx, int dy, Size canvasSize)
        {
            int change = dx != 0 ? dx : dy;
            int side = Size.Width + change;

            if (side < 4)
                return false;

            return CanFit(
                Position.X,
                Position.Y,
                new Size(side, side),
                canvasSize);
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

            if (diameter < 4)
                return;

            base.Resize(diameter, diameter, canvasSize);
        }
        public override void ResizeBy(int dx, int dy, Size canvasSize)
        {
            int change = dx != 0 ? dx : dy;
            Resize(
                Size.Width + change,
                Size.Height + change,
                canvasSize);
        }
        public override bool CanResizeBy(int dx, int dy, Size canvasSize)
        {
            int change = dx != 0 ? dx : dy;
            int diameter = Size.Width + change;

            if (diameter < 4)
                return false;

            return CanFit(
                Position.X,
                Position.Y,
                new Size(diameter, diameter),
                canvasSize);
        }
    }
    public class ShapeContainer
    {
        private List<Shape> shapes = new List<Shape>();

        public void Add(Shape shape)
        {
            shapes.Add(shape);
        }
        public void RemoveSelected()
        {
            shapes.RemoveAll(shape => shape.IsSelected);
        }

        public void DrawAll(Graphics g)
        {
            foreach (Shape shape in shapes)
            {
                shape.Draw(g);
            }
        }
        public void SelectAt(Point point, bool multiSelect)
        {
            if (!multiSelect)
            {
                foreach (Shape shape in shapes)
                {
                    shape.IsSelected = false;
                }
            }
            for (int i = shapes.Count - 1; i >= 0; i--)
            {
                if (shapes[i].Contains(point))
                {
                    shapes[i].IsSelected = true;
                    break;
                }
            }
        }
        public void MoveSelected(int dx, int dy, Size canvasSize)
        {
            foreach (Shape shape in shapes)
            {
                if (shape.IsSelected && !shape.CanMove(dx, dy, canvasSize))
                {
                    return;
                }
            }

            foreach (Shape shape in shapes)
            {
                if (shape.IsSelected)
                    shape.Move(dx, dy, canvasSize);
            }
        }
        public void ResizeSelected(int width, int height, Size canvasSize)
        {
            foreach(Shape shape in shapes)
            {
                if (shape.IsSelected)
                {
                    shape.Resize(width, height, canvasSize);
                }
            }
        }
        public void ResizeSelectedBy(int dx, int dy, Size canvasSize)
        {
            foreach (Shape shape in shapes)
            {
                if (shape.IsSelected &&
                    !shape.CanResizeBy(dx, dy, canvasSize))
                {
                    return;
                }
            }

            foreach (Shape shape in shapes)
            {
                if (shape.IsSelected)
                    shape.ResizeBy(dx, dy, canvasSize);
            }
        }
        public void ChangeSelectedColor(Color color)
        {
            foreach (Shape shape in shapes)
            {
                if (shape.IsSelected)
                {
                    shape.Color = color;
                }
            }
        }
    }
}
