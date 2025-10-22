using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AI_Curs3
{
    public partial class Form1 : Form
    {
        static Random rnd = new Random();

        int n;                     // dimensiunea sistemului
        public float[,] A;                // matricea sistemului
        float[] T;                 // vectorul termenilor liberi
        float[] solutieTest;       // vector folosit pentru test
        List<float[]> popSolutii = new List<float[]>();       // populația curentă
        List<float[]> popIntermediara = new List<float[]>();  // cei mai buni indivizi (părinți)

        int Npopulatie = 1000;  // numărul total de indivizi
        int Kpopulatie = 20;    // câți păstrăm (cei mai buni)
        float x = 200;          // amplitudine pentru mutație

        // Sortează populația după fitness (valoare de adaptare)
        void ordPop()
        {
            popSolutii.Sort((a, b) =>
                FunctieAdecvPatrate(a).CompareTo(FunctieAdecvPatrate(b))
            );
        }

        // Copiează o soluție (clonă)
        float[] clonePop(float[] p)
        {
            float[] res = new float[p.Length];
            for (int i = 0; i < p.Length; i++)
                res[i] = p[i];
            return res;
        }

        // Selectează cei mai buni K indivizi
        void selectPop()
        {
            popIntermediara.Clear();
            for (int i = 0; i < Kpopulatie; i++)
                popIntermediara.Add(clonePop(popSolutii[i]));
            popSolutii.Clear();
        }

        // Încrucișează doi părinți -> copil
        float[] incrucisare(float[] sol1, float[] sol2)
        {
            int a = rnd.Next(1, sol1.Length - 1);  // punct de tăiere
            float[] res = new float[sol1.Length];
            for (int i = 0; i < sol1.Length; i++)
                res[i] = (i < a) ? sol1[i] : sol2[i];
            return res;
        }

        // Mutație: schimbă o valoare aleator
        float[] mutatie(float[] sol1)
        {
            int a = rnd.Next(0, sol1.Length);         // poziția ce se modifică
            float v = rnd.Next(-(int)x, (int)x + 1);  // valoarea mutației
            float[] res = new float[sol1.Length];
            for (int i = 0; i < sol1.Length; i++)
                res[i] = (i != a) ? sol1[i] : sol1[i] + v;  // modifică doar o componentă
            return res;
        }

        // Creează noua generație prin încrucișare + mutație
        public void recombinare()
        {
            for (int i = 0; i < Npopulatie; i++)
            {
                int ix1, ix2;
                do
                {
                    ix1 = rnd.Next(Kpopulatie);
                    ix2 = rnd.Next(Kpopulatie);
                } while (ix1 == ix2);
                popSolutii.Add(mutatie(incrucisare(popIntermediara[ix1], popIntermediara[ix2])));
            }
        }

        public Form1() => InitializeComponent();

        // Inițializează o soluție aleatoare
        float[] initSol()
        {
            float[] v = new float[n];
            for (int i = 0; i < n; i++)
                v[i] = rnd.Next(-200, 201);
            return v;
        }

        // Funcția de adecvare (cu valori absolute)
        float FunctieAdecv(float[] X)
        {
            float sg = 0;
            for (int j = 0; j < n; j++)
            {
                float sp = 0;
                for (int i = 0; i < n; i++)
                    sp += A[j, i] * X[i] - T[j];
                sg += Math.Abs(sp);
            }
            return sg;
        }

        // Funcția de adecvare (cu pătrate) — măsoară eroarea totală
        float FunctieAdecvPatrate(float[] X)
        {
            float sg = 0;
            for (int j = 0; j < n; j++)
            {
                float sp = 0;
                for (int i = 0; i < n; i++)
                    sp += A[j, i] * X[i] - T[j];
                sg += sp * sp;
            }
            return sg;
        }

        // Citește datele din fișierul DateIn.txt
        public void Init()
        {
            TextReader load = new StreamReader(@"..\..\data.in");
            List<string> data = new List<string>();
            string buffer;
            while ((buffer = load.ReadLine()) != null)
                data.Add(buffer);

            n = data.Count - 1; // ultima linie e vectorul T
            A = new float[n, n];
            T = new float[n];

            // Citim matricea A
            for (int i = 0; i < n; i++)
            {
                string[] local = data[i].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < n; j++)
                    A[i, j] = float.Parse(local[j]);
            }

            // Afișăm A în listBox
            for (int i = 0; i < n; i++)
            {
                string buffer2 = string.Join(" ", Enumerable.Range(0, n).Select(j => A[i, j]));
                listBox1.Items.Add(buffer2);
            }

            // Citim vectorul T (ultima linie)
            string[] buffer3 = data[data.Count - 1].Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < n; i++)
                T[i] = float.Parse(buffer3[i]);

            foreach (float f in T)
                listBox1.Items.Add(f);

            solutieTest = new float[n];
        }

        // Inițializează populația aleatoare
        void initPop()
        {
            for (int i = 0; i < Npopulatie; i++)
                popSolutii.Add(initSol());
        }

        // Afișează o soluție în listBox
        void afisareSol(float[] v)
        {
            string buf = string.Join(" ", v) + $" [{FunctieAdecvPatrate(v)}]";
            listBox1.Items.Add(buf);
        }

        // Punctul de start al aplicației
        private void Form1_Load(object sender, EventArgs e)
        {
            Init();       // citește datele
            initPop();    // generează prima populație

            // Rulăm 1000 de generații
            for (int i = 0; i < 1000; i++)
            {
                ordPop();       // ordonează populația
                selectPop();    // păstrează cei mai buni 20
                recombinare();  // creează noua populație

                // La fiecare 10 generații, afișăm progresul
                if (i % 10 == 0)
                {
                    listBox1.Items.Add(" ");
                    x -= 1; // scade amplitudinea mutației
                    for (int j = 0; j < 10; j++)
                        afisareSol(popIntermediara[j]);
                }
            }

            // Afișează cele mai bune soluții finale
            listBox1.Items.Add("Ultima generație:");
            for (int j = 0; j < 10; j++)
                afisareSol(popIntermediara[j]);
        }
    }
}