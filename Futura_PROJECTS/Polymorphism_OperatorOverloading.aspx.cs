using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Polymorphism_OperatorOverloading : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public class Complex
        {
            private int REAL;
            private int IMG;

            public Complex(int real=0,int img=0)
            {
                REAL = real;
                IMG= img;
            }
            public static Complex operator +(Complex C1,Complex C2)
            {
                Complex temp = new Complex();
                temp.REAL = C1.REAL;
                temp.IMG = C2.IMG;
                return temp;
            }
            public string display()
            {
                return $"{REAL} + {IMG}i";
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Complex C1 = new Complex(3,7);
            C1.display();
            Complex C2 = new Complex(5,2);
            C2.display();
            Complex C3 = C1 + C2;
            TextBox1.Text = C3.display().ToString();


        }
    }
}