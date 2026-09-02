namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.buttonPlus = new System.Windows.Forms.Button();
            this.button0 = new System.Windows.Forms.Button();
            this.buttonMinus = new System.Windows.Forms.Button();
            this.buttonMultiply = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.buttonDivide = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonEqual = new System.Windows.Forms.Button();
            this.buttonDot = new System.Windows.Forms.Button();
            this.buttonNega = new System.Windows.Forms.Button();
            this.textBoxSecond = new System.Windows.Forms.TextBox();
            this.buttonRoot = new System.Windows.Forms.Button();
            this.textBoxNumeralMode = new System.Windows.Forms.TextBox();
            this.groupBoxNumeral = new System.Windows.Forms.GroupBox();
            this.buttonDec = new System.Windows.Forms.Button();
            this.buttonOct = new System.Windows.Forms.Button();
            this.buttonHex = new System.Windows.Forms.Button();
            this.buttonBin = new System.Windows.Forms.Button();
            this.textBoxNumeral = new System.Windows.Forms.TextBox();
            this.listBoxHistory = new System.Windows.Forms.ListBox();
            this.buttonHistoryClear = new System.Windows.Forms.Button();
            this.groupBoxNumeral.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(77, 61);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.Size = new System.Drawing.Size(178, 19);
            this.textBoxResult.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(77, 272);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(40, 40);
            this.button1.TabIndex = 1;
            this.button1.Text = "1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(123, 272);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(40, 40);
            this.button2.TabIndex = 2;
            this.button2.Text = "2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(169, 272);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(40, 40);
            this.button3.TabIndex = 3;
            this.button3.Text = "3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(77, 226);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(40, 40);
            this.button4.TabIndex = 4;
            this.button4.Text = "4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(123, 226);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(40, 40);
            this.button5.TabIndex = 5;
            this.button5.Text = "5";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(169, 226);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(40, 40);
            this.button6.TabIndex = 6;
            this.button6.Text = "6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(77, 180);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(40, 40);
            this.button7.TabIndex = 7;
            this.button7.Text = "7";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(123, 180);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(40, 40);
            this.button8.TabIndex = 8;
            this.button8.Text = "8";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(169, 180);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(40, 40);
            this.button9.TabIndex = 9;
            this.button9.Text = "9";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // buttonPlus
            // 
            this.buttonPlus.Location = new System.Drawing.Point(214, 318);
            this.buttonPlus.Name = "buttonPlus";
            this.buttonPlus.Size = new System.Drawing.Size(40, 40);
            this.buttonPlus.TabIndex = 10;
            this.buttonPlus.Text = "+";
            this.buttonPlus.UseVisualStyleBackColor = true;
            this.buttonPlus.Click += new System.EventHandler(this.buttonOperator_Click);
            // 
            // button0
            // 
            this.button0.Location = new System.Drawing.Point(123, 318);
            this.button0.Name = "button0";
            this.button0.Size = new System.Drawing.Size(40, 40);
            this.button0.TabIndex = 11;
            this.button0.Text = "0";
            this.button0.UseVisualStyleBackColor = true;
            this.button0.Click += new System.EventHandler(this.buttonNumber_Click);
            // 
            // buttonMinus
            // 
            this.buttonMinus.Location = new System.Drawing.Point(215, 272);
            this.buttonMinus.Name = "buttonMinus";
            this.buttonMinus.Size = new System.Drawing.Size(40, 40);
            this.buttonMinus.TabIndex = 12;
            this.buttonMinus.Text = "-";
            this.buttonMinus.UseVisualStyleBackColor = true;
            this.buttonMinus.Click += new System.EventHandler(this.buttonOperator_Click);
            // 
            // buttonMultiply
            // 
            this.buttonMultiply.Location = new System.Drawing.Point(215, 226);
            this.buttonMultiply.Name = "buttonMultiply";
            this.buttonMultiply.Size = new System.Drawing.Size(40, 40);
            this.buttonMultiply.TabIndex = 13;
            this.buttonMultiply.Text = "×";
            this.buttonMultiply.UseVisualStyleBackColor = true;
            this.buttonMultiply.Click += new System.EventHandler(this.buttonOperator_Click);
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(323, 387);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(8, 8);
            this.button10.TabIndex = 14;
            this.button10.Text = "button10";
            this.button10.UseVisualStyleBackColor = true;
            // 
            // buttonDivide
            // 
            this.buttonDivide.Location = new System.Drawing.Point(215, 180);
            this.buttonDivide.Name = "buttonDivide";
            this.buttonDivide.Size = new System.Drawing.Size(40, 40);
            this.buttonDivide.TabIndex = 15;
            this.buttonDivide.Text = "÷";
            this.buttonDivide.UseVisualStyleBackColor = true;
            this.buttonDivide.Click += new System.EventHandler(this.buttonOperator_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(215, 128);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(40, 40);
            this.buttonClear.TabIndex = 16;
            this.buttonClear.Text = "C";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonEqual
            // 
            this.buttonEqual.Location = new System.Drawing.Point(214, 371);
            this.buttonEqual.Name = "buttonEqual";
            this.buttonEqual.Size = new System.Drawing.Size(40, 40);
            this.buttonEqual.TabIndex = 17;
            this.buttonEqual.Text = "=";
            this.buttonEqual.UseVisualStyleBackColor = true;
            this.buttonEqual.Click += new System.EventHandler(this.buttonEquals_Click);
            // 
            // buttonDot
            // 
            this.buttonDot.Location = new System.Drawing.Point(168, 318);
            this.buttonDot.Name = "buttonDot";
            this.buttonDot.Size = new System.Drawing.Size(40, 40);
            this.buttonDot.TabIndex = 18;
            this.buttonDot.Text = ".";
            this.buttonDot.UseVisualStyleBackColor = true;
            this.buttonDot.Click += new System.EventHandler(this.btnDot_Click);
            // 
            // buttonNega
            // 
            this.buttonNega.Location = new System.Drawing.Point(77, 318);
            this.buttonNega.Name = "buttonNega";
            this.buttonNega.Size = new System.Drawing.Size(40, 40);
            this.buttonNega.TabIndex = 19;
            this.buttonNega.Text = "+/-";
            this.buttonNega.UseVisualStyleBackColor = true;
            this.buttonNega.Click += new System.EventHandler(this.btnPlusMinus_Click);
            // 
            // textBoxSecond
            // 
            this.textBoxSecond.Location = new System.Drawing.Point(79, 97);
            this.textBoxSecond.Name = "textBoxSecond";
            this.textBoxSecond.Size = new System.Drawing.Size(175, 19);
            this.textBoxSecond.TabIndex = 20;
            // 
            // buttonRoot
            // 
            this.buttonRoot.Location = new System.Drawing.Point(77, 371);
            this.buttonRoot.Name = "buttonRoot";
            this.buttonRoot.Size = new System.Drawing.Size(40, 40);
            this.buttonRoot.TabIndex = 31;
            this.buttonRoot.Text = "√";
            this.buttonRoot.UseVisualStyleBackColor = true;
            this.buttonRoot.Click += new System.EventHandler(this.buttonRoot_Click);
            // 
            // textBoxNumeralMode
            // 
            this.textBoxNumeralMode.Location = new System.Drawing.Point(18, 43);
            this.textBoxNumeralMode.Name = "textBoxNumeralMode";
            this.textBoxNumeralMode.ReadOnly = true;
            this.textBoxNumeralMode.Size = new System.Drawing.Size(55, 19);
            this.textBoxNumeralMode.TabIndex = 25;
            // 
            // groupBoxNumeral
            // 
            this.groupBoxNumeral.Controls.Add(this.buttonDec);
            this.groupBoxNumeral.Controls.Add(this.buttonOct);
            this.groupBoxNumeral.Controls.Add(this.buttonHex);
            this.groupBoxNumeral.Controls.Add(this.buttonBin);
            this.groupBoxNumeral.Controls.Add(this.textBoxNumeral);
            this.groupBoxNumeral.Controls.Add(this.textBoxNumeralMode);
            this.groupBoxNumeral.Location = new System.Drawing.Point(309, 85);
            this.groupBoxNumeral.Name = "groupBoxNumeral";
            this.groupBoxNumeral.Size = new System.Drawing.Size(126, 167);
            this.groupBoxNumeral.TabIndex = 30;
            this.groupBoxNumeral.TabStop = false;
            this.groupBoxNumeral.Text = "Numeral";
            // 
            // buttonDec
            // 
            this.buttonDec.Location = new System.Drawing.Point(64, 68);
            this.buttonDec.Name = "buttonDec";
            this.buttonDec.Size = new System.Drawing.Size(40, 40);
            this.buttonDec.TabIndex = 34;
            this.buttonDec.Text = "Dec";
            this.buttonDec.UseVisualStyleBackColor = true;
            this.buttonDec.Click += new System.EventHandler(this.buttonDec_Click);
            // 
            // buttonOct
            // 
            this.buttonOct.Location = new System.Drawing.Point(18, 114);
            this.buttonOct.Name = "buttonOct";
            this.buttonOct.Size = new System.Drawing.Size(40, 40);
            this.buttonOct.TabIndex = 33;
            this.buttonOct.Text = "Oct";
            this.buttonOct.UseVisualStyleBackColor = true;
            this.buttonOct.Click += new System.EventHandler(this.buttonOct_Click);
            // 
            // buttonHex
            // 
            this.buttonHex.Location = new System.Drawing.Point(64, 114);
            this.buttonHex.Name = "buttonHex";
            this.buttonHex.Size = new System.Drawing.Size(40, 40);
            this.buttonHex.TabIndex = 32;
            this.buttonHex.Text = "Hex";
            this.buttonHex.UseVisualStyleBackColor = true;
            this.buttonHex.Click += new System.EventHandler(this.buttonHex_Click);
            // 
            // buttonBin
            // 
            this.buttonBin.Location = new System.Drawing.Point(18, 68);
            this.buttonBin.Name = "buttonBin";
            this.buttonBin.Size = new System.Drawing.Size(40, 40);
            this.buttonBin.TabIndex = 31;
            this.buttonBin.Text = "Bin";
            this.buttonBin.UseVisualStyleBackColor = true;
            this.buttonBin.Click += new System.EventHandler(this.buttonBin_Click);
            // 
            // textBoxNumeral
            // 
            this.textBoxNumeral.Location = new System.Drawing.Point(16, 18);
            this.textBoxNumeral.Name = "textBoxNumeral";
            this.textBoxNumeral.Size = new System.Drawing.Size(100, 19);
            this.textBoxNumeral.TabIndex = 30;
            // 
            // listBoxHistory
            // 
            this.listBoxHistory.FormattingEnabled = true;
            this.listBoxHistory.ItemHeight = 12;
            this.listBoxHistory.Location = new System.Drawing.Point(295, 293);
            this.listBoxHistory.Name = "listBoxHistory";
            this.listBoxHistory.Size = new System.Drawing.Size(120, 88);
            this.listBoxHistory.TabIndex = 34;
            this.listBoxHistory.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // buttonHistoryClear
            // 
            this.buttonHistoryClear.Location = new System.Drawing.Point(337, 388);
            this.buttonHistoryClear.Name = "buttonHistoryClear";
            this.buttonHistoryClear.Size = new System.Drawing.Size(75, 23);
            this.buttonHistoryClear.TabIndex = 35;
            this.buttonHistoryClear.Text = "Clear";
            this.buttonHistoryClear.UseVisualStyleBackColor = true;
            this.buttonHistoryClear.Click += new System.EventHandler(this.buttonHistoryClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 495);
            this.Controls.Add(this.buttonHistoryClear);
            this.Controls.Add(this.listBoxHistory);
            this.Controls.Add(this.buttonRoot);
            this.Controls.Add(this.groupBoxNumeral);
            this.Controls.Add(this.textBoxSecond);
            this.Controls.Add(this.buttonNega);
            this.Controls.Add(this.buttonDot);
            this.Controls.Add(this.buttonEqual);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonDivide);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.buttonMultiply);
            this.Controls.Add(this.buttonMinus);
            this.Controls.Add(this.button0);
            this.Controls.Add(this.buttonPlus);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxResult);
            this.Name = "Form1";
            this.Text = "＋－";
            this.groupBoxNumeral.ResumeLayout(false);
            this.groupBoxNumeral.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button buttonPlus;
        private System.Windows.Forms.Button button0;
        private System.Windows.Forms.Button buttonMinus;
        private System.Windows.Forms.Button buttonMultiply;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button buttonDivide;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonEqual;
        private System.Windows.Forms.Button buttonDot;
        private System.Windows.Forms.Button buttonNega;
        private System.Windows.Forms.TextBox textBoxSecond;
        private System.Windows.Forms.Button buttonRoot;
        private System.Windows.Forms.TextBox textBoxNumeralMode;
        private System.Windows.Forms.GroupBox groupBoxNumeral;
        private System.Windows.Forms.TextBox textBoxNumeral;
        private System.Windows.Forms.Button buttonDec;
        private System.Windows.Forms.Button buttonOct;
        private System.Windows.Forms.Button buttonHex;
        private System.Windows.Forms.Button buttonBin;
        private System.Windows.Forms.ListBox listBoxHistory;
        private System.Windows.Forms.Button buttonHistoryClear;
    }
}

