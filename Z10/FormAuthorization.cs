using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Z10.Models;

namespace Z10
{
    public partial class FormAuthorization : Form
    {
        static ModelDB db = new ModelDB();  
        public FormAuthorization()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
 
            if (db.UsersHash.ToList().Any(x => x.Login == textBoxLogin.Text &&
                x.Password == SHA256Builder.ConvertToHash(textBoxPassword.Text)))
            {
                MessageBox.Show("Пользователь найден!");
                return;
            }

            MessageBox.Show("Пользователь не найден!");
        }
    }
}
