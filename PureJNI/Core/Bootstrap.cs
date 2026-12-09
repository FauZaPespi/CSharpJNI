using System.Runtime.InteropServices;
using HexaGen.Runtime;
using PureJNI.Game;
using PureJNI.Hook;
using PureJNI.Jvm;
using PureJNI.Modules;
using PureJNI.Native;

namespace PureJNI.Core
{
    internal static unsafe class Bootstrap
    {
        [UnmanagedCallersOnly]
        public static uint ThreadMain(IntPtr parameter)
        {
            try
            {
                Run();
            }
            catch (Exception e)
            {
                Log.Error($"bootstrap failed: {e}");
            }
            return 0;
        }

        private static void Run()
        {
            OpenConsole();
            string dir = ModuleDirectory();
            Log.Info($"PureJNI loaded from {dir}");

            if (!JavaVm.Find())
            {
                Log.Error("no JVM found");
                return;
            }
            JniNative.JNIEnv* env = JavaVm.Attach();
            if (env == null)
            {
                Log.Error("AttachCurrentThread failed");
                return;
            }
            if (!GameClasses.Init(env))
            {
                Log.Error("mappings failed, stopping");
                JavaVm.Detach();
                return;
            }
            Log.Info("JVM attached, mappings resolved");

            Log.Info("extracting native DLLs");
            string nativeDir = NativeDeps.Extract();
            Log.Info($"native DLLs in {nativeDir}");
            LibraryLoader.CustomLoadFolders.Add(nativeDir);
            Log.Info("loading MinHook");
            MinHook.Load(Path.Combine(nativeDir, NativeDeps.MinHook));
            NativeLibrary.Load(Path.Combine(nativeDir, NativeDeps.CImGui));
            NativeLibrary.Load(Path.Combine(nativeDir, NativeDeps.ImGuiImpl));

            Log.Info("installing SwapBuffers hook");
            if (!SwapBuffersHook.Install())
                Log.Error("SwapBuffers hook failed, no menu");

            Log.Info("module worker started, press INSERT in game for the menu");
            ModuleManager.Run(env);

            JavaVm.Detach();
            Log.Info("module worker stopped");
        }

        // Opens a visible console and sends Console output to it.
        // A launcher (Prism...) starts javaw.exe with CREATE_NO_WINDOW and stdout piped to its log view: the process
        // then already has a hidden console, AllocConsole fails, and stdout still goes to the launcher's pipe.
        // So: drop the hidden console, create our own, and point stdout/stderr at it (CONOUT$).
        private static void OpenConsole()
        {
            Kernel32.FreeConsole();
            Kernel32.AllocConsole();
            IntPtr conout = Kernel32.CreateFile("CONOUT$", Kernel32.GENERIC_READ | Kernel32.GENERIC_WRITE,
                Kernel32.FILE_SHARE_READ | Kernel32.FILE_SHARE_WRITE, IntPtr.Zero, Kernel32.OPEN_EXISTING, 0, IntPtr.Zero);
            if (conout == IntPtr.Zero || conout == new IntPtr(-1)) return;
            Kernel32.SetStdHandle(Kernel32.STD_OUTPUT_HANDLE, conout);
            Kernel32.SetStdHandle(Kernel32.STD_ERROR_HANDLE, conout);
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            Console.SetError(new StreamWriter(Console.OpenStandardError()) { AutoFlush = true });
        }

        private static string ModuleDirectory()
        {
            char* buffer = stackalloc char[1024];
            uint length = Kernel32.GetModuleFileName(Entrypoint.Module, buffer, 1024);
            string path = new string(buffer, 0, (int)length);
            return Path.GetDirectoryName(path) ?? AppContext.BaseDirectory;
        }
    }
}
