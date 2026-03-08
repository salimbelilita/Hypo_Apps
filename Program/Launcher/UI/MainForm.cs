using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Aemsoft.Hypo.Common;

namespace Launcher.UI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            MainModule.init();
            this.Icon = null;
           // this.Pic.Image = Resourcer.Image("Logon-"); 
        }

        private void bt_ok_Click(object sender, EventArgs e)
        {
            FunctionResult<bool> l_result_bool;
            txt_user_id.Text = txt_user_id.Text.Trim();
            if (txt_user_id.Text.Length == 0)
            {
                MessageBox.Show("Missing User ID!");
                return;
            }
            if (txt_password.Text.Length == 0)
            {
                MessageBox.Show("Missing Password!");
                return;
            }
            if (txt_password.Text != txt_confirmation.Text)
            {
                MessageBox.Show("Password and Confirmation are different!");
                return;
            }

            l_result_bool = MainModule.SetCredentialPassword(txt_user_id.Text, txt_password.Text);
            if (l_result_bool.ErrorMessageID.Length > 0)
            {
                MessageBox.Show(l_result_bool.ErrorMessage);
                return;
            }
            MessageBox.Show("Password set with success.");
        }
    }
}