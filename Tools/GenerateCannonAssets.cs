using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

public static partial class GeneratePolishAssets
{
    public static void RunCannon(string project)
    {
        string sprites = Path.Combine(project, "Assets", "Sprites");
        Draw(sprites, "CannonCarriage", 176, 101, Carriage);
        Draw(sprites, "CannonBarrel", 216, 84, Barrel);
        Draw(sprites, "CannonArmor", 140, 64, CannonArmor);
        Draw(sprites, "OperatorLegs", 91, 92, OperatorLegs);
        Draw(sprites, "OperatorBody", 86, 83, OperatorBody);
        Draw(sprites, "OperatorHead", 72, 76, OperatorHead);
        Draw(sprites, "OperatorArms", 97, 54, OperatorArms);
        Draw(sprites, "Cannonball", 48, 48, IronShot);
        Draw(sprites, "CannonTrail", 87, 35, ShotTrail);
        Draw(sprites, "MuzzleFlare", 96, 66, MuzzleFlare);
        Draw(sprites, "SmokePuff", 70, 61, SmokePuff);
        string effects = Path.Combine(project, "Assets", "Audio", "Effects");
        CannonCue(Path.Combine(effects, "CannonFire.wav"), .35, false);
        CannonCue(Path.Combine(effects, "CannonballImpact.wav"), .22, true);
    }

    private static void Carriage(Graphics g)
    {
        Oval(g, 0x1b2b31, 5, 84, 159, 14, 111);
        Poly(g, 0x202f33, 10,84, 19,55, 52,46, 74,12, 107,10, 125,45, 145,53, 160,81, 154,96, 20,96);
        Poly(g, 0x714834, 17,81, 27,60, 57,52, 80,18, 103,16, 121,51, 143,58, 154,81, 147,90, 21,90);
        Poly(g, 0xa87248, 24,69, 55,62, 82,28, 102,24, 110,36, 90,40, 66,71, 26,79);
        Line(g, 0x47372f, 2, 35,73, 65,66);
        Line(g, 0x47372f, 2, 88,49, 105,45);
        Line(g, 0x47372f, 2, 82,57, 110,53);
        Rect(g, 0x293c45, 28,85, 108,9);
        Oval(g, 0x28363c, 44,52, 63,47);
        Oval(g, 0xb28a4a, 47,54, 57,42);
        Oval(g, 0x543b2e, 54,59, 42,32);
        for (int i = 0; i < 7; i++)
        {
            double a = i * Math.PI * 2 / 7;
            Line(g, 0xa97b4c, 3, 75,75, 75+(float)Math.Cos(a)*19, 75+(float)Math.Sin(a)*14);
        }
        Oval(g, 0x26373c, 66,67, 18,17);
        Oval(g, 0xc7a259, 69,69, 12,11);
        Oval(g, 0x26373c, 75,11, 38,31);
        Oval(g, 0xb48b4d, 78,13, 32,26);
        Oval(g, 0x525953, 83,16, 21,19);
        Oval(g, 0xf0cb78, 88,18, 8,6);
        Rect(g, 0xdbc083, 116,61, 10,4);
    }

    private static void Barrel(Graphics g)
    {
        using (var shape = new GraphicsPath())
        {
            shape.AddBezier(13,32, 25,26, 34,20, 54,21);
            shape.AddBezier(54,21, 88,24, 131,27, 174,27);
            shape.AddLine(174,27, 183,16);
            shape.AddBezier(183,16, 197,13, 207,17, 210,29);
            shape.AddBezier(210,29, 218,52, 207,71, 194,71);
            shape.AddLine(194,71, 180,67);
            shape.AddLine(180,67, 174,58);
            shape.AddBezier(174,58, 124,58, 77,65, 53,66);
            shape.AddBezier(53,66, 33,66, 24,61, 13,55);
            shape.AddBezier(13,55, 1,52, 1,35, 13,32);
            shape.CloseFigure();
            using (var metal = new LinearGradientBrush(new Rectangle(0,13,216,59), C(0x8faaa9), C(0x26343f), LinearGradientMode.Vertical))
            {
                metal.InterpolationColors = new ColorBlend {
                    Colors = new[]{C(0xa9baba),C(0x586e73),C(0x3a4e59),C(0x26333e)},
                    Positions = new[]{0f,.26f,.60f,1f}
                };
                g.FillPath(metal,shape);
            }
            using (var pen = new Pen(C(0x1a2a33),4f) { LineJoin = LineJoin.Round }) g.DrawPath(pen,shape);
        }

        Line(g, 0x7d9a9a, 3, 46,29, 168,34);
        Line(g, 0x26373d, 2, 60,58, 163,51);
        Band(g, 32,21, 11,45);
        Band(g, 65,22, 10,42);
        Band(g, 145,24, 10,37);
        Band(g, 177,18, 13,49);
        Oval(g, 0x1a2932, 186,14, 28,60);
        Oval(g, 0xe4bb68, 188,16, 25,56);
        Oval(g, 0x695234, 190,21, 22,47);
        Oval(g, 0x17232b, 193,24, 16,42);
        Oval(g, 0x111a23, 196,30, 11,29);
        Line(g, 0xdec282, 2, 196,63, 203,62);
        Oval(g, 0xb1bcad, 90,32, 4,3);
        Oval(g, 0xb1bcad, 119,33, 4,3);
    }

