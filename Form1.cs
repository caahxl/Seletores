namespace _02___Seletores
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //radioButton
        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string resposta = "";

            if (rdoA.Checked)
            {
                resposta = "Resposta Errada, Tente Novamente.";
                lblResposta.ForeColor = Color.Red;
            }

            else if (rdoB.Checked)
            {
                resposta = "Resposta Errada, Tente Novamente.";
                lblResposta.ForeColor = Color.Red;
            }
            else if (rdoC.Checked)
            {
                resposta = "Resposta Errada, Tente Novamente.";
                lblResposta.ForeColor = Color.Red;

            }
            else if (rdoD.Checked)
            {
                resposta = "Parabéns! Resposta Correta";
                lblResposta.ForeColor = Color.Green;
            }


            lblResposta.Text = resposta;
            lblResposta.Visible = true;
        }

        //CheckBox
        private void btnAnime_Click(object sender, EventArgs e)
        {
            List<string> listaAnimes = new List<string> { };

            if (chkAnime1.Checked) listaAnimes.Add(chkAnime1.Text);
            if (chkAnime2.Checked) listaAnimes.Add(chkAnime2.Text);
            if (chkAnime3.Checked) listaAnimes.Add(chkAnime3.Text);
            if (chkAnime4.Checked) listaAnimes.Add(chkAnime4.Text);
            if (chkAnime5.Checked) listaAnimes.Add(chkAnime5.Text);
            if (chkAnime6.Checked) listaAnimes.Add(chkAnime6.Text);
            if (chkAnime7.Checked) listaAnimes.Add(chkAnime7.Text);
            if (chkAnime8.Checked) listaAnimes.Add(chkAnime8.Text);

            string resposta = string.Join(", ", listaAnimes);

            lblAnimes.Text = resposta;
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            string time = cmbTimes.SelectedItem.ToString();
            lblTime.Text = $"O melhor time é {time}";
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string resposta = "";

            if (rdoEstudante.Checked & rdoMaior.Checked)
                resposta = "Valor do Ingreso: Meia-Entrada";
            else if (rdoGeral.Checked & rdoMaior.Checked)
                resposta = "Valor do Ingreso: Inteira";
            else
                resposta = "Venda NÃO PERMITIDA!";

            lblIngreso.Text = resposta;
            lblIngreso.Visible = true;
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            // 1. Cria uma lista
            List<string> listaAnimes = new List<string> { };

            // 2. Verifica quais Animes estão selecionados
            foreach (var item in clbCheckedAnimes.CheckedItems)
            {
                // 3. Adiociona os animes na lista
                listaAnimes.Add(item.ToString());
            }

            //4. Converte a lista em uma string
            string resposta = string.Join(", ", listaAnimes);

            //5. Altera a lista em uma string
            lblResultado.Text = resposta;
            lblResultado.Visible = true;
        }
    }
}
