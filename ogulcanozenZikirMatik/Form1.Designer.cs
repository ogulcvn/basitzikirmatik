namespace ogulcanozenZikirMatik
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnZikir = new System.Windows.Forms.Button();
            this.lblZikir = new System.Windows.Forms.Label();
            this.btnBilgi = new System.Windows.Forms.Button();
            this.btnGeceModu = new System.Windows.Forms.Button();
            this.btnSabahModu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnZikir
            // 
            this.btnZikir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnZikir.FlatAppearance.BorderSize = 0;
            this.btnZikir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZikir.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnZikir.ForeColor = System.Drawing.Color.White;
            this.btnZikir.Location = new System.Drawing.Point(9, 41);
            this.btnZikir.Name = "btnZikir";
            this.btnZikir.Size = new System.Drawing.Size(196, 71);
            this.btnZikir.TabIndex = 0;
            this.btnZikir.Text = "Zikirmatik Düğmesi";
            this.btnZikir.UseVisualStyleBackColor = false;
            this.btnZikir.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblZikir
            // 
            this.lblZikir.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblZikir.AutoSize = true;
            this.lblZikir.BackColor = System.Drawing.Color.White;
            this.lblZikir.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblZikir.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblZikir.Location = new System.Drawing.Point(12, 10);
            this.lblZikir.Name = "lblZikir";
            this.lblZikir.Size = new System.Drawing.Size(25, 28);
            this.lblZikir.TabIndex = 1;
            this.lblZikir.Text = "0";
            // 
            // btnBilgi
            // 
            this.btnBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnBilgi.FlatAppearance.BorderSize = 0;
            this.btnBilgi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBilgi.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBilgi.ForeColor = System.Drawing.Color.White;
            this.btnBilgi.Location = new System.Drawing.Point(9, 147);
            this.btnBilgi.Name = "btnBilgi";
            this.btnBilgi.Size = new System.Drawing.Size(195, 23);
            this.btnBilgi.TabIndex = 2;
            this.btnBilgi.Text = "Bilgi";
            this.btnBilgi.UseVisualStyleBackColor = false;
            this.btnBilgi.Click += new System.EventHandler(this.btnBilgi_Click);
            // 
            // btnGeceModu
            // 
            this.btnGeceModu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnGeceModu.FlatAppearance.BorderSize = 0;
            this.btnGeceModu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeceModu.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeceModu.ForeColor = System.Drawing.Color.White;
            this.btnGeceModu.Location = new System.Drawing.Point(9, 118);
            this.btnGeceModu.Name = "btnGeceModu";
            this.btnGeceModu.Size = new System.Drawing.Size(93, 23);
            this.btnGeceModu.TabIndex = 3;
            this.btnGeceModu.Text = "Gece Teması";
            this.btnGeceModu.UseVisualStyleBackColor = false;
            this.btnGeceModu.Click += new System.EventHandler(this.btnGeceModu_Click);
            // 
            // btnSabahModu
            // 
            this.btnSabahModu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSabahModu.FlatAppearance.BorderSize = 0;
            this.btnSabahModu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSabahModu.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSabahModu.ForeColor = System.Drawing.Color.White;
            this.btnSabahModu.Location = new System.Drawing.Point(108, 118);
            this.btnSabahModu.Name = "btnSabahModu";
            this.btnSabahModu.Size = new System.Drawing.Size(97, 23);
            this.btnSabahModu.TabIndex = 4;
            this.btnSabahModu.Text = "Sabah Teması";
            this.btnSabahModu.UseVisualStyleBackColor = false;
            this.btnSabahModu.Click += new System.EventHandler(this.btnSabahModu_Click);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 180);
            this.panel1.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(216, 175);
            this.Controls.Add(this.btnSabahModu);
            this.Controls.Add(this.btnGeceModu);
            this.Controls.Add(this.btnBilgi);
            this.Controls.Add(this.lblZikir);
            this.Controls.Add(this.btnZikir);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "ogulcanozenZikirtmatik";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnZikir;
        private System.Windows.Forms.Label lblZikir;
        private System.Windows.Forms.Button btnBilgi;
        private System.Windows.Forms.Button btnGeceModu;
        private System.Windows.Forms.Button btnSabahModu;
        private System.Windows.Forms.Panel panel1;
    }
}

