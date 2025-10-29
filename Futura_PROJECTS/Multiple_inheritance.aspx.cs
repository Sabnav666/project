using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Multiple_inheritance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        interface Ishape
        {
            Double getArea();
        }
        interface Icolor
        {
            string getColor();
        }

        class Rectangle: Ishape, Icolor
        {
            private double length;
            private double breadth;
            private string color;
             public Rectangle(double length, double breadth,string color)
            {
                this.length = length;
                this.breadth = breadth;
                this.color = color;
            }
            public double getArea()
            {
                return length * breadth;
            }
            public string getColor()
            {
                return color;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            Rectangle rect = new Rectangle(5, 10, "blue");
            TextBox1.Text="Area of rectangle:" + rect.getArea();
            TextBox2.Text = "Color of rectangle:" + rect.getColor();

        }
    }
}