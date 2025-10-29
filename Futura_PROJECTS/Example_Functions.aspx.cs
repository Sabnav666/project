using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Example_Functions : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //funct();
        }
        public int funct()
        {
            int a = 4, b = 6, c;
            c = a + b;
            return c;
            //return 1;

        }

        //public int funct1(int a=5)
        //{
        //    int c;
        //    c = a * a;
        //    return c;
        //}
        public int funct1(int a)
        {
            int c;
            c = a * a;
            return c;
        }


      
        protected void Button1_Click(object sender, EventArgs e)
        {
            //TextBox1.Text = funct1().ToString();
            //int a;
            //a = Convert.ToInt32(TextBox1.Text);
            //TextBox2.Text = funct1(a).ToString();

            //int a = 10, b = 20, c;
            //c = a + b;
            //TextBox1.Text = c.ToString();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string a, b;
            a = "hello";
            b = "world";
            TextBox3.Text = string.Concat(a, b);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {

        }
    }
}