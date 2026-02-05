using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISPITANASILIC
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> candidates = Admin.GetCandidates();
            lstKandidati.Items.Clear();
            foreach (string candidate in candidates)
            {
                lstKandidati.Items.Add(candidate);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
