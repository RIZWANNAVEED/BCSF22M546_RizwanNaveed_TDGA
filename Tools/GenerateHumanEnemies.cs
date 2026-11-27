using System;
using System.Drawing;
using System.IO;

public static partial class GeneratePolishAssets
{
    private sealed class WarriorColors
    {
        public int Cloth, Light, Deep, Metal, Shine;
        public int Type;
    }

    public static void RunHumanEnemies(string project)
    {
        var art = Path.Combine(project, "Assets", "Sprites", "HumanEnemies");
        var voices = Path.Combine(project, "Assets", "Audio", "Voices");
        var effects = Path.Combine(project, "Assets", "Audio", "Effects");
        Directory.CreateDirectory(art);
        Directory.CreateDirectory(voices);
        var names = new[] {"Fast", "Heavy", "Progressive"};
        var palettes = new[] {
            new WarriorColors { Cloth=0x527b51, Light=0x86aa62, Deep=0x33504a, Metal=0xb89e5d, Shine=0xe2ca87, Type=0 },
            new WarriorColors { Cloth=0x813e4c, Light=0xa65c62, Deep=0x4b3341, Metal=0x795655, Shine=0xd3aa80, Type=1 },
            new WarriorColors { Cloth=0x66518c, Light=0x997db5, Deep=0x3e385c, Metal=0xb19263, Shine=0xe6c995, Type=2 }
        };
        for (int i=0;i<names.Length;i++)
        {
            string name=names[i];
            WarriorColors color=palettes[i];
            Draw(art,name+"Torso",136,122,g=>HumanTorso(g,color));
            Draw(art,name+"Arm",72,96,g=>HumanArm(g,color));
            Draw(art,name+"Thigh",64,65,g=>HumanThigh(g,color));
            Draw(art,name+"Shin",57,60,g=>HumanShin(g,color));
            Draw(art,name+"Boot",72,43,g=>HumanBoot(g,color));
        }
        Draw(art,"ProgressiveCape",110,124,HumanCape);
        VillainLaugh(Path.Combine(voices,"FastEnemyLaugh.wav"),.87,179,0);
        VillainLaugh(Path.Combine(voices,"HeavyEnemyLaugh.wav"),1.12,103,1);
        VillainLaugh(Path.Combine(voices,"ProgressiveEnemyLaugh.wav"),1.05,134,2);
        FortressExplosion(Path.Combine(effects,"SmallCastleExplosion.wav"),.25,118,.50,45);
        FortressExplosion(Path.Combine(effects,"MediumCastleExplosion.wav"),.40,86,.65,92);
        FortressExplosion(Path.Combine(effects,"HeavyCastleExplosion.wav"),.58,59,.79,208);
    }

    private static void HumanTorso(Graphics g, WarriorColors c)
    {
        const int ink=0x24333b;
        if (c.Type==1)
        {
            Poly(g,ink,16,29,32,22,42,12,56,15,79,15,91,11,116,27,125,49,110,72,104,106,93,115,44,116,28,107,24,76,11,55);
            Poly(g,c.Deep,21,30,39,26,49,20,80,21,95,17,113,32,119,49,102,72,97,105,90,110,46,110,34,103,30,72,18,53);
            Poly(g,c.Light,38,30,56,24,77,27,99,24,108,44,92,62,74,72,49,64,28,50);
            Poly(g,c.Metal,32,34,49,29,68,39,91,29,104,36,100,50,72,64,45,57,32,49);
            Poly(g,c.Cloth,41,53,69,68,96,53,92,79,70,89,48,78);
            Line(g,c.Shine,2,39,39,67,50);Line(g,c.Shine,2,70,50,95,37);
            Line(g,0x503b45,3,49,70,69,79);Line(g,0x503b45,3,70,79,90,70);
        }
        else
        {
            Poly(g,ink,20,35,38,24,53,14,76,13,90,23,111,32,117,51,102,70,100,92,112,114,87,119,64,111,43,118,22,112,35,92,31,69,18,56);
            Poly(g,c.Cloth,24,37,42,27,55,19,76,18,89,28,107,35,111,52,97,68,94,93,105,111,88,114,65,106,42,113,29,109,41,91,36,68,23,55);
            Poly(g,c.Light,41,32,55,21,79,22,91,31,79,39,62,42,55,56,37,55);
            Poly(g,c.Deep,91,40,102,47,93,61,91,88,83,99,68,97,72,72,78,51);
            Line(g,c.Shine,2,41,42,57,39);
            if (c.Type==2)
            {
                Poly(g,c.Metal,54,25,78,22,90,29,84,37,64,34);
                Poly(g,c.Deep,47,93,68,96,64,110,42,111);
                Poly(g,c.Light,74,93,92,89,95,105,86,110);
                Poly(g,c.Shine,65,51,73,60,64,70,56,61);
                Poly(g,0x51426e,65,55,69,60,64,66,60,61);
            }
            else
            {
                Poly(g,0x493e34,43,24,49,27,81,76,74,81,64,63);
                Line(g,0x966c4b,2,48,31,75,72);
                Rect(g,0xac8756,58,57,10,9);
            }
        }
        Poly(g,0x3e3231,30,80,54,84,79,82,103,78,102,89,75,95,54,96,32,91);
        Line(g,0x9d744f,2,38,86,93,85);
        Rect(g,0xe2bb71,58,84,16,12);Rect(g,0x433938,62,87,8,6);
        Oval(g,c.Shine,40,85,4,4);Oval(g,c.Shine,89,83,4,4);
        Poly(g,0x332e31,47,22,56,14,80,12,89,21,80,35,62,38);
        Poly(g,c.Metal,50,23,60,17,78,16,86,22,78,30,63,34);
    }

