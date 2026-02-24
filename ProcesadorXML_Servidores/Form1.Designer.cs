namespace ProcesadorXML_Servidores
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
            btnCargarXML = new Button();
            lstServidores = new ListBox();
            txtDetalles = new TextBox();
            lblServidores = new Label();
            SuspendLayout();
            // 
            // btnCargarXML
            // 
            btnCargarXML.Location = new Point(34, 433);
            btnCargarXML.Name = "btnCargarXML";
            btnCargarXML.Size = new Size(157, 29);
            btnCargarXML.TabIndex = 0;
            btnCargarXML.Text = "Cargar Archivo XML";
            btnCargarXML.UseVisualStyleBackColor = true;
            btnCargarXML.Click += btnCargarXML_Click;
            // 
            // lstServidores
            // 
            lstServidores.FormattingEnabled = true;
            lstServidores.Location = new Point(34, 22);
            lstServidores.Name = "lstServidores";
            lstServidores.Size = new Size(407, 364);
            lstServidores.TabIndex = 1;
            // 
            // txtDetalles
            // 
            txtDetalles.Location = new Point(500, 22);
            txtDetalles.Multiline = true;
            txtDetalles.Name = "txtDetalles";
            txtDetalles.Size = new Size(528, 364);
            txtDetalles.TabIndex = 2;
            // 
            // lblServidores
            // 
            lblServidores.AutoSize = true;
            lblServidores.Location = new Point(34, 514);
            lblServidores.Name = "lblServidores";
            lblServidores.Size = new Size(164, 20);
            lblServidores.TabIndex = 3;
            lblServidores.Text = "Servidores Encontrados";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.YellowGreen;
            ClientSize = new Size(1053, 627);
            Controls.Add(lblServidores);
            Controls.Add(txtDetalles);
            Controls.Add(lstServidores);
            Controls.Add(btnCargarXML);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCargarXML;
        private ListBox lstServidores;
        private TextBox txtDetalles;
        private Label lblServidores;
    }
}
