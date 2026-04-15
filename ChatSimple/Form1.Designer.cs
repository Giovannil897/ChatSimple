namespace ChatSimple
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
            txtIP = new TextBox();
            label1 = new Label();
            txtPuerto = new TextBox();
            label2 = new Label();
            btnIniciar = new Button();
            label3 = new Label();
            label4 = new Label();
            txtMensaje = new TextBox();
            btnEnviar = new Button();
            rtxtMensajes = new RichTextBox();
            SuspendLayout();
            // 
            // txtIP
            // 
            txtIP.Location = new Point(21, 36);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(210, 23);
            txtIP.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 18);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 1;
            label1.Text = "IP";
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(248, 36);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(92, 23);
            txtPuerto.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(248, 18);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 3;
            label2.Text = "Puerto";
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(356, 36);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(193, 23);
            btnIniciar.TabIndex = 4;
            btnIniciar.Text = "Iniciar Servidor";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 75);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 6;
            label3.Text = "Mensajes";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 356);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 7;
            label4.Text = "Mensaje";
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(21, 374);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(405, 23);
            txtMensaje.TabIndex = 8;
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(441, 374);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(108, 23);
            btnEnviar.TabIndex = 9;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += this.btnEnviar_Click;
            // 
            // rtxtMensajes
            // 
            rtxtMensajes.Location = new Point(21, 93);
            rtxtMensajes.Name = "rtxtMensajes";
            rtxtMensajes.Size = new Size(528, 260);
            rtxtMensajes.TabIndex = 10;
            rtxtMensajes.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(588, 450);
            Controls.Add(rtxtMensajes);
            Controls.Add(btnEnviar);
            Controls.Add(txtMensaje);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnIniciar);
            Controls.Add(label2);
            Controls.Add(txtPuerto);
            Controls.Add(label1);
            Controls.Add(txtIP);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIP;
        private Label label1;
        private TextBox txtPuerto;
        private Label label2;
        private Button btnIniciar;
        private RichTextBox richTextBox1;
        private Label label3;
        private Label label4;
        private TextBox txtMensaje;
        private Button btnEnviar;
        private RichTextBox rtxtMensajes;
    }
}
