using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using PureJNI.Jvm;

namespace TestPureJNI
{
    // Starts a real JDK 8 JVM inside the test process, with the fake Minecraft classes on its classpath.
    // In the game, javaw.exe has already created the JVM before PureJNI.dll is injected: here the test does it,
    // then the PureJNI code finds it with JNI_GetCreatedJavaVMs exactly as in javaw.exe.
    // A process can create only one JVM and cannot recreate it: it is shared by all tests and never destroyed.
    [TestClass]
    public static unsafe class JvmHost
    {
        public static string JdkHome { get; private set; } = "";
        public static string JvmDll { get; private set; } = "";

        [StructLayout(LayoutKind.Sequential)]
        private struct JavaVMOption
        {
            public byte* optionString;
            public void* extraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct JavaVMInitArgs
        {
            public int version;
            public int nOptions;
            public JavaVMOption* options;
            public byte ignoreUnrecognized;
        }

        [AssemblyInitialize]
        public static void Start(TestContext _)
        {
            JdkHome = Metadata("TestJdkHome");
            JvmDll = Path.Combine(JdkHome, "jre", "bin", "server", "jvm.dll");
            if (!File.Exists(JvmDll))
                Assert.Fail($"jvm.dll introuvable : {JvmDll}");

            IntPtr jvm = NativeLibrary.Load(JvmDll);
            // JavaVm uses [LibraryImport("jvm.dll")]: in javaw.exe it is already loaded, here point it to the JDK.
            NativeLibrary.SetDllImportResolver(typeof(JavaVm).Assembly,
                (name, _, _) => name == "jvm.dll" ? jvm : IntPtr.Zero);

            var create = (delegate* unmanaged[Stdcall]<IntPtr*, void**, JavaVMInitArgs*, int>)NativeLibrary.GetExport(jvm, "JNI_CreateJavaVM");

            // Created on its own thread: that thread is attached by JNI_CreateJavaVM, then detached.
            int result = JniNative.JNI_ERR;
            var thread = new Thread(() =>
            {
                string[] opts =
                {
                    "-Djava.class.path=" + Metadata("JavaClassesDir"),
                    "-Xrs",          // no signal/console handlers: the CLR owns the process
                    "-Xmx64m",
                    "-Xcheck:jni",   // the JVM itself reports bad JNI calls from PureJNI
                };
                byte[][] bytes = opts.Select(o => Encoding.UTF8.GetBytes(o + "\0")).ToArray();
                var handles = bytes.Select(b => GCHandle.Alloc(b, GCHandleType.Pinned)).ToArray();
                try
                {
                    JavaVMOption* options = stackalloc JavaVMOption[opts.Length];
                    for (int i = 0; i < opts.Length; i++)
                        options[i] = new JavaVMOption { optionString = (byte*)handles[i].AddrOfPinnedObject() };
                    var args = new JavaVMInitArgs { version = JniNative.JNI_VERSION_1_8, nOptions = opts.Length, options = options };
                    IntPtr vm;
                    void* env;
                    result = create(&vm, &env, &args);
                    if (result == JniNative.JNI_OK)
                        ((JniNative.JavaVM*)vm)->functions->DetachCurrentThread(vm);
                }
                finally
                {
                    foreach (var h in handles) h.Free();
                }
            }, 16 * 1024 * 1024);
            thread.Start();
            thread.Join();

            Assert.AreEqual(JniNative.JNI_OK, result, "JNI_CreateJavaVM a échoué");
        }

        // Runs body on a fresh thread attached to the JVM (like the PureJNI bootstrap thread), then detaches it.
        public static void OnAttachedThread(Action<IntPtr> body)
        {
            Exception? error = null;
            var thread = new Thread(() =>
            {
                try
                {
                    Assert.IsTrue(JavaVm.Find(), "JNI_GetCreatedJavaVMs n'a trouvé aucune JVM");
                    JniNative.JNIEnv* env = JavaVm.Attach();
                    Assert.IsTrue(env != null, "AttachCurrentThread a échoué");
                    try { body((IntPtr)env); }
                    finally { JavaVm.Detach(); }
                }
                catch (Exception e) { error = e; }
            }, 4 * 1024 * 1024);
            thread.Start();
            thread.Join();
            if (error != null)
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
        }

        public static string Metadata(string key)
            => typeof(JvmHost).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a => a.Key == key).Value ?? "";
    }
}
