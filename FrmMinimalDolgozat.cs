namespace WFA25110601
{
    public partial class FrmMinimalDolgozat : Form
    {
        public FrmMinimalDolgozat()
        {
            InitializeComponent();
            btnHozzaad.Click += BtnHozzaad_Click;
            btnTorles.Click += BtnTorles_Click;
            btnOsszesTorles.Click += BtnOsszesTorles_Click;
            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            using StreamWriter sw = new("C:\\Users\\juhaszz\\source\\repos\\WFA25110601\\save\\save.txt");
            foreach (var item in lsbxDiakok.Items)
            {
                sw.WriteLine(item);
            }
            
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            using StreamReader sr = new("C:\\Users\\juhaszz\\source\\repos\\WFA25110601\\save\\save.txt");
            while (!sr.EndOfStream)
            {
                lsbxDiakok.Items.Add(sr.ReadLine());
            }
            lblDiakokSzama.Text = $"diákok száma: {lsbxDiakok.Items.Count}";
        }

        private void BtnOsszesTorles_Click(object? sender, EventArgs e)
        {
            lsbxDiakok.Items.Clear();
            lblDiakokSzama.Text = $"diákok száma: {lsbxDiakok.Items.Count}";
        }

        private void BtnTorles_Click(object? sender, EventArgs e)
        {
            lsbxDiakok.Items.Remove(lsbxDiakok.SelectedItem);
            lblDiakokSzama.Text = $"diákok száma: {lsbxDiakok.Items.Count}";
        }

        private void BtnHozzaad_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNev.Text)) return;

            lsbxDiakok.Items.Add($"{txtNev.Text} ({nudKor.Value}) [{cbxSzak.SelectedItem}]");
            lblDiakokSzama.Text = $"diákok száma: {lsbxDiakok.Items.Count}";
        }
    }
}
