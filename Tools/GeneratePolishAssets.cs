using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Run with PowerShell and System.Drawing. All artwork and waveforms are generated from these shapes and notes.
public static partial class GeneratePolishAssets
{
    private static readonly Color Ink = C(0x223541);
    private static Color C(int rgb) { return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }

    public static void Run(string project)
    {
        var sprites = Path.Combine(project, "Assets", "Sprites");
        Draw(sprites, "BattlefieldSky", 1536, 550, Sky);
        Draw(sprites, "BattlefieldGround", 1536, 144, Ground);
        Draw(sprites, "CastleKeep", 336, 400, Castle);
        Draw(sprites, "FastEnemy", 128, 128, Fast);
        Draw(sprites, "HeavyEnemy", 128, 128, Heavy);
        Draw(sprites, "ProgressiveEnemy", 128, 128, Progressive);
        Draw(sprites, "TurretTriangle", 128, 80, Turret);
        Draw(sprites, "BrassFrame", 128, 80, Frame);
        Draw(sprites, "InsetButton", 112, 64, Button);
        Draw(sprites, "Spark", 24, 24, Spark);
        Audio(Path.Combine(project, "Assets", "Audio"));
    }

    private static void Draw(string directory, string name, int width, int height, Action<Graphics> draw)
    {
        using (var picture = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(picture))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            draw(g);
            picture.Save(Path.Combine(directory, name + ".png"), ImageFormat.Png);
        }
    }

    private static void Rect(Graphics g, int color, float x, float y, float w, float h)
    {
        using (var brush = new SolidBrush(C(color))) g.FillRectangle(brush, x, y, w, h);
    }

    private static void Oval(Graphics g, int color, float x, float y, float w, float h, int alpha = 255)
    {
        using (var brush = new SolidBrush(Color.FromArgb(alpha, C(color)))) g.FillEllipse(brush, x, y, w, h);
    }

    private static void Poly(Graphics g, int color, params float[] points)
    {
        var vertices = new PointF[points.Length / 2];
        for (int i = 0; i < vertices.Length; i++) vertices[i] = new PointF(points[2 * i], points[2 * i + 1]);
        using (var brush = new SolidBrush(C(color))) g.FillPolygon(brush, vertices);
    }

    private static void Line(Graphics g, int color, float width, float x1, float y1, float x2, float y2)
    {
        using (var pen = new Pen(C(color), width))
        {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            g.DrawLine(pen, x1, y1, x2, y2);
        }
    }

    private static void Gradient(Graphics g, int top, int bottom, int width, int height)
    {
        var rect = new Rectangle(0, 0, width, height);
        using (var brush = new LinearGradientBrush(rect, C(top), C(bottom), 90))
            g.FillRectangle(brush, rect);
    }

    private static void Sky(Graphics g)
    {
        Gradient(g, 0x466C83, 0xEFCA92, 1536, 550);
        for (int i = 0; i < 10; i++) Oval(g, 0xFAD79A, 1003 - i * 8, 155 - i * 8, 122 + i * 16, 122 + i * 16, 6);
        Oval(g, 0xFAE0A5, 1024, 176, 80, 80);

        var rng = new Random(109);
        for (int i = 0; i < 16; i++)
        {
            int x = rng.Next(-130, 1470), y = rng.Next(78, 275), w = rng.Next(65, 260);
            Oval(g, 0xFCE9CB, x, y + 7, w, 11, rng.Next(24, 54));
            Oval(g, 0xFFE7BE, x + 26, y, w * 0.67f, 12, 42);
            Oval(g, 0x8394AA, x + 10, y + 20, w * 0.75f, 6, 34);
        }

        Poly(g, 0x7E98A2, 0,407, 119,344, 251,389, 353,282, 389,257, 453,313, 550,384, 668,321,
            714,330, 824,229, 865,266, 934,323, 1036,359, 1162,292, 1272,366, 1368,292, 1455,345, 1536,322, 1536,550, 0,550);
        Poly(g, 0xAAB8AF, 330,305, 389,257, 446,308, 397,288, 381,306, 370,286);
        Poly(g, 0xBDC5B7, 759,289, 824,229, 883,280, 846,264, 829,273, 818,256, 793,278);
        Poly(g, 0x95A7A8, 824,260, 852,283, 891,321, 927,336, 887,350, 866,324);
        g.TranslateTransform(0f, -28f);
        Poly(g, 0x65858C, 0,406, 108,383, 218,408, 296,374, 417,421, 509,397, 590,428, 675,390,
            750,408, 818,366, 914,407, 1024,382, 1134,417, 1204,373, 1301,389, 1424,370, 1536,401, 1536,550, 0,550);
        Poly(g, 0x53777A, 0,427, 112,420, 243,445, 350,406, 492,444, 598,428, 691,443,
            801,415, 936,438, 1085,415, 1160,446, 1293,414, 1410,430, 1536,413, 1536,550, 0,550);
        for (int i = 0; i < 220; i++)
        {
            int x = rng.Next(-20, 1540);
            int y = 414 + (int)(Math.Sin(x / 85.0) * 9) + rng.Next(0, 18);
            int h = rng.Next(10, 35), w = h / 2;
            int tree = i % 3 == 0 ? 0x456967 : 0x4C706D;
            Poly(g, tree, x,y, x-w,y+h, x+w,y+h);
            Poly(g, tree, x,y+5, x-w-2,y+h+6, x+w+2,y+h+6);
        }
        Rect(g, 0x4C706D, 0,475,1536,75);
        g.ResetTransform();
    }

    private static void Ground(Graphics g)
    {
        Gradient(g, 0x52694B, 0x253B40, 1536, 144);
        Poly(g, 0x89945B, 0,2, 100,1, 320,4, 540,1, 720,3, 990,1, 1250,4, 1536,1, 1536,10, 0,10);
        var rng = new Random(145);
        for (int i = 0; i < 285; i++)
        {
            int x = rng.Next(0,1536), y = rng.Next(7,139), s = rng.Next(2,15);
            Oval(g, i % 3 == 0 ? 0x53675C : 0x354D4D, x,y,s*1.7f,2+rng.Next(1,4), 105);
        }
        for (int i = 0; i < 94; i++)
        {
            int x = rng.Next(0,1536), y = rng.Next(13,36);
            Line(g, 0x778653, 1.3f, x,y, x-3,y-6);
            Line(g, 0x657747, 1.4f, x,y, x+2,y-7);
            if (i % 9 == 0) Oval(g, 0xCFB06A, x-4,y-7,3,3);
        }
        for (int i = 0; i < 50; i++)
        {
            var x=rng.Next(0,1536); var y=rng.Next(49,137);
            Line(g, 0x566F66, 1, x,y, x+rng.Next(5,23),y+rng.Next(-2,3));
        }
    }

    private static void Castle(Graphics g)
    {
        Oval(g, 0x20343C, 11,369,315,28,135);
        Wall(g, 89,8,158,382);
        Wall(g, 13,132,111,250);
        Wall(g, 212,140,111,242);
        Arch(g, 140,238,60,141, true);
        Arch(g, 56,204,25,64, false);
        Arch(g, 255,212,25,64, false);
        Arch(g, 151,78,32,60, false);
        Banner(g, 108,76);
        Banner(g, 226,201);
        Rect(g, 0x263744, 17,371,302,12);
        Rect(g, 0xC1B290, 21,368,294,6);
        Rect(g, 0x697C7B, 28,378,276,5);
    }

    private static void Wall(Graphics g, int x, int y, int w, int h)
    {
        Rect(g, 0x263744, x,y+19,w,h-19);
        Rect(g, 0x667779, x+5,y+26,w-10,h-33);
        var rng = new Random(x + y);
        int[] stones = { 0xA5A393, 0x949D94, 0xAFA991, 0x87928B, 0xB6AC93, 0x969484 };
        for (int row = 0, cy = y+43; cy < y+h-7; row++, cy += 19)
        {
            for (int cx = x+7-(row%2)*14; cx<x+w-7; cx+=29)
            {
                int left=Math.Max(x+7,cx), right=Math.Min(x+w-7,cx+27);
                if(right<=left)continue;
                Rect(g, stones[rng.Next(stones.Length)], left,cy,right-left,Math.Min(16,y+h-7-cy));
                if(row%3==0)Rect(g,0xC7B99A,left,cy,Math.Min(14,right-left),2);
            }
        }
        Rect(g,0xCDD0AE,x+4,y+20,w-8,13);
        Rect(g,0x526B6B,x+4,y+33,w-8,8);
        int n = w < 130 ? 3 : 4;
        for(int i=0;i<n;i++)
        {
            int sx=x+(w-28)*i/(n-1);
            Rect(g,0x253744,sx,y,28,27);
            Rect(g,0xA5A48F,sx+4,y+4,20,17);
            Rect(g,0xD2C3A2,sx+4,y+4,20,4);
        }
        Rect(g,0x667C7D,x+w-11,y+40,6,h-48);
    }

    private static void Arch(Graphics g, int x, int y, int w, int h, bool gate)
    {
        using (var path=new GraphicsPath())
        {
            path.AddArc(x,y,w,w,180,180);
            path.AddLine(x+w,y+w/2,x+w,y+h);
            path.AddLine(x+w,y+h,x,y+h);
            path.CloseFigure();
            using(var border=new Pen(C(0xC7BA96),gate?9:5))g.DrawPath(border,path);
            using(var brush=new SolidBrush(C(gate?0x3F4949:0x304754)))g.FillPath(brush,path);
            if(gate)
            {
                var state=g.Save();
                g.SetClip(path);
                for(int i=5;i<w;i+=10)Line(g,0x62634F,4,x+i,y+8,x+i,y+h);
                Rect(g,0x252F36,x,y+62,w,6);
                Rect(g,0x252F36,x,y+105,w,6);
                Oval(g,0xDBAD60,x+w/2-7,y+82,14,14);
                Oval(g,0x323B3A,x+w/2-4,y+85,8,8);
                g.Restore(state);
            }
            else
            {
                Line(g,0xB18B54,3,x+w/2,y+13,x+w/2,y+h-7);
                Rect(g,0xDAC9A6,x-3,y+h,w+6,4);
            }
        }
    }

    private static void Banner(Graphics g,int x,int y)
    {
        Line(g,0x344653,4,x-2,y+3,x+26,y+3);
        Poly(g,0x314250,x,y+4,x+25,y+4,x+25,y+70,x+12,y+63,x,y+70);
        Poly(g,0x366E70,x+3,y+6,x+22,y+6,x+22,y+65,x+12,y+58,x+3,y+65);
        Poly(g,0xE8BC65,x+12,y+22,x+19,y+35,x+12,y+47,x+6,y+35);
        Line(g,0x8CAF99,1,x+4,y+8,x+4,y+59);
    }

    private static void Fast(Graphics g)
    {
        Oval(g,0x243944,17,107,93,13,75);
        Poly(g,0x263744, 20,51, 25,19, 46,30, 66,14, 79,34, 100,36, 112,60, 103,82, 93,89, 101,109,
            77,113, 66,96, 58,96, 50,112, 24,113, 29,96, 18,86, 13,64);
        Poly(g,0x599653, 21,52, 29,26, 46,38, 66,22, 75,42, 96,42, 105,61, 98,79, 88,87,
            94,105, 80,106, 70,89, 56,88, 45,105, 32,105, 36,91, 24,81, 20,66);
        Poly(g,0xB6D975, 25,52, 31,32, 47,43, 65,28, 71,45, 89,45, 74,64, 46,68, 24,65);
        Poly(g,0x3D6953, 25,73, 50,83, 92,69, 95,80, 74,92, 37,90, 25,82);
        Poly(g,0xDFBE71, 70,80, 84,73, 91,83, 77,94);
        Poly(g,0x314251,31,55,56,51,52,65,31,66);
        Poly(g,0xF8E7A4,34,58,49,55,46,62,34,63);
        Rect(g,0x2B3639,39,57,5,6);
        Poly(g,0xD7E4AC,37,74,46,75,39,82);
        Line(g,0xCDE39B,2,27,49,36,44);
    }

    private static void Heavy(Graphics g)
    {
        Oval(g,0x243944,8,107,113,14,83);
        Poly(g,0x352C3B, 15,51, 24,35, 39,33, 46,16, 78,14, 89,32, 106,37, 120,58, 115,86, 102,96,
            104,112, 74,115, 65,102, 55,114, 24,113, 25,92, 13,86, 7,63);
        Poly(g,0xA74D54, 21,55, 28,42, 47,39, 51,22, 76,21, 85,40, 104,43, 113,59, 108,82,
            95,93, 97,106, 78,108, 66,94, 51,106, 31,107, 32,89, 19,81, 15,63);
        Poly(g,0xD16D63,24,47,47,39,40,58,16,63);
        Poly(g,0xCE735D,86,41,104,45,111,57,94,58);
        Poly(g,0x703A4A,47,59,63,73,89,58,90,85,66,95,46,84);
        Poly(g,0xDE8C62,46,25,76,21,84,41,41,41);
        Poly(g,0x38313B,40,42,87,40,84,56,44,58);
        Line(g,0xF4C172,3,47,48,68,47);
        Poly(g,0xEBA768,61,63,72,66,74,76,65,83,56,75);
        Poly(g,0x553948,20,65,40,63,46,81,37,96,17,87);
        Poly(g,0xB26460,23,68,37,68,40,80,35,88,22,83);
        Line(g,0xEBBE79,2,26,72,33,72);
        Line(g,0xECB281,2,94,48,101,50);
        Line(g,0xE09675,2,33,100,44,100);
    }

    private static void Progressive(Graphics g)
    {
        Oval(g,0x394365,18,104,93,16,74);
        Poly(g,0x302943, 30,32, 52,18, 66,8, 86,22, 94,43, 108,55, 111,77, 103,89, 107,107,
            81,112, 67,103, 48,112, 22,107, 25,89, 13,80, 17,62);
        Poly(g,0x765DA6, 34,37, 54,23, 66,15, 82,25, 88,46, 102,58, 105,75, 96,89, 100,101,
            82,105, 67,96, 46,105, 29,101, 33,85, 21,78, 23,65);
        Poly(g,0xA78AC3, 36,37, 55,25, 66,16, 81,27, 74,35, 47,45, 31,62);
        Poly(g,0x393351, 38,46, 68,35, 87,48, 87,60, 65,70, 41,61);
        Line(g,0xF8D3CF,3,44,54,66,51);
        Poly(g,0x5F4F91,22,73,46,69,67,75,91,68,101,76,96,87,67,90,40,87);
        Poly(g,0xD8A9CC,67,68,77,80,67,93,57,80);
        Poly(g,0xFBE2A7,67,72,73,80,67,87,61,80);
        Poly(g,0x99B8D5,16,76,24,68,26,78,21,83);
        Poly(g,0xC6A7E4,98,68,111,58,111,70,105,76);
        Line(g,0xC6A7E4,2,39,98,52,95);
        Line(g,0xAFCBDC,2,72,24,77,27);
    }

    private static void Turret(Graphics g)
    {
        Poly(g,0x263442, 10,8, 120,40, 10,72);
        Poly(g,0xA36941, 17,17, 103,40, 17,63);
        Poly(g,0xD6964F, 17,17, 103,40, 26,43);
        Poly(g,0xF2C77C, 17,17, 87,36, 27,28);
        Poly(g,0x774E3F, 18,59, 102,41, 17,63);
        Line(g,0xFFE5A0,2,26,23,75,35);
        Oval(g,0x3D3F3C,30,32,16,16);
        Oval(g,0xD9A968,33,35,10,10);
        Oval(g,0xF2D386,34,35,5,5);
    }

    private static void Frame(Graphics g)
    {
        Poly(g,0x233743,8,0,120,0,128,8,128,72,120,80,8,80,0,72,0,8);
        Poly(g,0xDDAD65,9,2,119,2,126,9,126,71,119,78,9,78,2,71,2,9);
        Poly(g,0x536662,9,4,119,4,124,10,124,70,119,76,9,76,4,70,4,10);
        Poly(g,0x243943,11,7,117,7,121,11,121,69,117,73,11,73,7,69,7,11);
        Line(g,0x38535A,1,12,9,116,9);
        foreach(int x in new[]{11,117})foreach(int y in new[]{11,69})Oval(g,0xE4B86F,x-2,y-2,4,4);
    }

    private static void Button(Graphics g)
    {
        Poly(g,0x3A4647,7,0,105,0,112,7,112,57,105,64,7,64,0,57,0,7);
        Poly(g,0xC4C2AC,8,2,104,2,110,8,110,55,104,62,8,62,2,55,2,8);
        Poly(g,0xF9F2DE,8,5,104,5,107,8,107,52,104,56,8,56,5,52,5,8);
        Line(g,0xFFFEF1,2,9,7,103,7);
        Line(g,0x8D9C93,2,9,58,103,58);
    }

    private static void Spark(Graphics g)
    {
        Poly(g,0xFFFFFF, 12,0, 16,8, 24,12, 16,16, 12,24, 8,16, 0,12, 8,8);
    }

    private const int Rate = 24000;
    private static void Audio(string directory)
    {
        var music = Path.Combine(directory,"Music");
        var effects = Path.Combine(directory,"Effects");
        Directory.CreateDirectory(music); Directory.CreateDirectory(effects);
        var samples = new double[Rate * 24];
        int[] bass = { 50, 46, 53, 48, 50, 46, 55, 48 };
        int[][] harmony = { new[]{62,65,69},new[]{58,62,65},new[]{60,65,69},new[]{60,64,67},
            new[]{62,65,69},new[]{58,62,65},new[]{62,67,70},new[]{60,64,67} };
        int[] melody = { 74,77,76,72,74,69,70,74,77,74,72,67,69,72,74,69 };
        for(int bar=0;bar<8;bar++)
        {
            for(int beat=0;beat<6;beat++)
            {
                Note(samples,bar*3+beat*.5,harmony[bar][beat%3],1.1,.115,false);
                if(beat%3==0)Note(samples,bar*3+beat*.5,bass[bar],1.45,.17,false);
                if(beat%3==1)Note(samples,bar*3+beat*.5,melody[(bar*2+beat/3)%melody.Length],1.4,.10,true);
            }
        }
        Wave(Path.Combine(music,"BackgroundMusic.wav"),samples);
        Cue(effects,"CountdownTick",.17,new[]{72},.21);
        Cue(effects,"GameStart",.65,new[]{67,72,76,79},.30);
        Cue(effects,"EnemyDefeat",.24,new[]{76,71},.25);
        Cue(effects,"CastleHit",.24,new[]{48,43},.31);
        Cue(effects,"CastleDestroyed",.56,new[]{48,43,38},.29);
        Cue(effects,"ButtonClick",.13,new[]{67},.20);
        Cue(effects,"Victory",1.55,new[]{65,69,72,77,81},.32);
        Cue(effects,"GameOver",1.42,new[]{69,65,62,57},.27);
    }

    private static void Cue(string dir,string name,double length,int[] notes,double level)
    {
        var samples=new double[(int)(Rate*length)];
        for(int i=0;i<notes.Length;i++)
        {
            double offset=length*.58*i/notes.Length;
            Note(samples,offset,notes[i],length-offset-.01,level, i%2==0);
        }
        Wave(Path.Combine(dir,name+".wav"),samples);
    }

    private static void Note(double[] samples,double offset,int key,double length,double level,bool bell)
    {
        double f=440*Math.Pow(2,(key-69)/12.0);
        for(int i=0;i<(int)(Rate*length);i++)
        {
            double t=i/(double)Rate;
            double attack=Math.Min(1,t/.014), tail=Math.Min(1,(length-t)/.10);
            double phase=2*Math.PI*f*t;
            double harmonic=(Math.Sin(phase)+.21*Math.Sin(2*phase)+.10*Math.Sin((bell?3.01:3)*phase));
            double envelope=attack*tail*Math.Exp(-t*(bell?3:4.9));
            samples[((int)(offset*Rate)+i)%samples.Length]+=level*envelope*harmonic;
        }
    }

    private static void Wave(string path,double[] wave)
    {
        using(var file=new BinaryWriter(File.Create(path)))
        {
            file.Write(new []{'R','I','F','F'});file.Write(36+wave.Length*2);
            file.Write(new []{'W','A','V','E','f','m','t',' '});file.Write(16);
            file.Write((short)1);file.Write((short)1);file.Write(Rate);file.Write(Rate*2);
            file.Write((short)2);file.Write((short)16);file.Write(new[]{'d','a','t','a'});file.Write(wave.Length*2);
            foreach(var sample in wave)file.Write((short)(Math.Max(-.93,Math.Min(.93,sample))*32767));
        }
    }
}
