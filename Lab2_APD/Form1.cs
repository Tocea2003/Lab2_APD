using System.Security.Cryptography.X509Certificates;

namespace Lab2_APD
{
    public partial class Form1 : Form
    {
        // Avem 3 poze pe care trebuie sa le afisam in panel, acestea sunt reclame si trebuie sa le afisam in mod aleatoriu, fara random
        // poza a- are prioritate 5,poza b- are prioritate 3, poza c- are prioritate 2, adica daca avem 10 reclame, 5 vor fi a, 3 vor fi b si 2 vor fi c, dar nu trebuie sa fie in ordine
        // vom face o lista cu dimensiunea proportionala cu suma prioritatilor, adica 10, si vom adauga in lista de 5 ori litera a, de 3 ori litera b si de 2 ori litera c, apoi vom amesteca lista si vom afisa reclamele in ordinea din lista
        // vom pune in lista conform urm reguli , vom avea 3 for-uri pentru fiecare litera, a va merge de la 0 la 5, b va merge de la 0 la 3, c va merge de la 0 la 2, iar in interiorul fiecarui for vom adauga litera respectiva in lista
        // vom pune litera conform nr_de_prioritatii/la prioriate * iteratia

        int nr_de_prioritate_a = 5;
        int nr_de_prioritate_b = 3;
        int nr_de_prioritate_c = 1;

        List<char> lista_reclame;
        int index_reclama_curenta = 0;

        System.Threading.Timer timer_schimbare_reclama;
        object lock_object = new object();


        public Form1()
        {
            InitializeComponent();

            Task.Run(() => CreareListaReclame());
            timer_schimbare_reclama = new System.Threading.Timer(SchimbareReclama, null, 2000, 2000);
        }

        private void SchimbareReclama(object state)
        {
            if (lista_reclame == null)
                return;
            lock (lock_object)
            {
                index_reclama_curenta = (index_reclama_curenta + 1) % lista_reclame.Count;
            }
            if (panel1.InvokeRequired)
            {
                panel1.Invoke(new Action(() => panel1.Invalidate()));
            }
            else
            {
                panel1.Invalidate();
            }
        }

        private void CreareListaReclame()
        {


            int nr_de_prioritate_total = nr_de_prioritate_a + nr_de_prioritate_b + nr_de_prioritate_c;

            lista_reclame = new List<char>(new char[nr_de_prioritate_total]);

            for (int i = 0; i < nr_de_prioritate_a; i++)
            {
                int pozitie = i * nr_de_prioritate_total / nr_de_prioritate_a;
                lista_reclame[pozitie] = 'a';
            }
            for (int i = 0; i < nr_de_prioritate_b; i++)
            {
                int pozitie = i * nr_de_prioritate_total / nr_de_prioritate_b;
                while (lista_reclame[pozitie] != '\0')
                    pozitie++;
                lista_reclame[pozitie] = 'b';
            }
            for (int i = 0; i < nr_de_prioritate_c; i++)
            {
                int pozitie = i * nr_de_prioritate_total / nr_de_prioritate_c;
                while (lista_reclame[pozitie] != '\0')
                    pozitie++;
                lista_reclame[pozitie] = 'c';
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // acum ca avem lista amestecata, putem afisa reclamele in ordinea din lista
            // trebie sa folosim functia panel1_Paint pentru a afisa reclamele, iar in functie de litera din lista vom afisa poza corespunzatoare
            // pentru fiecare litera din lista, afisam poza corespunzatoare
            // de exemplu, daca avem litera 'a', afisam poza corespunzatoare literei a, daca avem litera 'b', afisam poza corespunzatoare literei b, daca avem litera 'c', afisam poza corespunzatoare literei c

            // Verificăm dacă lista este gata
            if (lista_reclame == null || lista_reclame.Count == 0)
                return;

            char reclama_curenta;
            lock (lock_object)
            {
                reclama_curenta = lista_reclame[index_reclama_curenta];
            }
            Bitmap imag_de_afisat = null;

            if (reclama_curenta == 'a')
            {
                imag_de_afisat = new Bitmap("C:\\Users\\crist\\Downloads\\download.bmp");
            }
            else if (reclama_curenta == 'b')
            {
                imag_de_afisat = new Bitmap("C:\\Users\\crist\\Downloads\\download (1).bmp");
            }
            else if (reclama_curenta == 'c')
            {
                imag_de_afisat = new Bitmap("C:\\Users\\crist\\Downloads\\download (2).bmp");
            }
            if (imag_de_afisat != null)
            {
                e.Graphics.DrawImage(imag_de_afisat, new Rectangle(20, 20, panel1.Width, panel1.Height));
                imag_de_afisat.Dispose();
            }

        }
    }

}
