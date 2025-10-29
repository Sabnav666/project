using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Parameterised_Function : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        //FUNCTION WITH PARAMETERS AND WITH RETURN
        public int funct(int a,int b)
        {
            int c;
            c = a * b;
            return c;
        }
 //METHOD OVERLOADING/ FUNCTION OVERLOADING: SAME FUNCTION NAME WITH COUNT OF PARAMETERS DIFFER
        public int funct(int a)
        {
            int c;
            c = a * a;
            return c;
        }
       

        protected void Button1_Click(object sender, EventArgs e)
        {
            int a, b;
             a = Convert.ToInt32(TextBox1.Text);  
            b= Convert.ToInt32(TextBox2.Text);
            TextBox3.Text = funct(a, b).ToString();
            TextBox4.Text = funct(a).ToString();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}