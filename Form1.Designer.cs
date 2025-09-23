namespace Practica_5_Parcial_DESARROLLO_ARQUITECTURA_SOFTWARE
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
            Grilla_Almacen = new DataGridView();
            BTN_AGREGAR = new Button();
            Piker_ALTA = new DateTimePicker();
            PIKER_BAJA = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)Grilla_Almacen).BeginInit();
            SuspendLayout();
            // 
            // Grilla_Almacen
            // 
            Grilla_Almacen.AllowUserToAddRows = false;
            Grilla_Almacen.AllowUserToDeleteRows = false;
            Grilla_Almacen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Almacen.Location = new Point(61, 39);
            Grilla_Almacen.Name = "Grilla_Almacen";
            Grilla_Almacen.ReadOnly = true;
            Grilla_Almacen.Size = new Size(240, 150);
            Grilla_Almacen.TabIndex = 0;
            // 
            // BTN_AGREGAR
            // 
            BTN_AGREGAR.Location = new Point(61, 207);
            BTN_AGREGAR.Name = "BTN_AGREGAR";
            BTN_AGREGAR.Size = new Size(75, 23);
            BTN_AGREGAR.TabIndex = 1;
            BTN_AGREGAR.Text = "Agregar";
            BTN_AGREGAR.UseVisualStyleBackColor = true;
            BTN_AGREGAR.Click += BTN_AGREGAR_Click;
            // 
            // Piker_ALTA
            // 
            Piker_ALTA.Location = new Point(61, 265);
            Piker_ALTA.Name = "Piker_ALTA";
            Piker_ALTA.Size = new Size(200, 23);
            Piker_ALTA.TabIndex = 2;
            // 
            // PIKER_BAJA
            // 
            PIKER_BAJA.Location = new Point(61, 317);
            PIKER_BAJA.Name = "PIKER_BAJA";
            PIKER_BAJA.Size = new Size(200, 23);
            PIKER_BAJA.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(PIKER_BAJA);
            Controls.Add(Piker_ALTA);
            Controls.Add(BTN_AGREGAR);
            Controls.Add(Grilla_Almacen);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Grilla_Almacen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Grilla_Almacen;
        private Button BTN_AGREGAR;
        private DateTimePicker Piker_ALTA;
        private DateTimePicker PIKER_BAJA;
    }
}
