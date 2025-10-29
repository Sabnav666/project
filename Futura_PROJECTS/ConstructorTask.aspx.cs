using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class ConstructorTask : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        class student
        {
            int ID;
            string NAME;
            string COURSE;
            public student()
            {
                ID = 0;
                NAME = "unknown";
                COURSE = "Not assigned";
            }

            public student(int id, string name, string course)
            {
                ID = id;
                NAME = name;
                COURSE = course;

            }
            public string Display()
            {
                return "ID: " + ID + "NAME: " + NAME + "COURSE: " + COURSE;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
               student objS = new student();
                student objS1 = new student(100, "sabna", "ASP.NET");

            TextBox1.Text = objS.Display();
            TextBox2.Text= objS1.Display(); 
        }
    }
}