    private static void Band(Graphics g, int x, int y, int w, int h)
    {
        Poly(g, 0x27383e, x,y, x+w,y-1, x+w+3,y+h-3, x+2,y+h+1);
        Poly(g, 0xc09650, x+2,y+2, x+w-1,y+1, x+w+1,y+h-5, x+4,y+h-2);
        Line(g, 0xf0cea0, 2, x+3,y+6, x+w-1,y+5);
        Line(g, 0x8b6837, 2, x+4,y+h-6, x+w,y+h-8);
    }

    private static void CannonArmor(Graphics g)
    {
        Poly(g, 0x1d3038, 5,5, 135,7, 74,61, 68,62);
        Poly(g, 0xac7f43, 13,9, 128,10, 71,57);
        Poly(g, 0x644638, 22,13, 116,14, 72,50);
        Poly(g, 0x865c42, 26,15, 110,16, 71,43);
        Poly(g, 0xe3ad56, 47,19, 94,19, 71,41);
        Poly(g, 0x8e6139, 54,23, 87,22, 71,36);
        foreach (Point p in new[]{new Point(20,13),new Point(120,13),new Point(70,52)})
            Oval(g,0xf2cc88,p.X-2,p.Y-2,5,5);
    }

    private static void OperatorLegs(Graphics g)
    {
        Oval(g, 0x182b35, 6,79, 79,11, 105);
        Poly(g, 0x25343e, 16,6, 68,7, 69,28, 59,53, 72,71, 83,74, 86,84, 79,88, 57,88, 49,79, 41,54, 39,44, 30,66, 32,77, 26,84, 8,84, 5,77, 11,65, 14,39);
        Poly(g, 0x3e6066, 20,12, 63,13, 60,29, 47,54, 39,36, 26,60, 15,60, 19,39);
        Poly(g, 0x658380, 21,20, 56,19, 48,28, 40,32, 33,46, 20,52);
        Poly(g, 0x674735, 12,61, 28,59, 26,72, 28,79, 10,80, 9,75);
        Poly(g, 0x6f5039, 43,53, 58,49, 65,69, 73,75, 80,77, 81,83, 57,83, 51,75);
        Line(g, 0xb58650, 3, 12,65, 27,64);
        Line(g, 0xb58650, 3, 47,57, 61,55);
        Line(g, 0xb58650, 2, 61,77, 75,80);
    }

    private static void OperatorBody(Graphics g)
    {
        Poly(g, 0x22343b, 13,14, 31,6, 53,10, 70,13, 78,26, 70,44, 68,68, 72,78, 16,81, 11,71, 17,59, 7,34);
        Poly(g, 0x345759, 17,18, 32,12, 50,15, 67,17, 73,26, 66,43, 63,70, 67,74, 18,76, 17,68, 22,59, 12,33);
        Poly(g, 0x658782, 27,23, 58,20, 66,31, 60,49, 50,58, 24,56, 22,49);
        Poly(g, 0x89a09a, 29,26, 54,25, 60,30, 48,36, 30,35, 26,39);
        Poly(g, 0x4c686a, 25,51, 51,47, 62,42, 59,55, 50,61, 25,60);
        Poly(g, 0xa7573e, 25,9, 48,8, 62,13, 57,20, 41,25, 26,19, 13,23, 16,15);
        Line(g, 0xd29160, 3, 26,14, 47,16);
        Poly(g, 0x382e2c, 17,62, 42,64, 65,60, 67,72, 17,75);
        Rect(g, 0xcbac67, 43,63, 12,9);
        Rect(g, 0x443c34, 46,65, 6,5);
        Poly(g, 0x664632, 18,68, 32,67, 35,79, 19,81);
        Line(g, 0xc18e52, 2, 20,71, 31,70);
    }

    private static void OperatorHead(Graphics g)
    {
        Poly(g, 0x20333c, 8,22, 15,10, 26,4, 49,5, 62,15, 67,24, 62,33, 64,43, 70,48, 67,54, 62,56, 61,66, 51,72, 40,69, 38,75, 24,72, 19,54, 11,49, 7,37);
        Poly(g, 0xd38c60, 23,32, 53,28, 59,37, 60,45, 65,49, 61,52, 57,52, 58,62, 51,67, 41,66, 40,72, 27,70, 24,53, 19,45);
        Poly(g, 0xf1bb8b, 39,34, 53,32, 56,39, 56,46, 62,49, 56,50, 55,55, 46,57, 40,52, 32,49);
        Oval(g, 0x9a5b46, 28,42, 11,14);
        Oval(g, 0xe4a475, 30,43, 7,10);
        Line(g, 0x4b3630, 2, 46,38, 54,39);
        Oval(g, 0x233744, 51,41, 3,4);
        Line(g, 0x794939, 2, 49,58, 56,57);
        Poly(g, 0x533e36, 42,61, 55,62, 53,67, 44,67);
        Poly(g, 0x4d6872, 10,23, 17,13, 28,7, 47,8, 58,15, 63,25, 57,29, 32,35, 27,48, 17,49, 11,37);
        Poly(g, 0x8fa5a4, 16,23, 22,13, 30,10, 46,12, 53,17, 44,18, 32,22, 25,31, 13,33);
        Poly(g, 0xb38c54, 12,34, 27,29, 60,23, 63,26, 60,30, 33,33, 15,42);
        Oval(g, 0xf3d08a, 20,33, 5,5);
        Line(g, 0xa3b5ac, 2, 15,44, 22,46);
    }

