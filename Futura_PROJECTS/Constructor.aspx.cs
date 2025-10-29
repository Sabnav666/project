using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Constructor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        class construct
        {
            int a;
            public construct()
            //DEFAULT CONSTRUCTOR
            {

            }


            public construct(int ar)
            //parameterised constructor
            {
                a = ar;
            }

            public int area()
            {
                return a * a;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            construct obj = new construct();
            construct obj1 = new construct(5);
            TextBox1.Text = obj1.area().ToString();
        }
    }
}

       
    