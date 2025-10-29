using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class String_Functions : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

       

        protected void Button1_Click(object sender, EventArgs e)
        {
            //string a = "Hello, ";
            //string b = "world";
            //string c = string.Concat(a, b);
            //TextBox1.Text = c;

            //string sentance = "c is a programming language";
            //string searchsentence = "is";
            //bool result = sentance.Contains(searchsentence);
            //TextBox1.Text = result.ToString();

            //string sentance = "c is a programming language";
            //string searchsentence = "c is a programming language";
            //bool result = sentance.Equals(searchsentence, StringComparison.OrdinalIgnoreCase);
            //TextBox1.Text = result.ToString();

            string sentence = "hello, world!";
            string insertedsentence = sentence.Insert(0, " beautiful");
            TextBox1.Text = insertedsentence.ToString();

            // string sentance = "c is a programming language";

            //string result = sentance.Replace("is", "isss");
            //TextBox1.Text = result.ToString();

            //string stringWithWhitespace = "   hello, world";
            //string trim = stringWithWhitespace.Trim();
            //TextBox1.Text = trim;

        }
    }
}