    private static void HumanArm(Graphics g, WarriorColors c)
    {
        int right=c.Type==1?63:55;
        Poly(g,0x28343b,15,9,32,4,49,7,right,17,right-2,36,47,46,45,65,50,74,45,91,37,95,23,92,16,84,19,71,17,53,12,41,9,26);
        Poly(g,c.Cloth,17,13,31,9,48,11,right-4,19,right-6,33,43,45,40,66,44,76,40,88,34,90,25,88,21,83,23,70,21,52,17,39,13,26);
        Poly(g,c.Metal,15,15,28,9,46,11,right-5,20,right-7,30,46,37,27,32,14,26);
        Line(g,c.Shine,3,18,18,30,13);
        if(c.Type==1)
        {
            Line(g,c.Shine,2,30,27,55,22);
            Line(g,0x3d2e3b,3,21,33,49,39);
            Poly(g,0x784a4a,23,47,43,45,40,68,23,71);
        }
        else
            Poly(g,c.Light,20,39,40,43,36,54,22,54);
        Poly(g,0x483936,22,62,40,59,43,76,26,79,21,74);
        Line(g,c.Shine,2,25,67,39,64);
        Poly(g,0xbb825a,24,79,39,77,44,82,39,88,34,91,25,87);
        Line(g,0x765144,2,26,82,35,85);
    }

    private static void HumanThigh(Graphics g, WarriorColors c)
    {
        Poly(g,0x29353c,12,4,46,4,55,13,52,37,44,60,20,63,13,50,11,30,8,16);
        Poly(g,c.Deep,15,8,43,8,50,15,47,37,40,56,22,58,17,48,15,29,12,17);
        Poly(g,c.Cloth,15,10,43,11,47,18,39,47,24,52,18,44);
        Line(g,c.Light,3,21,15,27,38);
        if(c.Type==1) Poly(g,c.Metal,23,33,42,29,43,45,35,53,23,49);
    }

    private static void HumanShin(Graphics g, WarriorColors c)
    {
        Poly(g,0x26343b,13,4,45,3,48,15,44,34,42,55,17,57,12,46,9,23,10,12);
        Poly(g,c.Deep,17,8,41,7,44,15,40,35,38,51,20,53,16,43,13,22);
        Poly(g,c.Metal,16,10,39,9,42,14,34,38,20,41,16,32);
        Line(g,c.Shine,2,20,13,22,29);
        Rect(g,0x493b36,17,43,23,5);
    }

    private static void HumanBoot(Graphics g, WarriorColors c)
    {
        Poly(g,0x273037,28,4,51,4,56,12,53,20,63,29,59,34,13,34,6,30,7,23,19,18,26,15);
        Poly(g,0x614536,30,7,49,7,52,13,48,21,58,28,55,30,14,30,10,27,13,23,22,22,32,16);
        Poly(g,0x956744,10,26,20,23,35,20,39,17,46,20,37,25,19,28);
        Line(g,c.Metal,2,31,11,48,11);
        Line(g,0x352f32,2,12,30,54,30);
    }

