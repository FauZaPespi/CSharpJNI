using System.Reflection.PortableExecutable;
using System.Text;
using PureJNI.Game;
using PureJNI.Jvm;
using static TestPureJNI.JniTestHelpers;

namespace TestPureJNI
{
    // US-02 / T02 : finding the JVM and getting a JNIEnv with P/Invoke only.
    // Runs the real PureJNI code against the JVM started by JvmHost (fake classes in TestPureJNI/java).
    [TestClass]
    public sealed unsafe class US02_JvmTests
    {
        [TestMethod]
        public void TestValidJvm()
        {
            RunOnNewThread(() =>
            {
                Assert.IsTrue(JavaVm.Find(), "JNI_GetCreatedJavaVMs doit trouver la JVM");
                Assert.IsTrue(JavaVm.IsFound);
                Assert.IsTrue(JavaVm.GetEnv() == null, "thread pas encore attaché");
            });
        }

        [TestMethod]
        public void TestValidJNIEnv()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.IsTrue(env->functions != null, "table de fonctions JNI nulle");
                Assert.AreEqual(JniNative.JNI_VERSION_1_8, env->functions->GetVersion(e));
                Assert.IsTrue(JavaVm.GetEnv() == env);
                Assert.IsTrue(JavaVm.Attach() == env);
            });
        }
    }
}
