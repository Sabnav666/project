using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class DataAbstraction : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        abstract class Animal
        {
            public abstract string animalsound();
            public string sleep()
            {
                return "sleep";
            }
           
        }
        class pig:Animal
        {
            public override string animalsound()
            {
                return "sound";
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            pig mypig= new pig();
            TextBox1.Text = mypig.animalsound();
            TextBox2.Text = mypig.sleep();
        }
    }
}