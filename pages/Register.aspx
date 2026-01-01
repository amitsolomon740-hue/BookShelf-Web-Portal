<%@ Page Title="Recover password" Language="C#" MasterPageFile="~/pages/forms.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MyProject.pages.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../js/register.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Register</h1>
        <table style=" width: 48%; ">
            <tr>
                <td><label for="userName">User name: </label></td>
                <td><input type="text" oninput="userNameVal()" id="userName" name="userName" value="" /></td>
                <td><div class="errorMsg" id="userNameMsg" name="userNameMsg"></div></td>
            </tr>

            <tr>
                <td><label for="password">Password: </label></td>
                <td><input type="password" oninput="passwordVal()"  id="password" name="password" value="" /></td>
                <td><div class="errorMsg" id="passMsg" name="passMsg"></div></td>
            </tr>

            <tr>
                <td><label for="verify password">Verify password: </label></td>
                <td><input type="password" oninput="verifyPasswordVal()" id="verify password" name="verify password" value="" /></td>
                <td><div class="errorMsg" id="verifyPassMsg" name="verifyPassMsg"></div></td>
            </tr>

            <tr>
                <td><label for="first name">First name: </label></td>
                <td><input type="text" oninput=" firstNameVal()" id="first name" name="first name" value="" /></td>
                <td><div class="errorMsg" id="firstNameMsg" name="firstNameMsg"></div></td>
            </tr>

            <tr>
                <td><label for="last name">Last name: </label></td>
                <td><input type="text" oninput=" lastNameVal()" id="last name" name="last name" value="" /></td>
                <td><div class="errorMsg" id="lastNameMsg" name="lastNameMsg"></div></td>
            </tr>

            <tr>
                <td><label for="birthday">Birthday: </label></td>
                <td> <input type="date" oninput="birthdayVal()" id="birthday" name="birthday"/></td>
                <td><div class="errorMsg" id="birthdayMsg" name="birthdayMsg"></div></td>
            </tr>

            <tr>
                <td><label for="city">City: </label></td>
                <td><input type="text" oninput="cityVal()" id="city" name="city" value="" /></td>
                <td><div class="errorMsg" id="cityMsg" name="cityMsg"></div></td>
            </tr>

            <tr>
                <td><label for="phone number">Phone number: </label></td>
                <td><input type="text" oninput="phoneNumberVal()" id="phone number" name="phone number" value="" /></td>
                <td><div class="errorMsg" id="phoneNumberMsg" name="phoneNumberMsg"></div></td>
            </tr>

            <tr>
                <td><label for="email address">Email address: </label></td>
                <td><input type="text" oninput="emailAddressVal()" id="email address" name="email address" value="" /></td>
                <td><div class="errorMsg" id="emailAddressMsg" name="emailAddressMsg"></div></td>
            </tr>

            <tr>
                <td><label for="gender"> Gender: </label></td>
                <td oninput=" GenderVal() ">
                    <label for="male"> Male </label>
                    <input type="radio" id="male" name="gender" value="male" />
                    <label for="female"> Female </label>
                    <input type="radio" id="female" name="gender" value="female" />
                    <label for="other"+> Other </label>
                    <input type="radio" id="other" name="gender" value="other" />
                </td>
                <td><div class="errorMsg" id="genderMsg" name="genderMsg"></div></td>
            </tr>
            <tr>
                <td><label for="questions"> Choose a question (1): </label></td>
                <td>
                    <select oninput="question1Val()" id="question1" name="question1">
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
                <td><input type="text" oninput="answer1Val()" id="answer1" name="answer1" value="" /></td>
                <td><div class="errorMsg" id="answer1Msg" name="answer1Msg"></div></td>
            </tr>

            <tr>
                <td><label for="questions"> Choose a question (2): </label></td>
                <td>
                    <select oninput="question2Val()" id="question2" name="question2">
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
                <td><input type="text" oninput="answer2Val() " id="answer2" name="answer2" value="" /></td>
                <td><div class="errorMsg" id="answer2Msg" name="answer2Msg"></div></td>
            </tr>

            <tr>
                <td><input style="font-size:large" type="submit" value="submit" onclick="return validateLoginForm()" /></td>
                <td>
                    <input style="font-size:large" type="reset" value="reset" />
                </td>
                <td><div2 name="div2" id="div2" runat="server"></div2></td>
            </tr>
        </table>
</asp:Content>
