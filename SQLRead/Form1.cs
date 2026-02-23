using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SQLRead
{
    public partial class Form1 : Form
    {
        Button btnOpen;
        Button btnSave;

        ListBox listTables;
        DataGridView grid;

        SQLiteConnection connection;
        SQLiteDataAdapter adapter;
        DataTable table;

        string currentTable = "";
        string dbPath = "";
        public Form1()
        {
            InitializeComponent();
            InitUI();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // ================= UI =================
        void InitUI()
        {
            this.Text = "SQLRead";
            this.Width = 1000;
            this.Height = 600;

            // Open
            btnOpen = new Button();
            btnOpen.Text = "Open DB";
            btnOpen.Left = 10;
            btnOpen.Top = 10;
            btnOpen.Width = 100;
            btnOpen.Click += BtnOpen_Click;

            // Save
            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Left = 120;
            btnSave.Top = 10;
            btnSave.Width = 100;
            btnSave.Click += BtnSave_Click;

            // Tables list
            listTables = new ListBox();
            listTables.Left = 10;
            listTables.Top = 50;
            listTables.Width = 200;
            listTables.Height = 500;
            listTables.SelectedIndexChanged += ListTables_SelectedIndexChanged;

            // Grid
            grid = new DataGridView();
            grid.Left = 220;
            grid.Top = 50;
            grid.Width = 750;
            grid.Height = 500;

            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(btnOpen);
            this.Controls.Add(btnSave);
            this.Controls.Add(listTables);
            this.Controls.Add(grid);
        }

        // ================= Open DB =================
        private void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            dlg.Filter = "SQLite DB|*.db;*.sqlite";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            dbPath = dlg.FileName;

            OpenDatabase();
        }

        void OpenDatabase()
        {
            try
            {
                listTables.Items.Clear();

                string connStr =
                    $"Data Source={dbPath};Version=3;";

                connection =
                    new SQLiteConnection(connStr);

                connection.Open();

                string sql =
                    "SELECT name FROM sqlite_master WHERE type='table'";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, connection);

                SQLiteDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    listTables.Items.Add(
                        reader["name"].ToString());
                }

                reader.Close();

                if (listTables.Items.Count > 0)
                    listTables.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= Select Table =================
        private void ListTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listTables.SelectedItem == null)
                return;

            currentTable =
                listTables.SelectedItem.ToString();

            LoadTable(currentTable);
        }

        void LoadTable(string tableName)
        {
            try
            {
                string sql =
                    $"SELECT * FROM {tableName}";

                adapter =
                    new SQLiteDataAdapter(sql, connection);

                SQLiteCommandBuilder builder =
                    new SQLiteCommandBuilder(adapter);

                table = new DataTable();

                adapter.Fill(table);

                grid.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= Save =================
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (adapter == null || table == null)
                    return;

                adapter.Update(table);

                MessageBox.Show("Saved!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= Close =================
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (connection != null)
                connection.Close();

            base.OnFormClosing(e);
        }
    }
}
