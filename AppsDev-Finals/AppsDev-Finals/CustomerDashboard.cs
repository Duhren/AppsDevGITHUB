using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AppsDev_Finals
{
    public partial class CustomerDashboard : Form
    {
        private List<MenuItem> menuItems = new List<MenuItem>();
        private int cartCount = 0;

        public CustomerDashboard()
        {
            InitializeComponent();
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {
            // sample menu items (replace with real data source)
            menuItems = new List<MenuItem>
            {
                new MenuItem("Cheese Pizza", "Classic pizza with cheese", 8.99m),
                new MenuItem("Pepperoni Pizza", "Pepperoni and cheese", 9.99m),
                new MenuItem("Burger", "Beef patty with lettuce and tomato", 7.49m),
                new MenuItem("Fried Chicken", "Crispy classic", 6.99m),
                new MenuItem("Pasta Carbonara", "Creamy pasta with bacon", 10.50m),
                new MenuItem("Salad", "Fresh mixed greens", 5.25m)
            };

            PopulateMenu(menuItems);
            UpdateCartLabel();
        }

        private void PopulateMenu(IEnumerable<MenuItem> items)
        {
            flowMenu.Controls.Clear();
            foreach (var item in items)
            {
                var card = CreateMenuCard(item);
                flowMenu.Controls.Add(card);
            }
        }

        private Control CreateMenuCard(MenuItem item)
        {
            var panel = new Panel
            {
                Width = 220,
                Height = 120,
                Margin = new Padding(8),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblName = new Label
            {
                Text = item.Name,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(8, 8),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = item.Description,
                Font = new Font("Segoe UI", 8F),
                Location = new Point(8, 32),
                Size = new Size(200, 36)
            };

            var lblPrice = new Label
            {
                Text = $"${item.Price:F2}",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(8, 72),
                AutoSize = true
            };

            var btnAdd = new Button
            {
                Text = "Add",
                Size = new Size(60, 26),
                Location = new Point(140, 72)
            };
            btnAdd.Click += (s, e) =>
            {
                cartCount++;
                UpdateCartLabel();
                MessageBox.Show($"{item.Name} added to cart.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            panel.Controls.Add(lblName);
            panel.Controls.Add(lblDesc);
            panel.Controls.Add(lblPrice);
            panel.Controls.Add(btnAdd);

            return panel;
        }

        private void UpdateCartLabel()
        {
            // lblCartCount.Text = $"Cart: {cartCount}";
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            // flowMenu.Visible = true;
            // dgvOrders.Visible = false;
            // profileGroup.Visible = false;
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
                // flowMenu.Visible = false;
            // dgvOrders.Visible = true;
            // profileGroup.Visible = false;
            // LoadSampleOrders();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            // flowMenu.Visible = false;
            // dgvOrders.Visible = false;
            // profileGroup.Visible = true;
            // ShowProfileInfo();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
        }

        private void LoadSampleOrders()
        {
            // var dgv = GetControl<DataGridView>("dgvOrders");
            // if (dgv != null)
            // {
            //     var orders = new List<Order>
            //     {
            //         new Order { OrderId = 1001, Items = "Cheese Pizza, Salad", Total = 14.24m, Date = DateTime.Today.AddDays(-2) },
            //         new Order { OrderId = 1002, Items = "Burger", Total = 7.49m, Date = DateTime.Today.AddDays(-1) }
            //     };
            //     dgv.DataSource = orders;
            // }
        }

        private void ShowProfileInfo()
        {
        }

        private class MenuItem
        {
            public string Name { get; }
            public string Description { get; }
            public decimal Price { get; }

            public MenuItem(string name, string description, decimal price)
            {
                Name = name;
                Description = description;
                Price = price;
            }
        }

        private class Order
        {
            public int OrderId { get; set; }
            public string Items { get; set; }
            public decimal Total { get; set; }
            public DateTime Date { get; set; }
        }
    }
}
