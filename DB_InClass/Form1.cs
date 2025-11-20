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
//using Microsoft.Data.SqlClient;

namespace DB_InClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string connectionString;

            //where, database, who, password, cetificate
            connectionString = @"Data Source=BB21312\FA25_OOP_SQL_AND; Initial Catalog=myfirstdb; User ID=LibraryUser; Password=1; TrustServerCertificate=True;";

            SqlConnection currConnection;
            currConnection = new SqlConnection(connectionString);
            currConnection.Open();

            string bookTitle = txtTitle.Text;
            string bookAuthor = txtAuthor.Text;

            string sqlStatement = "INSERT INTO dbo.books (BookTitle, BookAuthor) VALUES (@bookTitle, @bookAuthor)";

            SqlCommand myQuery = new SqlCommand(sqlStatement, currConnection);
            myQuery.Parameters.AddWithValue("@bookTitle", bookTitle);
            myQuery.Parameters.AddWithValue("@bookAuthor", bookAuthor);
            myQuery.ExecuteNonQuery();

            currConnection.Close();
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            listGet.Items.Clear();

            string connectionString;

            //where, database, who, password, cetificate
            connectionString = @"Data Source=BB21312\FA25_OOP_SQL_AND; Initial Catalog=myfirstdb; User ID=LibraryUser; Password=1; TrustServerCertificate=True;";

            SqlConnection currConnection;
            currConnection = new SqlConnection(connectionString);
            currConnection.Open();

            string sqlStatement = "SELECT * FROM dbo.books";
            SqlCommand myQuery = new SqlCommand(sqlStatement, currConnection);

            SqlDataReader myReader = myQuery.ExecuteReader();

            while (myReader.Read())
            {
                listGet.Items.Add("Book Title: " + myReader["BookTitle"] + ", ");
                listGet.Items.Add("Book Author: " + myReader["BookAuthor"] + ", ");
                listGet.Items.Add("Book ISBN: " + myReader["BookISBN"] + ", ");
                listGet.Items.Add("---------------------------------------");
            }

            currConnection.Close();
        }
    }
}
