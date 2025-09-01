using System;
using System.Diagnostics;
using System.Windows.Forms;

using WindowsShortcutTipsList.src.config;

namespace WindowsShortcutTipsList.src.form
{
    public partial class MainForm : Form
    {

        private Ini _Config = new Ini();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            for (int ii = 0; ii < _Config.DataList.Count; ii++)
            {
                DataGridView.Rows.Add(_Config.DataList[ii].Name, _Config.DataList[ii].FileName);
            }
        }


        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;

            string result = DataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
            try
            {
                Process.Start(result);
            }
            catch
            {
                MessageBox.Show("処理できませんでした。");
            }
        }
    }
}
