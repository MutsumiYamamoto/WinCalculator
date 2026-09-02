using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        //変数の宣言
        private decimal firstNumber = 0;
        private string operation = "";

        private bool isResultDisplayed = false;
        public Form1()
        {
            InitializeComponent();
        }

        //数字ボタンのイベント
        private void buttonNumber_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (isResultDisplayed)
            {
                textBoxResult.Clear();
                textBoxSecond.Clear();
                isResultDisplayed = false;

            }

            textBoxResult.Text += btn.Text;
            textBoxSecond.Text += btn.Text;


        }

        //四則演算ボタンのイベント
        private void buttonOperator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            firstNumber = decimal.Parse(textBoxResult.Text);
            //  textBoxSecond.Text = firstNumber.ToString();
            operation = btn.Text;
            textBoxSecond.Text += btn.Text;
            textBoxResult.Clear();
        }

        //実行ボタンのイベント
        private void buttonEquals_Click(object sender, EventArgs e)
        {

            // buttonEquals_Click 内の先頭付近
            string input = textBoxResult.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("数値を入力してください。");
                return;
            }
            // 数字と小数点（カルチャ依存）と符号のみを許可する簡易チェック
            // もっと厳密にするなら TryParse を使う（下で例示）
            bool looksNumeric = input.All(c => char.IsDigit(c) || c == '.' || c == ',' || c == '-' || c == '+');
            if (!looksNumeric)
            {
                MessageBox.Show("数値の形式が正しくありません。");
                return;
            }

            decimal secondNumber = decimal.Parse(textBoxResult.Text);
            //    textBoxSecond.Text = secondNumber.ToString();


            decimal result = 0;

            switch (operation)  
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "×":
                    result = firstNumber * secondNumber;
                    break;
                case "÷":
                    if (secondNumber == 0) {
                        MessageBox.Show("0で割ることはできません。");
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;

            }
            isResultDisplayed = true;
            textBoxSecond.Text += "=";
            textBoxSecond.Text += result.ToString();

            textBoxResult.Text = result.ToString();

            // 履歴へ追加
            listBoxHistory.Items.Add(result.ToString());
            if (listBoxHistory.Items.Count > 100)
            {
                listBoxHistory.Items.RemoveAt(0);
            }
            

        }

        //クリアボタンのイベント
        private void buttonClear_Click(object sender, EventArgs e)

        {

            textBoxResult.Clear();
            textBoxSecond.Clear();
            firstNumber = 0;
            operation = "";

        }

        //
        private void btnDot_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxResult.Text))
            {
                textBoxResult.Text = "0.";
                textBoxSecond.Text += "0.";
            }
            else if (!textBoxResult.Text.Contains("."))
            {
                textBoxResult.Text += ".";
                textBoxSecond.Text += ".";
            }

        }

        private void btnPlusMinus_Click(object sender, EventArgs e)
        {

            if (decimal.TryParse(textBoxResult.Text, out decimal value))
            {
                textBoxResult.Text = (-value).ToString();
            }

        }

        private void buttonRoot_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBoxResult.Text, out decimal value))
            {
                if (value < 0)
                {
                    MessageBox.Show("負の数の平方根は計算できません。");
                    return;
                }
                double result = Math.Sqrt((double)value);

                textBoxSecond.Text = $"√({value})";
                textBoxResult.Text = result.ToString();
            }

        }


        private void buttonBin_Click(object sender, EventArgs e)
        {
            textBoxNumeralMode.Text = "2進数";

            if (decimal.TryParse(textBoxResult.Text, out decimal value))
            {
                if (value < 0)
                {
                    MessageBox.Show("負の数は変換できません。");
                    return;
                }

                textBoxNumeral.Text = Convert.ToString((long)value, 2);
            }

        }


        private void buttonOct_Click(object sender, EventArgs e)
        {
            textBoxNumeralMode.Text = "8進数";

            if (decimal.TryParse(textBoxResult.Text, out decimal value))
            {
                if (value < 0)
                {
                    MessageBox.Show("負の数は変換できません。");
                    return;
                }

                textBoxNumeral.Text = Convert.ToString((long)value, 8);
            }


        }

        private void buttonDec_Click(object sender, EventArgs e)
        {
            textBoxNumeralMode.Text = "10進数";

            if (!decimal.TryParse(textBoxResult.Text, out decimal value))
            {
                MessageBox.Show("数値を入力してください。");
                return;
            }

            if (value < 0)
            {
                MessageBox.Show("負の数は変換できません。");
                return;
            }

            textBoxNumeral.Text = ((long)value).ToString();
        }


        private void buttonHex_Click(object sender, EventArgs e)
        {
            textBoxNumeralMode.Text = "16進数";

            if (!decimal.TryParse(textBoxResult.Text, out decimal value))
            {
                MessageBox.Show("数値を入力してください。");
                return;
            }

            if (value < 0)
            {
                MessageBox.Show("負の数は変換できません。");
                return;
            }

            long n = (long)value;

            textBoxNumeral.Text = n.ToString("X");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBoxHistory_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxHistory.SelectedItem == null)
                return;

            string history = listBoxHistory.SelectedItem.ToString();

            int pos = history.LastIndexOf('=');

            if (pos >= 0)
            {
                string result = history.Substring(pos + 1);

                textBoxResult.Text = result;
            }
        }

        private void buttonHistoryClear_Click(object sender, EventArgs e)
        {
            listBoxHistory.Items.Clear();
        }


    }
}




