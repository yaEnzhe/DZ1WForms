namespace dz1Bookstore
{
    partial class BooksList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvBooksTable = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.interactiveMenu = new System.Windows.Forms.MenuStrip();
            this.add = new System.Windows.Forms.ToolStripMenuItem();
            this.change = new System.Windows.Forms.ToolStripMenuItem();
            this.delete = new System.Windows.Forms.ToolStripMenuItem();
            this.exit = new System.Windows.Forms.ToolStripMenuItem();
            this.bookAuthorText = new System.Windows.Forms.TextBox();
            this.bookNameText = new System.Windows.Forms.TextBox();
            this.bookGenreText = new System.Windows.Forms.TextBox();
            this.labelAuthor = new System.Windows.Forms.Label();
            this.labelBookName = new System.Windows.Forms.Label();
            this.labelGenre = new System.Windows.Forms.Label();
            this.discountTrue = new System.Windows.Forms.RadioButton();
            this.discountFalse = new System.Windows.Forms.RadioButton();
            this.panelDiscount = new System.Windows.Forms.Panel();
            this.discountInfo = new System.Windows.Forms.Label();
            this.labelBook = new System.Windows.Forms.Label();
            this.fromFile = new System.Windows.Forms.ToolStripMenuItem();
            this.newBook = new System.Windows.Forms.ToolStripMenuItem();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Author = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Genre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooksTable)).BeginInit();
            this.interactiveMenu.SuspendLayout();
            this.panelDiscount.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvBooksTable
            // 
            this.dgvBooksTable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dgvBooksTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooksTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.Discount,
            this.BookName,
            this.Author,
            this.Genre});
            this.dgvBooksTable.EnableHeadersVisualStyles = false;
            this.dgvBooksTable.Location = new System.Drawing.Point(-2, 27);
            this.dgvBooksTable.Name = "dgvBooksTable";
            this.dgvBooksTable.RowHeadersWidth = 51;
            this.dgvBooksTable.RowTemplate.Height = 24;
            this.dgvBooksTable.Size = new System.Drawing.Size(634, 479);
            this.dgvBooksTable.TabIndex = 0;
            this.dgvBooksTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dgvBooksTable.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // interactiveMenu
            // 
            this.interactiveMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.interactiveMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.change,
            this.add,
            this.delete,
            this.exit});
            this.interactiveMenu.Location = new System.Drawing.Point(0, 0);
            this.interactiveMenu.Name = "interactiveMenu";
            this.interactiveMenu.Size = new System.Drawing.Size(1078, 28);
            this.interactiveMenu.TabIndex = 1;
            this.interactiveMenu.Text = "menuStrip1";
            // 
            // add
            // 
            this.add.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fromFile,
            this.newBook});
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(90, 24);
            this.add.Text = "Добавить";
            this.add.Click += new System.EventHandler(this.добавитьToolStripMenuItem_Click);
            // 
            // change
            // 
            this.change.Name = "change";
            this.change.Size = new System.Drawing.Size(92, 24);
            this.change.Text = "Изменить";
            // 
            // delete
            // 
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(79, 24);
            this.delete.Text = "Удалить";
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // exit
            // 
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(67, 24);
            this.exit.Text = "Выйти";
            this.exit.Click += new System.EventHandler(this.выйтиToolStripMenuItem_Click);
            // 
            // bookAuthorText
            // 
            this.bookAuthorText.Location = new System.Drawing.Point(744, 155);
            this.bookAuthorText.Name = "bookAuthorText";
            this.bookAuthorText.Size = new System.Drawing.Size(334, 22);
            this.bookAuthorText.TabIndex = 3;
            // 
            // bookNameText
            // 
            this.bookNameText.Location = new System.Drawing.Point(744, 198);
            this.bookNameText.Name = "bookNameText";
            this.bookNameText.Size = new System.Drawing.Size(334, 22);
            this.bookNameText.TabIndex = 4;
            // 
            // bookGenreText
            // 
            this.bookGenreText.Location = new System.Drawing.Point(744, 243);
            this.bookGenreText.Name = "bookGenreText";
            this.bookGenreText.Size = new System.Drawing.Size(334, 22);
            this.bookGenreText.TabIndex = 5;
            // 
            // labelAuthor
            // 
            this.labelAuthor.AutoSize = true;
            this.labelAuthor.Location = new System.Drawing.Point(691, 158);
            this.labelAuthor.Name = "labelAuthor";
            this.labelAuthor.Size = new System.Drawing.Size(47, 16);
            this.labelAuthor.TabIndex = 6;
            this.labelAuthor.Text = "Автор";
            // 
            // labelBookName
            // 
            this.labelBookName.AutoSize = true;
            this.labelBookName.Location = new System.Drawing.Point(665, 198);
            this.labelBookName.Name = "labelBookName";
            this.labelBookName.Size = new System.Drawing.Size(73, 16);
            this.labelBookName.TabIndex = 7;
            this.labelBookName.Text = "Название";
            // 
            // labelGenre
            // 
            this.labelGenre.AutoSize = true;
            this.labelGenre.Location = new System.Drawing.Point(691, 243);
            this.labelGenre.Name = "labelGenre";
            this.labelGenre.Size = new System.Drawing.Size(44, 16);
            this.labelGenre.TabIndex = 8;
            this.labelGenre.Text = "Жанр";
            this.labelGenre.Click += new System.EventHandler(this.labelGenre_Click);
            // 
            // discountTrue
            // 
            this.discountTrue.AutoSize = true;
            this.discountTrue.Location = new System.Drawing.Point(33, 52);
            this.discountTrue.Name = "discountTrue";
            this.discountTrue.Size = new System.Drawing.Size(165, 20);
            this.discountTrue.TabIndex = 9;
            this.discountTrue.TabStop = true;
            this.discountTrue.Text = "Скидка для студента";
            this.discountTrue.UseVisualStyleBackColor = true;
            // 
            // discountFalse
            // 
            this.discountFalse.AutoSize = true;
            this.discountFalse.Location = new System.Drawing.Point(33, 78);
            this.discountFalse.Name = "discountFalse";
            this.discountFalse.Size = new System.Drawing.Size(101, 20);
            this.discountFalse.TabIndex = 10;
            this.discountFalse.TabStop = true;
            this.discountFalse.Text = "Нет скидки";
            this.discountFalse.UseVisualStyleBackColor = true;
            this.discountFalse.CheckedChanged += new System.EventHandler(this.discountFalse_CheckedChanged);
            // 
            // panelDiscount
            // 
            this.panelDiscount.Controls.Add(this.discountInfo);
            this.panelDiscount.Controls.Add(this.discountFalse);
            this.panelDiscount.Controls.Add(this.discountTrue);
            this.panelDiscount.Location = new System.Drawing.Point(656, 281);
            this.panelDiscount.Name = "panelDiscount";
            this.panelDiscount.Size = new System.Drawing.Size(422, 213);
            this.panelDiscount.TabIndex = 11;
            // 
            // discountInfo
            // 
            this.discountInfo.AutoSize = true;
            this.discountInfo.Location = new System.Drawing.Point(30, 15);
            this.discountInfo.Name = "discountInfo";
            this.discountInfo.Size = new System.Drawing.Size(157, 16);
            this.discountInfo.TabIndex = 11;
            this.discountInfo.Text = "Информация о скидках";
            // 
            // labelBook
            // 
            this.labelBook.AutoSize = true;
            this.labelBook.Location = new System.Drawing.Point(739, 112);
            this.labelBook.Name = "labelBook";
            this.labelBook.Size = new System.Drawing.Size(51, 16);
            this.labelBook.TabIndex = 12;
            this.labelBook.Text = "КНИГА";
            // 
            // fromFile
            // 
            this.fromFile.Name = "fromFile";
            this.fromFile.Size = new System.Drawing.Size(230, 26);
            this.fromFile.Text = "отобразить с файла";
            this.fromFile.Click += new System.EventHandler(this.отобразитьСФайлаToolStripMenuItem_Click);
            // 
            // newBook
            // 
            this.newBook.Name = "newBook";
            this.newBook.Size = new System.Drawing.Size(230, 26);
            this.newBook.Text = "новая книга";
            this.newBook.Click += new System.EventHandler(this.новаяКнигаToolStripMenuItem_Click);
            // 
            // id
            // 
            this.id.HeaderText = "id";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            this.id.Width = 125;
            // 
            // Discount
            // 
            this.Discount.HeaderText = "Discount";
            this.Discount.MinimumWidth = 6;
            this.Discount.Name = "Discount";
            this.Discount.Width = 125;
            // 
            // BookName
            // 
            this.BookName.HeaderText = "BookName";
            this.BookName.MinimumWidth = 6;
            this.BookName.Name = "BookName";
            this.BookName.Width = 125;
            // 
            // Author
            // 
            this.Author.HeaderText = "Author";
            this.Author.MinimumWidth = 6;
            this.Author.Name = "Author";
            this.Author.Width = 125;
            // 
            // Genre
            // 
            this.Genre.HeaderText = "Genre";
            this.Genre.MinimumWidth = 6;
            this.Genre.Name = "Genre";
            this.Genre.Width = 125;
            // 
            // BooksList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 506);
            this.Controls.Add(this.labelBook);
            this.Controls.Add(this.panelDiscount);
            this.Controls.Add(this.labelGenre);
            this.Controls.Add(this.labelBookName);
            this.Controls.Add(this.labelAuthor);
            this.Controls.Add(this.bookGenreText);
            this.Controls.Add(this.bookNameText);
            this.Controls.Add(this.bookAuthorText);
            this.Controls.Add(this.interactiveMenu);
            this.Controls.Add(this.dgvBooksTable);
            this.Name = "BooksList";
            this.Text = "Книжная лавка";
            this.Load += new System.EventHandler(this.BooksList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooksTable)).EndInit();
            this.interactiveMenu.ResumeLayout(false);
            this.interactiveMenu.PerformLayout();
            this.panelDiscount.ResumeLayout(false);
            this.panelDiscount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBooksTable;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.MenuStrip interactiveMenu;
        private System.Windows.Forms.ToolStripMenuItem add;
        private System.Windows.Forms.ToolStripMenuItem change;
        private System.Windows.Forms.ToolStripMenuItem delete;
        private System.Windows.Forms.ToolStripMenuItem exit;
        private System.Windows.Forms.TextBox bookAuthorText;
        private System.Windows.Forms.TextBox bookNameText;
        private System.Windows.Forms.TextBox bookGenreText;
        private System.Windows.Forms.Label labelAuthor;
        private System.Windows.Forms.Label labelBookName;
        private System.Windows.Forms.Label labelGenre;
        private System.Windows.Forms.RadioButton discountTrue;
        private System.Windows.Forms.RadioButton discountFalse;
        private System.Windows.Forms.Panel panelDiscount;
        private System.Windows.Forms.Label discountInfo;
        private System.Windows.Forms.Label labelBook;
        private System.Windows.Forms.ToolStripMenuItem fromFile;
        private System.Windows.Forms.ToolStripMenuItem newBook;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Author;
        private System.Windows.Forms.DataGridViewTextBoxColumn Genre;
    }
}