using System.Reflection.PortableExecutable;
using System.Text;
using PureJNI.Game;
using PureJNI.Jvm;
using static TestPureJNI.JniTestHelpers;

namespace TestPureJNI
{
    // US-03 / T03 : resolving the obfuscated 1.8.9 classes, fields and methods of Mappings.
    // Runs the real PureJNI code against the JVM started by JvmHost (fake classes in TestPureJNI/java).
    [TestClass]
    public sealed unsafe class US03_ClassResolutionTests
    {
        [TestMethod]
        public void TestValidClass()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                IntPtr ave = Jni.FindClassGlobal(env, Mappings.Minecraft.Class);
                Assert.AreNotEqual(IntPtr.Zero, ave, "FindClass(\"ave\")");
                Assert.IsFalse(Jni.ClearException(env), "aucune exception Java ne doit rester");

                // Every class, method and field of Mappings resolves, with the right signatures.
                Assert.IsTrue(GameClasses.Init(env), "GameClasses.Init: voir les 'mapping not found' dans la sortie");
                Assert.IsTrue(GameClasses.Ready);

                Minecraft mc = Minecraft.Get(env);
                Assert.IsTrue(mc.IsValid, "ave.A() doit renvoyer l'instance");
                Assert.AreEqual(60, mc.Fps);
            });
        }

        [TestMethod]
        public void TestWrongClass()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.AreEqual(IntPtr.Zero, Jni.FindClassGlobal(env, "zzz_does_not_exist"));
                // FindClass threw NoClassDefFoundError: FindClassGlobal must have cleared it,
                // otherwise the next JNI call on this thread is undefined behaviour.
                Assert.AreEqual(0, env->functions->ExceptionCheck(e), "exception Java pendante");
                Assert.AreNotEqual(IntPtr.Zero, Jni.FindClassGlobal(env, Mappings.Minecraft.Class), "le thread doit rester utilisable");
            });
        }

        [TestMethod]
        public void TestValidField()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                IntPtr pk = Jni.FindClassGlobal(env, Mappings.Entity.Class);
                Assert.AreNotEqual(IntPtr.Zero, Jni.GetFieldID(env, pk, Mappings.Entity.Width, Mappings.Entity.SizeSig));
                Assert.AreNotEqual(IntPtr.Zero, Jni.GetFieldID(env, pk, Mappings.Entity.Height, Mappings.Entity.SizeSig));
                Assert.AreNotEqual(IntPtr.Zero, Jni.GetFieldID(env, pk, Mappings.Entity.PosX, Mappings.Entity.PosSig));
                // Fields of Entity are reachable from the EntityPlayerSP subclass (bew).
                IntPtr bew = Jni.FindClassGlobal(env, "bew");
                Assert.AreNotEqual(IntPtr.Zero, Jni.GetFieldID(env, bew, Mappings.Entity.Width, Mappings.Entity.SizeSig));
            });
        }

        [TestMethod]
        public void TestWrongField()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                IntPtr pk = Jni.FindClassGlobal(env, Mappings.Entity.Class);
                // Unknown name, and right name with a wrong type (width is F, not D).
                Assert.AreEqual(IntPtr.Zero, Jni.GetFieldID(env, pk, "zzz", "F"));
                Assert.AreEqual(0, env->functions->ExceptionCheck(e));
                Assert.AreEqual(IntPtr.Zero, Jni.GetFieldID(env, pk, Mappings.Entity.Width, "D"));
                Assert.AreEqual(0, env->functions->ExceptionCheck(e));
                Assert.AreEqual(IntPtr.Zero, Jni.GetMethodID(env, pk, "zzz", "()V"));
                Assert.AreEqual(0, env->functions->ExceptionCheck(e));
            });
        }
    }
}
