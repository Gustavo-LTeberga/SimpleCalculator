using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraSimples {
    public partial class lblResultado : Form {
        public lblResultado() {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e) {

        }

        private void btnCalculeite_Click(object sender, EventArgs e) {

            if(txbNUm.Text == "") {
                MessageBox.Show("fill in number 1", "Error!" , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txbNDois.Text == ""){
                MessageBox.Show("fill in number 2", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (cmbOperacao.SelectedIndex == -1) {
                MessageBox.Show("Choose the operation", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                double n1 = double.Parse(txbNUm.Text);
                double n2 = double.Parse(txbNDois.Text);
                double resultado = 0;

                if (cmbOperacao.SelectedIndex == 0) {
                    resultado = n1 + n2;
                }
                else if (cmbOperacao.SelectedIndex == 1) {
                    resultado = n1 - n2;
                }
                else if (cmbOperacao.SelectedIndex == 2) {
                    resultado = n1 * n2;
                }
                else if (cmbOperacao.SelectedIndex == 3) {
                    if (n2 != 0) {
                        resultado = n1 / n2;
                    }
                    else {
                        MessageBox.Show("impossible to divide by zero", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else {
                    MessageBox.Show("invalid option");
                }
                if (n2 == 0) {
                    txbResultado.Text = "error";

                }
                else {
                    txbResultado.Text = resultado.ToString();
                }
            }

               



        }





    }
}
