<%@ Page Title="Recover password" Language="C#" MasterPageFile="~/pages/forms.Master" AutoEventWireup="true" CodeBehind="Recover password.aspx.cs" Inherits="MyProject.pages.Recover_password" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../js/recoverPassword.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Recover password</h1>

        <table style=" width: 35%;">
            <tr>
                <td><label for="userName">User name: </label></td>
                <td><input type="text" oninput="userNameVal()" id="userName" name="userName" value="" runat="server"/></td>
                <td><div class="errorMsg" id="userNameMsg" name="userNameMsg"></div></td>
            </tr>

            <tr>
                <td><label for="questions"> Choose a question (1): </label></td>
                <td>
                    <select oninput="question1Val()" id="question1" name="question1" runat="server">
                        <option >select here</option>
                        <option value="What is your favorite color?">What is your favorite color?</option>
                        <option value="What is your favorite sport?">What is your favorite sport?</option>
                        <option value="What is your favorite season?">What is your favorite season?</option>
                        <option value="What is your favorite food?">What is your favorite food?</option>
                        <option value="What is your favorite animal?">What is your favorite animal?</option>
                    </select>
                </td>
                <td><div class="errorMsg" id="question1Msg" name="question1Msg"></div></td>
            </tr>

            <tr>
                <td><label for="question1">Answer (1): </label></td>
                <td><input type="text" oninput="answer1Val()" id="answer1" name="answer1" value="" runat="server"/></td>
                <td><div class="errorMsg" id="answer1Msg" name="answer1Msg"></div></td>
            </tr>

            <tr>
                <td><label for="questions"> Choose a question (2): </label></td>
                <td>
                    <select oninput="question2Val()" id="question2" name="question2" runat="server">
                        <option> select here </option>
                        <option value="What is your favorite color?">What is your favorite color?</option>
                        <option value="What is your favorite sport?">What is your favorite sport?</option>
                        <option value="What is your favorite season?">What is your favorite season?</option>
                        <option value="What is your favorite food?">What is your favorite food?</option>
                        <option value="What is your favorite animal?">What is your favorite animal?</option>
                    </select>
                </td>
                <td><div class="errorMsg" id="question2Msg" name="question2Msg"></div></td>
            </tr>

            <tr>
                <td><label for="question2">Answer (2): </label></td>
                <td><input type="text" oninput="answer2Val()" id="answer2" name="answer2" value="" runat="server"/></td>
                <td><div class="errorMsg" id="answer2Msg" name="answer2Msg"></div></td>
            </tr>
            <tr>
                <td><label for="password">New Password: </label></td>
                <td><input type="password" oninput="passwordVal()"  id="newPsw" name="newPsw" value="" runat="server"/></td>
                <td><div class="errorMsg" id="passMsg" name="passMsg"></div></td>
            </tr>
            <tr>
                <td><input style="font-size:large" type="submit" value="submit" onclick="return validateLoginForm()"/></td>
                &nbsp;
                <td>
                    <input style="font-size:large" type="reset" value="reset" />
                </td>
                <td><div2 name="div2" id="div2" runat="server"></div2></td>
            </tr>
        </table>
</asp:Content>
