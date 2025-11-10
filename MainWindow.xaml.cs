using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Praktika_Artemyu_i_Leonid
{
    class Record
    {
        public int Id { get; set; }
        public String Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }

        public Record(int id, String Surname, String Name, String Patronymic)
        {
            this.Id = id;
            this.Surname = Surname;
            this.Name = Name;
            this.Patronymic = Patronymic;
        }
    }
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        OdbcConnection conn;
        OdbcCommand cmd;
        OdbcDataAdapter adapter;
        DataTable dt;
        DataRow dr;
        List<Record> RecordList;
        String ConStr = "Driver={MySQL Odbc 5.1 Driver};" +
                    "Server=LocalHost;" +
                    "Port=3308;" +
                    "Integrated Security=SSPI;" +
                    "DataBase=stend;" +
                    "User=root;" +
                    "PassWord=3;";
        String SelectText = "SELECT * FROM Person";
        String InsertText = "INSERT INTO Person VALUES (?, ?, ?, ?)";
        String UpdateText = "Update Person Set Surname = ? , Name = ? , Patronymic = ? Where Id = ? ";
        String DeleteText = "Delete From Person Where Id = ? ";
        int i, n;


        public MainWindow()
        {
            InitializeComponent();
            conn = new OdbcConnection();
            conn.ConnectionString = ConStr;
            cmd = new OdbcCommand();
            cmd.Connection = conn;
            adapter = new OdbcDataAdapter();
            dt = new DataTable();
            RecordList = new List<Record>();
        }
        void Select()

        {
            dg.ItemsSource = null;

            dt.Clear();

            RecordList.Clear();

            cmd.CommandText = SelectText;

            adapter.SelectCommand = cmd;

            adapter.Fill(dt);

            for (i = 0; i <= dt.Rows.Count - 1; i++)

                RecordList.Add(new Record((int)dt.Rows[i][0],
                                            (String)dt.Rows[i][1],
                                            (String)dt.Rows[i][2],
                                            (String)dt.Rows[i][3]
                                          )
                              );

            dg.ItemsSource = RecordList;
        }
        private void MIInsert(object sender, RoutedEventArgs e)
        {
            cmd.CommandText = SelectText;
            adapter.SelectCommand = cmd;
            adapter.Fill(dt);
            cmd.CommandText = InsertText;
            cmd.Parameters.Add("@Id", OdbcType.Int, 4, "Id");
            cmd.Parameters.Add("@Surname", OdbcType.Char, 20, "Surname");
            cmd.Parameters.Add("@Name", OdbcType.Char, 20, "Name");
            cmd.Parameters.Add("@Patronymic", OdbcType.Char, 20, "Patronymic");

            dr = dt.NewRow();
            dr[0] = Convert.ToInt32(EId.Text);
            dr[1] = ESurname.Text;
            dr[2] = EName.Text;
            dr[3] = EPatronymic.Text;
            dt.Rows.Add(dr);
            adapter.InsertCommand = cmd;
            adapter.Update(dt);
            cmd.Parameters.Clear();
            Select();
        }

        private void MIUpdate_Click(object sender, RoutedEventArgs e)

        {
            cmd.CommandText = SelectText;

            adapter.SelectCommand = cmd;

            adapter.Fill(dt);

            cmd.CommandText = UpdateText;

            cmd.Parameters.Add("@Surname", OdbcType.Char, 20, "Surname");

            cmd.Parameters.Add("@Name", OdbcType.Char, 20, "Name");

            cmd.Parameters.Add("@Patronymic", OdbcType.Char, 20, "Patronymic");

            cmd.Parameters.Add("@Id", OdbcType.Int, 4, "Id");

            n = dg.SelectedIndex;

            dt.Rows[n][1] = ESurname.Text;

            dt.Rows[n][2] = EName.Text;

            dt.Rows[n][3] = EPatronymic.Text;

            adapter.UpdateCommand = cmd;

            adapter.Update(dt);

            cmd.Parameters.Clear();

            Select();
        }

        private void MIDelete_Click(object sender, RoutedEventArgs e)

        {
            cmd.CommandText = SelectText;

            adapter.SelectCommand = cmd;

            adapter.Fill(dt);

            cmd.CommandText = DeleteText;

            cmd.Parameters.Add("@Id", OdbcType.Int, 4, "Id");

            n = dg.SelectedIndex;

            dt.Rows[n].Delete();

            adapter.DeleteCommand = cmd;

            adapter.Update(dt);

            cmd.Parameters.Clear();

            Select();
        }

        private void MISelect_Click(object sender, RoutedEventArgs e)

        {
            Select();
        }



        private void MIHelp_Click(object sender, RoutedEventArgs e)
        {
            switch (((MenuItem)sender).Header) {
                case "About":
                    MessageBox.Show("Разработал:\nСелезнев Леонид");
                    break;
                case "Tools":
                    MessageBox.Show("1. Язык прогроммирования : C#" + "\n\n" +
                    "2. Библиотека : WPF" + "\n\n" +
                    "3. MySQL Server",
                    "Tools"
                  );
                    break;
            }
            
        }
    }
}
