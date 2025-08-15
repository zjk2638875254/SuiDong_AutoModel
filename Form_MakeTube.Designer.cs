namespace MultiTube
{
    partial class Form_MakeTube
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
            this.ShapeType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.MakeModels = new System.Windows.Forms.Button();
            this.SingleLength = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.BeginHigh = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.EndHigh = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SetShape = new System.Windows.Forms.Button();
            this.CutWidth = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.SingleLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BeginHigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EndHigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CutWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // ShapeType
            // 
            this.ShapeType.FormattingEnabled = true;
            this.ShapeType.Location = new System.Drawing.Point(12, 12);
            this.ShapeType.Name = "ShapeType";
            this.ShapeType.Size = new System.Drawing.Size(265, 27);
            this.ShapeType.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(283, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "截面类型";
            // 
            // MakeModels
            // 
            this.MakeModels.Location = new System.Drawing.Point(283, 140);
            this.MakeModels.Name = "MakeModels";
            this.MakeModels.Size = new System.Drawing.Size(85, 64);
            this.MakeModels.TabIndex = 2;
            this.MakeModels.Text = "生成多段模型";
            this.MakeModels.UseVisualStyleBackColor = true;
            this.MakeModels.Click += new System.EventHandler(this.MakeModels_Click);
            // 
            // SingleLength
            // 
            this.SingleLength.DecimalPlaces = 2;
            this.SingleLength.Location = new System.Drawing.Point(12, 140);
            this.SingleLength.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.SingleLength.Name = "SingleLength";
            this.SingleLength.Size = new System.Drawing.Size(136, 29);
            this.SingleLength.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(163, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "单段长度/米";
            // 
            // BeginHigh
            // 
            this.BeginHigh.DecimalPlaces = 4;
            this.BeginHigh.Location = new System.Drawing.Point(11, 48);
            this.BeginHigh.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.BeginHigh.Name = "BeginHigh";
            this.BeginHigh.Size = new System.Drawing.Size(137, 29);
            this.BeginHigh.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(163, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "起点高程/米";
            // 
            // EndHigh
            // 
            this.EndHigh.DecimalPlaces = 4;
            this.EndHigh.Location = new System.Drawing.Point(12, 83);
            this.EndHigh.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.EndHigh.Name = "EndHigh";
            this.EndHigh.Size = new System.Drawing.Size(137, 29);
            this.EndHigh.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(163, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 19);
            this.label4.TabIndex = 8;
            this.label4.Text = "终点高程/米";
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(12, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(360, 2);
            this.label5.TabIndex = 9;
            this.label5.Text = "label5";
            // 
            // SetShape
            // 
            this.SetShape.Location = new System.Drawing.Point(299, 49);
            this.SetShape.Name = "SetShape";
            this.SetShape.Size = new System.Drawing.Size(69, 63);
            this.SetShape.TabIndex = 10;
            this.SetShape.Text = "放置截面";
            this.SetShape.UseVisualStyleBackColor = true;
            this.SetShape.Click += new System.EventHandler(this.SetShape_Click);
            // 
            // CutWidth
            // 
            this.CutWidth.DecimalPlaces = 2;
            this.CutWidth.Location = new System.Drawing.Point(13, 175);
            this.CutWidth.Name = "CutWidth";
            this.CutWidth.Size = new System.Drawing.Size(136, 29);
            this.CutWidth.TabIndex = 11;
            this.CutWidth.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(163, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 19);
            this.label6.TabIndex = 12;
            this.label6.Text = "切线长度/米";
            // 
            // Form_MakeTube
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 214);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.CutWidth);
            this.Controls.Add(this.SetShape);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.EndHigh);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BeginHigh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SingleLength);
            this.Controls.Add(this.MakeModels);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ShapeType);
            this.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form_MakeTube";
            this.Text = "分段三维模型生成器";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_MakeTube_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SingleLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BeginHigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EndHigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CutWidth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ShapeType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button MakeModels;
        private System.Windows.Forms.NumericUpDown SingleLength;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown BeginHigh;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown EndHigh;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button SetShape;
        private System.Windows.Forms.NumericUpDown CutWidth;
        private System.Windows.Forms.Label label6;
    }
}