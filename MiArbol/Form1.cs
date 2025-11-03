using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiArbol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrearArbol_Click(object sender, EventArgs e)
        {
            TreeNode nodoRaiz = new TreeNode("UAM");
            TreeNode nodoHijo1 = new TreeNode("FIA");
            TreeNode nodoHijo2 = new TreeNode("FCAE");
            TreeNode isi = new TreeNode("Ingenieria en Sistemas");
            TreeNode ii = new TreeNode("Ingenieria Indrustrial");
            TreeNode contabilidad = new TreeNode("Contabilidad");
            

            nodoHijo1.Nodes.Add(isi);
            nodoHijo1.Nodes.Add(ii);
            nodoHijo2.Nodes.Add(contabilidad);

            nodoRaiz.Nodes.Add(nodoHijo1);
            nodoRaiz.Nodes.Add((nodoHijo2));
            tvArbol.Nodes.Add(nodoRaiz);
            tvArbol.Nodes.Add(nodoRaiz);
        }
    }
}
