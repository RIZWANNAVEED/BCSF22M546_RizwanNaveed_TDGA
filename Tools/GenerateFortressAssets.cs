using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

public static partial class GeneratePolishAssets
{
    public static void RunFortress(string project)
    {
        string sprites = Path.Combine(project, "Assets", "Sprites");
        string fortress = Path.Combine(sprites, "Fortress");
        Directory.CreateDirectory(fortress);
        Layer(fortress, "Foundation", 0, 483, 448, 65, Foundation);
        Layer(fortress, "LowerWalls", 8, 253, 436, 270, LowerWalls);
        Layer(fortress, "MiddleStructure", 157, 151, 263, 254, MiddleStructure);
        Layer(fortress, "MainGate", 191, 326, 136, 207, FortressGate);
        Layer(fortress, "UpperWalls", 5, 101, 182, 191, UpperWalls);
        Layer(fortress, "Battlements", 7, 4, 157, 138, Battlements);
        Layer(fortress, "DecorativeTowers", 121, 62, 65, 158, SentryTower);
        Layer(fortress, "Banners", 35, 72, 117, 189, UpperBanners);
        Layer(fortress, "UpperFractures", 25, 123, 130, 160, UpperFractures);
        Layer(fortress, "MinorCracks", 48, 315, 367, 194, MinorCracks);
        Layer(fortress, "MediumCracks", 22, 230, 402, 263, MediumCracks);
        Layer(fortress, "BrokenUpper", 9, 222, 176, 102, BrokenUpper);
        Layer(fortress, "UpperRubble", 0, 482, 182, 66, UpperRubble);
        Layer(fortress, "SevereCracks", 41, 271, 372, 258, SevereCracks);
        Layer(fortress, "BrokenGate", 198, 332, 120, 200, BrokenGate);
        Layer(fortress, "FinalRubble", 1, 393, 446, 155, FinalRubble);
        Draw(fortress, "StoneFragment", 42, 38, StoneFragment);
        Draw(fortress, "ImpactMark", 28, 24, ImpactMark);

        string audio = Path.Combine(project, "Assets", "Audio", "Effects");
        StoneCue(Path.Combine(audio, "LightStoneImpact.wav"), .19, 283, 1, 557);
        StoneCue(Path.Combine(audio, "HeavyStoneImpact.wav"), .33, 141, 1, 724);
        StoneCue(Path.Combine(audio, "UpperCastleCollapse.wav"), 1.20, 104, 9, 135);
        StoneCue(Path.Combine(audio, "CompleteCastleCollapse.wav"), 1.71, 73, 16, 874);
    }

    // Crops each independent renderer to its authored region on the 448 x 548 fortress grid.
    private static void Layer(string dir, string name, int x, int y, int width, int height, Action<Graphics> draw)
    {
        Draw(dir, name, width, height, g => { g.TranslateTransform(-x, -y); draw(g); });
    }

    private static void Foundation(Graphics g)
    {
        Oval(g, 0x263842, 0, 526, 448, 22, 124);
        Poly(g, 0x263744, 13,534, 21,507, 40,490, 406,490, 427,507, 440,534);
        Poly(g, 0x8f9383, 21,529, 28,512, 47,495, 401,495, 420,512, 431,529);
        Rect(g, 0xb7ac8c, 35, 506, 380, 8);
        Rect(g, 0x667776, 25, 522, 401, 6);
        for (int i=37;i<423;i+=33) Line(g,0x47575a,2,i,515,i-6,530);
        Rect(g,0xd2c2a0, 56, 507, 332, 2);
    }

    private static void LowerWalls(Graphics g)
    {
        Wall(g, 10, 257, 157, 262);
        Wall(g, 105, 285, 187, 231);
        Wall(g, 303, 259, 140, 259);
        Quoins(g, 13, 307, 204, false);
        Quoins(g, 425, 312, 202, true);
        Arch(g, 51, 335, 27, 59, false);
        Arch(g, 113, 361, 25, 53, false);
        Arch(g, 373, 323, 30, 67, false);
        Arch(g, 337, 398, 20, 51, false);
        Rect(g, 0x647776, 24, 447, 111, 7);
        Rect(g, 0xc9b696, 23, 444, 110, 4);
        Rect(g, 0x647776, 338, 464, 91, 7);
        Rect(g, 0xc9b696, 337, 461, 90, 4);
        Banner(g, 384, 396);
    }

