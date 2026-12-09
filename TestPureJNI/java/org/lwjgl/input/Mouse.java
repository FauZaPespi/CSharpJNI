package org.lwjgl.input;

// Fake of LWJGL 2 Mouse.
public class Mouse {
    private static boolean grabbed;
    public static void setGrabbed(boolean g) { grabbed = g; }
    public static boolean isGrabbed() { return grabbed; }
}
