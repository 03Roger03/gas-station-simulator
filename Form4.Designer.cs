namespace 期末專案
{
    partial class Form4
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.lblCurrentTotalPrice = new System.Windows.Forms.Label();
            this.lblCurrentLiters = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPricePerLiter = new System.Windows.Forms.TextBox();
            this.txtLiters = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chkRandom = new System.Windows.Forms.CheckBox();
            this.chkFullTank = new System.Windows.Forms.CheckBox();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnRefuel = new System.Windows.Forms.Button();
            this.timerRefuel = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblCurrentTotalPrice
            // 
            this.lblCurrentTotalPrice.AutoSize = true;
            this.lblCurrentTotalPrice.Font = new System.Drawing.Font("新細明體", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCurrentTotalPrice.Location = new System.Drawing.Point(536, 176);
            this.lblCurrentTotalPrice.Name = "lblCurrentTotalPrice";
            this.lblCurrentTotalPrice.Size = new System.Drawing.Size(151, 60);
            this.lblCurrentTotalPrice.TabIndex = 21;
            this.lblCurrentTotalPrice.Text = "$0.00";
            // 
            // lblCurrentLiters
            // 
            this.lblCurrentLiters.AutoSize = true;
            this.lblCurrentLiters.Font = new System.Drawing.Font("新細明體", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCurrentLiters.Location = new System.Drawing.Point(566, 105);
            this.lblCurrentLiters.Name = "lblCurrentLiters";
            this.lblCurrentLiters.Size = new System.Drawing.Size(53, 60);
            this.lblCurrentLiters.TabIndex = 20;
            this.lblCurrentLiters.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(238, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(285, 47);
            this.label3.TabIndex = 19;
            this.label3.Text = "一公升30.8元";
            // 
            // txtPricePerLiter
            // 
            this.txtPricePerLiter.Font = new System.Drawing.Font("新細明體", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPricePerLiter.Location = new System.Drawing.Point(337, 181);
            this.txtPricePerLiter.Name = "txtPricePerLiter";
            this.txtPricePerLiter.Size = new System.Drawing.Size(159, 52);
            this.txtPricePerLiter.TabIndex = 18;
            this.txtPricePerLiter.Text = "30.8";
            // 
            // txtLiters
            // 
            this.txtLiters.Font = new System.Drawing.Font("新細明體", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtLiters.Location = new System.Drawing.Point(328, 105);
            this.txtLiters.Name = "txtLiters";
            this.txtLiters.Size = new System.Drawing.Size(159, 52);
            this.txtLiters.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(196, 186);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 47);
            this.label2.TabIndex = 16;
            this.label2.Text = "油錢:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(196, 105);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 47);
            this.label1.TabIndex = 15;
            this.label1.Text = "公升:";
            // 
            // chkRandom
            // 
            this.chkRandom.AutoSize = true;
            this.chkRandom.Location = new System.Drawing.Point(212, 389);
            this.chkRandom.Name = "chkRandom";
            this.chkRandom.Size = new System.Drawing.Size(59, 19);
            this.chkRandom.TabIndex = 14;
            this.chkRandom.Text = "隨機";
            this.chkRandom.UseVisualStyleBackColor = true;
            this.chkRandom.CheckedChanged += new System.EventHandler(this.chkRandom_CheckedChanged);
            // 
            // chkFullTank
            // 
            this.chkFullTank.AutoSize = true;
            this.chkFullTank.Location = new System.Drawing.Point(209, 335);
            this.chkFullTank.Name = "chkFullTank";
            this.chkFullTank.Size = new System.Drawing.Size(59, 19);
            this.chkFullTank.TabIndex = 13;
            this.chkFullTank.Text = "加滿";
            this.chkFullTank.UseVisualStyleBackColor = true;
            this.chkFullTank.CheckedChanged += new System.EventHandler(this.chkFullTank_CheckedChanged);
            // 
            // btnStop
            // 
            this.btnStop.Font = new System.Drawing.Font("新細明體", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnStop.Location = new System.Drawing.Point(422, 324);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(170, 86);
            this.btnStop.TabIndex = 12;
            this.btnStop.Text = "停止";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);
            // 
            // btnRefuel
            // 
            this.btnRefuel.Font = new System.Drawing.Font("新細明體", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnRefuel.Location = new System.Drawing.Point(204, 324);
            this.btnRefuel.Name = "btnRefuel";
            this.btnRefuel.Size = new System.Drawing.Size(178, 89);
            this.btnRefuel.TabIndex = 11;
            this.btnRefuel.Text = "加油";
            this.btnRefuel.UseVisualStyleBackColor = true;
            this.btnRefuel.Click += new System.EventHandler(this.btnRefuel_Click);
            // 
            // timerRefuel
            // 
            this.timerRefuel.Tick += new System.EventHandler(this.timerRefuel_Tick);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblCurrentTotalPrice);
            this.Controls.Add(this.lblCurrentLiters);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtPricePerLiter);
            this.Controls.Add(this.txtLiters);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkRandom);
            this.Controls.Add(this.chkFullTank);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnRefuel);
            this.Name = "Form4";
            this.Text = "95無鉛汽油";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCurrentTotalPrice;
        private System.Windows.Forms.Label lblCurrentLiters;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPricePerLiter;
        private System.Windows.Forms.TextBox txtLiters;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkRandom;
        private System.Windows.Forms.CheckBox chkFullTank;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnRefuel;
        private System.Windows.Forms.Timer timerRefuel;
    }
}