// Fake of net.minecraft.client.Minecraft (1.8.9 obfuscated name "ave").
// Only the members listed in PureJNI/Game/Mappings.cs, with the same names and signatures.
public class ave {
    private static final ave instance = new ave();

    public bew h = new bew();             // thePlayer
    public avl Y = new avl();             // timer
    avm session = new avm("TestPlayer");

    public static ave A() { return instance; }   // getMinecraft()
    public static int ai() { return 60; }        // getDebugFPS()
    public avm L() { return session; }           // getSession()
}
