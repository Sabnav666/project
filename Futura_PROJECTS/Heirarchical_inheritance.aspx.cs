using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Heirarchical_inheritance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        class A
        {
            int a = 10,b=5,c;
            public int add()
            {
              c=a+b;
                return c;
            }
        }
        class B:A
        {
            int a = 20, b = 10, c;
            public int sub()
            {
                c = a-b;
                 return c;
            }
        }
        class C : A
        {
            int a = 20, b = 10, c;
            public int mul()
            {
                c = a *b;
                return c;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            B objB = new B();
            TextBox1.Text = objB.add().ToString();
            TextBox2.Text=objB.sub().ToString();
            C objC=new C();
            TextBox3.Text= objC.mul().ToString();
        }
    }
}