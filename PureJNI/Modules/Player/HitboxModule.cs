using PureJNI.Game;
using PureJNI.Modules.Settings;

namespace PureJNI.Modules.Player
{
    public sealed class HitboxModule : Module
    {
        private readonly SliderSetting _width;
        private readonly SliderSetting _height;
        private nint _applied;

        public HitboxModule() : base("Hitbox", Category.Player)
        {
            _width = Add(new SliderSetting("Width", 0.1f, 5f, 1f));
            _height = Add(new SliderSetting("Height", 0.1f, 5f, 1f));
        }

        protected unsafe override void OnTick(Minecraft mc)
        {
            double width = _width.Value;
            double height = _height.Value;
            
            double minY = height / 2;
            double maxY = height / 2;
            
            double minX = width / 2;
            double maxX = width / 2;

            var BBox = AxisAlignedBB.Create(mc.Env, minX, minY, 0.0D, maxX, maxY, 0.0D);

            if (BBox.Handle != _applied)
            {
                var Player = mc.Player;
                if (!Player.IsValid) return;
                var Entity = Player.Entity;
                if (!Entity.IsValid) return;
                var EBBox = Entity.BoundingBox;
                EBBox = BBox;
                _applied = BBox.Handle;
            }
            SetDisplay($"width: {width:F2}");
            SetDisplay($"height: {height:F2}");
        }

        protected override void OnDisable(Minecraft mc)
        {
            var Player = mc.Player;
            if (!Player.IsValid) return;
            var Entity = Player.Entity;
            if (!Entity.IsValid) return;
            var EBBox = Entity.BoundingBox;
            EBBox = ; // a finir
            _applied = float.NaN;
            SetDisplay("");
        }
    }
}
