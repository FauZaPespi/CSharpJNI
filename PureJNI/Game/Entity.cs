using PureJNI.Jvm;
using C = PureJNI.Game.GameClasses;

namespace PureJNI.Game
{
    // net.minecraft.entity.Entity (pk). Works on any subclass handle (players, mobs, items...).
    public readonly unsafe struct Entity
    {
        private readonly JniNative.JNIEnv* _env;
        public readonly IntPtr Handle;

        internal Entity(JniNative.JNIEnv* env, IntPtr handle)
        {
            _env = env;
            Handle = handle;
        }

        public bool IsValid => Handle != IntPtr.Zero;

        // ---- position / motion -------------------------------------------------------

        public double X { get => GetD(C.EntityPosX); set => SetD(C.EntityPosX, value); }
        public double Y { get => GetD(C.EntityPosY); set => SetD(C.EntityPosY, value); }
        public double Z { get => GetD(C.EntityPosZ); set => SetD(C.EntityPosZ, value); }

        public double PrevX { get => GetD(C.EntityPrevPosX); set => SetD(C.EntityPrevPosX, value); }
        public double PrevY { get => GetD(C.EntityPrevPosY); set => SetD(C.EntityPrevPosY, value); }
        public double PrevZ { get => GetD(C.EntityPrevPosZ); set => SetD(C.EntityPrevPosZ, value); }

        // Position at the start of the tick: lerp with X/Y/Z by partialTicks for render.
        public double LastTickX { get => GetD(C.EntityLastTickPosX); set => SetD(C.EntityLastTickPosX, value); }
        public double LastTickY { get => GetD(C.EntityLastTickPosY); set => SetD(C.EntityLastTickPosY, value); }
        public double LastTickZ { get => GetD(C.EntityLastTickPosZ); set => SetD(C.EntityLastTickPosZ, value); }

        public double MotionX { get => GetD(C.EntityMotionX); set => SetD(C.EntityMotionX, value); }
        public double MotionY { get => GetD(C.EntityMotionY); set => SetD(C.EntityMotionY, value); }
        public double MotionZ { get => GetD(C.EntityMotionZ); set => SetD(C.EntityMotionZ, value); }

        // ---- rotation ----------------------------------------------------------------

        public float Yaw { get => GetF(C.EntityRotationYaw); set => SetF(C.EntityRotationYaw, value); }
        public float Pitch { get => GetF(C.EntityRotationPitch); set => SetF(C.EntityRotationPitch, value); }
        public float PrevYaw { get => GetF(C.EntityPrevRotationYaw); set => SetF(C.EntityPrevRotationYaw, value); }
        public float PrevPitch { get => GetF(C.EntityPrevRotationPitch); set => SetF(C.EntityPrevRotationPitch, value); }

        // ---- size / hitbox -----------------------------------------------------------

        // Hitbox/collision size (Entity.width / Entity.height).
        public float Width { get => GetF(C.EntityWidth); set => SetF(C.EntityWidth, value); }
        public float Height { get => GetF(C.EntityHeight); set => SetF(C.EntityHeight, value); }

        public float EyeHeight => Jni.CallFloatMethod(_env, Handle, C.EntityGetEyeHeight);

        // getEntityBoundingBox() / setEntityBoundingBox(). The getter returns a new local ref.
        public AxisAlignedBB BoundingBox
        {
            get => new(_env, Jni.CallObjectMethod(_env, Handle, C.EntityGetEntityBoundingBox));
            set
            {
                JniNative.jvalue arg = default;
                arg.l = value.Handle;
                Jni.CallVoidMethod(_env, Handle, C.EntitySetEntityBoundingBox, arg);
            }
        }

        // ---- state -------------------------------------------------------------------

        public float FallDistance { get => GetF(C.EntityFallDistance); set => SetF(C.EntityFallDistance, value); }
        public float StepHeight { get => GetF(C.EntityStepHeight); set => SetF(C.EntityStepHeight, value); }

        public bool OnGround { get => GetZ(C.EntityOnGround); set => SetZ(C.EntityOnGround, value); }
        public bool IsCollidedHorizontally => GetZ(C.EntityIsCollidedHorizontally);
        public bool IsCollidedVertically => GetZ(C.EntityIsCollidedVertically);
        public bool IsCollided => GetZ(C.EntityIsCollided);
        public bool IsDead => GetZ(C.EntityIsDead);
        public bool NoClip { get => GetZ(C.EntityNoClip); set => SetZ(C.EntityNoClip, value); }

        public int TicksExisted => Jni.GetIntField(_env, Handle, C.EntityTicksExisted);
        public int HurtResistantTime { get => Jni.GetIntField(_env, Handle, C.EntityHurtResistantTime); set => Jni.SetIntField(_env, Handle, C.EntityHurtResistantTime, value); }

        // ---- helpers -----------------------------------------------------------------

        private double GetD(IntPtr f) => Jni.GetDoubleField(_env, Handle, f);
        private void SetD(IntPtr f, double v) => Jni.SetDoubleField(_env, Handle, f, v);
        private float GetF(IntPtr f) => Jni.GetFloatField(_env, Handle, f);
        private void SetF(IntPtr f, float v) => Jni.SetFloatField(_env, Handle, f, v);
        private bool GetZ(IntPtr f) => Jni.GetBooleanField(_env, Handle, f);
        private void SetZ(IntPtr f, bool v) => Jni.SetBooleanField(_env, Handle, f, v);
    }
}
