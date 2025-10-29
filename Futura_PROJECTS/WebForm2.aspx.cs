using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //TextBox2.Text = "hii";
            //TextBox3.Text = "hello";
        }

      
        protected void Button1_Click(object sender, EventArgs e)
        {
            //TextBox3.Text = "textbox3";


            int b, c, d;
            b = Convert.ToInt32(TextBox2.Text);
            c = Convert.ToInt32(TextBox3.Text);
            d = b + c;
            TextBox4.Text=d.ToString();


        }

       
    }
}