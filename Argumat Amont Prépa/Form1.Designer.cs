namespace Argumat_Amont_Prépa
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.ouvrirnomenclature = new System.Windows.Forms.Button();
            this.ouvrirdossier = new System.Windows.Forms.Button();
            this.dispatcher = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.infodispatcher = new System.Windows.Forms.Label();
            this.infodossier = new System.Windows.Forms.Label();
            this.infonomenclature = new System.Windows.Forms.Label();
            this.OFD1 = new System.Windows.Forms.OpenFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.label5 = new System.Windows.Forms.Label();
            this.DXF = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.colonne = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.PDF = new System.Windows.Forms.ComboBox();
            this.BiblioAdresse = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ouvrirnomenclature
            // 
            this.ouvrirnomenclature.Location = new System.Drawing.Point(23, 48);
            this.ouvrirnomenclature.Name = "ouvrirnomenclature";
            this.ouvrirnomenclature.Size = new System.Drawing.Size(216, 23);
            this.ouvrirnomenclature.TabIndex = 0;
            this.ouvrirnomenclature.Text = "Nomenclature Argumat à traiter";
            this.ouvrirnomenclature.UseVisualStyleBackColor = true;
            this.ouvrirnomenclature.Click += new System.EventHandler(this.button1_Click);
            // 
            // ouvrirdossier
            // 
            this.ouvrirdossier.Enabled = false;
            this.ouvrirdossier.Location = new System.Drawing.Point(23, 103);
            this.ouvrirdossier.Name = "ouvrirdossier";
            this.ouvrirdossier.Size = new System.Drawing.Size(216, 23);
            this.ouvrirdossier.TabIndex = 1;
            this.ouvrirdossier.Text = "Dossier des plans fournis par Argumat";
            this.ouvrirdossier.UseVisualStyleBackColor = true;
            this.ouvrirdossier.Click += new System.EventHandler(this.ouvrirdossier_Click);
            // 
            // dispatcher
            // 
            this.dispatcher.Enabled = false;
            this.dispatcher.Location = new System.Drawing.Point(23, 132);
            this.dispatcher.Name = "dispatcher";
            this.dispatcher.Size = new System.Drawing.Size(216, 23);
            this.dispatcher.TabIndex = 2;
            this.dispatcher.Text = "Dispatcher dans Bibliothèque STECO";
            this.dispatcher.UseVisualStyleBackColor = true;
            this.dispatcher.Click += new System.EventHandler(this.dispatcher_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "1-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(16, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "2-";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(16, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "3-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Monotype Corsiva", 12F, System.Drawing.FontStyle.Italic);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(20, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(233, 18);
            this.label4.TabIndex = 10;
            this.label4.Text = "Par Romu pour Steco Ind. octobre 2025";
            // 
            // infodispatcher
            // 
            this.infodispatcher.AutoSize = true;
            this.infodispatcher.Location = new System.Drawing.Point(245, 137);
            this.infodispatcher.Name = "infodispatcher";
            this.infodispatcher.Size = new System.Drawing.Size(64, 13);
            this.infodispatcher.TabIndex = 13;
            this.infodispatcher.Text = "en attente...";
            // 
            // infodossier
            // 
            this.infodossier.AutoSize = true;
            this.infodossier.Location = new System.Drawing.Point(245, 108);
            this.infodossier.Name = "infodossier";
            this.infodossier.Size = new System.Drawing.Size(64, 13);
            this.infodossier.TabIndex = 12;
            this.infodossier.Text = "en attente...";
            this.infodossier.Click += new System.EventHandler(this.infodossier_Click);
            // 
            // infonomenclature
            // 
            this.infonomenclature.AutoSize = true;
            this.infonomenclature.Location = new System.Drawing.Point(245, 53);
            this.infonomenclature.Name = "infonomenclature";
            this.infonomenclature.Size = new System.Drawing.Size(64, 13);
            this.infonomenclature.TabIndex = 11;
            this.infonomenclature.Text = "en attente...";
            // 
            // OFD1
            // 
            this.OFD1.FileName = "openFileDialog1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(476, 79);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Colonne DXF :";
            // 
            // DXF
            // 
            this.DXF.AllowDrop = true;
            this.DXF.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.DXF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.DXF.ForeColor = System.Drawing.SystemColors.WindowText;
            this.DXF.FormattingEnabled = true;
            this.DXF.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D",
            "E",
            "F",
            "G",
            "H",
            "I",
            "J",
            "K",
            "L",
            "M",
            "N",
            "O",
            "P",
            "Q",
            "R",
            "S",
            "T",
            "U",
            "V",
            "W",
            "X",
            "Y",
            "Z",
            "AA",
            "AB",
            "AC",
            "AD",
            "AE",
            "AF"});
            this.DXF.Location = new System.Drawing.Point(558, 76);
            this.DXF.Name = "DXF";
            this.DXF.Size = new System.Drawing.Size(39, 21);
            this.DXF.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(118, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(139, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Colonne du doc à travailler :";
            // 
            // colonne
            // 
            this.colonne.AllowDrop = true;
            this.colonne.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.colonne.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.colonne.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.colonne.ForeColor = System.Drawing.SystemColors.WindowText;
            this.colonne.FormattingEnabled = true;
            this.colonne.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.colonne.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D",
            "E",
            "F",
            "G",
            "H",
            "I",
            "J",
            "K",
            "L",
            "M",
            "N",
            "O",
            "P",
            "Q",
            "R",
            "S",
            "T",
            "U",
            "V",
            "W",
            "X",
            "Y",
            "Z",
            "AA",
            "AB",
            "AC",
            "AD",
            "AE",
            "AF"});
            this.colonne.Location = new System.Drawing.Point(263, 76);
            this.colonne.MaxDropDownItems = 10;
            this.colonne.Name = "colonne";
            this.colonne.Size = new System.Drawing.Size(39, 21);
            this.colonne.TabIndex = 22;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(331, 79);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Colonne PDF :";
            // 
            // PDF
            // 
            this.PDF.AllowDrop = true;
            this.PDF.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.PDF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PDF.ForeColor = System.Drawing.SystemColors.WindowText;
            this.PDF.FormattingEnabled = true;
            this.PDF.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D",
            "E",
            "F",
            "G",
            "H",
            "I",
            "J",
            "K",
            "L",
            "M",
            "N",
            "O",
            "P",
            "Q",
            "R",
            "S",
            "T",
            "U",
            "V",
            "W",
            "X",
            "Y",
            "Z",
            "AA",
            "AB",
            "AC",
            "AD",
            "AE",
            "AF"});
            this.PDF.Location = new System.Drawing.Point(413, 76);
            this.PDF.Name = "PDF";
            this.PDF.Size = new System.Drawing.Size(39, 21);
            this.PDF.TabIndex = 27;
            // 
            // BiblioAdresse
            // 
            this.BiblioAdresse.Location = new System.Drawing.Point(155, 12);
            this.BiblioAdresse.Name = "BiblioAdresse";
            this.BiblioAdresse.Size = new System.Drawing.Size(444, 20);
            this.BiblioAdresse.TabIndex = 29;
            this.BiblioAdresse.Text = "O:\\3_Standards_Clients\\Argumat\\Bibliotheque";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(8, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(137, 13);
            this.label8.TabIndex = 28;
            this.label8.Text = "Adresse de la bibliothèque :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(611, 201);
            this.Controls.Add(this.BiblioAdresse);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.PDF);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.DXF);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.colonne);
            this.Controls.Add(this.infodispatcher);
            this.Controls.Add(this.infodossier);
            this.Controls.Add(this.infonomenclature);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dispatcher);
            this.Controls.Add(this.ouvrirdossier);
            this.Controls.Add(this.ouvrirnomenclature);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Argumat Amont Prépa v1.3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ouvrirnomenclature;
        private System.Windows.Forms.Button ouvrirdossier;
        private System.Windows.Forms.Button dispatcher;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label infodispatcher;
        private System.Windows.Forms.Label infodossier;
        private System.Windows.Forms.Label infonomenclature;
        private System.Windows.Forms.OpenFileDialog OFD1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.ComboBox DXF;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.ComboBox colonne;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.ComboBox PDF;
        private System.Windows.Forms.TextBox BiblioAdresse;
        private System.Windows.Forms.Label label8;
    }
}

