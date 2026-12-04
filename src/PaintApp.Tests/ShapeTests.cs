using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Paint_App.Models;
using Paint_App.Services;
using ModelRectangle = Paint_App.Models.Rectangle;

namespace PaintApp.Tests
{
    [TestClass]
    public class ShapeTests
    {
        private readonly ShapeManager templates = new ShapeManager();

        [TestMethod]
        public void Templates_CreateDefaultShapes_WithDefaultParameters()
        {
            Shape line = templates.Get(ShapeType.Line).CreateDefault(new Point(10, 20), Color.Black, Color.Empty, 2);
            Shape circle = templates.Get(ShapeType.Circle).CreateDefault(new Point(100, 100), Color.Black, Color.Red, 2);
            Shape square = templates.Get(ShapeType.Square).CreateDefault(new Point(100, 100), Color.Black, Color.Red, 2);
            Shape rect = templates.Get(ShapeType.Rectangle).CreateDefault(new Point(5, 5), Color.Black, Color.Red, 2);

            Assert.IsInstanceOfType(line, typeof(Line));
            Assert.AreEqual(new Point(110, 20), ((Line)line).End);
            Assert.AreEqual(50, ((Circle)circle).Radius);
            Assert.AreEqual(100, ((Square)square).Side);
            Assert.AreEqual(160, ((ModelRectangle)rect).Width);
            Assert.AreEqual(100, ((ModelRectangle)rect).Height);
            Assert.AreEqual(2, rect.StrokeWidth);
            Assert.AreEqual(Color.Empty, line.FillColor, "у линии нет заливки");
        }

        [TestMethod]
        public void CreateFromDrag_RectangleDraggedBackwards_IsNormalized()
        {
            Shape rect = templates.Get(ShapeType.Rectangle).CreateFromDrag(new Point(200, 150), new Point(100, 50), Color.Black, Color.Empty, 2);
            Assert.AreEqual(new System.Drawing.Rectangle(100, 50, 100, 100), rect.GetBounds());
        }

        [TestMethod]
        public void CreateFromDrag_CircleAndSquare_UseCenterAsAnchor()
        {
            var circle = (Circle)templates.Get(ShapeType.Circle).CreateFromDrag(new Point(100, 100), new Point(130, 140), Color.Black, Color.Empty, 2);
            var square = (Square)templates.Get(ShapeType.Square).CreateFromDrag(new Point(100, 100), new Point(130, 110), Color.Black, Color.Empty, 2);
            Assert.AreEqual(50, circle.Radius);
            Assert.AreEqual(60, square.Side);
        }

        [TestMethod]
        public void Contains_PointsInsideOnOutlineAndOutside()
        {
            var circle = new Circle(new Point(100, 100), 50) { StrokeWidth = 4 };
            Assert.IsTrue(circle.Contains(new Point(100, 100)));
            Assert.IsTrue(circle.Contains(new Point(151, 100)), "контур с допуском половины толщины");
            Assert.IsFalse(circle.Contains(new Point(160, 100)));

            var rect = new ModelRectangle(new Point(10, 10), 100, 50);
            Assert.IsTrue(rect.Contains(new Point(50, 30)));
            Assert.IsFalse(rect.Contains(new Point(200, 30)));
        }

        [TestMethod]
        public void LineContains_UsesDistanceToSegment()
        {
            var line = new Line(new Point(0, 0), new Point(100, 0)) { StrokeWidth = 2 };
            Assert.IsTrue(line.Contains(new Point(50, 3)));
            Assert.IsFalse(line.Contains(new Point(50, 10)));
            Assert.IsFalse(line.Contains(new Point(110, 0)), "за концом линии");
        }

        [TestMethod]
        public void MoveHandle_RectangleKeepsOppositeCorner()
        {
            var rect = new ModelRectangle(new Point(100, 100), 50, 40);
            rect.MoveHandle(2, new Point(200, 180)); // правый нижний угол
            Assert.AreEqual(new System.Drawing.Rectangle(100, 100, 100, 80), rect.GetBounds());
            rect.MoveHandle(0, new Point(250, 250)); // левый верхний угол за противоположный
            Assert.AreEqual(new System.Drawing.Rectangle(200, 180, 50, 70), rect.GetBounds());
        }

        [TestMethod]
        public void Clone_IsIndependentCopy()
        {
            var square = new Square(new Point(50, 50), 20) { FillColor = Color.Red };
            var copy = (Square)square.Clone();
            copy.Side = 40;
            copy.FillColor = Color.Blue;
            Assert.AreEqual(20, square.Side);
            Assert.AreEqual(Color.Red, square.FillColor);
        }
    }
}
