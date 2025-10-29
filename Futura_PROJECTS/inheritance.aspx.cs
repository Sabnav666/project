using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class inheritance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        class A
        {
            int a = 10, b = 40, c;
            public int add()
            {
                c = a + b;
                return c;
            }
        }
        //B INHERIT A,,,SYMBOL :
        class B:A
        {
            int a = 30, b = 10, c;
            public int sub()
            {
                c = a - b;
                return c;

            }
        }
        class C:B
        {
            int a = 20, b = 30, c;
            public int mul()
            {
                c = a * b;
                return c;
            }
        }

        //SINGLE INHERITANCE
        protected void Button1_Click(object sender, EventArgs e)
        {
           B objB = new B();    
            TextBox1.Text=objB.add().ToString();
            TextBox2.Text=objB.sub().ToString();
        }




        //MULTILEVEL INHERITANCE
        protected void Button2_Click(object sender, EventArgs e)
        {
            C objC = new C();
            TextBox1.Text = objC.add().ToString();

            TextBox2.Text = objC.sub().ToString();

            TextBox3.Text = objC.mul().ToString();


        }


    }
}