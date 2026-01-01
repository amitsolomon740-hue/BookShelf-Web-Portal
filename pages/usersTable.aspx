<%@ Page Title="" Language="C#" MasterPageFile="~/pages/forms.Master" AutoEventWireup="true" CodeBehind="usersTable.aspx.cs" Inherits="MyProject.pages.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Users table</h1>

    <table style="width:70%; height:100px; background-color:pink">
        <tr>
            <td>
                <div style=""><br />Enter Text to search name:
        <input type="text" name ="filter" id="filter" />
        <input type="button" value="Filter" name="bthFilter" id="btnFilter" runat="server" onserverclick="Click_Filter" /></div>
            </td>
            <td>
                <div ><br/>
        <label for="Columns">Sort by Column:</label> &nbsp &nbsp
        <select id="Columns" runat="server">
            <option value="userID">userId</option>
            <option value="firstName">firstName</option>
            <option value="lastName">lastName</option>
            <option value="userName">userName</option>
            <option value="admin">Admin</option>
            <option value="birthday">birthday</option>
            <option value="city">city</option>
        </select>    
        <input type ="radio" id="ASC" name="order" value="ASC" checked />
        <label for="ASC">ASC</label>  
        <input type ="radio" id="DESC" name="order" value="DESC" />
        <label for="DESC">DESC</label> 
        <input type="button" value ="Sort" name="btnSort" runat="server" onserverclick="Click_Sort" /></div>
            </td>
        </tr>
        <tr>
            <td>
                <input type ="button" name="btnDel" id= "btnDel" value="DELETE" runat="server" onserverclick="Delete"/>
            </td>
            <td>
                <input type="button" name="btnEdit" id="btnEdit" value="EDIT" runat="server" onserverclick="Edit" />
            </td>
        </tr>
    </table>
    <br /> <br />

    <div runat="server" id="tableDiv" name="tableDiv"></div>
</asp:Content>
