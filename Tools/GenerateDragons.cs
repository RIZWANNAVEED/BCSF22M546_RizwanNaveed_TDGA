using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

// Uses the same local System.Drawing pipeline as the existing castle and character artwork.
public static partial class GeneratePolishAssets
{
    private sealed class DragonColors
    {
        public int Light, Skin, Shade, Membrane, DarkMembrane, Horn, Eye, Type;
    }

    public static void RunDragons(string project)
    {
        string art = Path.Combine(project, "Assets", "Sprites", "Dragons");
        string audio = Path.Combine(project, "Assets", "Audio", "Dragons");
        Directory.CreateDirectory(art);
        Directory.CreateDirectory(audio);
        string[] names = { "Fast", "Heavy", "Progressive" };
        var colors = new[] {
            new DragonColors { Light=0xb6d67b, Skin=0x70a65d, Shade=0x396c60, Membrane=0xa0ba55, DarkMembrane=0x527e54, Horn=0xe2c78b, Eye=0xffdf65, Type=0 },
            new DragonColors { Light=0xe68e63, Skin=0xb85047, Shade=0x773645, Membrane=0xd36e63, DarkMembrane=0x803e4e, Horn=0xe7b975, Eye=0xffd590, Type=1 },
            new DragonColors { Light=0xca9edd, Skin=0x946db9, Shade=0x5d4a8d, Membrane=0xab81ca, DarkMembrane=0x68538f, Horn=0xc6dbed, Eye=0x9ff8ec, Type=2 }
        };
        for (int i = 0; i < names.Length; i++)
        {
            DragonColors c = colors[i];
            Draw(art, names[i] + "Body", 216, 132, g => DragonBody(g, c, false));
            Draw(art, names[i] + "Breathing", 216, 132, g => DragonBody(g, c, true));
            Draw(art, names[i] + "Wing", 156, 130, g => DragonWing(g, c));
            Draw(art, names[i] + "Tail", 108, 75, g => DragonTail(g, c));
            Draw(art, names[i] + "Saddle", 112, 76, g => DragonSaddle(g, c));
            DragonSound(Path.Combine(audio, names[i] + "Roar.wav"), 0.82 + i * 0.11, new[] { 92.0, 53.0, 73.0 }[i], i);
        }
        Draw(art, "DragonFire", 96, 52, DragonFireArt);
        Draw(art, "DragonReins", 114, 84, DragonReins);
        DragonSound(Path.Combine(audio, "DragonCry.wav"), 0.55, 156, 3);
        DragonSound(Path.Combine(audio, "DragonBreath.wav"), 0.42, 44, 4);
    }

    private static void DragonShape(Graphics g, int top, int bottom, float weight, params float[] points)
    {
        using (var path = new GraphicsPath())
        {
            for (int i = 2; i < points.Length; i += 6)
                path.AddBezier(points[i-2], points[i-1], points[i], points[i+1], points[i+2], points[i+3], points[i+4], points[i+5]);
            path.CloseFigure();
            using (var brush = new LinearGradientBrush(path.GetBounds(), C(top), C(bottom), 95))
            using (var pen = new Pen(C(0x273341), weight) { LineJoin = LineJoin.Round })
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }
    }

