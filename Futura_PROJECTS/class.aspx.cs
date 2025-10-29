using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class _class : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        class classname1
        {
            public int funct()
            {
                int a=5, b=10, c;
                c = a + b;
                return c;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            classname1 c1 = new classname1();
            TextBox1.Text = c1.funct().ToString();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Mathfunct obj1 = new Mathfunct();
            TextBox2.Text = obj1.area().ToString();
        }
    }
}