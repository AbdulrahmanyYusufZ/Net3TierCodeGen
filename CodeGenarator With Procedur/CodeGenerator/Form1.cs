using CodeGeneratorBusinessLayers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CodeGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void _FillNameDataBase()
        {
            DataTable dt = clsDatabase.GetAllDataBase();

            foreach (DataRow item in dt.Rows)
            {
                cmbDatabase.Items.Add(item[0]);
            }
            cmbDatabase.SelectedIndex = 0;

        }

        private void _RefreshTableInfo()
        {
            dgvTableInfo.DataSource = clsDatabase.GetTableInfo(cmbDatabase.SelectedItem.ToString(), cmbTable.SelectedItem.ToString());
        }

        private void _FillNameTableFromDatabase()
       {
            cmbTable.Items.Clear();
            DataTable dt = clsDatabase.GetAllTables(cmbDatabase.SelectedItem.ToString());

            foreach (DataRow item in dt.Rows)
            {
                cmbTable.Items.Add(item[0]);
            }
            if (cmbTable.SelectedIndex != 0)
            {
                cmbTable.SelectedIndex = 0;
            }
           
        }

        private void _GetCoulmnName()
        {
            clbTables.Items.Clear();
            DataTable dt = clsDatabase.GetCoulmnName(cmbDatabase.SelectedItem.ToString(),
              cmbTable.SelectedItem.ToString());
            short counter = 0;
            foreach (DataRow item in dt.Rows)
            {
                if (counter > 0)
                {
                    clbTables.Items.Add(item[0].ToString());
                }
                counter++;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           

            _FillNameDataBase();
            _FillNameTableFromDatabase();
        }

        private void cmbDatabase_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            _FillNameTableFromDatabase();
        }

        private DataTable _ConvertSelectedCoulnmToDatatable()
             {
            DataTable dt = clsDatabase.GetCoulmnName(cmbDatabase.SelectedItem.ToString(),
            cmbTable.SelectedItem.ToString());

            DataTable CoulmnSelected = new DataTable();
            CoulmnSelected.Columns.Add("Name", typeof(string));
            CoulmnSelected.Columns.Add("DataType", typeof(string));

            if (clbTables.CheckedItems.Count == 0)
                return null;

            

            short counter = 0;
            for (int i = 0; i < clbTables.Items.Count; i++)
            {

                foreach (DataRow item in dt.Rows)
                {

                    if (counter == clbTables.CheckedItems.Count) 
                    {
                        break;
                    }
                    if (item[0].ToString() == clbTables.CheckedItems[i].ToString()) 
                            {
                        
                        counter++;
                        CoulmnSelected.Rows.Add(item[0].ToString(), item[1].ToString());
                       
                            }
                        }
                    }
            return CoulmnSelected;
             } 

        private void FillAlltxtDataAccsess()
        {
             string NameBaseTable = cmbTable.SelectedItem.ToString().Substring(0, cmbTable.SelectedItem.ToString().Length - 1);

          
                clsCreateDataAccsess DataAccsess = new clsCreateDataAccsess();



             DataAccsess.BasicParameters
               (clsDatabase.GetTableInfo(cmbDatabase.SelectedItem.ToString(),
               cmbTable.SelectedItem.ToString()), NameBaseTable, cmbTable.SelectedItem.ToString(), _ConvertSelectedCoulnmToDatatable());
    
             WebTxtDataAccsess.DocumentText = DataAccsess.AllFunctionForDataAccsess();

            }
        private void FillAlltxtBusinessLayerss()
        {
            string NameBaseTable = cmbTable.SelectedItem.ToString().Substring(0, cmbTable.SelectedItem.ToString().Length - 1);
          
            clsCreateBusinessLayerss BusinessLayers = new clsCreateBusinessLayerss(clsDatabase.GetTableInfo(cmbDatabase.SelectedItem.ToString(),
               cmbTable.SelectedItem.ToString()), NameBaseTable, cmbTable.SelectedItem.ToString(), _ConvertSelectedCoulnmToDatatable());


            WebTxtBusinessLayers.DocumentText = BusinessLayers.AllFunctionForBusinessLayers();


        }
        private void btnGenerateCode_Click(object sender, EventArgs e)
        {
             FillAlltxtDataAccsess();
            FillAlltxtBusinessLayerss();
        }

        private void btnCopyDataAcc_Click(object sender, EventArgs e)
        {
            if (WebTxtDataAccsess.DocumentText != "")
                Clipboard.SetText(WebTxtDataAccsess.DocumentText);
        }

        private void cmbTable_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            _RefreshTableInfo();
            _GetCoulmnName();
            txtTableName.Text = cmbTable.Text;
        }

        private void btnCopyBusunessLayer_Click(object sender, EventArgs e)
        {
            if (WebTxtBusinessLayers.DocumentText != "")
                Clipboard.SetText(WebTxtBusinessLayers.DocumentText);
        }
    }
}
