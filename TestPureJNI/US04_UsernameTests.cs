using System.Reflection.PortableExecutable;
using System.Text;
using PureJNI.Game;
using PureJNI.Jvm;
using static TestPureJNI.JniTestHelpers;

namespace TestPureJNI
{
    // US-04 / T04 : reading the username through JNI (Minecraft -> Session -> username).
    // Runs the real PureJNI code against the JVM started by JvmHost (fake classes in TestPureJNI/java).
    [TestClass]
    public sealed unsafe class US04_UsernameTests
    {
        [TestMethod]
        public void TestJstringToCsharp()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.IsTrue(GameClasses.Init(env));
                Minecraft mc = Minecraft.Get(env);

                Assert.AreEqual("TestPlayer", mc.Session.Username);

                // Non-ASCII and supplementary characters: Java gives "modified UTF-8".
                try
                {
                    foreach (string name in new[] { "Éloïse_ß", "名前", "a😀b" })
                    {
                        SetUsername(env, name);
                        Assert.AreEqual(name, mc.Session.Username);
                    }
                }
                finally { SetUsername(env, "TestPlayer"); }

                Assert.IsNull(Jni.GetString(env, IntPtr.Zero));
            });
        }
    }
}
