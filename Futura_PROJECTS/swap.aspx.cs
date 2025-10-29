using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class swap : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button_Click(object sender, EventArgs e)
        {
            //int a, b, temp;
            //a=Convert.ToInt32(TextBox1.Text);
            //b=Convert.ToInt32(TextBox2.Text);
            //temp = a;
            //a = b;
            //b = temp;
            //TextBox3.Text=a.ToString();
            //TextBox4.Text=b.ToString();

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            int a, b ;
            a = Convert.ToInt32(TextBox1.Text);
            b = Convert.ToInt32(TextBox2.Text);
            a = a + b;
            b = a - b;
            a = a - b;

            TextBox3.Text = a.ToString();
            TextBox4.Text = b.ToString();

        }
    }
}