    private static void MiddleStructure(Graphics g)
    {
        Wall(g, 169, 180, 231, 221);
        Wall(g, 203, 154, 192, 235);
        Arch(g, 234, 227, 23, 47, false);
        Arch(g, 280, 210, 32, 65, false);
        Arch(g, 335, 227, 23, 48, false);
        Arch(g, 179, 257, 19, 38, false);
        Banner(g, 263, 280);
        Banner(g, 324, 280);
        Quoins(g,205,198,164,false);
        Quoins(g,375,200,162,true);
        Poly(g, 0x293b45, 170, 157, 395, 156, 395, 171, 207, 171, 191, 188, 178, 188, 184, 171, 170, 168);
        Rect(g, 0xc0b594, 171, 152, 224, 8);
        Rect(g, 0x7b8680, 174, 160, 219, 5);
        Poly(g, 0x86958a, 187, 169, 201, 169, 189, 181, 184, 184);
        Line(g, 0xd6c5a1, 2, 173,154, 217,154);
        for (int i=217;i<382;i+=27)
        {
            Rect(g,0x344951,i,167,13,14);
            Rect(g,0xa1a18f,i+1,167,10,6);
        }
    }

    private static void FortressGate(Graphics g)
    {
        using (var frame = new GraphicsPath())
        {
            frame.AddArc(199,335,120,120,180,180);
            frame.AddLine(319,395,319,529);frame.AddLine(319,529,199,529);frame.CloseFigure();
            using (var dark = new SolidBrush(C(0x263744))) g.FillPath(dark,frame);
            using (var trim = new Pen(C(0x9e9b85),10f)) g.DrawPath(trim,frame);
        }
        using (var door = new GraphicsPath())
        {
            door.AddArc(211,349,96,96,180,180);
            door.AddLine(307,397,307,525); door.AddLine(307,525,211,525); door.CloseFigure();
            var old=g.Save();
            g.SetClip(door);
            Rect(g,0x553f34,209,345,100,184);
            for(int i=212;i<308;i+=12)
            {
                Rect(g,(i%24==20)?0x866247:0x77523c,i,348,10,179);
                Line(g,0xb3865b,1,i+2,351,i+2,523);
                Line(g,0x604232,1,i+6,382,i+5,504);
            }
            foreach(int y in new[]{401,457,505})
            {
                Rect(g,0x273944,209,y,100,9);
                Rect(g,0x63716d,211,y+1,96,2);
                for(int i=218;i<306;i+=19) Oval(g,0xcea973,i,y+2,4,4);
            }
            Line(g,0x392d2b,4,258,355,258,523);
            Oval(g,0xd0a668,244,433,11,13);
            Oval(g,0xd0a668,264,433,11,13);
            Oval(g,0x463a35,247,436,5,7); Oval(g,0x463a35,267,436,5,7);
            g.Restore(old);
        }
        for(int i=0;i<=8;i++)
        {
            double a=Math.PI+Math.PI*i/8;
            float x=259+(float)Math.Cos(a)*55,y=395+(float)Math.Sin(a)*55;
            Line(g,0xd5c29a,3,x,y,x+7*(float)Math.Cos(a),y+7*(float)Math.Sin(a));
        }
    }

    private static void Quoins(Graphics g, int x, int y, int height, bool shade)
    {
        for(int i=0;i<height;i+=17)
        {
            int w=i%34==0?15:10;
            Rect(g,0x455b64,x,y+i,w+3,15);
            Rect(g,shade?0x8f9b93:0xc1b79b,x+1,y+i+1,w,12);
            Line(g,shade?0xadb7a2:0xe0cca9,1,x+2,y+i+2,x+w-1,y+i+2);
        }
    }

    private static void UpperWalls(Graphics g)
    {
        Wall(g, 15, 103, 151, 187);
        Quoins(g,17,124,147,false); Quoins(g,153,135,133,true);
        Arch(g, 61, 158, 35, 73, false);
        Arch(g, 114, 225, 21, 49, false);
        Rect(g, 0x364a52, 24, 249, 90, 9);
        Rect(g, 0xaca78f, 23, 248, 91, 4);
    }

    private static void Battlements(Graphics g)
    {
        Wall(g, 10, 6, 148, 136);
        Rect(g, 0xdacfaa, 17, 29, 134, 4);
        Arch(g, 65, 57, 32, 64, false);
        Quoins(g,14,49,69,false);
        Quoins(g,144,49,69,true);
    }

