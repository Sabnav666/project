<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Futura_PROJECTS.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:TextBox ID="demo1" runat="server" BorderColor="#3333FF"></asp:TextBox>
        <p>
            &nbsp;</p>
        <asp:TextBox ID="Demo2" runat="server" BorderColor="Blue"></asp:TextBox>
        <p>
            <asp:Button ID="Button1" runat="server" BackColor="red" Text="Button" />
        </p>
        <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="Black" BorderStyle="Solid" CellSpacing="1" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="250px" NextPrevFormat="ShortMonth" OnSelectionChanged="Calendar1_SelectionChanged" Width="330px">
            <DayHeaderStyle Font-Bold="True" Font-Size="8pt" ForeColor="#333333" Height="8pt" />
            <DayStyle BackColor="#CCCCCC" />
            <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="White" />
            <OtherMonthDayStyle ForeColor="#999999" />
            <SelectedDayStyle BackColor="#333399" ForeColor="White" />
            <TitleStyle BackColor="#333399" BorderStyle="Solid" Font-Bold="True" Font-Size="12pt" ForeColor="White" Height="12pt" />
            <TodayDayStyle BackColor="#999999" ForeColor="White" />
        </asp:Calendar>
        <asp:CheckBoxList ID="CheckBoxList1" runat="server" Height="47px" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged" Width="267px">
            <asp:ListItem>SSLC</asp:ListItem>
            <asp:ListItem>PLUS TWO</asp:ListItem>
            <asp:ListItem>DEGREE</asp:ListItem>
        </asp:CheckBoxList>
        <asp:CheckBox ID="CheckBox2" runat="server" Text="female" />
        <asp:CheckBox ID="CheckBox1" runat="server" Text="male" />
        <br />
      
          <br />
        <asp:DropDownList ID="DropDownList2" runat="server">
            <asp:ListItem>fruits</asp:ListItem>
            <asp:ListItem>apple</asp:ListItem>
            <asp:ListItem>banana</asp:ListItem>
            <asp:ListItem></asp:ListItem>
        </asp:DropDownList>
        <asp:ImageMap ID="ImageMap1" runat="server">
        </asp:ImageMap>
        <p>
            <asp:FileUpload ID="FileUpload1" runat="server" />
        </p>
        <p>
            <asp:Image ID="Image1" runat="server" Height="300px" ImageUrl="https://images.unsplash.com/photo-1526779259212-939e64788e3c?fm=jpg&amp;q=60&amp;w=3000&amp;ixlib=rb-4.1.0&amp;ixid=M3wxMjA3fDB8MHxzZWFyY2h8M3x8ZnJlZSUyMGltYWdlc3xlbnwwfHwwfHx8MA%3D%3D" style="margin-bottom: 0px" Width="300px" />
        </p>
        <asp:ListBox ID="ListBox1" runat="server">
            <asp:ListItem>1</asp:ListItem>
            <asp:ListItem>2</asp:ListItem>
            <asp:ListItem>3</asp:ListItem>
        </asp:ListBox>
        <br />
        <asp:RadioButton ID="RadioButton1" runat="server" Text="Passed" />
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:RadioButton ID="RadioButton2" runat="server" Text="Failed" />
        <br />
        <asp:RadioButtonList ID="RadioButtonList1" runat="server">
            <asp:ListItem>Btech cse</asp:ListItem>
            <asp:ListItem>Btech EEE</asp:ListItem>
            <asp:ListItem>Btech Civil</asp:ListItem>
            <asp:ListItem>Btech Electronics</asp:ListItem>
        </asp:RadioButtonList>
        <br />
        <asp:TextBox ID="TextBox1" runat="server" Height="23px" OnTextChanged="TextBox1_TextChanged" Width="348px">Name</asp:TextBox>
&nbsp;<br />
        <asp:TextBox ID="TextBox2" runat="server" Height="21px" OnTextChanged="TextBox1_TextChanged" Width="351px">email</asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
        <asp:TextBox ID="TextBox3" runat="server" Height="20px" OnTextChanged="TextBox1_TextChanged" Width="343px">password</asp:TextBox>
        <br />
        <br />
        <asp:Button ID="Button2" runat="server" Text="Submit" />
    </form>
</body>
</html>
