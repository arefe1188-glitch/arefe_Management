using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace CustomerManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Database.Initialize();
            Application.Run(new LoginForm());
        }
    }

    public static class Database
    {
        private const string ConnectionString =
            "Data Source=customers.db";

        public static void Initialize()
        {
            using (var con = new SqliteConnection(ConnectionString))
            {
                con.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS Customers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Address TEXT
                )";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable GetCustomers(string search = "")
        {
            DataTable table = new DataTable();

            using (var con = new SqliteConnection(ConnectionString))
            {
                con.Open();

                string sql = @"
                SELECT Id, FirstName, LastName, Phone, Address
                FROM Customers
                WHERE FirstName LIKE @search
                OR LastName LIKE @search
                OR Phone LIKE @search";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@search", "%" + search + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
            }

            return table;
        }

        public static void Execute(string sql, params SqliteParameter[] parameters)
        {
            using (var con = new SqliteConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public class LoginForm : Form
    {
        TextBox username = new TextBox();
        TextBox password = new TextBox();

        public LoginForm()
        {
            Text = "ورود به سیستم مدیریت مشتریان";
            Size = new Size(450, 350);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            Label title = new Label();
            title.Text = "سیستم مدیریت مشتریان";
            title.Font = new Font("Tahoma", 15, FontStyle.Bold);
            title.SetBounds(70, 35, 300, 40);
            title.TextAlign = ContentAlignment.MiddleCenter;

            Label userLabel = new Label();
            userLabel.Text = "نام کاربری:";
            userLabel.SetBounds(280, 110, 100, 30);

            username.SetBounds(80, 110, 190, 30);

            Label passLabel = new Label();
            passLabel.Text = "رمز عبور:";
            passLabel.SetBounds(280, 160, 100, 30);

            password.SetBounds(80, 160, 190, 30);
            password.PasswordChar = '*';

            Button login = new Button();
            login.Text = "ورود";
            login.SetBounds(130, 220, 160, 40);

            login.Click += Login_Click;

            Controls.AddRange(new Control[]
            {
                title, userLabel, username,
                passLabel, password, login
            });

            AcceptButton = login;
        }

        private void Login_Click(object sender, EventArgs e)
        {
            if (username.Text == "arefe" &&
                password.Text == "1234")
            {
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
                Hide();

                dashboard.FormClosed += (s, args) => Close();
            }
            else
            {
                MessageBox.Show("نام کاربری یا رمز عبور اشتباه است");
            }
        }
    }

    public class DashboardForm : Form
    {
        public DashboardForm()
        {
            Text = "داشبورد مدیریت مشتریان";
            Size = new Size(600, 450);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            Label title = new Label();
            title.Text = "داشبورد سیستم مدیریت مشتریان";
            title.Font = new Font("Tahoma", 16, FontStyle.Bold);
            title.SetBounds(90, 40, 420, 50);
            title.TextAlign = ContentAlignment.MiddleCenter;

            Button customers = new Button();
            customers.Text = "مدیریت مشتریان";
            customers.SetBounds(160, 140, 260, 55);

            Button exit = new Button();
            exit.Text = "خروج از برنامه";
            exit.SetBounds(160, 230, 260, 55);

            customers.Click += (s, e) =>
            {
                using (CustomerForm form = new CustomerForm())
                {
                    form.ShowDialog();
                }
            };

            exit.Click += (s, e) => Application.Exit();

            Controls.Add(title);
            Controls.Add(customers);
            Controls.Add(exit);
        }
    }

    public class CustomerForm : Form
    {
        TextBox firstName = new TextBox();
        TextBox lastName = new TextBox();
        TextBox phone = new TextBox();
        TextBox address = new TextBox();
        TextBox search = new TextBox();

        DataGridView grid = new DataGridView();

        int selectedId = 0;

        public CustomerForm()
        {
            Text = "مدیریت مشتریان";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            Label title = new Label();
            title.Text = "فرم مدیریت مشتریان";
            title.Font = new Font("Tahoma", 16, FontStyle.Bold);
            title.SetBounds(350, 15, 300, 40);

            AddField("نام:", firstName, 50, 90);
            AddField("نام خانوادگی:", lastName, 520, 90);
            AddField("شماره تماس:", phone, 50, 145);
            AddField("آدرس:", address, 520, 145);

            Button add = MakeButton("ثبت مشتری", 50, 215);
            Button edit = MakeButton("ویرایش مشتری", 210, 215);
            Button delete = MakeButton("حذف مشتری", 370, 215);
            Button clear = MakeButton("پاک کردن فرم", 530, 215);

            Label searchLabel = new Label();
            searchLabel.Text = "جستجو:";
            searchLabel.SetBounds(850, 275, 80, 30);

            search.SetBounds(600, 275, 240, 30);

            grid.SetBounds(30, 320, 920, 290);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            add.Click += Add_Click;
            edit.Click += Edit_Click;
            delete.Click += Delete_Click;
            clear.Click += (s, e) => ClearFields();
            search.TextChanged += (s, e) => LoadCustomers(search.Text);
            grid.CellClick += Grid_CellClick;

            Controls.Add(title);
            Controls.Add(searchLabel);
            Controls.Add(search);
            Controls.Add(grid);
            Controls.Add(add);
            Controls.Add(edit);
            Controls.Add(delete);
            Controls.Add(clear);

            LoadCustomers();
        }

        void AddField(string text, TextBox box, int x, int y)
        {
            Label label = new Label();

            label.Text = text;
            label.SetBounds(x + 150, y, 130, 30);

            box.SetBounds(x, y, 145, 30);

            Controls.Add(label);
            Controls.Add(box);
        }

        Button MakeButton(string text, int x, int y)
        {
            Button button = new Button();
            button.Text = text;
            button.SetBounds(x, y, 145, 40);
            return button;
        }

        void LoadCustomers(string keyword = "")
        {
            grid.DataSource = Database.GetCustomers(keyword);

            if (grid.Columns.Count > 0)
            {
                grid.Columns["Id"].HeaderText = "کد مشتری";
                grid.Columns["FirstName"].HeaderText = "نام";
                grid.Columns["LastName"].HeaderText = "نام خانوادگی";
                grid.Columns["Phone"].HeaderText = "شماره تماس";
                grid.Columns["Address"].HeaderText = "آدرس";
            }
        }

        bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(firstName.Text) ||
                string.IsNullOrWhiteSpace(lastName.Text) ||
                string.IsNullOrWhiteSpace(phone.Text))
            {
                MessageBox.Show("نام، نام خانوادگی و شماره تماس الزامی است");
                return false;
            }

            return true;
        }

        void Add_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            Database.Execute(
                @"INSERT INTO Customers
                (FirstName, LastName, Phone, Address)
                VALUES (@f, @l, @p, @a)",
                new SqliteParameter("@f", firstName.Text.Trim()),
                new SqliteParameter("@l", lastName.Text.Trim()),
                new SqliteParameter("@p", phone.Text.Trim()),
                new SqliteParameter("@a", address.Text.Trim())
            );

            MessageBox.Show("مشتری ثبت شد");
            ClearFields();
            LoadCustomers(search.Text);
        }

        void Edit_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("یک مشتری انتخاب کنید");
                return;
            }

            if (!ValidateFields()) return;

            Database.Execute(
                @"UPDATE Customers SET
                FirstName=@f, LastName=@l,
                Phone=@p, Address=@a WHERE Id=@id",
                new SqliteParameter("@f", firstName.Text.Trim()),
                new SqliteParameter("@l", lastName.Text.Trim()),
                new SqliteParameter("@p", phone.Text.Trim()),
                new SqliteParameter("@a", address.Text.Trim()),
                new SqliteParameter("@id", selectedId)
            );

            MessageBox.Show("اطلاعات ویرایش شد");
            ClearFields();
            LoadCustomers(search.Text);
        }

        void Delete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("یک مشتری انتخاب کنید");
                return;
            }

            DialogResult result = MessageBox.Show(
                "آیا از حذف مشتری مطمئن هستید؟",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                Database.Execute(
                    "DELETE FROM Customers WHERE Id=@id",
                    new SqliteParameter("@id", selectedId)
                );

                MessageBox.Show("مشتری حذف شد");
                ClearFields();
                LoadCustomers(search.Text);
            }
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["Id"].Value);

            firstName.Text = row.Cells["FirstName"].Value.ToString();
            lastName.Text = row.Cells["LastName"].Value.ToString();
            phone.Text = row.Cells["Phone"].Value.ToString();
            address.Text = row.Cells["Address"].Value?.ToString() ?? "";
        }

        void ClearFields()
        {
            firstName.Clear();
            lastName.Clear();
            phone.Clear();
            address.Clear();

            selectedId = 0;
            grid.ClearSelection();
        }
    }
}