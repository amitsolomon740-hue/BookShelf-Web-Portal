<%@ Page Title="" Language="C#" MasterPageFile="~/pages/forms.Master" AutoEventWireup="true" CodeBehind="Stats.aspx.cs" Inherits="MyProject.pages.Stats" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>stats</h1>
    <table >
    <tr>
        <%--מספר הכניסות לאתר של מבקרים רשומים ואורחים--%>
        <td style="width:70%;">total number of people in the site</td>
        <td>
            <%=Application["numVisitors"]%>
        </td>
    </tr>
    <tr>
        <%--מספר המשתמשים הכולל שנמצאים כרגע באתר--%>
        <td style="width:70%;">number of people currently in the site</td>
        <td><%=Application["numVisitorsCurrently"]%></td>
    </tr>
    <tr>
        <%--מספר הכניסות שבוצעו על ידי משתמשים רשומים בלבד כולל מנהלי מערכת--%>
        <td style="width:70%;">The number of logins made by registered users only</td>
        <td><%=Application["numLogin"]%></td>
    </tr>
    <tr>
        <%--מספר המשתמשים הרשומים שנמצאים כרגע באתר--%>
        <td style="width:70%;">number of users currently in the site</td>
        <td><%=Application["LoginUsersCurrently"]%></td>
    </tr>
    <tr>
        <%--מספר האורחים שנמצאים כרגע באתר--%>
        <td style="width:70%;">number of un users currently in the site</td>
        <td><%=Application["LoginUnUsersCurrently"]%></td>
    </tr>
</table>
</asp:Content>