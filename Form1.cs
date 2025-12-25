using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace String_Helper
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Point te = new Point(-6, -19); //basic point 1
            groupBox1.Location = te;
            Size ab = new Size(391, 190);
            this.Size = ab;
            groupBox1.Show();
        }

        #region --LOCA 1--
        private void FirstDoc_OpenFileBtn_Click(object sender, EventArgs e)
        {
            OpenFile.Title = "Выберите первый документ";
            if (OpenFile.ShowDialog() == DialogResult.OK)
            {
                FirstDoc_PathBox.Text = OpenFile.FileName;
            }
        }

        private void SecondDoc_OpenFileBtn_Click(object sender, EventArgs e)
        {
            OpenFile.Title = "Выберите второй документ";
            if (OpenFile.ShowDialog() == DialogResult.OK)
            {
                SecondDoc_PathBox.Text = OpenFile.FileName;
            }
        }

        private void ConcDoc_SaveFileBtn_Click(object sender, EventArgs e)
        {
            if(ConcDoc_SaveFile.ShowDialog() == DialogResult.OK)
            {
                ConcatenatedDoc_PathBox.Text = ConcDoc_SaveFile.FileName;
            }
        }

        private void ConcatenateIt_Click(object sender, EventArgs e)
        {
            if (FirstDoc_PathBox.Text == "" && SecondDoc_PathBox.Text == "")
            {
                goto skip;
            }

            string[] a = File.ReadAllLines(FirstDoc_PathBox.Text);
            string[] b = File.ReadAllLines(SecondDoc_PathBox.Text);

            List<String> c = new List<String>();
            foreach (string stringa in a)
            {

                bool u = false;
                foreach (string stringb in b)
                {
                    string[] strb = stringb.Split('=');
                    if (strb[0].Length > 2)
                    {
                        if (stringa.Contains(strb[0]))
                        {
                            u = true;
                            break;
                        }
                    }
                }
                if (u == false)
                {
                    c.Insert(0, stringa);
                }
            }
            foreach (string stringb in b)
            {

                bool u = false;
                foreach (string stringa in a)
                {
                    string[] stra = stringa.Split('=');
                    if (checkBox2.Checked)
                    {
                        stra = stringa.Split(Convert.ToChar(Offset_textBox.Text));
                    }
                    else
                    {
                        stra[0] = new string(stringa.Take(Convert.ToInt16(Offset_textBox.Text)).ToArray());
                    }
                    if (stra[0].Length > 2)
                    {
                        if (stringb.Contains(stra[0]))
                        {
                            u = true;
                            break;
                        }
                    }
                }
                if (u == false)
                {
                    if (!c.Contains(stringb))
                    {
                        c.Insert(0, stringb);
                    }
                }
            }

            List<String> ccleared = new List<String>();
            foreach (string cstring in c)
            {
                if (cstring!=null && cstring != "" && cstring !="\n")
                {
                    ccleared.Insert(0,cstring);
                }
            }
            File.WriteAllLines(ConcatenatedDoc_PathBox.Text, ccleared);

        skip: { }
        }

        private void checkBox2_MouseClick(object sender, MouseEventArgs e)
        {
            checkBox2.Checked = true;
            checkBox1.Checked = false;
        }

        private void checkBox1_MouseClick(object sender, MouseEventArgs e)
        {
            checkBox2.Checked = false;
            checkBox1.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Point te = new Point(-6,-19); //basic point 1
            groupBox1.Location = te;
            groupBox1.Hide();
            groupBox2.Location = te;
            groupBox2.Show();
        }

        #endregion

        #region  --LOCA 2--

        private void button2_Click(object sender, EventArgs e)
        {
            Point te = new Point(-6, -19); //basic point 1
            groupBox2.Location = te;
            groupBox2.Hide();
            groupBox1.Location = te;
            groupBox1.Show();
        }
        #endregion
    }
}
