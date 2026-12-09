using System.Reflection.PortableExecutable;
using System.Runtime.ExceptionServices;
using System.Text;
using PureJNI.Jvm;

namespace TestPureJNI
{
    // Shared by the user story test classes: threads, calls to the Java-side TestProbe, PE export reading.
    internal static unsafe class JniTestHelpers
    {
        internal static void RunOnNewThread(Action body)
        {
            Exception? error = null;
            var thread = new Thread(() =>
            {
                try { body(); }
                catch (Exception ex) { error = ex; }
            });
            thread.Start();
            thread.Join();
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }

        internal static IntPtr Probe(JniNative.JNIEnv* env) => Jni.FindClassGlobal(env, "TestProbe");

        internal static float ProbeFloat(JniNative.JNIEnv* env, string name)
        {
            IntPtr c = Probe(env);
            return env->functions->CallStaticFloatMethodA((IntPtr)env, c, Jni.GetStaticMethodID(env, c, name, "()F"), null);
        }

        internal static double ProbeDouble(JniNative.JNIEnv* env, string name)
        {
            IntPtr c = Probe(env);
            return env->functions->CallStaticDoubleMethodA((IntPtr)env, c, Jni.GetStaticMethodID(env, c, name, "()D"), null);
        }

        internal static void CallProbeVoid(JniNative.JNIEnv* env, string name)
        {
            IntPtr c = Probe(env);
            env->functions->CallStaticVoidMethodA((IntPtr)env, c, Jni.GetStaticMethodID(env, c, name, "()V"), null);
        }

        internal static void SetUsername(JniNative.JNIEnv* env, string name)
        {
            IntPtr c = Probe(env);
            IntPtr m = Jni.GetStaticMethodID(env, c, "setUsername", "(Ljava/lang/String;)V");
            // NewString takes UTF-16, so the setup does not depend on the modified-UTF-8 path being tested.
            fixed (char* chars = name)
            {
                IntPtr str = env->functions->NewString((IntPtr)env, (ushort*)chars, name.Length);
                var arg = new JniNative.jvalue { l = str };
                env->functions->CallStaticVoidMethodA((IntPtr)env, c, m, &arg);
                Jni.DeleteLocalRef(env, str);
            }
        }

        internal static List<string> ExportNames(PEReader pe)
        {
            var names = new List<string>();
            DirectoryEntry dir = pe.PEHeaders.PEHeader!.ExportTableDirectory;
            if (dir.Size == 0) return names;
            var table = pe.GetSectionData(dir.RelativeVirtualAddress).GetReader();
            table.Offset = 24;                  // IMAGE_EXPORT_DIRECTORY.NumberOfNames
            int count = table.ReadInt32();
            table.Offset = 32;                  // AddressOfNames
            var namePtrs = pe.GetSectionData(table.ReadInt32()).GetReader();
            for (int i = 0; i < count; i++)
            {
                var name = pe.GetSectionData(namePtrs.ReadInt32()).GetReader();
                var sb = new StringBuilder();
                for (byte b; (b = name.ReadByte()) != 0;) sb.Append((char)b);
                names.Add(sb.ToString());
            }
            return names;
        }
    }
}
