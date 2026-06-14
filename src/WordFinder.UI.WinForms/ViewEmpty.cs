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
    public partial class ViewEmpty : UserControl
    {
        public ViewEmpty()
        {
            InitializeComponent();

            this.Padding = new Padding(50);

            picLogoBackground.Dock = DockStyle.Fill;
            picLogoBackground.SizeMode = PictureBoxSizeMode.Zoom;
        }

    }
}
