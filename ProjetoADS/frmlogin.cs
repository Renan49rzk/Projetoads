using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoADS
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Usuario;
            int Senha;
            Usuario = txtusuario.Text;
            Senha = Convert.ToInt32(txtsenha.Text);

            if( Usuario=="admin" & Senha == 123)
            {
                frmmenuprincipal abrir= new frmmenuprincipal();
                abrir.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtusuario.Clear();
            txtsenha.Clear();                           
        }
    }
}
