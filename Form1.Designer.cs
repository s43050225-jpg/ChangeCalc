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
            btnClear = new Button();
            lstDetail = new ListBox();
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(84, 348);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(112, 34);
            btnCalc.TabIndex = 0;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(497, 359);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(97, 23);
            lblChange.TabIndex = 1;
            lblChange.Text = "應找：0 元";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(501, 305);
            lbl.Name = "lbl";
            lbl.Size = new Size(93, 23);
            lbl.TabIndex = 2;
            lbl.Text = "應補 : 0 元";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(269, 348);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 3;
            btnClear.Text = "清除";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(37, 65);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(217, 188);
            lstDetail.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(323, 108);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(150, 30);
            txtPrice.TabIndex = 5;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(323, 203);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(150, 30);
            txtPaid.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(352, 82);
            label1.Name = "label1";
            label1.Size = new Size(82, 23);
            label1.TabIndex = 7;
            label1.Text = "商品金額";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(352, 177);
            label2.Name = "label2";
            label2.Size = new Size(82, 23);
            label2.TabIndex = 8;
            label2.Text = "付款金額";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Controls.Add(lstDetail);
            Controls.Add(btnClear);
            Controls.Add(lbl);
            Controls.Add(lblChange);
            Controls.Add(btnCalc);
            Name = "Form1";
            Text = "43050225 陳賢璋";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalc;
        private Label lblChange;
        private Label lbl;
        private Button btnClear;
        private ListBox lstDetail;
        private TextBox txtPrice;
        private TextBox txtPaid;
        private Label label1;
        private Label label2;
    }
}
