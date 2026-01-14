using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace edanur_ayhan_233908039
{
    public partial class Form1 : Form
    {
        private Random rastgele = new Random(); // rastgele sayı üretmek için.
      
        private Timer timerIslemci = new Timer(); // işlemci için timer
        private Timer timerProses1 = new Timer(); // proses1 için timer
        private Timer timerProses2 = new Timer(); // proses2 için timer
        private Timer timerProses3 = new Timer(); // proses3 için timer
        private List<string> kuyruk = new List<string>(); // kuyrukta bekleyen işlemler
        public Form1()
        {
            InitializeComponent();
            
            // timerlar için başlangıç ayarları.
            timerIslemci.Interval = 1000; // işlemci için başlangıç hızı (1 saniye).
            timerIslemci.Tick += TimerIslemci_Tick;   //tick intervalden sonra işlemi devreye sokar

            timerProses1.Interval = 1000; // proses1 için başlangıç hızı
            timerProses1.Tick += TimerProses1_Tick;

            timerProses2.Interval = 1000; // proses2 için başlangıç hızı
            timerProses2.Tick += TimerProses2_Tick;

            timerProses3.Interval = 1000; // proses3 için başlangıç hızı
            timerProses3.Tick += TimerProses3_Tick;
            //interval sıklık belirtir
            // timerları başlat
            timerIslemci.Start();
            timerProses1.Start();
            timerProses2.Start();
            timerProses3.Start();
        }
        private void TimerIslemci_Tick(object sender, EventArgs e)
        {
            
            
            if (kuyruk.Count > 0)
            {
                // kuyruğun en önündeki işlemi al ve kuyruktan çıkar
                string islem = kuyruk[0];
                kuyruk.RemoveAt(0);
                proseskuyruk();

                // işlemci, işlemi işliyor
                label2.Text = $"İşlemci {islem} işlemini işliyor...";
            }
            
        }

        private void TimerProses1_Tick(object sender, EventArgs e)
        {
            ProsesEkle(listBox2, "P1");
        }

        private void TimerProses2_Tick(object sender, EventArgs e)
        {
           
            ProsesEkle(listBox3, "P2");
        }

        private void TimerProses3_Tick(object sender, EventArgs e)
        {
            ProsesEkle(listBox4, "P3");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            timerIslemci.Start();
            timerProses1.Start();
            timerProses2.Start();
            timerProses3.Start();
            //her bir listbox için rastgele işlemler oluştur

        }
        private void ProsesEkle(ListBox listBox, string prosesAdi)
        {
            // rastgele bir öncelik belirler(0 ile 5 arasında)
            int oncelik = rastgele.Next(0, 6);

            // işlem adını oluşturur 
            string islem = $"{prosesAdi}-{oncelik}";

            // Listbox'a ekle
            listBox.Items.Add(islem);

            kuyruk.Add(islem);
            proseskuyruk();

        }
        private void proseskuyruk()
        {
            // kuyruğu önceliğe göre sırala
            kuyruk = kuyruk.OrderByDescending(i => int.Parse(i.Split('-')[1])).ToList(); //dizi oluşturur.

            // ListBoxtaki kuyruk gösterimini güncelle
            richTextBox1.Clear();
            
            // kuyruğu yatay olarak Labelda göster
            richTextBox1.Text = string.Join(" → ", kuyruk);//join ile birleştirdi
        }
        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            // her bir ListBox için rastgele işlemler oluştur
            ProsesEkle(listBox2, "P1");
            ProsesEkle(listBox4, "P2");
            ProsesEkle(listBox3, "P3");
        }

        private void button2_Click(object sender, EventArgs e)
        { //durdur butonu
            timerIslemci.Stop();
            timerProses1.Stop();
            timerProses2.Stop();
            timerProses3.Stop();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            // işlemci hızını kontrol et
            timerIslemci.Interval = trackBar1.Value * 100; 
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            // proses1 hızını kontrol et
            timerProses1.Interval = trackBar2.Value * 100;
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            //proses2 hızını kontrol et
            timerProses2.Interval = trackBar3.Value * 100;
        }

        private void trackBar4_Scroll(object sender, EventArgs e)
        { //proses3 hızını kontrol et
            timerProses3.Interval = trackBar4.Value * 100;

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // İşlenmiş proseslerin listesini tutacak
            List<string> islenmisProsesler = new List<string>();

            // Proses1 seçiliyse ve kuyrukta varsa işlenmiş proseslere ekle   
            if (checkBox1.Checked)
            {
                islenmisProsesler.AddRange(kuyruk.Where(p => p.StartsWith("P1")));
            }

            // Proses2 seçiliyse ve kuyrukta varsa işlenmiş proseslere ekle
            if (checkBox2.Checked)
            {
                islenmisProsesler.AddRange(kuyruk.Where(p => p.StartsWith("P2")));
            }

            // Proses3 seçiliyse ve kuyrukta varsa işlenmiş proseslere ekle
            if (checkBox3.Checked)
            {
                islenmisProsesler.AddRange(kuyruk.Where(p => p.StartsWith("P3")));
            }

            // İşlenmiş prosesleri ListBoxta göster
            listBox1.Items.Clear(); 
            foreach (var proses in islenmisProsesler)
            {
                listBox1.Items.Add(proses);   //işlenmiş prosesler listesindeki her bir elemanı  listBox1e ekler
            }
        }
    }
}
 