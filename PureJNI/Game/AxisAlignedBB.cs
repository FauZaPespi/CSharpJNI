using PureJNI.Jvm;
using C = PureJNI.Game.GameClasses;

namespace PureJNI.Game
{
    // net.minecraft.util.AxisAlignedBB (aug). Immutable in Java: all six bounds are final,
    // so a changed box is a new object (Create / Entity.BoundingBox setter).
    // Handle is a JNI local ref: release it with Dispose when done in a loop.
    public readonly unsafe struct AxisAlignedBB
    {
        private readonly JniNative.JNIEnv* _env;
        public readonly IntPtr Handle;

        internal AxisAlignedBB(JniNative.JNIEnv* env, IntPtr handle)
        {
            _env = env;
            Handle = handle;
        }

        public bool IsValid => Handle != IntPtr.Zero;

        public double MinX => Jni.GetDoubleField(_env, Handle, C.AabbMinX);
        public double MinY => Jni.GetDoubleField(_env, Handle, C.AabbMinY);
        public double MinZ => Jni.GetDoubleField(_env, Handle, C.AabbMinZ);
        public double MaxX => Jni.GetDoubleField(_env, Handle, C.AabbMaxX);
        public double MaxY => Jni.GetDoubleField(_env, Handle, C.AabbMaxY);
        public double MaxZ => Jni.GetDoubleField(_env, Handle, C.AabbMaxZ);

        // new AxisAlignedBB(x1, y1, z1, x2, y2, z2): Java sorts each axis into min/max.
        public static AxisAlignedBB Create(JniNative.JNIEnv* env, double x1, double y1, double z1, double x2, double y2, double z2)
        {
            JniNative.jvalue* args = stackalloc JniNative.jvalue[6];
            args[0].d = x1; args[1].d = y1; args[2].d = z1;
            args[3].d = x2; args[4].d = y2; args[5].d = z2;
            return new AxisAlignedBB(env, Jni.NewObject(env, C.AxisAlignedBB, C.AabbCtor, args));
        }

        public void Dispose() => Jni.DeleteLocalRef(_env, Handle);

        public override string ToString()
            => IsValid ? $"box[{MinX}, {MinY}, {MinZ} -> {MaxX}, {MaxY}, {MaxZ}]" : "box[null]";
    }
}
