namespace Ejercicio1PlanillaTurnos
{
    partial class Form1
    {
        /// <summary>
        /// Variable necesaria para el diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el diseñador de Windows Forms

        // ---- Controles del formulario ----
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;

        private System.Windows.Forms.GroupBox grpManana;
        private System.Windows.Forms.Label lblM1;
        private System.Windows.Forms.Label lblM2;
        private System.Windows.Forms.Label lblM3;
        private System.Windows.Forms.TextBox txbM1;
        private System.Windows.Forms.TextBox txbM2;
        private System.Windows.Forms.TextBox txbM3;

        private System.Windows.Forms.GroupBox grpTarde;
        private System.Windows.Forms.Label lblT1;
        private System.Windows.Forms.Label lblT2;
        private System.Windows.Forms.TextBox txbT1;
        private System.Windows.Forms.TextBox txbT2;

        private System.Windows.Forms.GroupBox grpNoche;
        private System.Windows.Forms.Label lblN1;
        private System.Windows.Forms.Label lblN2;
        private System.Windows.Forms.TextBox txbN1;
        private System.Windows.Forms.TextBox txbN2;

        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnDatosPrueba;
        private System.Windows.Forms.Label lblTurnoMayor;

        private System.Windows.Forms.Label lblResultadosTitulo;
        private System.Windows.Forms.ListBox lstResultados;

        /// <summary>
        /// Método necesario para admitir el Diseñador. No modifique
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();

            this.grpManana = new System.Windows.Forms.GroupBox();
            this.lblM1 = new System.Windows.Forms.Label();
            this.txbM1 = new System.Windows.Forms.TextBox();
            this.lblM2 = new System.Windows.Forms.Label();
            this.txbM2 = new System.Windows.Forms.TextBox();
            this.lblM3 = new System.Windows.Forms.Label();
            this.txbM3 = new System.Windows.Forms.TextBox();

            this.grpTarde = new System.Windows.Forms.GroupBox();
            this.lblT1 = new System.Windows.Forms.Label();
            this.txbT1 = new System.Windows.Forms.TextBox();
            this.lblT2 = new System.Windows.Forms.Label();
            this.txbT2 = new System.Windows.Forms.TextBox();

            this.grpNoche = new System.Windows.Forms.GroupBox();
            this.lblN1 = new System.Windows.Forms.Label();
            this.txbN1 = new System.Windows.Forms.TextBox();
            this.lblN2 = new System.Windows.Forms.Label();
            this.txbN2 = new System.Windows.Forms.TextBox();

            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnDatosPrueba = new System.Windows.Forms.Button();
            this.lblTurnoMayor = new System.Windows.Forms.Label();

            this.lblResultadosTitulo = new System.Windows.Forms.Label();
            this.lstResultados = new System.Windows.Forms.ListBox();

            this.grpManana.SuspendLayout();
            this.grpTarde.SuspendLayout();
            this.grpNoche.SuspendLayout();
            this.SuspendLayout();

            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(320, 32);
            this.lblTitulo.Text = "Ejercicio 1: Planilla por turnos";

            //
            // lblDescripcion
            //
            this.lblDescripcion.Location = new System.Drawing.Point(20, 55);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(820, 40);
            this.lblDescripcion.Text = "Ingrese los sueldos de los trabajadores por turno. El programa calcula el gasto" +
    " total, identifica el turno más costoso y ordena los sueldos de menor a mayor usando burbuja.";

            //
            // grpManana
            //
            this.grpManana.Controls.Add(this.lblM1);
            this.grpManana.Controls.Add(this.txbM1);
            this.grpManana.Controls.Add(this.lblM2);
            this.grpManana.Controls.Add(this.txbM2);
            this.grpManana.Controls.Add(this.lblM3);
            this.grpManana.Controls.Add(this.txbM3);
            this.grpManana.Location = new System.Drawing.Point(20, 110);
            this.grpManana.Name = "grpManana";
            this.grpManana.Size = new System.Drawing.Size(260, 180);
            this.grpManana.TabStop = false;
            this.grpManana.Text = "Turno Mañana";

            //
            // lblM1 / txbM1
            //
            this.lblM1.AutoSize = true;
            this.lblM1.Location = new System.Drawing.Point(15, 35);
            this.lblM1.Name = "lblM1";
            this.lblM1.Text = "Sueldo 1: S/";
            this.txbM1.Location = new System.Drawing.Point(120, 30);
            this.txbM1.Name = "txbM1";
            this.txbM1.Size = new System.Drawing.Size(110, 23);

            //
            // lblM2 / txbM2
            //
            this.lblM2.AutoSize = true;
            this.lblM2.Location = new System.Drawing.Point(15, 75);
            this.lblM2.Name = "lblM2";
            this.lblM2.Text = "Sueldo 2: S/";
            this.txbM2.Location = new System.Drawing.Point(120, 70);
            this.txbM2.Name = "txbM2";
            this.txbM2.Size = new System.Drawing.Size(110, 23);

            //
            // lblM3 / txbM3
            //
            this.lblM3.AutoSize = true;
            this.lblM3.Location = new System.Drawing.Point(15, 115);
            this.lblM3.Name = "lblM3";
            this.lblM3.Text = "Sueldo 3: S/";
            this.txbM3.Location = new System.Drawing.Point(120, 110);
            this.txbM3.Name = "txbM3";
            this.txbM3.Size = new System.Drawing.Size(110, 23);

