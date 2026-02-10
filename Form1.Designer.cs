namespace _02___Seletores
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            RadioButton = new TabPage();
            lblResposta = new Label();
            btnEnviar = new Button();
            label = new Label();
            rdoD = new RadioButton();
            rdoC = new RadioButton();
            rdoB = new RadioButton();
            rdoA = new RadioButton();
            CheckBox = new TabPage();
            lblAnimes = new Label();
            lblSuaResposta = new Label();
            btnAnime = new Button();
            lblPergunta1 = new Label();
            chkAnime5 = new CheckBox();
            chkAnime6 = new CheckBox();
            chkAnime7 = new CheckBox();
            chkAnime8 = new CheckBox();
            chkAnime4 = new CheckBox();
            chkAnime2 = new CheckBox();
            chkAnime3 = new CheckBox();
            chkAnime1 = new CheckBox();
            Combobox = new TabPage();
            btnVerificar = new Button();
            lblTime = new Label();
            lblTimes = new Label();
            cmbTimes = new ComboBox();
            GrupBox = new TabPage();
            btnConsultar = new Button();
            lblIngreso = new Label();
            lblBilheteria = new Label();
            groupBox2 = new GroupBox();
            rdoMenor = new RadioButton();
            rdoMaior = new RadioButton();
            groupBox1 = new GroupBox();
            rdoGeral = new RadioButton();
            rdoEstudante = new RadioButton();
            CheckedListBox = new TabPage();
            btnLista = new Button();
            lblTituloAnimes = new Label();
            lblResultado = new Label();
            lblTituloResposta = new Label();
            clbCheckedAnimes = new CheckedListBox();
            tabControl1.SuspendLayout();
            RadioButton.SuspendLayout();
            CheckBox.SuspendLayout();
            Combobox.SuspendLayout();
            GrupBox.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            CheckedListBox.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(RadioButton);
            tabControl1.Controls.Add(CheckBox);
            tabControl1.Controls.Add(Combobox);
            tabControl1.Controls.Add(GrupBox);
            tabControl1.Controls.Add(CheckedListBox);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // RadioButton
            // 
            RadioButton.BackColor = Color.LavenderBlush;
            RadioButton.Controls.Add(lblResposta);
            RadioButton.Controls.Add(btnEnviar);
            RadioButton.Controls.Add(label);
            RadioButton.Controls.Add(rdoD);
            RadioButton.Controls.Add(rdoC);
            RadioButton.Controls.Add(rdoB);
            RadioButton.Controls.Add(rdoA);
            RadioButton.ForeColor = SystemColors.ActiveCaptionText;
            RadioButton.Location = new Point(4, 29);
            RadioButton.Name = "RadioButton";
            RadioButton.Padding = new Padding(3);
            RadioButton.Size = new Size(792, 417);
            RadioButton.TabIndex = 0;
            RadioButton.Text = "RadioButton";
            // 
            // lblResposta
            // 
            lblResposta.BackColor = Color.Transparent;
            lblResposta.Font = new Font("Segoe UI", 10F);
            lblResposta.ForeColor = Color.DarkGreen;
            lblResposta.Location = new Point(257, 288);
            lblResposta.Name = "lblResposta";
            lblResposta.Size = new Size(291, 23);
            lblResposta.TabIndex = 18;
            lblResposta.Text = "Parabéns! Resposta Correta!";
            lblResposta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEnviar
            // 
            btnEnviar.FlatAppearance.BorderColor = Color.Fuchsia;
            btnEnviar.FlatAppearance.BorderSize = 10;
            btnEnviar.Font = new Font("Segoe UI", 12F);
            btnEnviar.Location = new Point(322, 331);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(161, 41);
            btnEnviar.TabIndex = 17;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 12F);
            label.Location = new Point(22, 25);
            label.Name = "label";
            label.Size = new Size(231, 28);
            label.TabIndex = 16;
            label.Text = "O que é a instrução FOR?";
            // 
            // rdoD
            // 
            rdoD.AutoSize = true;
            rdoD.BackColor = Color.Transparent;
            rdoD.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoD.Location = new Point(19, 202);
            rdoD.Name = "rdoD";
            rdoD.Size = new Size(210, 24);
            rdoD.TabIndex = 15;
            rdoD.Text = "D) Estrutura de Repetição";
            rdoD.UseVisualStyleBackColor = false;
            // 
            // rdoC
            // 
            rdoC.AutoSize = true;
            rdoC.BackColor = Color.Transparent;
            rdoC.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoC.Location = new Point(19, 159);
            rdoC.Name = "rdoC";
            rdoC.Size = new Size(104, 24);
            rdoC.TabIndex = 14;
            rdoC.Text = "C) Método";
            rdoC.UseVisualStyleBackColor = false;
            // 
            // rdoB
            // 
            rdoB.AutoSize = true;
            rdoB.BackColor = Color.Transparent;
            rdoB.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoB.Location = new Point(19, 119);
            rdoB.Name = "rdoB";
            rdoB.Size = new Size(116, 24);
            rdoB.TabIndex = 13;
            rdoB.Text = "B) Operador";
            rdoB.UseVisualStyleBackColor = false;
            // 
            // rdoA
            // 
            rdoA.AutoSize = true;
            rdoA.BackColor = Color.Transparent;
            rdoA.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoA.Location = new Point(19, 79);
            rdoA.Name = "rdoA";
            rdoA.Size = new Size(101, 24);
            rdoA.TabIndex = 12;
            rdoA.Text = "A) Função";
            rdoA.UseVisualStyleBackColor = false;
            // 
            // CheckBox
            // 
            CheckBox.BackColor = Color.LavenderBlush;
            CheckBox.Controls.Add(lblAnimes);
            CheckBox.Controls.Add(lblSuaResposta);
            CheckBox.Controls.Add(btnAnime);
            CheckBox.Controls.Add(lblPergunta1);
            CheckBox.Controls.Add(chkAnime5);
            CheckBox.Controls.Add(chkAnime6);
            CheckBox.Controls.Add(chkAnime7);
            CheckBox.Controls.Add(chkAnime8);
            CheckBox.Controls.Add(chkAnime4);
            CheckBox.Controls.Add(chkAnime2);
            CheckBox.Controls.Add(chkAnime3);
            CheckBox.Controls.Add(chkAnime1);
            CheckBox.Location = new Point(4, 29);
            CheckBox.Name = "CheckBox";
            CheckBox.Padding = new Padding(3);
            CheckBox.Size = new Size(792, 417);
            CheckBox.TabIndex = 1;
            CheckBox.Text = "CheckBox";
            // 
            // lblAnimes
            // 
            lblAnimes.Font = new Font("Cambria", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAnimes.Location = new Point(49, 284);
            lblAnimes.Name = "lblAnimes";
            lblAnimes.Size = new Size(735, 34);
            lblAnimes.TabIndex = 11;
            lblAnimes.Text = "Animes...";
            // 
            // lblSuaResposta
            // 
            lblSuaResposta.AutoSize = true;
            lblSuaResposta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuaResposta.Location = new Point(49, 261);
            lblSuaResposta.Name = "lblSuaResposta";
            lblSuaResposta.Size = new Size(111, 23);
            lblSuaResposta.TabIndex = 10;
            lblSuaResposta.Text = "Sua resposta:";
            // 
            // btnAnime
            // 
            btnAnime.Location = new Point(330, 350);
            btnAnime.Name = "btnAnime";
            btnAnime.Size = new Size(140, 33);
            btnAnime.TabIndex = 9;
            btnAnime.Text = "Enviar";
            btnAnime.UseVisualStyleBackColor = true;
            btnAnime.Click += btnAnime_Click;
            // 
            // lblPergunta1
            // 
            lblPergunta1.AutoSize = true;
            lblPergunta1.Font = new Font("Segoe UI", 12F);
            lblPergunta1.Location = new Point(49, 23);
            lblPergunta1.Name = "lblPergunta1";
            lblPergunta1.Size = new Size(325, 28);
            lblPergunta1.TabIndex = 8;
            lblPergunta1.Text = "Qual desses Animes você ja assistiu?";
            // 
            // chkAnime5
            // 
            chkAnime5.AutoSize = true;
            chkAnime5.Location = new Point(272, 81);
            chkAnime5.Name = "chkAnime5";
            chkAnime5.Size = new Size(92, 24);
            chkAnime5.TabIndex = 7;
            chkAnime5.Text = "Pokémon";
            chkAnime5.UseVisualStyleBackColor = true;
            // 
            // chkAnime6
            // 
            chkAnime6.AutoSize = true;
            chkAnime6.Location = new Point(272, 119);
            chkAnime6.Name = "chkAnime6";
            chkAnime6.Size = new Size(96, 24);
            chkAnime6.TabIndex = 6;
            chkAnime6.Text = "Yu-Gi-Oh!";
            chkAnime6.UseVisualStyleBackColor = true;
            // 
            // chkAnime7
            // 
            chkAnime7.AutoSize = true;
            chkAnime7.Location = new Point(272, 159);
            chkAnime7.Name = "chkAnime7";
            chkAnime7.Size = new Size(136, 24);
            chkAnime7.TabIndex = 5;
            chkAnime7.Text = "Hunter x Hunter";
            chkAnime7.UseVisualStyleBackColor = true;
            // 
            // chkAnime8
            // 
            chkAnime8.AutoSize = true;
            chkAnime8.Location = new Point(272, 197);
            chkAnime8.Name = "chkAnime8";
            chkAnime8.Size = new Size(122, 24);
            chkAnime8.TabIndex = 4;
            chkAnime8.Text = "Jujutsu Kaisen";
            chkAnime8.UseVisualStyleBackColor = true;
            // 
            // chkAnime4
            // 
            chkAnime4.AutoSize = true;
            chkAnime4.Location = new Point(49, 197);
            chkAnime4.Name = "chkAnime4";
            chkAnime4.Size = new Size(108, 24);
            chkAnime4.TabIndex = 3;
            chkAnime4.Text = "Death Note";
            chkAnime4.UseVisualStyleBackColor = true;
            // 
            // chkAnime2
            // 
            chkAnime2.AutoSize = true;
            chkAnime2.Location = new Point(49, 119);
            chkAnime2.Name = "chkAnime2";
            chkAnime2.Size = new Size(97, 24);
            chkAnime2.TabIndex = 2;
            chkAnime2.Text = "One Piece";
            chkAnime2.UseVisualStyleBackColor = true;
            // 
            // chkAnime3
            // 
            chkAnime3.AutoSize = true;
            chkAnime3.Location = new Point(49, 159);
            chkAnime3.Name = "chkAnime3";
            chkAnime3.Size = new Size(124, 24);
            chkAnime3.TabIndex = 1;
            chkAnime3.Text = "Demon Slayer";
            chkAnime3.UseVisualStyleBackColor = true;
            // 
            // chkAnime1
            // 
            chkAnime1.AutoSize = true;
            chkAnime1.Location = new Point(49, 81);
            chkAnime1.Name = "chkAnime1";
            chkAnime1.Size = new Size(77, 24);
            chkAnime1.TabIndex = 0;
            chkAnime1.Text = "Naruto";
            chkAnime1.UseVisualStyleBackColor = true;
            // 
            // Combobox
            // 
            Combobox.BackColor = Color.LavenderBlush;
            Combobox.Controls.Add(btnVerificar);
            Combobox.Controls.Add(lblTime);
            Combobox.Controls.Add(lblTimes);
            Combobox.Controls.Add(cmbTimes);
            Combobox.Location = new Point(4, 29);
            Combobox.Name = "Combobox";
            Combobox.Padding = new Padding(3);
            Combobox.Size = new Size(792, 417);
            Combobox.TabIndex = 2;
            Combobox.Text = "Combobox";
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(316, 319);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(169, 35);
            btnVerificar.TabIndex = 3;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // lblTime
            // 
            lblTime.Location = new Point(258, 172);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(284, 49);
            lblTime.TabIndex = 2;
            lblTime.Text = "O melhor time do Brasil é o {Time}";
            lblTime.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTimes
            // 
            lblTimes.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimes.Location = new Point(291, 67);
            lblTimes.Name = "lblTimes";
            lblTimes.Size = new Size(219, 46);
            lblTimes.TabIndex = 1;
            lblTimes.Text = "Selecione seu time:";
            lblTimes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbTimes
            // 
            cmbTimes.FormattingEnabled = true;
            cmbTimes.Items.AddRange(new object[] { "Flamengo", "Corinthians", "Palmeiras", "São Paulo", "Grêmio", "Internacional", "Cruzeiro", "Atlético Mineiro" });
            cmbTimes.Location = new Point(291, 116);
            cmbTimes.Name = "cmbTimes";
            cmbTimes.Size = new Size(219, 28);
            cmbTimes.TabIndex = 0;
            // 
            // GrupBox
            // 
            GrupBox.BackColor = Color.LavenderBlush;
            GrupBox.BackgroundImage = Properties.Resources.Composição_de_elementos_de_cinema_em_fundo_rosa_com_espaço_de_cópia___Foto_Grátis;
            GrupBox.Controls.Add(btnConsultar);
            GrupBox.Controls.Add(lblIngreso);
            GrupBox.Controls.Add(lblBilheteria);
            GrupBox.Controls.Add(groupBox2);
            GrupBox.Controls.Add(groupBox1);
            GrupBox.ForeColor = SystemColors.ActiveCaptionText;
            GrupBox.Location = new Point(4, 29);
            GrupBox.Name = "GrupBox";
            GrupBox.Padding = new Padding(3);
            GrupBox.Size = new Size(792, 417);
            GrupBox.TabIndex = 3;
            GrupBox.Text = "GrupBox";
            // 
            // btnConsultar
            // 
            btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(128, 64, 64);
            btnConsultar.FlatAppearance.BorderSize = 2;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.Location = new Point(317, 314);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(167, 46);
            btnConsultar.TabIndex = 4;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.BackColor = Color.Transparent;
            lblIngreso.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblIngreso.ForeColor = Color.Black;
            lblIngreso.Location = new Point(260, 261);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(312, 23);
            lblIngreso.TabIndex = 3;
            lblIngreso.Text = "Valor do Ingreso: Meia Entrada";
            lblIngreso.Visible = false;
            // 
            // lblBilheteria
            // 
            lblBilheteria.AutoSize = true;
            lblBilheteria.BackColor = Color.Transparent;
            lblBilheteria.Font = new Font("Bernard MT Condensed", 19.8000011F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBilheteria.ForeColor = SystemColors.ActiveCaptionText;
            lblBilheteria.Location = new Point(296, 49);
            lblBilheteria.Name = "lblBilheteria";
            lblBilheteria.Size = new Size(209, 40);
            lblBilheteria.TabIndex = 2;
            lblBilheteria.Text = "Bilheteria Milly";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LavenderBlush;
            groupBox2.Controls.Add(rdoMenor);
            groupBox2.Controls.Add(rdoMaior);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.Purple;
            groupBox2.Location = new Point(418, 113);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 127);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Idade";
            // 
            // rdoMenor
            // 
            rdoMenor.AutoSize = true;
            rdoMenor.Location = new Point(6, 67);
            rdoMenor.Name = "rdoMenor";
            rdoMenor.Size = new Size(178, 32);
            rdoMenor.TabIndex = 5;
            rdoMenor.Text = "Menor de Idade";
            rdoMenor.UseVisualStyleBackColor = true;
            // 
            // rdoMaior
            // 
            rdoMaior.AutoSize = true;
            rdoMaior.Checked = true;
            rdoMaior.Location = new Point(6, 37);
            rdoMaior.Name = "rdoMaior";
            rdoMaior.Size = new Size(174, 32);
            rdoMaior.TabIndex = 4;
            rdoMaior.TabStop = true;
            rdoMaior.Text = "Maior de Idade";
            rdoMaior.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoGeral);
            groupBox1.Controls.Add(rdoEstudante);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Purple;
            groupBox1.Location = new Point(146, 113);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(244, 127);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Público";
            // 
            // rdoGeral
            // 
            rdoGeral.AutoSize = true;
            rdoGeral.Checked = true;
            rdoGeral.Location = new Point(16, 67);
            rdoGeral.Name = "rdoGeral";
            rdoGeral.Size = new Size(83, 32);
            rdoGeral.TabIndex = 1;
            rdoGeral.TabStop = true;
            rdoGeral.Text = "Geral";
            rdoGeral.UseVisualStyleBackColor = true;
            // 
            // rdoEstudante
            // 
            rdoEstudante.AutoSize = true;
            rdoEstudante.Location = new Point(16, 37);
            rdoEstudante.Name = "rdoEstudante";
            rdoEstudante.Size = new Size(127, 32);
            rdoEstudante.TabIndex = 0;
            rdoEstudante.Text = "Estudante";
            rdoEstudante.UseVisualStyleBackColor = true;
            // 
            // CheckedListBox
            // 
            CheckedListBox.Controls.Add(btnLista);
            CheckedListBox.Controls.Add(lblTituloAnimes);
            CheckedListBox.Controls.Add(lblResultado);
            CheckedListBox.Controls.Add(lblTituloResposta);
            CheckedListBox.Controls.Add(clbCheckedAnimes);
            CheckedListBox.Location = new Point(4, 29);
            CheckedListBox.Name = "CheckedListBox";
            CheckedListBox.Padding = new Padding(3);
            CheckedListBox.Size = new Size(792, 417);
            CheckedListBox.TabIndex = 4;
            CheckedListBox.Text = "CheckedListBox";
            CheckedListBox.UseVisualStyleBackColor = true;
            // 
            // btnLista
            // 
            btnLista.Location = new Point(325, 337);
            btnLista.Name = "btnLista";
            btnLista.Size = new Size(140, 33);
            btnLista.TabIndex = 20;
            btnLista.Text = "Enviar";
            btnLista.UseVisualStyleBackColor = true;
            btnLista.Click += btnLista_Click;
            // 
            // lblTituloAnimes
            // 
            lblTituloAnimes.AutoSize = true;
            lblTituloAnimes.Font = new Font("Segoe UI", 12F);
            lblTituloAnimes.Location = new Point(233, 21);
            lblTituloAnimes.Name = "lblTituloAnimes";
            lblTituloAnimes.Size = new Size(325, 28);
            lblTituloAnimes.TabIndex = 19;
            lblTituloAnimes.Text = "Qual desses Animes você ja assistiu?";
            // 
            // lblResultado
            // 
            lblResultado.Font = new Font("Cambria", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(20, 281);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(735, 34);
            lblResultado.TabIndex = 18;
            lblResultado.Text = "Animes...";
            lblResultado.Visible = false;
            // 
            // lblTituloResposta
            // 
            lblTituloResposta.AutoSize = true;
            lblTituloResposta.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloResposta.Location = new Point(20, 258);
            lblTituloResposta.Name = "lblTituloResposta";
            lblTituloResposta.Size = new Size(111, 23);
            lblTituloResposta.TabIndex = 17;
            lblTituloResposta.Text = "Sua resposta:";
            // 
            // clbCheckedAnimes
            // 
            clbCheckedAnimes.FormattingEnabled = true;
            clbCheckedAnimes.Items.AddRange(new object[] { "Naturo", "One Piece", "Demon Slayer", "Death Note", "Pokémon", "Yu-Gi-Oh!", "Hunter x Hunter", "Jujutsu Kaisen" });
            clbCheckedAnimes.Location = new Point(20, 65);
            clbCheckedAnimes.Name = "clbCheckedAnimes";
            clbCheckedAnimes.Size = new Size(751, 180);
            clbCheckedAnimes.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            RadioButton.ResumeLayout(false);
            RadioButton.PerformLayout();
            CheckBox.ResumeLayout(false);
            CheckBox.PerformLayout();
            Combobox.ResumeLayout(false);
            GrupBox.ResumeLayout(false);
            GrupBox.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            CheckedListBox.ResumeLayout(false);
            CheckedListBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage RadioButton;
        private TabPage CheckBox;
        private Button btnEnviar;
        private Label label;
        private RadioButton rdoD;
        private RadioButton rdoC;
        private RadioButton rdoB;
        private RadioButton rdoA;
        private Label lblResposta;
        private CheckBox chkAnime2;
        private CheckBox chkAnime3;
        private CheckBox chkAnime1;
        private CheckBox chkAnime5;
        private CheckBox chkAnime6;
        private CheckBox chkAnime7;
        private CheckBox chkAnime8;
        private CheckBox chkAnime4;
        private Label lblPergunta1;
        private Button btnAnime;
        private Label lblAnimes;
        private Label lblSuaResposta;
        private TabPage Combobox;
        private Label lblTimes;
        private ComboBox cmbTimes;
        private Button btnVerificar;
        private Label lblTime;
        private TabPage GrupBox;
        private GroupBox groupBox1;
        private RadioButton rdoGeral;
        private RadioButton rdoEstudante;
        private GroupBox groupBox2;
        private Label lblBilheteria;
        private RadioButton rdoMenor;
        private RadioButton rdoMaior;
        private Label lblIngreso;
        private Button btnConsultar;
        private TabPage CheckedListBox;
        private CheckedListBox clbCheckedAnimes;
        private Button btnLista;
        private Label lblTituloAnimes;
        private Label lblResultado;
        private Label lblTituloResposta;
    }
}
