namespace ChangeCalc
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
            btnCalc = new Button();
            lblChange = new Label();
            lbl = new Label();
            lstDetail = new ListBox();
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(52, 318);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(112, 35);
            btnCalc.TabIndex = 0;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(234, 345);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(102, 24);
            lblChange.TabIndex = 1;
            lblChange.Text = "應找：0 元";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(239, 296);
            lbl.Name = "lbl";
            lbl.Size = new Size(97, 24);
            lbl.TabIndex = 2;
            lbl.Text = "應補 : 0 元";
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(34, 47);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(218, 196);
            lstDetail.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(278, 98);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(150, 32);
            txtPrice.TabIndex = 5;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(278, 211);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(150, 32);
            txtPaid.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(311, 60);
            label1.Name = "label1";
            label1.Size = new Size(86, 24);
            label1.TabIndex = 7;
            label1.Text = "商品金額";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(311, 165);
            label2.Name = "label2";
            label2.Size = new Size(86, 24);
            label2.TabIndex = 8;
            label2.Text = "付款金額";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 419);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Controls.Add(lstDetail);
            Controls.Add(lbl);
            Controls.Add(lblChange);
            Controls.Add(btnCalc);
            Font = new Font("Microsoft JhengHei UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Name = "Form1";
            Text = "43050225 陳賢璋";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalc;
        private Label lblChange;
        private Label lbl;
        private ListBox lstDetail;
        private TextBox txtPrice;
        private TextBox txtPaid;
        private Label label1;
        private Label label2;
    }
}
