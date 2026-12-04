using System.Drawing;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Paint_App.Commands;
using Paint_App.Models;
using Paint_App.Services;

namespace PaintApp.Tests
{
    [TestClass]
    public class HistoryTests
    {
        private static Shape Circle(int x)
        {
            return new Circle(new Point(x, 100), 20);
        }

        [TestMethod]
        public void CreateShape_AddsToEndAndSelects_UndoRedo()
        {
            var manager = new DocumentManager();
            Shape a = Circle(100);
            Assert.IsTrue(manager.CreateShape(a).IsValid);
            Assert.AreSame(a, manager.Selection.Selected);
            Assert.AreEqual(1, manager.Document.Shapes.Count);

            manager.Undo();
            Assert.AreEqual(0, manager.Document.Shapes.Count);
            Assert.IsNull(manager.Selection.Selected, "выделение снято после отмены создания");

            manager.Redo();
            Assert.AreEqual(1, manager.Document.Shapes.Count);
        }

        [TestMethod]
        public void InvalidShape_DoesNotChangeDocument()
        {
            var manager = new DocumentManager();
            ValidationResult result = manager.CreateShape(new Circle(new Point(10, 10), 50));
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(0, manager.Document.Shapes.Count);
            Assert.IsFalse(manager.History.CanUndo);
        }

        [TestMethod]
        public void UndoRemove_RestoresOriginalOrder()
        {
            var manager = new DocumentManager();
            Shape a = Circle(100), b = Circle(200), c = Circle(300);
            manager.CreateShape(a);
            manager.CreateShape(b);
            manager.CreateShape(c);
            manager.Selection.Select(a);
            manager.RemoveSelected();
            CollectionAssert.AreEqual(new[] { b, c }, manager.Document.Shapes);
            manager.Undo();
            CollectionAssert.AreEqual(new[] { a, b, c }, manager.Document.Shapes);
        }

        [TestMethod]
        public void UndoClear_RestoresAllShapes()
        {
            var manager = new DocumentManager();
            manager.CreateShape(Circle(100));
            manager.CreateShape(Circle(200));
            manager.Clear();
            Assert.AreEqual(0, manager.Document.Shapes.Count);
            manager.Undo();
            Assert.AreEqual(2, manager.Document.Shapes.Count);
        }

        [TestMethod]
        public void ChangeColor_OfSelectedShape_IsUndoable()
        {
            var manager = new DocumentManager();
            Shape a = Circle(100);
            manager.CreateShape(a);
            manager.ChangeColor(Color.Red, true);
            Assert.AreEqual(Color.Red, a.FillColor);
            manager.Undo();
            Assert.AreEqual(Color.Empty, a.FillColor);
        }

        [TestMethod]
        public void ApplyGeometry_ResizeIsUndoable_InvalidIsRejected()
        {
            var manager = new DocumentManager();
            var a = (Circle)Circle(100);
            manager.CreateShape(a);
            Shape before = a.Clone();
            var after = (Circle)a.Clone();
            after.Radius = 40;
            Assert.IsTrue(manager.ApplyGeometry(a, before, after).IsValid);
            Assert.AreEqual(40, a.Radius);
            manager.Undo();
            Assert.AreEqual(20, a.Radius);

            var bad = (Circle)a.Clone();
            bad.Radius = 299;
            Assert.IsFalse(manager.ApplyGeometry(a, a.Clone(), bad).IsValid);
            Assert.AreEqual(20, a.Radius, "некорректное изменение не применяется");
        }

        [TestMethod]
        public void NewCommandAfterUndo_ClearsRedo_AndHistoryIsLimited()
        {
            var history = new HistoryManager();
            var document = new Document();
            for (int i = 0; i < 105; i++)
            {
                history.Execute(new AddShapeCommand(document, new Circle(new Point(100, 100), 10)));
            }
            Assert.AreEqual(HistoryManager.MaxUndoCount, history.UndoCount);
            history.Undo();
            Assert.IsTrue(history.CanRedo);
            history.Execute(new AddShapeCommand(document, new Circle(new Point(200, 100), 10)));
            Assert.IsFalse(history.CanRedo);
        }

        [TestMethod]
        public void HitTest_ReturnsTopmostShape()
        {
            var manager = new DocumentManager();
            Shape lower = new Paint_App.Models.Rectangle(new Point(100, 100), 200, 200);
            Shape upper = new Circle(new Point(200, 200), 30);
            manager.CreateShape(lower);
            manager.CreateShape(upper);
            Assert.AreSame(upper, SelectionManager.HitTest(manager.Document, new Point(200, 200)));
            Assert.AreSame(lower, SelectionManager.HitTest(manager.Document, new Point(120, 120)));
        }

        [TestMethod]
        public void Save_WritesPng_AndResetsModifiedFlag()
        {
            var manager = new DocumentManager();
            manager.CreateShape(Circle(100));
            string path = Path.Combine(Path.GetTempPath(), "paintapp_test_" + System.Guid.NewGuid().ToString("N") + ".png");
            try
            {
                manager.Save(path);
                Assert.IsFalse(manager.Document.IsModified);
                using (var image = Image.FromFile(path))
                {
                    Assert.AreEqual(1000, image.Width);
                    Assert.AreEqual(600, image.Height);
                    Assert.AreEqual(System.Drawing.Imaging.ImageFormat.Png.Guid, image.RawFormat.Guid);
                }
                manager.Save(path); // перезапись существующего файла через временный файл
                Assert.AreEqual(0, Directory.GetFiles(Path.GetTempPath(), "~" + Path.GetFileName(path) + "*.tmp").Length);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