    private static void DragonBody(Graphics g, DragonColors c, bool breathing)
    {
        DragonShape(g, c.Shade, 0x283f4c, 4, 118,76, 123,67,137,68,145,78, 143,89,134,93,130,105,
            123,108,114,106,107,105, 105,101,110,99,118,98, 121,92,117,86,118,76);
        DragonShape(g, c.Light, c.Shade, 4, 43,69, 51,56,59,42,86,45, 112,47,115,58,143,49,
            163,43,190,52,199,66, 200,78,177,93,151,95, 112,104,87,100,68,83, 58,83,48,81,43,69);
        DragonShape(g, c.Horn, c.Skin, 2, 56,70, 85,57,85,84,108,86, 130,95,151,85,167,85,
            154,95,126,103,104,96, 78,93,70,79,56,70);
        for (int i = 0; i < 4; i++)
        {
            int x = 86 + 13 * i;
            Line(g, c.Shade, 1.6f, x, 84 + Math.Min(i, 2) * 3, x - 7, 89 + Math.Min(i, 2) * 3);
        }
        for (int i = 0; i < 3 + c.Type; i++)
        {
            int x = 100 + 16 * i;
            Poly(g, 0x303844, x-9,52,x-5,39-i%2*4,x+5,47,x+10,55);
            Poly(g, i % 2 == 0 ? c.Horn : c.Light, x-6,51,x-4,43-i%2*4,x+3,49,x+6,53);
        }
        DragonShape(g, c.Light, c.Shade, 3.5f, 145,72, 156,64,165,70,168,78, 166,85,155,95,153,101,
            145,109,131,112,126,106, 127,101,135,101,142,97, 148,87,139,78,145,72);
        for (int i = 0; i < 3; i++) Poly(g,c.Horn,126+i*5,105+i%2*2,121+i*5,111+i%2*2,133+i*5,109+i%2*2);
        // The heavy dragon has a blunt crown, the progressive one has split swept horns.
        float tipX = c.Type == 2 ? 100 : c.Type == 1 ? 79 : 89;
        float tipY = c.Type == 2 ? 12 : c.Type == 1 ? 6 : 21;
        DragonShape(g, c.Horn, c.Shade, 3.2f, 58,41, 63,28,tipX-12,23,tipX,tipY,
            tipX-2,tipY+14,tipX-5,34,77,48, 72,49,64,47,58,41);
        DragonShape(g, c.Horn, c.Shade, 3.2f, 54,44, 57,33,68,31,62,14,
            77,22,77,37,70,46, 65,48,58,48,54,44);
        if (c.Type == 2) Poly(g, c.Horn, 71,40,88,29,98,29,88,38,77,44);
        DragonShape(g, c.Light, c.Skin, 4, 17,64, 14,55,29,52,37,51, 44,39,59,39,71,42,
            86,47,90,60,79,70, 71,78,59,80,48,76, 37,82,20,78,18,72, 16,70,15,67,17,64);
        if (breathing)
        {
            DragonShape(g, c.Horn, c.Shade, 2.3f, 20,82, 34,81,44,75,54,68,
                63,67,70,66,74,70, 65,84,48,92,33,92, 26,92,22,89,20,82);
            Poly(g,0x412c39,21,71,35,72,47,69,58,63,65,70,53,80,37,86,23,84);
            Poly(g,0xe78452,22,82,35,81,47,75,38,84,25,86);
            Poly(g,0xeee2bd,31,70,39,70,36,77);
            Poly(g,0xeee2bd,45,68,52,66,49,74);
            Poly(g,0xeee2bd,25,83,31,78,33,83);
        }
        else
        {
            DragonShape(g, c.Horn, c.Shade, 2.3f, 22,70, 34,72,43,71,52,67, 63,67,70,65,74,70,
                64,77,57,82,46,81, 36,81,26,78,22,70);
            Poly(g,0x242f3c,22,65,35,68,47,67,58,63,53,70,43,73,30,73,21,70);
            Poly(g,0xeee2bd,31,69,38,70,34,74);
            Poly(g,0xeee2bd,44,68,50,67,47,72);
        }
        Oval(g,0x243141,22,58,7,4);
        Oval(g,0x263442,48,48,20,13);
        Oval(g,c.Eye,50,50,16,9);
        Oval(g,0x1d2837,54,50,5.5f,9);
        Oval(g,0xffffff,54,51,2.3f,2.3f);
        Line(g,c.Shade,3,46,48,64,46);
        Line(g,c.Light,2,32,56,40,53);
        Poly(g,c.Type == 2 ? c.Eye : c.Shade,74,58,81,56,77,63);
        Poly(g,c.Shade,62,76,75,73,70,84);
    }

    private static void DragonSaddle(Graphics g, DragonColors c)
    {
        DragonShape(g, c.Type == 1 ? 0xb77657 : 0xb48962, 0x493640, 4.5f, 13,24,
            22,12,24,13,33,20, 50,24,64,24,78,16, 88,8,99,16,98,29,
            91,43,72,52,54,47, 38,50,10,39,13,24);
        Poly(g,0x392e38, 33,36,47,40,45,67,39,74,33,64);
        Poly(g,c.Shade, 39,36,78,33,73,56,62,64,43,61);
        Line(g,c.Horn,2.3f,42,55,69,57);
        Line(g,c.Horn,2.3f,26,24,76,25);
        Oval(g,c.Horn,21,26,6,6);
        Oval(g,c.Horn,84,20,7,7);
        if (c.Type == 1)
        {
            Poly(g,0x65505a,49,37,75,34,71,48,60,55,48,48);
            Oval(g,c.Horn,52,39,4,4);
            Oval(g,c.Horn,65,37,4,4);
        }
    }

    private static void DragonReins(Graphics g)
    {
        var first = new[] { new Point(6,62), new Point(29,74), new Point(64,56), new Point(105,12) };
        var second = new[] { new Point(7,67), new Point(38,81), new Point(66,60), new Point(108,17) };
        using (var dark = new Pen(C(0x2f303b), 4))
        using (var leather = new Pen(C(0xcd9a68), 2))
        {
            g.DrawBezier(dark, first[0], first[1], first[2], first[3]);
            g.DrawBezier(dark, second[0], second[1], second[2], second[3]);
            g.DrawBezier(leather, first[0], first[1], first[2], first[3]);
        }
        Oval(g,0xf3cf83,4,60,8,8);
        Oval(g,0x382c35,6,62,4,4);
    }

