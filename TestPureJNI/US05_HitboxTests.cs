using System.Reflection.PortableExecutable;
using System.Text;
using PureJNI.Game;
using PureJNI.Jvm;
using static TestPureJNI.JniTestHelpers;

namespace TestPureJNI
{
    // US-05 / T05 : writing Java fields through JNI (hitbox width/height, position, timer).
    // Runs the real PureJNI code against the JVM started by JvmHost (fake classes in TestPureJNI/java).
    [TestClass]
    public sealed unsafe class US05_HitboxTests
    {
        [TestMethod]
        public void TestEditField()
        {
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.IsTrue(GameClasses.Init(env));
                Minecraft mc = Minecraft.Get(env);
                Player player = mc.Player;
                Assert.IsTrue(player.IsValid, "thePlayer");

                Assert.AreEqual(0.6f, player.Width);
                Assert.AreEqual(1.8f, player.Height);
                try
                {
                    player.Width = 2.5f;
                    player.Height = 3.25f;
                    // Read back from the Java side: the write is really in the JVM object, not a C# copy.
                    Assert.AreEqual(2.5f, ProbeFloat(env, "width"));
                    Assert.AreEqual(3.25f, ProbeFloat(env, "height"));

                    player.X = 123.5;
                    Assert.AreEqual(123.5, ProbeDouble(env, "posX"));

                    PureJNI.Game.Timer timer = mc.Timer;
                    timer.Speed = 2f;
                    Assert.AreEqual(2f, ProbeFloat(env, "timerSpeed"));
                    timer.Speed = 1f;
                }
                finally
                {
                    player.Width = 0.6f;
                    player.Height = 1.8f;
                    player.X = 0;
                }
            });
        }

        [TestMethod]
        public void TestNoPlayerInMenu()
        {
            // In the main menu thePlayer is null: PureJNI must see an invalid player, not crash.
            JvmHost.OnAttachedThread(e =>
            {
                var env = (JniNative.JNIEnv*)e;
                Assert.IsTrue(GameClasses.Init(env));
                CallProbeVoid(env, "clearPlayer");
                try { Assert.IsFalse(Minecraft.Get(env).Player.IsValid); }
                finally { CallProbeVoid(env, "resetPlayer"); }
            });
        }
    }
}
