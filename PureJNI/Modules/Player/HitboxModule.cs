using PureJNI.Game;
using PureJNI.Modules.Settings;

namespace PureJNI.Modules.Player
{
    public sealed class HitboxModule : Module
    {
        private readonly SliderSetting _width;
        private readonly SliderSetting _height;
        private float _wapplied = float.NaN;
        private float _happlied = float.NaN;

        public HitboxModule() : base("Hitbox", Category.Player)
        {
            _width = Add(new SliderSetting("Width", 0.1f, 5f, 1f));
            _height = Add(new SliderSetting("Height", 0.1f, 5f, 1f));
        }

        protected override void OnTick(Minecraft mc)
        {
            float width = _width.Value;
            float height = _height.Value;
            if (width != _wapplied)
            {
                var Player = mc.Player;
                if (!Player.IsValid) return;
                Player.Width = width;
                _wapplied = width;
            }
            if (height != _happlied)
            {
                var Player = mc.Player;
                if (!Player.IsValid) return;
                Player.Height = height;
                _happlied = height;
            }
            SetDisplay($"width: {width:F2}");
            SetDisplay($"height: {height:F2}");
        }

        protected override void OnDisable(Minecraft mc)
        {
            var Player = mc.Player;
            if (Player.IsValid) Player.Width = 0.6f;
            if (Player.IsValid) Player.Height = 1.8f;
            _wapplied = float.NaN;
            _happlied = float.NaN;
            SetDisplay("");
        }
    }
}
