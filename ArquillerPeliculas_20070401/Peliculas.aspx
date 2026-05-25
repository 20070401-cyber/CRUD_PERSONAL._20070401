<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Peliculas.aspx.cs" Inherits="ArquillerPeliculas_20070401.Peliculas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 75%;
            margin-left: 0px;
        }
        .auto-style2 {
            height: 26px;
        }
        .auto-style3 {
            font-size: large;
        }
        .auto-style4 {
            height: 26px;
            font-size: large;
        }
        .auto-style5 {
            font-size: large;
            width: 216px;
        }
        .auto-style6 {
            height: 26px;
            font-size: large;
            width: 216px;
        }
    </style>
</head>
<body>
    <center>
    <form id="form1" runat="server">
        <div>
            <h1>ARQUILER DE PELICULAS</h1>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style5">ID Arquiler</td>
                    <td class="auto-style3">:</td>
                    <td>
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="auto-style3"></asp:TextBox>
                        <span class="auto-style3">&nbsp;
                        </span>
                        <asp:Button ID="Button1" runat="server" Text="Search" CssClass="auto-style3" OnClick="Button1_Click" />
                        <br class="auto-style3" />
                        <asp:Label ID="Label1" runat="server" Text="Label" CssClass="auto-style3"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style5">Titulo de la pelicula</td>
                    <td class="auto-style3">:</td>
                    <td>
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="auto-style3"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style5">Genero de la pelicula</td>
                    <td class="auto-style3">:</td>
                    <td>
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="auto-style3"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style5">Precio Arquiler</td>
                    <td class="auto-style3">:</td>
                    <td>
                        <asp:TextBox ID="TextBox4" runat="server" CssClass="auto-style3"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style5">Nombre Cliente</td>
                    <td class="auto-style3">:</td>
                    <td>
                        <asp:TextBox ID="TextBox5" runat="server" CssClass="auto-style3"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style5">Fecha del Alquiler</td>
                    <td class="auto-style3">:</td>
                    <td>
                        <asp:TextBox ID="TextBox6" runat="server" CssClass="auto-style3"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style6">Fecha Devolucion</td>
                    <td class="auto-style4">:</td>
                    <td class="auto-style2">
                        <asp:TextBox ID="TextBox7" runat="server" CssClass="auto-style3"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
   
   
        <br />
   
   
    <asp:Button ID="Button2" runat="server" Text="New" CssClass="auto-style3" OnClick="Button2_Click" />
        <span class="auto-style3">&nbsp;
    </span>
    <asp:Button ID="Button3" runat="server" Text="Save" CssClass="auto-style3" OnClick="Button3_Click" />
        <span class="auto-style3">&nbsp;
    </span>
    <asp:Button ID="Button4" runat="server" Text="Update" CssClass="auto-style3" OnClick="Button4_Click" />
        <span class="auto-style3">&nbsp;
    </span>
    <asp:Button ID="Button5" runat="server" Text="Delete" CssClass="auto-style3" OnClick="Button5_Click" />
        <span class="auto-style3">&nbsp;
    </span>
    <asp:Button ID="Button6" runat="server" Text="Show" CssClass="auto-style3" OnClick="Button6_Click" />
        <br />
        <br />
 
    <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="759px">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <EditRowStyle BackColor="#999999" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#E9E7E2" />
        <SortedAscendingHeaderStyle BackColor="#506C8C" />
        <SortedDescendingCellStyle BackColor="#FFFDF8" />
        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
    </asp:GridView>
   </form>
</center>
</body>
</html>

