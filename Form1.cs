using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LR4_Vatavu.ModelEF;

namespace LR4_Vatavu
{
    public partial class Form1 : Form
    {
        Model1 database = new Model1();

        List<Pavilion> pavilions = new List<Pavilion>();

        List<Pavilion> PavilionsChange = new List<Pavilion>();

        List<string> pavilionsProp = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PavilionsChange = pavilions = database.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            PavilionsChange = pavilions.Where(x => x.Status.Contains(textBox1.Text)).ToList();
            LoadDataOrder();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadOrder();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            loadOrder();
        }
        private void loadStartData()
        {
            pavilionBindingSource.DataSource = PavilionsChange;
        }
        private void LoadDataCombo()
        {
            pavilionsProp = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();
            pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);
            comboBox1.DataSource = pavilionsProp;
            comboBox1.SelectedIndex = 0;
        }
        private void LoadDataOrder()
        {
            if (checkBox1.Checked == false)
            {
                switch (comboBox1.SelectedItem)
                {
                    case "Num_Pav": PavilionsChange = PavilionsChange.OrderBy(p => p.Num_pav).ToList(); break;
                    case "ID_mall": PavilionsChange = PavilionsChange.OrderBy(p => p.ID_mall).ToList(); break;
                    case "Floor": PavilionsChange = PavilionsChange.OrderBy(p => p.Floor).ToList(); break;
                    case "Status": PavilionsChange = PavilionsChange.OrderBy(p => p.Status).ToList(); break;
                    case "Square": PavilionsChange = PavilionsChange.OrderBy(p => p.Square).ToList(); break;
                    case "Cost_meter": PavilionsChange = PavilionsChange.OrderBy(p => p.Cost_meter).ToList(); break;
                    case "Coeff_cost": PavilionsChange = PavilionsChange.OrderBy(p => p.Coeff_cost).ToList(); break;
                }
            }
            else if (checkBox1.Checked == true)
            {
                switch (comboBox1.SelectedItem)
                {
                    case "Num_Pav": PavilionsChange = PavilionsChange.OrderByDescending(p => p.Num_pav).ToList(); break;
                    case "ID_mall": PavilionsChange = PavilionsChange.OrderByDescending(p => p.ID_mall).ToList(); break;
                    case "Floor": PavilionsChange = PavilionsChange.OrderByDescending(p => p.Floor).ToList(); break;
                    case "Status": PavilionsChange = PavilionsChange.OrderByDescending(p => p.Status).ToList(); break;
                    case "Square": PavilionsChange = PavilionsChange.OrderByDescending(p => p.Square).ToList(); break;
                    case "Cost_meter": PavilionsChange = PavilionsChange.OrderByDescending(p => p.Cost_meter).ToList(); break;
                    case "Coeff_cost": PavilionsChange = PavilionsChange.OrderByDescending(p => p.Coeff_cost).ToList(); break;
                }
            }
            loadStartData();
        }
        private void loadOrder()
        {
            PavilionsChange = checkBox1.Checked ?
            PavilionsChange.OrderByDescending(p => p.GetType().GetProperties().

            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList()
            : PavilionsChange.OrderBy(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList();
            loadStartData();
        }
    }
}