    private static void SentryTower(Graphics g)
    {
        Wall(g, 128, 67, 53, 149);
        Quoins(g,131,110,99,false);
        Arch(g, 150, 127, 16, 54, false);
    }

    private static void UpperBanners(Graphics g)
    {
        Banner(g,35,77);
        Banner(g,116,178);
        Line(g,0xcda36a,1,47,103,47,123);
    }

    private static void Crack(Graphics g, int width, params float[] path)
    {
        for(int i=0;i<path.Length-2;i+=2)
        {
            Line(g,0xbfad8d,width+1,path[i]+1,path[i+1]+1,path[i+2]+1,path[i+3]+1);
            Line(g,0x3a4b4c,width,path[i],path[i+1],path[i+2],path[i+3]);
        }
    }

    private static void UpperFractures(Graphics g)
    {
        Crack(g, 5, 35,138, 49,152, 44,174, 64,196, 59,214, 77,234, 70,267);
        Crack(g, 3, 63,196, 79,198, 92,211, 116,202);
        Crack(g, 4, 149,133, 135,150, 142,171, 124,187, 130,216, 115,230, 123,266);
        Poly(g, 0x53625c, 115,240, 134,234, 132,252, 123,260);
    }

    private static void MinorCracks(Graphics g)
    {
        Crack(g,3, 412,335, 400,346, 405,356, 391,370, 393,382);
        Crack(g,2, 400,346, 388,342, 384,329);
        Crack(g,3, 76,463, 66,475, 72,483, 57,499);
        Poly(g,0x53615a, 394,481, 415,473, 408,488, 398,493);
        Rect(g,0xabb097,397,480,10,3);
    }

    private static void MediumCracks(Graphics g)
    {
        Crack(g,4, 419,281, 406,300, 419,313, 407,333, 411,353, 395,376, 401,391);
        Crack(g,3, 419,313, 401,316, 391,307, 385,310);
        Crack(g,3, 161,243, 142,260, 142,273, 126,286, 119,307, 100,321);
        Crack(g,3, 88,389, 87,409, 74,420, 79,434, 63,447);
        Poly(g,0x465856, 98,358, 122,354, 114,365, 103,372);
        Poly(g,0x3b4c4d, 370,351, 402,351, 395,371, 373,366);
        Line(g,0xe7c68d,2,372,360,384,350);
        Oval(g,0x39494b,391,405,30,23,100);
    }

    private static void BrokenUpper(Graphics g)
    {
        Poly(g,0x293c43, 11,305, 13,251, 33,242, 47,255, 68,234, 83,247, 106,229, 115,255,
            136,249, 149,274, 171,272, 180,315);
        Poly(g,0x7b8880, 16,299, 19,255, 33,248, 46,263, 69,241, 83,255, 104,237, 112,263,
            134,256, 146,281, 167,279, 173,315);
        Poly(g,0xbeb191, 22,254, 32,248, 46,263, 68,241, 82,253, 104,238, 107,248, 84,263, 69,250, 48,272);
        Crack(g,4,67,246, 65,267, 78,280, 74,307);
        Crack(g,3,111,264, 104,277, 117,288, 109,315);
    }

    private static void UpperRubble(Graphics g)
    {
        Oval(g,0x263842,1,527,178,19,118);
        Rock(g,8,521,34,22,0x7a8980);Rock(g,51,525,37,17,0x999881);
        Rock(g,29,507,35,30,0xada689);Rock(g,90,516,32,23,0x829087);
        Rock(g,111,510,31,26,0x9c9e88);Rock(g,142,525,29,16,0x7e8980);
    }

    private static void SevereCracks(Graphics g)
    {
        Crack(g,5, 57,301, 78,325, 70,347, 89,365, 82,389, 106,412, 98,447, 123,468, 118,497, 130,516);
        Crack(g,4, 100,408, 125,394, 139,400, 152,381);
        Crack(g,5, 381,279, 367,307, 383,331, 363,360, 377,382, 363,415, 379,439, 369,482, 388,507);
        Crack(g,3, 379,438, 400,427, 411,430);
        Crack(g,4, 174,413, 158,437, 171,450, 151,478, 160,520);
        Oval(g,0x3c4748, 366,422,45,39,131);
        Oval(g,0x535950, 388,430,18,20,146);
        Rock(g,116,499,34,27,0x989780);
        Rock(g,343,505,36,24,0x898a76);
        Rock(g,372,500,42,28,0x9d9b80);
        Rock(g,401,514,35,13,0x78887e);
    }

