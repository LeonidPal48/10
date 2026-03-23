using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Z10.Models;

namespace Z10
{
    public partial class FormAddUsers : Form
    {
        static ModelDB db = new ModelDB();

        public FormAddUsers()
        {
            InitializeComponent();
        }

        private void FormAddUsers_Load(object sender, EventArgs e)
        {
            StartLoad();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBoxLogin.Text == "" ||
                    textBoxPassword.Text == "" ||
                    textBoxUsername.Text == "")
                {
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                UsersHash usersHash = new UsersHash();
                usersHash.Login = textBoxLogin.Text;
                usersHash.Password = SHA256Builder.ConvertToHash(textBoxPassword.Text);
                usersHash.FirstName = textBoxUsername.Text;

                db.UsersHash.Add(usersHash);
                db.SaveChanges();

                textBoxLogin.Text = "";
                textBoxPassword.Text = "";
                textBoxUsername.Text = "";

                MessageBox.Show("Данные добавлены");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                StartLoad();
            }
        }

        private void buttonAuth_Click(object sender, EventArgs e)
        {
            FormAuthorization auth = new FormAuthorization();
            auth.ShowDialog();
        }

        void StartLoad()
        {
            dataGridView.DataSource = db.UsersHash.ToList();
        }
    }
}
