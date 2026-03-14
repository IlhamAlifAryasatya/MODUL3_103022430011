namespace Modul3_103022430011
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (cbAwal.SelectedItem == null || cbAkhir.SelectedItem == null)
            {
                MessageBox.Show("Pilih satuan terlebih dahulu!");
                return;
            }

            if (string.IsNullOrEmpty(txtAwal.Text) || !double.TryParse(txtAwal.Text, out double nilaiAwal))
            {
                MessageBox.Show("Masukkan angka yang valid!");
                return;
            }

            string dari = cbAwal.SelectedItem.ToString();
            string ke = cbAkhir.SelectedItem.ToString();
            double hasil = 0;

            double celcius = 0;
            if (dari == "Celcius") celcius = nilaiAwal;
            else if (dari == "Fahrenheit") celcius = (nilaiAwal - 32) * 5 / 9;
            else if (dari == "Kelvin") celcius = nilaiAwal - 273.15;
            else if (dari == "Reamur") celcius = nilaiAwal * 5 / 4;

            if (ke == "Celcius") hasil = celcius;
            else if (ke == "Fahrenheit") hasil = (celcius * 9 / 5) + 32;
            else if (ke == "Kelvin") hasil = celcius + 273.15;
            else if (ke == "Reamur") hasil = celcius * 4 / 5;

            txtAkhir.Text = hasil.ToString();
        }
    }
}
