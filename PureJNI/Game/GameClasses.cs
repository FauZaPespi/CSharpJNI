using PureJNI.Jvm;
using M = PureJNI.Game.Mappings;

namespace PureJNI.Game
{
    public static unsafe class GameClasses
    {
        public static IntPtr Minecraft, Timer, Session, Entity, AxisAlignedBB, Mouse;

        public static IntPtr MinecraftGetMinecraft, MinecraftGetDebugFps, MinecraftGetSession, MinecraftThePlayer, MinecraftTimer;
        public static IntPtr TimerSpeed;
        public static IntPtr SessionGetUsername;
        public static IntPtr EntityPosX, EntityPosY, EntityPosZ, EntityWidth, EntityHeight;
        public static IntPtr EntityPrevPosX, EntityPrevPosY, EntityPrevPosZ, EntityLastTickPosX, EntityLastTickPosY, EntityLastTickPosZ;
        public static IntPtr EntityMotionX, EntityMotionY, EntityMotionZ;
        public static IntPtr EntityRotationYaw, EntityRotationPitch, EntityPrevRotationYaw, EntityPrevRotationPitch;
        public static IntPtr EntityFallDistance, EntityStepHeight;
        public static IntPtr EntityOnGround, EntityIsCollidedHorizontally, EntityIsCollidedVertically, EntityIsCollided, EntityIsDead, EntityNoClip;
        public static IntPtr EntityTicksExisted, EntityHurtResistantTime;
        public static IntPtr EntityGetEntityBoundingBox, EntitySetEntityBoundingBox, EntityGetEyeHeight;
        public static IntPtr AabbMinX, AabbMinY, AabbMinZ, AabbMaxX, AabbMaxY, AabbMaxZ, AabbCtor;
        public static IntPtr MouseSetGrabbed, MouseIsGrabbed;

        private static readonly object InitLock = new();
        private static volatile bool _ready;
        public static bool Ready => _ready;

