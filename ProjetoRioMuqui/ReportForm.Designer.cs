namespace ProjetoRioMuqui
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnNascimentos = new System.Windows.Forms.Button();
            this.btnEvolucao = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMortalidade = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvReport
            // 
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 0);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(800, 416);
            this.dgvReport.TabIndex = 0;
            // 
            // btnNascimentos
            // 
            this.btnNascimentos.AutoSize = true;
            this.btnNascimentos.Location = new System.Drawing.Point(3, 3);
            this.btnNascimentos.Name = "btnNascimentos";
            this.btnNascimentos.Size = new System.Drawing.Size(75, 23);
            this.btnNascimentos.TabIndex = 1;
            this.btnNascimentos.Text = "button1";
            this.btnNascimentos.UseVisualStyleBackColor = true;
            this.btnNascimentos.Click += new System.EventHandler(this.btnNascimentos_Click);
            // 
            // btnEvolucao
            // 
            this.btnEvolucao.AutoSize = true;
            this.btnEvolucao.Location = new System.Drawing.Point(165, 3);
            this.btnEvolucao.Name = "btnEvolucao";
            this.btnEvolucao.Size = new System.Drawing.Size(75, 23);
            this.btnEvolucao.TabIndex = 2;
            this.btnEvolucao.Text = "button2";
            this.btnEvolucao.UseVisualStyleBackColor = true;
            this.btnEvolucao.Click += new System.EventHandler(this.btnEvolucao_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(246, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 23);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "button3";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.flowLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvReport);
            this.splitContainer1.Size = new System.Drawing.Size(800, 450);
            this.splitContainer1.SplitterDistance = 30;
            this.splitContainer1.TabIndex = 4;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnNascimentos);
            this.flowLayoutPanel1.Controls.Add(this.btnMortalidade);
            this.flowLayoutPanel1.Controls.Add(this.btnEvolucao);
            this.flowLayoutPanel1.Controls.Add(this.btnPrint);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(800, 30);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // btnMortalidade
            // 
            this.btnMortalidade.AutoSize = true;
            this.btnMortalidade.Location = new System.Drawing.Point(84, 3);
            this.btnMortalidade.Name = "btnMortalidade";
            this.btnMortalidade.Size = new System.Drawing.Size(75, 23);
            this.btnMortalidade.TabIndex = 4;
            this.btnMortalidade.Text = "button1";
            this.btnMortalidade.UseVisualStyleBackColor = true;
            this.btnMortalidade.Click += new System.EventHandler(this.btnMortalidade_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer1);
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReportForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnNascimentos;
        private System.Windows.Forms.Button btnEvolucao;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnMortalidade;
    }
}