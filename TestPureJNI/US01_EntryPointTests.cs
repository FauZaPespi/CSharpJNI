using System.Reflection.PortableExecutable;
using System.Text;
using PureJNI.Game;
using PureJNI.Jvm;
using static TestPureJNI.JniTestHelpers;

namespace TestPureJNI
{
    // US-01 / T01 : the DLL that the injector loads into javaw.exe. AllocConsole itself only shows in game (manual check).
    // Runs the real PureJNI code against the JVM started by JvmHost (fake classes in TestPureJNI/java).
    [TestClass]
    public sealed unsafe class US01_EntryPointTests
    {
        [TestMethod]
        public void TestValidEntryPoint()
        {
            string dll = JvmHost.Metadata("PublishedPureJNI");
            if (!File.Exists(dll))
                Assert.Inconclusive($"PureJNI.dll pas publié : {dll} (dotnet publish -c Release -r win-x64)");

            byte[] image = File.ReadAllBytes(dll);
            using var pe = new PEReader(new MemoryStream(image));
            PEHeaders h = pe.PEHeaders;

            Assert.AreEqual(Machine.Amd64, h.CoffHeader.Machine, "javaw.exe est 64 bits");
            Assert.IsTrue(h.IsDll, "doit être une DLL");
            CollectionAssert.Contains(ExportNames(pe), "DllMain");

            foreach (string res in new[] { "native.minhook.x64.dll", "native.cimgui.dll", "native.ImGuiImpl.dll" })
                Assert.IsTrue(image.AsSpan().IndexOf(Encoding.UTF8.GetBytes(res)) >= 0, $"ressource {res} absente");
        }
    }
}