    private static void DragonWing(Graphics g, DragonColors c)
    {
        float tip = c.Type == 0 ? 128 : c.Type == 1 ? 150 : 145;
        float point = c.Type == 2 ? 6 : c.Type == 1 ? 19 : 10;
        DragonShape(g, c.Membrane, c.DarkMembrane, 4.5f, 17,111, 32,75,48,42,66,28,
            85,13,108,point,tip,point+1, tip-19,25,tip-25,44,tip-15,61,
            tip-38,53,tip-52,70,tip-49,87, tip-75,74,tip-82,85,tip-87,103,
            46,91,28,106,17,111);
        Line(g,c.Light,3.3f,20,108,65,34);
        Line(g,c.Light,3.1f,65,34,tip-3,point+4);
        Line(g,c.Skin,3,65,36,tip-17,59);
        Line(g,c.Skin,3,58,47,tip-50,85);
        Line(g,c.Skin,3,48,65,tip-88,101);
        Poly(g,c.Horn,63,33,58,27,72,20,71,29);
        Poly(g,c.Light,42,70,53,54,46,75);
        if (c.Type == 2)
        {
            Poly(g,c.Eye,83,40,89,44,84,51,78,46);
            Poly(g,c.Horn,105,31,110,34,105,39,100,35);
        }
        if (c.Type == 1)
        {
            Line(g,c.Horn,1.8f,93,47,101,54);
            Line(g,c.Horn,1.6f,96,44,103,50);
        }
    }

    private static void DragonTail(Graphics g, DragonColors c)
    {
        DragonShape(g,c.Light,c.Shade,3.7f, 8,32, 35,29,51,51,68,48, 87,46,86,31,95,22,
            103,37,100,54,85,61, 62,76,34,58,12,52, 4,49,1,38,8,32);
        Poly(g,0x273341,78,51,87,31,95,16,105,8,102,31,93,46);
        Poly(g,c.Type == 2 ? c.Eye : c.Horn,87,45,92,30,101,15,98,30,92,41);
        for (int i = 0; i < 3; i++) Line(g,c.Light,2,24+i*16,38+i*5,18+i*16,46+i*4);
    }

    private static void DragonFireArt(Graphics g)
    {
        DragonShape(g,0xffda73,0xde553d,2.7f, 6,27, 3,13,20,6,34,15,
            48,21,57,12,78,9, 67,17,70,22,91,22, 76,28,72,32,82,39,
            62,34,46,43,31,44, 17,47,8,40,6,27);
        Poly(g,0xffeead,10,26,17,18,31,20,44,25,69,25,47,30,36,36,20,38,13,34);
        Oval(g,0xfffbdd,13,21,18,12);
        Oval(g,0xffbb60,77,44,7,3);
        Oval(g,0xffd778,83,13,7,2.5f);
    }

    private static void DragonSound(string path, double length, double pitch, int kind)
    {
        const int rate = 24000;
        const double tau = Math.PI * 2;
        int count = (int)(length * rate);
        var random = new Random(719 + kind);
        double phase = 0, noise = 0, slowerNoise = 0;
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + count * 2);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16); writer.Write((short)1); writer.Write((short)1);
            writer.Write(rate); writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(count * 2);
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / rate, p = t / length;
                double raw = random.NextDouble() * 2 - 1;
                noise += (raw - noise) * (kind == 4 ? 0.26 : 0.15);
                slowerNoise += (noise - slowerNoise) * 0.025;
                double pulse = 0.67 + 0.33 * Math.Sin(tau * (17 + kind * 4) * t);
                double frequency = pitch * (1.23 - 0.64 * p + 0.16 * Math.Sin(Math.PI * p) + 0.07 * pulse);
                phase += tau * frequency / rate;
                double growl = Math.Sin(phase) * 0.59 + Math.Sin(phase * 2.0 + 0.9) * 0.25
                    + Math.Sin(phase * 3.03) * 0.22 + Math.Sin(phase * 5.6) * 0.12;
                double env = Math.Min(1.0, p * 20) * Math.Pow(1 - p, kind == 4 ? 1.45 : 0.86);
                double sample = kind == 4 ? (noise * 0.7 + slowerNoise * 1.3 + growl * 0.08)
                    : (growl * (0.64 + pulse * 0.36) * 0.7 + noise * 0.75 - slowerNoise * 0.29);
                writer.Write((short)(Math.Max(-1, Math.Min(1, sample * env)) * (kind == 4 ? 17000 : 19300)));
            }
        }
    }
}