            //
            // grpTarde
            //
            this.grpTarde.Controls.Add(this.lblT1);
            this.grpTarde.Controls.Add(this.txbT1);
            this.grpTarde.Controls.Add(this.lblT2);
            this.grpTarde.Controls.Add(this.txbT2);
            this.grpTarde.Location = new System.Drawing.Point(300, 110);
            this.grpTarde.Name = "grpTarde";
            this.grpTarde.Size = new System.Drawing.Size(260, 180);
            this.grpTarde.TabStop = false;
            this.grpTarde.Text = "Turno Tarde";

            //
            // lblT1 / txbT1
            //
            this.lblT1.AutoSize = true;
            this.lblT1.Location = new System.Drawing.Point(15, 35);
            this.lblT1.Name = "lblT1";
            this.lblT1.Text = "Sueldo 1: S/";
            this.txbT1.Location = new System.Drawing.Point(120, 30);
            this.txbT1.Name = "txbT1";
            this.txbT1.Size = new System.Drawing.Size(110, 23);

            //
            // lblT2 / txbT2
            //
            this.lblT2.AutoSize = true;
            this.lblT2.Location = new System.Drawing.Point(15, 75);
            this.lblT2.Name = "lblT2";
            this.lblT2.Text = "Sueldo 2: S/";
            this.txbT2.Location = new System.Drawing.Point(120, 70);
            this.txbT2.Name = "txbT2";
            this.txbT2.Size = new System.Drawing.Size(110, 23);

            //
            // grpNoche
            //
            this.grpNoche.Controls.Add(this.lblN1);
            this.grpNoche.Controls.Add(this.txbN1);
            this.grpNoche.Controls.Add(this.lblN2);
            this.grpNoche.Controls.Add(this.txbN2);
            this.grpNoche.Location = new System.Drawing.Point(580, 110);
            this.grpNoche.Name = "grpNoche";
            this.grpNoche.Size = new System.Drawing.Size(260, 180);
            this.grpNoche.TabStop = false;
            this.grpNoche.Text = "Turno Noche";

            //
            // lblN1 / txbN1
            //
            this.lblN1.AutoSize = true;
            this.lblN1.Location = new System.Drawing.Point(15, 35);
            this.lblN1.Name = "lblN1";
            this.lblN1.Text = "Sueldo 1: S/";
            this.txbN1.Location = new System.Drawing.Point(120, 30);
            this.txbN1.Name = "txbN1";
            this.txbN1.Size = new System.Drawing.Size(110, 23);

            //
            // lblN2 / txbN2
            //
            this.lblN2.AutoSize = true;
            this.lblN2.Location = new System.Drawing.Point(15, 75);
            this.lblN2.Name = "lblN2";
            this.lblN2.Text = "Sueldo 2: S/";
            this.txbN2.Location = new System.Drawing.Point(120, 70);
            this.txbN2.Name = "txbN2";
            this.txbN2.Size = new System.Drawing.Size(110, 23);

            //
            // btnCalcular
            //
            this.btnCalcular.Location = new System.Drawing.Point(20, 310);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(150, 40);
            this.btnCalcular.Text = "Calcular y ordenar";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            //
            // btnLimpiar
            //
            this.btnLimpiar.Location = new System.Drawing.Point(190, 310);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 40);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            //
            // btnDatosPrueba
            //
            this.btnDatosPrueba.Location = new System.Drawing.Point(310, 310);
            this.btnDatosPrueba.Name = "btnDatosPrueba";
            this.btnDatosPrueba.Size = new System.Drawing.Size(150, 40);
            this.btnDatosPrueba.Text = "Datos de prueba";
            this.btnDatosPrueba.UseVisualStyleBackColor = true;
            this.btnDatosPrueba.Click += new System.EventHandler(this.btnDatosPrueba_Click);

            //
            // lblTurnoMayor
            //
            this.lblTurnoMayor.BackColor = System.Drawing.Color.LightYellow;
            this.lblTurnoMayor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTurnoMayor.Location = new System.Drawing.Point(480, 310);
            this.lblTurnoMayor.Name = "lblTurnoMayor";
            this.lblTurnoMayor.Size = new System.Drawing.Size(360, 40);
            this.lblTurnoMayor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTurnoMayor.Text = "Turno con mayor gasto: -";

            //
            // lblResultadosTitulo
            //
            this.lblResultadosTitulo.AutoSize = true;
            this.lblResultadosTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResultadosTitulo.Location = new System.Drawing.Point(20, 365);
            this.lblResultadosTitulo.Name = "lblResultadosTitulo";
            this.lblResultadosTitulo.Text = "Resultados";

            //
            // lstResultados
            //
            this.lstResultados.FormattingEnabled = true;
            this.lstResultados.HorizontalScrollbar = true;
            this.lstResultados.Location = new System.Drawing.Point(20, 390);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.Size = new System.Drawing.Size(820, 220);

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 650);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.grpManana);
            this.Controls.Add(this.grpTarde);
            this.Controls.Add(this.grpNoche);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnDatosPrueba);
            this.Controls.Add(this.lblTurnoMayor);
            this.Controls.Add(this.lblResultadosTitulo);
            this.Controls.Add(this.lstResultados);
            this.Name = "Form1";
            this.Text = "Ejercicio 1 - Planilla por turnos";
            this.grpManana.ResumeLayout(false);
            this.grpManana.PerformLayout();
            this.grpTarde.ResumeLayout(false);
            this.grpTarde.PerformLayout();
            this.grpNoche.ResumeLayout(false);
            this.grpNoche.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
