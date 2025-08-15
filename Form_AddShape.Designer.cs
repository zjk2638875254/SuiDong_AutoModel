namespace MultiTube
{
    partial class Form_AddShape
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
            this.AddShapeAlready = new System.Windows.Forms.Button();
            this.ShapeName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.AddShapeNew = new System.Windows.Forms.Button();
            this.MessageWord = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // AddShapeAlready
            // 
            this.AddShapeAlready.Location = new System.Drawing.Point(16, 89);
            this.AddShapeAlready.Name = "AddShapeAlready";
            this.AddShapeAlready.Size = new System.Drawing.Size(157, 34);
            this.AddShapeAlready.TabIndex = 0;
            this.AddShapeAlready.Text = "录入已有库";
            this.AddShapeAlready.UseVisualStyleBackColor = true;
            this.AddShapeAlready.Click += new System.EventHandler(this.AddShapeAlready_Click);
            // 
            // ShapeName
            // 
            this.ShapeName.Location = new System.Drawing.Point(16, 44);
            this.ShapeName.Name = "ShapeName";
            this.ShapeName.Size = new System.Drawing.Size(352, 29);
            this.ShapeName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "截面名(之后选择截面时显示的名称)";
            // 
            // AddShapeNew
            // 
            this.AddShapeNew.Location = new System.Drawing.Point(211, 89);
            this.AddShapeNew.Name = "AddShapeNew";
            this.AddShapeNew.Size = new System.Drawing.Size(157, 34);
            this.AddShapeNew.TabIndex = 3;
            this.AddShapeNew.Text = "录入新库";
            this.AddShapeNew.UseVisualStyleBackColor = true;
            this.AddShapeNew.Click += new System.EventHandler(this.AddShapeNew_Click);
            // 
            // MessageWord
            // 
            this.MessageWord.Location = new System.Drawing.Point(16, 129);
            this.MessageWord.Name = "MessageWord";
            this.MessageWord.Size = new System.Drawing.Size(352, 29);
            this.MessageWord.TabIndex = 4;
            this.MessageWord.Text = "说明文档";
            this.MessageWord.UseVisualStyleBackColor = true;
            this.MessageWord.Click += new System.EventHandler(this.MessageWord_Click);
            // 
            // Form_AddShape
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 172);
            this.Controls.Add(this.MessageWord);
            this.Controls.Add(this.AddShapeNew);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ShapeName);
            this.Controls.Add(this.AddShapeAlready);
            this.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form_AddShape";
            this.Text = "Form_AddShape";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button AddShapeAlready;
        private System.Windows.Forms.TextBox ShapeName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AddShapeNew;
        private System.Windows.Forms.Button MessageWord;
    }
}