using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace dz1Bookstore
{
    public partial class BooksList : Form
    {
        List<Book> books = new List<Book>();
        List<string> authors = new List<string>();
        List<string> genres = new List<string>();

        public BooksList()
        {
            InitializeComponent();
            AuthorsFromFile();
            GenresFromFile();
            BooksFromFile();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BooksList_Load(object sender, System.EventArgs e)
        {
            dgvBooksTable.SelectionChanged += dataGridView1_SelectionChanged;
        }

        private void labelGenre_Click(object sender, System.EventArgs e)
        {

        }

        private void discountFalse_CheckedChanged(object sender, System.EventArgs e)
        {

        }

        private void выйтиToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void newBook_Click(object sender, System.EventArgs e)
        {
            
        }

        private void delete_Click(object sender, System.EventArgs e)
        {
            var rowsToDelete = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in dgvBooksTable.SelectedRows)
            rowsToDelete.Add(row);

            foreach (var row in rowsToDelete)
            {
                dgvBooksTable.Rows.Remove(row);
            }
        }

        void AuthorsFromFile()
        {
            foreach (var line in File.ReadAllLines("Authors.txt"))
            {
                authors.Add(line.Split('.')[1].Trim());
            }

        }
        void GenresFromFile()
        {
            foreach (var line in File.ReadAllLines("Genres.txt"))
            {
                genres.Add(line.Split('.')[1].Trim());
            }
        }
        void BooksFromFile()
        {
            foreach (var line in File.ReadAllLines("Books.txt"))
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string[] lineParts = line.Split(',');
                    string[] part = lineParts[0].Split('.');
                    Book book = new Book();
                    book.Id = int.Parse(part[0]);
                    book.Discount = bool.Parse(lineParts[3].Trim());
                    book.Name = part[1].Trim();
                    book.Author = authors[int.Parse(lineParts[1].Trim()) - 1];
                    book.Genre = genres[int.Parse(lineParts[2].Trim()) - 1];
                    books.Add(book);
                }
            }
        }
        void Books()
        {
            dgvBooksTable.DataSource = null; //чтобы таблица не дублировалась
            dgvBooksTable.Columns.Clear(); //чтобы таблица не дублировалась
            dgvBooksTable.Rows.Clear(); //чтобы таблица не дублировалась
            dgvBooksTable.DataSource = books;
        }

        private void добавитьToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
        }

        private void отобразитьСФайлаToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            Books();
        }

        private void новаяКнигаToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            var newBooks = new theBooks();
            this.Hide();
            newBooks.ShowDialog();
        }

        private void dataGridView1_SelectionChanged(object sender, System.EventArgs e)
        {
            if (dgvBooksTable.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBooksTable.SelectedRows[0];
                bookAuthorText.Text = row.Cells["Author"].Value?.ToString();
                bookNameText.Text = row.Cells["Name"].Value?.ToString();
                bookGenreText.Text = row.Cells["Genre"].Value?.ToString();
                var cellValue = row.Cells["Discount"].Value;
                bool hasDiscount = true;
                hasDiscount = Convert.ToBoolean(cellValue);
                discountTrue.Checked = hasDiscount;
                discountFalse.Checked = !hasDiscount;
            }
        }
    }
}
