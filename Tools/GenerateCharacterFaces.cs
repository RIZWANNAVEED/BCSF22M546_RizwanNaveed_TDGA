using System.Drawing;
using System.IO;

public static partial class GeneratePolishAssets
{
    public static void RunFaces(string project)
    {
        string sprites = Path.Combine(project, "Assets", "Sprites");
        Draw(sprites, "FastEnemy", 128, 128, Fast);
        Draw(sprites, "HeavyEnemy", 128, 128, Heavy);
        Draw(sprites, "ProgressiveEnemy", 128, 128, Progressive);
        Draw(sprites, "OperatorHead", 72, 76, OperatorHead);
        Layer(sprites, "FastEnemyFace", 25, 48, 39, 41, FastFace);
        Layer(sprites, "HeavyEnemyFace", 37, 37, 54, 24, HeavyFace);
        Layer(sprites, "ProgressiveEnemyFace", 35, 32, 56, 42, ProgressiveFace);
        Layer(sprites, "SoldierFace", 17, 23, 54, 53, SoldierFace);
    }

    private static void FastFace(Graphics g)
    {
        Poly(g,0x314251,31,55,56,51,52,65,31,66);
        Poly(g,0xF8E7A4,34,58,49,55,46,62,34,63);
        Rect(g,0x2B3639,39,57,5,6);
        Poly(g,0xD7E4AC,37,74,46,75,39,82);
    }

    private static void HeavyFace(Graphics g)
    {
        Poly(g,0x38313B,40,42,87,40,84,56,44,58);
        Line(g,0xF4C172,3,47,48,68,47);
    }

    private static void ProgressiveFace(Graphics g)
    {
        Poly(g,0x393351,38,46,68,35,87,48,87,60,65,70,41,61);
        Line(g,0xF8D3CF,3,44,54,66,51);
    }

    private static void SoldierFace(Graphics g)
    {
        Poly(g,0x20333c,18,29,57,25,62,33,64,43,70,48,67,54,62,56,61,66,51,72,40,69,38,75,24,72,19,54,17,45);
        Poly(g,0xd38c60,23,32,53,28,59,37,60,45,65,49,61,52,57,52,58,62,51,67,41,66,40,72,27,70,24,53,19,45);
        Poly(g,0xf1bb8b,39,34,53,32,56,39,56,46,62,49,56,50,55,55,46,57,40,52,32,49);
        Oval(g,0x9a5b46,28,42,11,14);
        Oval(g,0xe4a475,30,43,7,10);
        Line(g,0x4b3630,2,46,38,54,39);
        Oval(g,0x233744,51,41,3,4);
        Line(g,0x794939,2,49,58,56,57);
        Poly(g,0x533e36,42,61,55,62,53,67,44,67);
    }
}
