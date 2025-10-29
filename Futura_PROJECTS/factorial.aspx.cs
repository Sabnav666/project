using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class factorial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int i, n, fact=1;
            n = Convert.ToInt32(TextBox1.Text);
            for (i = 1; i <= n; i++)
            {
                fact = fact * i;
            }
            TextBox2.Text = fact.ToString();
        }
    }
}