using DemoExzamWdyb.Models;
using DemoExzamWdyb;
using DemoExzamWdyb.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DemoExzamWdyb
{
    public partial class FormOrder : Form
    {
        private Product _product;
        public FormOrder(Product product)
        {
            InitializeComponent();
            _product = product;
            label1.Text = product.Category + " | " + product.Productname;
            label2.Text = "Производитель: " + product.Fabric;
            label4.Text = "Поставщик: " + product.Fabric;
            label3.Text = product.Decription;
            label5.Text = product.Price.ToString();
            label7.Text = product.Quantity.ToString() + " " + product.Edinicaizm;
            if (product.Img != "")
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + product.Img);
            using (DemoEkzamWdybContext db = new DemoEkzamWdybContext())
            {
                comboBox1.DataSource = db.Adres.ToList();
                comboBox1.DisplayMember = nameof(Adre.Adress);
                comboBox1.ValueMember = nameof(Adre.Idadress);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Order order = new Order();
            order.Dateorder = DateOnly.FromDateTime(DateTime.Now);
            order.Datedelever = DateOnly.FromDateTime(dateTimePicker1.Value.Date);
            order.Login = ProductForm.loginUser.Login;
            order.Quantity = int.Parse(textBox1.Text);
            order.Idadress = (int)comboBox1.SelectedValue;
            order.Articl = _product.Articl;
            using (DemoEkzamWdybContext db = new DemoEkzamWdybContext())
            {
                List<Order> orders = db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if (item.Cod > max) max = item.Cod;
                }
                order.Cod = max + 1;
            }
            using (DemoEkzamWdybContext db = new DemoEkzamWdybContext())
            {
                List<Order> orders = db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if (item.Number > max) max = item.Number;
                }
                order.Number = max + 1;
            }
            order.Status = "Новый";
            ProductForm.order.Add(order);
            ProductForm.instance.UpdateCart();
            this.Close();
        }
    }
}