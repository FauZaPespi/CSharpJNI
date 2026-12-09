using PureJNI.Jvm;

namespace PureJNI.Game
{
    
    // EntityPlayerSP (bew), through the Entity (pk) fields and methods (see Entity.cs).
    public readonly unsafe struct Player
    {
        public readonly IntPtr Handle;
        private readonly Entity _e;

        internal Player(JniNative.JNIEnv* env, IntPtr handle)
        {
            Handle = handle;
            _e = new Entity(env, handle);
        }

        public bool IsValid => Handle != IntPtr.Zero;

        // Same handle seen as a plain Entity.
        public Entity Entity => _e;

        // ---- position / motion -------------------------------------------------------

        public double X { get => _e.X; set => _e.X = value; }
        public double Y { get => _e.Y; set => _e.Y = value; }
        public double Z { get => _e.Z; set => _e.Z = value; }

        public double PrevX { get => _e.PrevX; set => _e.PrevX = value; }
        public double PrevY { get => _e.PrevY; set => _e.PrevY = value; }
        public double PrevZ { get => _e.PrevZ; set => _e.PrevZ = value; }

        public double LastTickX { get => _e.LastTickX; set => _e.LastTickX = value; }
        public double LastTickY { get => _e.LastTickY; set => _e.LastTickY = value; }
        public double LastTickZ { get => _e.LastTickZ; set => _e.LastTickZ = value; }

        public double MotionX { get => _e.MotionX; set => _e.MotionX = value; }
        public double MotionY { get => _e.MotionY; set => _e.MotionY = value; }
        public double MotionZ { get => _e.MotionZ; set => _e.MotionZ = value; }

        // ---- rotation ----------------------------------------------------------------

        public float Yaw { get => _e.Yaw; set => _e.Yaw = value; }
        public float Pitch { get => _e.Pitch; set => _e.Pitch = value; }
        public float PrevYaw { get => _e.PrevYaw; set => _e.PrevYaw = value; }
        public float PrevPitch { get => _e.PrevPitch; set => _e.PrevPitch = value; }

        // ---- size / hitbox -----------------------------------------------------------

        // Hitbox/collision size (Entity.width / Entity.height).
        public float Width { get => _e.Width; set => _e.Width = value; }
        public float Height { get => _e.Height; set => _e.Height = value; }

        public float EyeHeight => _e.EyeHeight;

        // getEntityBoundingBox() / setEntityBoundingBox(). The getter returns a new local ref: Dispose it.
        public AxisAlignedBB BoundingBox { get => _e.BoundingBox; set => _e.BoundingBox = value; }

        // ---- state -------------------------------------------------------------------

        public float FallDistance { get => _e.FallDistance; set => _e.FallDistance = value; }
        public float StepHeight { get => _e.StepHeight; set => _e.StepHeight = value; }

        public bool OnGround { get => _e.OnGround; set => _e.OnGround = value; }
        public bool IsCollidedHorizontally => _e.IsCollidedHorizontally;
        public bool IsCollidedVertically => _e.IsCollidedVertically;
        public bool IsCollided => _e.IsCollided;
        public bool IsDead => _e.IsDead;
        public bool NoClip { get => _e.NoClip; set => _e.NoClip = value; }

        public int TicksExisted => _e.TicksExisted;
        public int HurtResistantTime { get => _e.HurtResistantTime; set => _e.HurtResistantTime = value; }
    }
}
