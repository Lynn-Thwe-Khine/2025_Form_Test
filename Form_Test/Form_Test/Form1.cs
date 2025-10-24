using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form_Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < 6; i++)


            {

                for (int j = 0; j < 4; j++)
                {

                    TestButton testButton = new TestButton();

                    testButton.Location = new Point(i * 50, j * 50);

                    testButton.Size = new Size(100, 500);

                    testButton.Text = "あいうえお";




                    Controls.Add(testButton);

                }
            }
        }
        
        

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("('(≧▽≦)'");
        }
    }
}
