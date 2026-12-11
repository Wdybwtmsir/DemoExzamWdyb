using DemoExzamWdyb.Models;
namespace DemoExzamWdyb
{
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void buttonLogin_Click(object sender, EventArgs e)
    {
        using (DemoEkzamWdybContext db=new DemoEkzamWdybContext())
        {
            Users user = db.Userss.FirstOrDefault(p=>p.Login==textBoxLogin.Text)!;
            if (user != null)
            {
                ProductForm.loginUser = user;
                ProductForm.instance.Show();
                this.Close();

            }
            else MessageBox.Show("Пользователя с таким логином не существует!");
         }
      }
   }
}