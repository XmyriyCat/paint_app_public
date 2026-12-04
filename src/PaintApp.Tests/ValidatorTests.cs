using System.Collections.Generic;
using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Paint_App.Models;
using Paint_App.Services;
using ModelRectangle = Paint_App.Models.Rectangle;

namespace PaintApp.Tests
{
    [TestClass]
    public class ValidatorTests
    {
        private static readonly Size Canvas = Document.DefaultCanvasSize;

        [TestMethod]
        public void ParseIntegers_NonNumeric_ReportsEnterInteger()
        {
            var result = new ValidationResult();
            Dictionary<string, int> values = ShapeValidator.ParseIntegers(
                new Dictionary<string, string> { { "Xc", "12" }, { "Yc", "a" } }, result);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Yc", result.Errors[0].Parameter);
            Assert.AreEqual("Введите целое число", result.Errors[0].Message);
            Assert.AreEqual(12, values["Xc"]);
        }

        [TestMethod]
        public void CircleRadius_Bounds()
        {
            Assert.IsTrue(ShapeValidator.Validate(new Circle(new Point(500, 300), 1), Canvas).IsValid);
            Assert.IsTrue(ShapeValidator.Validate(new Circle(new Point(500, 300), 290), Canvas).IsValid);
            ValidationResult tooBig = ShapeValidator.Validate(new Circle(new Point(500, 300), 400), Canvas);
            Assert.IsFalse(tooBig.IsValid);
            Assert.AreEqual("Radius", tooBig.Errors[0].Parameter);
            Assert.IsFalse(ShapeValidator.Validate(new Circle(new Point(500, 300), 0), Canvas).IsValid);
        }

        [TestMethod]
        public void DegenerateShapes_AreRejected()
        {
            Assert.IsFalse(ShapeValidator.Validate(new Line(new Point(10, 10), new Point(10, 10)), Canvas).IsValid);
            Assert.IsFalse(ShapeValidator.Validate(new ModelRectangle(new Point(10, 10), 1, 50), Canvas).IsValid);
            Assert.IsFalse(ShapeValidator.Validate(new Square(new Point(100, 100), 1), Canvas).IsValid);
        }

        [TestMethod]
        public void ShapeOutsideCanvas_IsRejected_WithStrokeWidthTaken()
        {
            var nearEdge = new Circle(new Point(50, 50), 49) { StrokeWidth = 2 };
            Assert.IsTrue(ShapeValidator.Validate(nearEdge, Canvas).IsValid);
            nearEdge.StrokeWidth = 6;
            ValidationResult result = ShapeValidator.Validate(nearEdge, Canvas);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(ShapeValidator.BoundsParameter, result.Errors[0].Parameter);
            Assert.AreEqual("Фигура выходит за границы рабочей области", result.FirstMessage);
        }

        [TestMethod]
        public void StrokeWidth_Range()
        {
            var result = new ValidationResult();
            ShapeValidator.ValidateStrokeWidth(21, result);
            Assert.IsFalse(result.IsValid);
            result = new ValidationResult();
            ShapeValidator.ValidateStrokeWidth(20, result);
            Assert.IsTrue(result.IsValid);
        }
    }
}
