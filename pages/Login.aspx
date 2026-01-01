<%@ Page Title="Login" Language="C#" MasterPageFile="~/pages/forms.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MyProject.pages.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../js/loginverification.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <h1>Login</h1>
        <table>
            <tr>
                <td><label for="userName">User name: </label></td>
                <td><input type="text" oninput="userNameVal()" id="userName" name="userName" value="" /></td>
                <td><div class="errorMsg" id="userNameMsg" name="userNameMsg"></div></td>
            </tr>

            <tr>
                <td><label for="password">Password: </label></td>
                <td><input type="password" oninput="passwordVal()" id="password" name="password" value="" /></td>
                <td><div class="errorMsg" id="passMsg" name="passMsg"></div></td>
            </tr>

            <tr>
                <td><input style="font-size:large" type="submit" name="name" value="submit" onclick="return validateLoginForm()"/></td>
                <td><input style="font-size:large" type="reset" name="name" value="reset" /></td>
            </tr>

            <tr>
                <td><a href="Register.aspx">Register</a></td>
                <td><a href="Recover password.aspx">Recover password</a></td>
            </tr>
            
            <tr>
                <td><div2 name="div2" id="div2" runat="server"></div2></td>
            </tr>
        </table>
</asp:Content>
