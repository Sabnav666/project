using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Constructor_Copy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        class person
        {
            public string NAME {  get; set; }   
            public int AGE { get; set; }


            public person(string name,int age)
            {
                NAME=name;
                AGE =age;
            }

            public person(person otherperson)
            {
                NAME=otherperson.NAME;
                AGE=otherperson.AGE;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            person person1 = new person("sabna",22);
            person person2 = new person(person1);
            TextBox1.Text = person1.NAME;
            TextBox2.Text = person1.AGE.ToString();
            TextBox3.Text = person2.NAME;
            TextBox5.Text = person2.AGE.ToString();


        }

       
    }
}