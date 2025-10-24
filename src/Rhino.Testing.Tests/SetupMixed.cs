using NUnit.Framework.Internal;
using Rhino.Geometry;
using Rhino.Runtime.InProcess;
using Rhino.Testing.Fixtures;

namespace Rhino.Testing.Tests
{
    [RhinoTestFixture]
    public class SetupFromAttributeTest : RhinoTestFixture
    {
        [Test]
        public void Test() => Assert.True(true);


        private void RhinoDoc_NewDocument(object? sender, DocumentEventArgs e)
        {
            Console.Write($"New document created: {e.Document.Name}");
        }

        [Test, Apartment(ApartmentState.STA)]
        public void attributeCreateNewDocumentTest()
        {
            var invoke = RhinoApp.InvokeRequired;
            RhinoDoc.NewDocument += RhinoDoc_NewDocument;
            var newRhinoDoc = RhinoDoc.Create(null);
        }
    }

    [SetUpFixture, Apartment(ApartmentState.STA)]
    public sealed class SetupFixture : Rhino.Testing.Fixtures.RhinoSetupFixture
    {
        public override void OneTimeSetup() => base.OneTimeSetup();

        public override void OneTimeTearDown() => base.OneTimeTearDown();
    }

    public class SetupFromFixtureTest : RhinoTestFixture
    {
        [Test]
        public void Test() => Assert.True(true);

        private void RhinoDoc_NewDocument(object? sender, DocumentEventArgs e)
        {
            Console.Write($"New document created: {e.Document.Name}");
        }
        [Test]
        public void CreateNewDocumentTest()
        {
            var invoke = RhinoApp.InvokeRequired;
            RhinoDoc.NewDocument += RhinoDoc_NewDocument;
            var newRhinoDoc = RhinoDoc.Create(null);
        }
    }
}
