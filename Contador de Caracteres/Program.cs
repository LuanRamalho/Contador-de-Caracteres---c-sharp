using System;
using System.Drawing;
using System.Windows.Forms;

namespace ContadorDeCaracteres
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ContadorForm());
        }
    }

    public class ContadorForm : Form
    {
        // Adicionado '!' para indicar que serão inicializados no método ConfigurarInterface
        private TextBox txtInput = null!;
        private Label lblComEspaco = null!;
        private Label lblSemEspaco = null!;
        private Button btnContar = null!;

        public ContadorForm()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Modern Character Counter";
            this.Size = new Size(500, 450);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitulo = new Label()
            {
                Text = "Analisador de Texto",
                ForeColor = Color.Cyan,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtInput = new TextBox()
            {
                Multiline = true,
                Location = new Point(25, 60),
                Size = new Size(430, 200),
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                Font = new Font("Consolas", 11),
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };

            btnContar = new Button()
            {
                Text = "CONTAR CARACTERES",
                Location = new Point(25, 280),
                Size = new Size(430, 45),
                BackColor = Color.BlueViolet,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnContar.FlatAppearance.BorderSize = 0;
            btnContar.Click += BtnContar_Click;

            lblComEspaco = new Label()
            {
                Text = "Com espaços: 0",
                Location = new Point(25, 340),
                Size = new Size(200, 30),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 11, FontStyle.Regular)
            };

            lblSemEspaco = new Label()
            {
                Text = "Sem espaços: 0",
                Location = new Point(25, 370),
                Size = new Size(200, 30),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 11, FontStyle.Regular)
            };

            this.Controls.Add(lblTitulo);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnContar);
            this.Controls.Add(lblComEspaco);
            this.Controls.Add(lblSemEspaco);
        }

        // Adicionado '?' nos parâmetros para resolver o aviso CS8622 (Nulidade)
        private void BtnContar_Click(object? sender, EventArgs e)
        {
            string texto = txtInput.Text;

            int totalComEspaco = texto.Length;
            int totalSemEspaco = texto.Replace(" ", "").Replace("\r", "").Replace("\n", "").Length;

            lblComEspaco.Text = $"Com espaços: {totalComEspaco}";
            lblSemEspaco.Text = $"Sem espaços: {totalSemEspaco}";

            btnContar.BackColor = Color.MediumSpringGreen;
            btnContar.ForeColor = Color.Black;
            
            // Resolvido CS0104: Especificando explicitamente System.Windows.Forms.Timer
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 500 };
            t.Tick += (s, ev) => { 
                btnContar.BackColor = Color.BlueViolet; 
                btnContar.ForeColor = Color.White;
                t.Stop(); 
                t.Dispose();
            };
            t.Start();
        }
    }
}