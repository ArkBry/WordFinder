using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordFinder.UI.WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ShowView(new ViewEmpty());
        }


        /// <summary>
        /// Adding views with specific controls into right panel
        /// </summary>
        /// <param name="activeView"></param>
        private void ShowView(UserControl activeView)
        {
            contentPanel.Controls.Clear();

            activeView.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(activeView);
        }

        private void btnWords_Click(object sender, EventArgs e)
        {
            ShowView(new ViewWords());
        }

        private void btnDictionary_Click(object sender, EventArgs e)
        {
            ShowView(new ViewDictionary());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ShowView(new ViewSettings());
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            ShowView(new ViewAbout());
        }
    }
}