        public static bool Init(JniNative.JNIEnv* env)
        {
            lock (InitLock)
            {
                if (_ready) return true;
                bool ok = true;

                Minecraft = Class(env, M.Minecraft.Class, ref ok);
                Timer = Class(env, M.Timer.Class, ref ok);
                Session = Class(env, M.Session.Class, ref ok);
                Entity = Class(env, M.Entity.Class, ref ok);
                AxisAlignedBB = Class(env, M.AxisAlignedBB.Class, ref ok);
                Mouse = Class(env, M.LwjglMouse.Class, ref ok);
                if (!ok) return false;

                MinecraftGetMinecraft = Check(Jni.GetStaticMethodID(env, Minecraft, M.Minecraft.GetMinecraft, M.Minecraft.GetMinecraftSig), "Minecraft.getMinecraft", ref ok);
                MinecraftGetDebugFps = Check(Jni.GetStaticMethodID(env, Minecraft, M.Minecraft.GetDebugFps, M.Minecraft.GetDebugFpsSig), "Minecraft.getDebugFPS", ref ok);
                MinecraftGetSession = Check(Jni.GetMethodID(env, Minecraft, M.Minecraft.GetSession, M.Minecraft.GetSessionSig), "Minecraft.getSession", ref ok);
                MinecraftThePlayer = Check(Jni.GetFieldID(env, Minecraft, M.Minecraft.ThePlayer, M.Minecraft.ThePlayerSig), "Minecraft.thePlayer", ref ok);
                MinecraftTimer = Check(Jni.GetFieldID(env, Minecraft, M.Minecraft.Timer, M.Minecraft.TimerSig), "Minecraft.timer", ref ok);
                TimerSpeed = Check(Jni.GetFieldID(env, Timer, M.Timer.TimerSpeed, M.Timer.TimerSpeedSig), "Timer.timerSpeed", ref ok);
                SessionGetUsername = Check(Jni.GetMethodID(env, Session, M.Session.GetUsername, M.Session.GetUsernameSig), "Session.getUsername", ref ok);
                EntityPosX = Check(Jni.GetFieldID(env, Entity, M.Entity.PosX, M.Entity.PosSig), "Entity.posX", ref ok);
                EntityPosY = Check(Jni.GetFieldID(env, Entity, M.Entity.PosY, M.Entity.PosSig), "Entity.posY", ref ok);
                EntityPosZ = Check(Jni.GetFieldID(env, Entity, M.Entity.PosZ, M.Entity.PosSig), "Entity.posZ", ref ok);
                EntityWidth = Check(Jni.GetFieldID(env, Entity, M.Entity.Width, M.Entity.SizeSig), "Entity.width", ref ok);
                EntityHeight = Check(Jni.GetFieldID(env, Entity, M.Entity.Height, M.Entity.SizeSig), "Entity.height", ref ok);
                EntityPrevPosX = Field(env, Entity, M.Entity.PrevPosX, M.Entity.PosSig, "Entity.prevPosX", ref ok);
                EntityPrevPosY = Field(env, Entity, M.Entity.PrevPosY, M.Entity.PosSig, "Entity.prevPosY", ref ok);
                EntityPrevPosZ = Field(env, Entity, M.Entity.PrevPosZ, M.Entity.PosSig, "Entity.prevPosZ", ref ok);
                EntityLastTickPosX = Field(env, Entity, M.Entity.LastTickPosX, M.Entity.PosSig, "Entity.lastTickPosX", ref ok);
                EntityLastTickPosY = Field(env, Entity, M.Entity.LastTickPosY, M.Entity.PosSig, "Entity.lastTickPosY", ref ok);
                EntityLastTickPosZ = Field(env, Entity, M.Entity.LastTickPosZ, M.Entity.PosSig, "Entity.lastTickPosZ", ref ok);
                EntityMotionX = Field(env, Entity, M.Entity.MotionX, M.Entity.PosSig, "Entity.motionX", ref ok);
                EntityMotionY = Field(env, Entity, M.Entity.MotionY, M.Entity.PosSig, "Entity.motionY", ref ok);
                EntityMotionZ = Field(env, Entity, M.Entity.MotionZ, M.Entity.PosSig, "Entity.motionZ", ref ok);
                EntityRotationYaw = Field(env, Entity, M.Entity.RotationYaw, M.Entity.SizeSig, "Entity.rotationYaw", ref ok);
                EntityRotationPitch = Field(env, Entity, M.Entity.RotationPitch, M.Entity.SizeSig, "Entity.rotationPitch", ref ok);
                EntityPrevRotationYaw = Field(env, Entity, M.Entity.PrevRotationYaw, M.Entity.SizeSig, "Entity.prevRotationYaw", ref ok);
                EntityPrevRotationPitch = Field(env, Entity, M.Entity.PrevRotationPitch, M.Entity.SizeSig, "Entity.prevRotationPitch", ref ok);
                EntityFallDistance = Field(env, Entity, M.Entity.FallDistance, M.Entity.SizeSig, "Entity.fallDistance", ref ok);
                EntityStepHeight = Field(env, Entity, M.Entity.StepHeight, M.Entity.SizeSig, "Entity.stepHeight", ref ok);
                EntityOnGround = Field(env, Entity, M.Entity.OnGround, M.Entity.BoolSig, "Entity.onGround", ref ok);
                EntityIsCollidedHorizontally = Field(env, Entity, M.Entity.IsCollidedHorizontally, M.Entity.BoolSig, "Entity.isCollidedHorizontally", ref ok);
                EntityIsCollidedVertically = Field(env, Entity, M.Entity.IsCollidedVertically, M.Entity.BoolSig, "Entity.isCollidedVertically", ref ok);
                EntityIsCollided = Field(env, Entity, M.Entity.IsCollided, M.Entity.BoolSig, "Entity.isCollided", ref ok);
                EntityIsDead = Field(env, Entity, M.Entity.IsDead, M.Entity.BoolSig, "Entity.isDead", ref ok);
                EntityNoClip = Field(env, Entity, M.Entity.NoClip, M.Entity.BoolSig, "Entity.noClip", ref ok);
                EntityTicksExisted = Field(env, Entity, M.Entity.TicksExisted, M.Entity.IntSig, "Entity.ticksExisted", ref ok);
                EntityHurtResistantTime = Field(env, Entity, M.Entity.HurtResistantTime, M.Entity.IntSig, "Entity.hurtResistantTime", ref ok);
                EntityGetEntityBoundingBox = Check(Jni.GetMethodID(env, Entity, M.Entity.GetEntityBoundingBox, M.Entity.GetEntityBoundingBoxSig), "Entity.getEntityBoundingBox", ref ok);
                EntitySetEntityBoundingBox = Check(Jni.GetMethodID(env, Entity, M.Entity.SetEntityBoundingBox, M.Entity.SetEntityBoundingBoxSig), "Entity.setEntityBoundingBox", ref ok);
                EntityGetEyeHeight = Check(Jni.GetMethodID(env, Entity, M.Entity.GetEyeHeight, M.Entity.GetEyeHeightSig), "Entity.getEyeHeight", ref ok);
                AabbMinX = Field(env, AxisAlignedBB, M.AxisAlignedBB.MinX, M.AxisAlignedBB.CoordSig, "AxisAlignedBB.minX", ref ok);
                AabbMinY = Field(env, AxisAlignedBB, M.AxisAlignedBB.MinY, M.AxisAlignedBB.CoordSig, "AxisAlignedBB.minY", ref ok);
                AabbMinZ = Field(env, AxisAlignedBB, M.AxisAlignedBB.MinZ, M.AxisAlignedBB.CoordSig, "AxisAlignedBB.minZ", ref ok);
                AabbMaxX = Field(env, AxisAlignedBB, M.AxisAlignedBB.MaxX, M.AxisAlignedBB.CoordSig, "AxisAlignedBB.maxX", ref ok);
                AabbMaxY = Field(env, AxisAlignedBB, M.AxisAlignedBB.MaxY, M.AxisAlignedBB.CoordSig, "AxisAlignedBB.maxY", ref ok);
                AabbMaxZ = Field(env, AxisAlignedBB, M.AxisAlignedBB.MaxZ, M.AxisAlignedBB.CoordSig, "AxisAlignedBB.maxZ", ref ok);
                AabbCtor = Check(Jni.GetMethodID(env, AxisAlignedBB, M.AxisAlignedBB.Ctor, M.AxisAlignedBB.CtorSig), "AxisAlignedBB.<init>", ref ok);
                MouseSetGrabbed = Check(Jni.GetStaticMethodID(env, Mouse, M.LwjglMouse.SetGrabbed, M.LwjglMouse.SetGrabbedSig), "Mouse.setGrabbed", ref ok);
                MouseIsGrabbed = Check(Jni.GetStaticMethodID(env, Mouse, M.LwjglMouse.IsGrabbed, M.LwjglMouse.IsGrabbedSig), "Mouse.isGrabbed", ref ok);

                _ready = ok;
                return ok;
            }
        }

        private static IntPtr Class(JniNative.JNIEnv* env, string name, ref bool ok)
            => Check(Jni.FindClassGlobal(env, name), "class " + name, ref ok);

        private static IntPtr Field(JniNative.JNIEnv* env, IntPtr clazz, string name, string sig, string what, ref bool ok)
            => Check(Jni.GetFieldID(env, clazz, name, sig), what, ref ok);

        private static IntPtr Check(IntPtr value, string what, ref bool ok)
        {
            if (value == IntPtr.Zero)
            {
                Core.Log.Error($"mapping not found: {what}");
                ok = false;
            }
            return value;
        }
    }
}
