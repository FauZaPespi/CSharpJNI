namespace PureJNI.Game
{
    public static class Mappings
    {
        public static class Minecraft
        {
            public const string Class = "ave";
            public const string GetMinecraft = "A", GetMinecraftSig = "()Lave;";      // static Minecraft getMinecraft()
            public const string GetDebugFps = "ai", GetDebugFpsSig = "()I";          // static int getDebugFPS()
            public const string GetSession = "L", GetSessionSig = "()Lavm;";         // Session getSession()
            public const string ThePlayer = "h", ThePlayerSig = "Lbew;";             // EntityPlayerSP thePlayer
            public const string Timer = "Y", TimerSig = "Lavl;";                     // Timer timer
        }

        public static class Timer
        {
            public const string Class = "avl";
            public const string TimerSpeed = "d", TimerSpeedSig = "F";               // float timerSpeed
        }

        public static class Session
        {
            public const string Class = "avm";
            public const string GetUsername = "c", GetUsernameSig = "()Ljava/lang/String;";
        }

        public static class Entity
        {
            public const string Class = "pk";
            public const string PosX = "s", PosY = "t", PosZ = "u", PosSig = "D";    // double posX/posY/posZ
            public const string PrevPosX = "p", PrevPosY = "q", PrevPosZ = "r";        // double prevPosX/Y/Z
            public const string LastTickPosX = "P", LastTickPosY = "Q", LastTickPosZ = "R"; // double lastTickPosX/Y/Z
            public const string MotionX = "v", MotionY = "w", MotionZ = "x";          // double motionX/Y/Z
            public const string RotationYaw = "y", RotationPitch = "z";              // float rotationYaw/Pitch
            public const string PrevRotationYaw = "A", PrevRotationPitch = "B";      // float prevRotationYaw/Pitch
            public const string Width = "J", Height = "K", SizeSig = "F";            // float width/height (hitbox)
            public const string FallDistance = "O", StepHeight = "S";                // float fallDistance/stepHeight
            public const string OnGround = "C", IsCollidedHorizontally = "D";       // boolean
            public const string IsCollidedVertically = "E", IsCollided = "F";       // boolean
            public const string IsDead = "I", NoClip = "T", BoolSig = "Z";            // boolean isDead/noClip
            public const string TicksExisted = "W", HurtResistantTime = "Z", IntSig = "I"; // int
            public const string GetEntityBoundingBox = "aR", GetEntityBoundingBoxSig = "()Laug;"; // AxisAlignedBB getEntityBoundingBox()
            public const string SetEntityBoundingBox = "a", SetEntityBoundingBoxSig = "(Laug;)V"; // void setEntityBoundingBox(AxisAlignedBB)
            public const string GetEyeHeight = "aS", GetEyeHeightSig = "()F";        // float getEyeHeight()
        }

        public static class AxisAlignedBB
        {
            public const string Class = "aug";
            public const string MinX = "a", MinY = "b", MinZ = "c", MaxX = "d", MaxY = "e", MaxZ = "f", CoordSig = "D"; // final double
            public const string Ctor = "<init>", CtorSig = "(DDDDDD)V";             // AxisAlignedBB(x1, y1, z1, x2, y2, z2)
        }

        // LWJGL 2 is not obfuscated.
        public static class LwjglMouse
        {
            public const string Class = "org/lwjgl/input/Mouse";
            public const string SetGrabbed = "setGrabbed", SetGrabbedSig = "(Z)V";
            public const string IsGrabbed = "isGrabbed", IsGrabbedSig = "()Z";
        }
    }
}
