using System;

namespace GetionFactures
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvFactures = new System.Windows.Forms.DataGridView();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.txtMontant = new System.Windows.Forms.TextBox();
            this.cboDevise = new System.Windows.Forms.ComboBox();
            this.txtDelai = new System.Windows.Forms.TextBox();
            this.cboMoyen = new System.Windows.Forms.ComboBox();
            this.txtObservation = new System.Windows.Forms.TextBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnVider = new System.Windows.Forms.Button();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblMontant = new System.Windows.Forms.Label();
            this.lblDevise = new System.Windows.Forms.Label();
            this.lblDelai = new System.Windows.Forms.Label();
            this.lblMoyen = new System.Windows.Forms.Label();
            this.lblObservation = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFactures)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            // ── FORM WINDOW ───────────────────────────────────────
            this.Text = "Gestion des Factures";
            this.Size = new System.Drawing.Size(980, 660);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.MinimumSize = new System.Drawing.Size(980, 660);

            // ── TITLE ─────────────────────────────────────────────
            this.lblTitle.Text = "Application de Gestion des Factures";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Size = new System.Drawing.Size(940, 35);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── LEFT PANEL ────────────────────────────────────────
            this.pnlForm.Location = new System.Drawing.Point(12, 55);
            this.pnlForm.Size = new System.Drawing.Size(320, 480);
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Numéro label + field
            this.lblNumero.Text = "Numéro";
            this.lblNumero.Location = new System.Drawing.Point(14, 14);
            this.lblNumero.Size = new System.Drawing.Size(290, 18);
            this.lblNumero.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblNumero.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.txtNumero.Location = new System.Drawing.Point(14, 34);
            this.txtNumero.Size = new System.Drawing.Size(290, 28);
            this.txtNumero.ReadOnly = true;
            this.txtNumero.BackColor = System.Drawing.Color.FromArgb(235, 238, 245);
            this.txtNumero.Font = new System.Drawing.Font("Segoe UI", 9.5f);

            // Date label + field
            this.lblDate.Text = "Date";
            this.lblDate.Location = new System.Drawing.Point(14, 74);
            this.lblDate.Size = new System.Drawing.Size(290, 18);
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.dtpDate.Location = new System.Drawing.Point(14, 94);
            this.dtpDate.Size = new System.Drawing.Size(290, 28);
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // Montant label + field
            this.lblMontant.Text = "Montant";
            this.lblMontant.Location = new System.Drawing.Point(14, 134);
            this.lblMontant.Size = new System.Drawing.Size(290, 18);
            this.lblMontant.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblMontant.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.txtMontant.Location = new System.Drawing.Point(14, 154);
            this.txtMontant.Size = new System.Drawing.Size(290, 28);
            this.txtMontant.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtMontant.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);

            // Devise label + field
            this.lblDevise.Text = "Devise";
            this.lblDevise.Location = new System.Drawing.Point(14, 194);
            this.lblDevise.Size = new System.Drawing.Size(290, 18);
            this.lblDevise.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblDevise.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.cboDevise.Location = new System.Drawing.Point(14, 214);
            this.cboDevise.Size = new System.Drawing.Size(290, 28);
            this.cboDevise.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.cboDevise.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDevise.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);

            // Délai label + field
            this.lblDelai.Text = "Délai de paiement (jours)";
            this.lblDelai.Location = new System.Drawing.Point(14, 254);
            this.lblDelai.Size = new System.Drawing.Size(290, 18);
            this.lblDelai.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblDelai.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.txtDelai.Location = new System.Drawing.Point(14, 274);
            this.txtDelai.Size = new System.Drawing.Size(290, 28);
            this.txtDelai.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtDelai.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);

            // Moyen label + field
            this.lblMoyen.Text = "Moyen de paiement";
            this.lblMoyen.Location = new System.Drawing.Point(14, 314);
            this.lblMoyen.Size = new System.Drawing.Size(290, 18);
            this.lblMoyen.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblMoyen.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.cboMoyen.Location = new System.Drawing.Point(14, 334);
            this.cboMoyen.Size = new System.Drawing.Size(290, 28);
            this.cboMoyen.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.cboMoyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMoyen.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);

            // Observation label + field
            this.lblObservation.Text = "Observation";
            this.lblObservation.Location = new System.Drawing.Point(14, 374);
            this.lblObservation.Size = new System.Drawing.Size(290, 18);
            this.lblObservation.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblObservation.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);

            this.txtObservation.Location = new System.Drawing.Point(14, 394);
            this.txtObservation.Size = new System.Drawing.Size(290, 70);
            this.txtObservation.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtObservation.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
            this.txtObservation.Multiline = true;
            this.txtObservation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // Add all to pnlForm
            this.pnlForm.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNumero,      this.txtNumero,
                this.lblDate,        this.dtpDate,
                this.lblMontant,     this.txtMontant,
                this.lblDevise,      this.cboDevise,
                this.lblDelai,       this.txtDelai,
                this.lblMoyen,       this.cboMoyen,
                this.lblObservation, this.txtObservation
            });

            // ── BUTTON PANEL ──────────────────────────────────────
            this.pnlButtons.Location = new System.Drawing.Point(12, 545);
            this.pnlButtons.Size = new System.Drawing.Size(320, 60);
            this.pnlButtons.BackColor = System.Drawing.Color.Transparent;

            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Location = new System.Drawing.Point(0, 8);
            this.btnAjouter.Size = new System.Drawing.Size(75, 38);
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(34, 139, 87);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.btnAjouter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            this.btnModifier.Text = "Modifier";
            this.btnModifier.Location = new System.Drawing.Point(82, 8);
            this.btnModifier.Size = new System.Drawing.Size(75, 38);
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(30, 100, 200);
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.FlatAppearance.BorderSize = 0;
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.btnModifier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);

            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Location = new System.Drawing.Point(164, 8);
            this.btnSupprimer.Size = new System.Drawing.Size(75, 38);
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(210, 60, 60);
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.FlatAppearance.BorderSize = 0;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.btnSupprimer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            this.btnVider.Text = "Vider";
            this.btnVider.Location = new System.Drawing.Point(246, 8);
            this.btnVider.Size = new System.Drawing.Size(70, 38);
            this.btnVider.BackColor = System.Drawing.Color.FromArgb(130, 130, 145);
            this.btnVider.ForeColor = System.Drawing.Color.White;
            this.btnVider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVider.FlatAppearance.BorderSize = 0;
            this.btnVider.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.btnVider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVider.Click += new System.EventHandler(this.btnVider_Click);

            this.pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnAjouter, this.btnModifier, this.btnSupprimer, this.btnVider
            });

            // ── DATAGRIDVIEW ──────────────────────────────────────
            this.dgvFactures.Location = new System.Drawing.Point(345, 55);
            this.dgvFactures.Size = new System.Drawing.Size(615, 550);
            this.dgvFactures.BackgroundColor = System.Drawing.Color.White;
            this.dgvFactures.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvFactures.ColumnHeadersHeight = 36;
            this.dgvFactures.RowTemplate.Height = 30;
            this.dgvFactures.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFactures.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFactures.MultiSelect = false;
            this.dgvFactures.ReadOnly = true;
            this.dgvFactures.AllowUserToAddRows = false;
            this.dgvFactures.AllowUserToDeleteRows = false;
            this.dgvFactures.RowHeadersVisible = false;
            this.dgvFactures.GridColor = System.Drawing.Color.FromArgb(220, 225, 235);
            this.dgvFactures.Font = new System.Drawing.Font("Segoe UI", 9f);

            this.dgvFactures.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.dgvFactures.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFactures.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.dgvFactures.EnableHeadersVisualStyles = false;
            this.dgvFactures.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.dgvFactures.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.dgvFactures.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            this.dgvFactures.SelectionChanged += new System.EventHandler(this.dgvFactures_SelectionChanged);

            // ── ADD ALL TO FORM ───────────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle,
                this.pnlForm,
                this.pnlButtons,
                this.dgvFactures
            });

            ((System.ComponentModel.ISupportInitialize)(this.dgvFactures)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // ── FIELD DECLARATIONS ────────────────────────────────────
        private System.Windows.Forms.DataGridView dgvFactures;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.TextBox txtMontant;
        private System.Windows.Forms.ComboBox cboDevise;
        private System.Windows.Forms.TextBox txtDelai;
        private System.Windows.Forms.ComboBox cboMoyen;
        private System.Windows.Forms.TextBox txtObservation;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnVider;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.Label lblDevise;
        private System.Windows.Forms.Label lblDelai;
        private System.Windows.Forms.Label lblMoyen;
        private System.Windows.Forms.Label lblObservation;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Panel pnlButtons;
    }
}