using System.Reflection.PortableExecutable;
using System.Text;
using PureJNI.Game;
using PureJNI.Jvm;
using static TestPureJNI.JniTestHelpers;

namespace TestPureJNI
{
    // T06 : detaching the thread and freeing JNI references.
    // Runs the real PureJNI code against the JVM started by JvmHost (fake classes in TestPureJNI/java).
    [TestClass]
    public sealed unsafe class T06_DetachTests
    {
        [TestMethod]
        public void TestDetachThread()
        {
            RunOnNewThread(() =>
            {
                Assert.IsTrue(JavaVm.Find());
                Assert.IsTrue(JavaVm.Attach() != null);
                JavaVm.Detach();
                Assert.IsTrue(JavaVm.GetEnv() == null, "le thread doit être détaché (JNI_EDETACHED)");
                // Detach then reattach, as when the module worker restarts.
                Assert.IsTrue(JavaVm.Attach() != null);
                JavaVm.Detach();
            });

            // The JVM is still usable by another thread after the detach (the game keeps running).
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.IsTrue(GameClasses.Init(env));
                Assert.AreEqual("TestPlayer", Minecraft.Get(env).Session.Username);
            });
        }

        [TestMethod]
        public void TestNoLocalRefLeak()
        {
            // The module worker never returns to Java, so its local refs are only freed if PureJNI deletes them.
            // Reading the username every tick must not leak: 100k reads would exhaust the local ref table.
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.IsTrue(GameClasses.Init(env));
                Minecraft mc = Minecraft.Get(env);
                for (int i = 0; i < 100_000; i++)
                {
                    Session session = mc.Session;
                    Assert.AreEqual("TestPlayer", session.Username);
                    Jni.DeleteLocalRef(env, session.Handle);
                }

                Assert.AreEqual(JniNative.JNI_OK, env->functions->PushLocalFrame(e, 16));
                env->functions->PopLocalFrame(e, IntPtr.Zero);
            });
        }
    }
}
