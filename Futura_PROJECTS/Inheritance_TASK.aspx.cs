using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Inheritance_TASK : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        class person
        {
           private  string NAME;
            private int AGE;
            
            public string pers(string name, int age)
            {
               NAME = name;
               AGE = age;
                return NAME + AGE;

            }
        }
        class employee:person
        {
            private string JOBTITLE;
            private string SALARY;
            public string emp(string jobtitle, string salary)
            {
               JOBTITLE=jobtitle;
                SALARY=salary;
                return JOBTITLE + SALARY;
            }
        }





    

        protected void Button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}