    private static void HumanCape(Graphics g)
    {
        Poly(g,0x2f3049,8,16,34,3,56,12,63,40,81,63,106,82,87,86,105,106,79,101,77,118,61,112,40,94,25,77,19,44);
        Poly(g,0x51416f,13,18,34,7,53,15,59,42,79,66,99,80,81,85,94,100,74,95,71,112,61,107,44,91,29,75,23,43);
        Poly(g,0x7c639a,21,17,38,12,55,37,62,63,82,87,72,86,53,66,44,43,37,31);
        Line(g,0xa58aba,2,28,22,40,32);
    }

    private static void VillainLaugh(string path, double duration, double pitch, int style)
    {
        const int sampleRate=24000;
        var dry=new double[(int)(duration*sampleRate)];
        var rng=new Random(9706+style*57);
        double repeat=style==0?.175:style==1?.222:.204;
        double previousNoise=0;
        for(int syllable=0;syllable<4;syllable++)
        {
            int start=(int)((.022+repeat*syllable)*sampleRate);
            double voiceLength=repeat*(style==1?.96:.88);
            double angle=0;
            for(int i=start;i<dry.Length&&i<start+(int)(voiceLength*sampleRate);i++)
            {
                double t=(i-start)/(double)sampleRate;
                double shape=Math.Sin(Math.PI*t/voiceLength);
                double pitchSlide=pitch*(1.12-0.24*t/voiceLength+0.035*Math.Sin(2*Math.PI*t*11)+.04*syllable);
                angle+=2*Math.PI*pitchSlide/sampleRate;
                double voice=0, weightSum=0;
                double mouth=1.06-.13*t/voiceLength;
                for(int h=1;h<Math.Min(40,4700/pitchSlide);h++)
                {
                    double hz=h*pitchSlide;
                    double weight=(.18+1.6*Resonance(hz,730*mouth,155)+.92*Resonance(hz,1180*mouth,195)+.34*Resonance(hz,2550,290))/Math.Pow(h,.78);
                    voice+=Math.Sin(angle*h+.29*h)*weight;
                    weightSum+=weight;
                }
                double noise=rng.NextDouble()*2-1;
                previousNoise+=(noise-previousNoise)*.42;
                double breath=(noise-previousNoise)*.18+previousNoise*.23;
                double aspirate=Math.Exp(-36*t);
                double connected=Math.Min(1,Math.Max(0,t-.016)/.030);
                dry[i]+=(voice/weightSum*connected*.88+breath*(.22+aspirate*.85))*Math.Pow(shape,.72)*(1-.10*syllable);
            }
        }
        var mix=(double[])dry.Clone();
        int delay=(int)(sampleRate*(style==2?.089:.055));
        for(int i=delay;i<mix.Length;i++)
            mix[i]+=dry[i-delay]*(style==2?.24:.095);
        ScaleWave(mix,.65);
        Wave(path,mix);
    }

    private static double Resonance(double hz,double center,double bandwidth)
    {
        double diff=(hz-center)/bandwidth;
        return Math.Exp(-.5*diff*diff);
    }

    private static void FortressExplosion(string path,double duration,double pitch,double ceiling,int seed)
    {
        var wave=new double[(int)(duration*24000)];
        var rng=new Random(seed);
        double low=0, mid=0;
        for(int i=0;i<wave.Length;i++)
        {
            double t=i/24000d;
            double noise=rng.NextDouble()*2-1;
            low+=(noise-low)*.047;
            mid+=(noise-mid)*.19;
            double rumble=low*3.5*Math.Exp(-5.4*t/duration);
            double crack=(noise-mid)*.29*Math.Exp(-41*t);
            double boom=Math.Sin(2*Math.PI*(pitch*.55*t+pitch*.018*(1-Math.Exp(-t*29))))*Math.Exp(-7.3*t/duration)*.64;
            double rubble=(mid-low)*1.35*Math.Pow(.34+.66*Math.Abs(Math.Sin(109*t+seed)),2)*Math.Exp(-2.4*t/duration);
            double envelope=Math.Min(1,t/.003)*Math.Min(1,(duration-t)/.058);
            wave[i]=(rumble+crack+boom+rubble)*envelope;
        }
        ScaleWave(wave,ceiling);
        Wave(path,wave);
    }

    private static void ScaleWave(double[] wave, double ceiling)
    {
        double peak=0;
        for(int i=0;i<wave.Length;i++)peak=Math.Max(peak,Math.Abs(wave[i]));
        if(peak<=0)return;
        for(int i=0;i<wave.Length;i++)wave[i]*=ceiling/peak;
    }
}