    private static void BrokenGate(Graphics g)
    {
        Poly(g,0x273139, 208,509, 212,435, 230,427, 246,457, 260,423, 279,436, 288,399, 309,403, 314,511, 302,526, 210,526);
        Poly(g,0x855740, 212,514, 225,461, 232,448, 247,478, 232,512);
        Poly(g,0x624733, 240,523, 255,476, 267,458, 269,505, 285,513, 277,523);
        Poly(g,0x9b6e4a, 263,498, 287,451, 295,417, 303,438, 296,476, 282,514);
        Line(g,0xc79360,3,220,504,235,465); Line(g,0xc49769,2,275,494,297,446);
        Rock(g,215,504,35,20,0xa19e87);Rock(g,285,511,27,15,0x79867e);
    }

    private static void FinalRubble(Graphics g)
    {
        Oval(g,0x263842,4,520,441,28,158);
        Poly(g,0x37484b, 16,532, 48,503, 79,499, 113,447, 139,451, 165,478, 218,435, 256,437,
            287,471, 303,457, 328,467, 367,495, 404,489, 434,522, 441,535);
        var rng=new Random(692);
        int[] stones={0x818b80,0xa6a48b,0xb7ad91,0x667d76,0x969f92,0x8e8c79,0x6e7d79};
        for(int row=0;row<4;row++)
        {
            int start=103-row*25, end=344+row*24;
            for(int x=start;x<end;x+=26)
                Rock(g,x+rng.Next(-7,7),457+row*18+rng.Next(-13,9),rng.Next(18,47),rng.Next(9,29),stones[rng.Next(stones.Length)]);
        }
        Poly(g,0x644937, 239,502, 268,458, 276,463, 259,511, 229,522);
        Line(g,0x9f7652,3,241,505,266,467);
        Poly(g,0x294b51,140,485,185,494,202,515,166,512);
        Poly(g,0xb08b52, 170,500, 178,506, 172,511, 164,504);
        Rock(g,29,515,43,19,0xaaa189);Rock(g,384,515,46,20,0x919588);
    }

    private static void Rock(Graphics g, int x, int y, int w, int h, int face)
    {
        Poly(g,0x35464a,x,y+h/2, x+w*.22f,y+1, x+w*.77f,y, x+w,y+h*.43f, x+w*.91f,y+h, x+w*.12f,y+h);
        Poly(g,face,x+3,y+h*.5f, x+w*.25f,y+3, x+w*.73f,y+2, x+w-3,y+h*.44f, x+w*.70f,y+h*.71f, x+w*.2f,y+h*.65f);
        Line(g,0xc1b89a,1.4f,x+w*.25f,y+3,x+w*.70f,y+3);
    }

    private static void StoneFragment(Graphics g) { Rock(g,1,5,39,32,0x9da596); }

    private static void ImpactMark(Graphics g)
    {
        Poly(g,0x4a5c5d, 1,13, 7,7, 14,8, 19,2, 24,6, 19,11, 27,16, 22,19, 15,15, 13,23, 9,21, 8,16);
        Poly(g,0xb6aa8c, 3,13, 8,10, 13,10, 17,7, 18,10, 14,14, 9,13);
    }

    private static void StoneCue(string path, double duration, double pitch, int clusters, int seed)
    {
        var result = new double[(int)(24000 * duration)];
        var random = new Random(seed);
        for(int hit=0;hit<clusters;hit++)
        {
            double at=hit==0 ? 0 : (duration-.19)*hit/clusters + random.NextDouble()*.062;
            int start=(int)(at*24000);
            double center=pitch*(.68+random.NextDouble()*.60);
            double gain=hit==0?.77:.39 + random.NextDouble()*.24;
            double smooth=0;
            for(int i=start;i<result.Length && i<start+9600;i++)
            {
                double t=(i-start)/24000d;
                double grit=random.NextDouble()*2-1;
                smooth+=(grit-smooth)*.19;
                double strike=(grit-smooth)*Math.Exp(-51*t)*.41;
                double crumble=smooth*Math.Exp(-13*t)*.53;
                double weight=Math.Sin(2*Math.PI*(center*t+1-Math.Exp(-21*t)))*Math.Exp(-29*t)*.47;
                result[i]+=(strike+crumble+weight)*gain*Math.Min(1,t/.003)*Math.Min(1,(duration-i/24000d)/.055);
            }
        }
        Wave(path,result);
    }
}
