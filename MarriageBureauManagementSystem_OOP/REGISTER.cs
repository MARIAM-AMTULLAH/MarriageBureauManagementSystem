using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarriageBureauManagementSystem_OOP
{
    public partial class REGISTER : Form
    {
        public static REGISTER instance;
        public REGISTER()
        {
            InitializeComponent();
            instance = this;
        }

        private void REGISTER_Load(object sender, EventArgs e)
        {

        }
    }
}