    private static void OperatorArms(Graphics g)
    {
        Poly(g, 0x22343b, 5,10, 17,4, 30,5, 40,14, 54,29, 75,24, 80,20, 92,22, 96,27, 94,35, 86,39, 74,37, 54,46, 45,44, 27,33, 18,34, 9,29);
        Poly(g, 0x687d7e, 9,13, 18,8, 29,9, 36,16, 31,25, 22,30, 12,27);
        Poly(g, 0xa0ae9f, 12,15, 21,10, 30,13, 33,17, 24,20, 13,23);
        Line(g, 0xc4a465, 2, 12,26, 22,28);
        Poly(g, 0x406c6c, 34,19, 53,33, 72,28, 77,34, 53,42, 46,39, 30,27);
        Line(g, 0x73938a, 2, 46,35, 68,33);
        Poly(g, 0xb28656, 74,27, 82,23, 90,24, 93,28, 91,32, 85,36, 76,34);
        Line(g, 0x60432f, 2, 83,29, 91,28);
        Oval(g, 0xb69757, 47,32, 6,6);
    }

    private static void IronShot(Graphics g)
    {
        Oval(g, 0x14242b, 2,2, 44,44);
        using (var trim = new LinearGradientBrush(new Rectangle(4,4,40,40),C(0x7e9693),C(0x25333b),LinearGradientMode.ForwardDiagonal))
            g.FillEllipse(trim,6,5,37,38);
        Oval(g, 0xb2bcaa, 10,10, 13,9);
        Oval(g, 0xe9d9ad, 11,10, 7,4);
        Line(g, 0x4c6265, 2, 28,38, 37,32);
    }

    private static void ShotTrail(Graphics g)
    {
        Oval(g, 0xe7ad63, 13,7, 71,21, 56);
        Oval(g, 0xf5d389, 30,10, 54,13, 99);
        Oval(g, 0xffe7a4, 48,13, 31,7, 181);
        Oval(g, 0xefcc83, 0,15, 10,4, 115);
        Oval(g, 0xefcc83, 21,24, 10,3, 112);
    }

    private static void MuzzleFlare(Graphics g)
    {
        Poly(g, 0xea7e30, 2,33, 22,24, 17,6, 41,20, 52,2, 57,24, 94,22, 69,35, 88,51, 58,47, 50,63, 39,48, 17,56, 25,43);
        Poly(g, 0xffc255, 9,34, 37,28, 33,17, 49,24, 54,13, 55,33, 81,28, 62,36, 71,46, 46,43, 40,53, 35,41);
        Poly(g, 0xffedb1, 17,34, 44,31, 50,23, 56,32, 69,34, 52,38, 47,45, 42,38);
    }

    private static void SmokePuff(Graphics g)
    {
        Oval(g, 0x9e9f96, 2,20, 41,34, 127);
        Oval(g, 0xb1afa1, 22,12, 42,42, 144);
        Oval(g, 0xe8e1d1, 12,12, 32,34, 163);
        Oval(g, 0xe0dac9, 28,4, 33,31, 160);
        Oval(g, 0xf4e6ca, 25,11, 19,16, 151);
        Oval(g, 0xd0cbbe, 37,28, 32,28, 156);
    }

    private static void CannonCue(string path, double seconds, bool impact)
    {
        var samples = new double[(int)(24000 * seconds)];
        var random = new Random(impact ? 315 : 189);
        double smoothNoise = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            double t = i / 24000d;
            double noise = random.NextDouble() * 2 - 1;
            smoothNoise += (noise - smoothNoise) * (impact ? .16 : .075);
            double phase = 2 * Math.PI * ((impact ? 169 : 62) * t + (impact ? 3 : 2.1) * (1 - Math.Exp(-t * 20)));
            double hit = .57 * Math.Sin(phase) * Math.Exp(-(impact ? 29 : 15) * t);
            double dust = .24 * smoothNoise * Math.Exp(-9 * t) + .29 * noise * Math.Exp(-55 * t);
            double ring = (impact ? .14 : .045) * Math.Sin(2 * Math.PI * (impact ? 580 : 280) * t) * Math.Exp(-22 * t);
            double fade = Math.Min(1, t / .003) * Math.Min(1, (seconds - t) / .035);
            samples[i] = (hit + dust + ring) * fade;
        }
        Wave(path, samples);
    }
}
