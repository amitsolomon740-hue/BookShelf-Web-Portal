<%@ Page Title="מורדים" Language="C#" MasterPageFile="~/pages/Books.Master" AutoEventWireup="true" CodeBehind="מורדים.aspx.cs" Inherits="MyProject.pages.מורדים" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="divTable">
        <div id="flex">
            <iframe width="942" height="530" src="https://www.youtube.com/embed/7SQ8Ehr3R-s" title="טריילר לסרט מורדים" frameborder="0" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
            <div id="pVideo" style="background-color:darkslategrey; color:white;">
                <p>טריילר לסרט מורדים המבוסס הספר</p>
            </div>
            <div id="logo">
                <img src="../img/logo.jpg" />
            </div>
            <p style="width:7%;">   </p>
            <h1 style="-webkit-text-fill-color: darkslategrey">מורדים</h1>
        </div>

        <br />
        <table>
            <tr>
                <td style="width:30%">
                    <img src="../img/מפוצלים2.jpg" />
                </td>
                <td style="width: 1%; border: 0px solid"></td>
                <td style=" width: 15%; background-color: seagreen; font-size: 160%">
                    <h2>מידע כללי</h2>
                    <p>שם הסופר/ת: ורוניקה רות</p>
                    <p>תרגום: נילי לוי</p>
                    <p>הוצאה: הקיבוץ המאוחד</p>
                    <p>תאריך הוצאה: 2013</p>
                    <p>קטגוריה: מד"ב ופנטזיה</p>
                    <p>מספר עמודים מודפסים: 412</p>
                    <h2>הביקורת שלי</h2>
                    <p> ספר טוב, מעניין, מקורי, מותח, מרגש וקצת עצוב</p>
                    <p>לא טוב כמו הראשון, אבל תמיד הספר הראשון מעניין יותר </p>
                    <p>ספר מומלץ מאוד וכיפי לקריאה </p>
                </td>
                <td style="width:6.5%; border: 0px solid ">  </td>
                <td style="width: 45.5%; background-color: cadetblue; text-align: center; font-size: 150%">
                    <h2>:תקציר</h2>
                    <p><b>בחירה אחת</b></p>
                    <p>מובילה להקרבה</p>
                    <p><b>הקרבה</b></p>
                    <p>מובילה לאובדן</p>
                    <p><b>אובדן</b></p>
                    <p>מוביל לעול</p>
                    <p><b>עול</b></p>
                    <p>מוביל לקרב</p>
                    <p><b>בחירה אחת</b></p>
                    <p><b>עלולה להרוס אותך</b></p>
                    <p>,ספר שני בסדרה שכבשה את ארצות-הברית בסערה </p>
                    <p>.ומכרה תוך שנה למעלה ממילון עותקים</p>
                    <div id="flex">
                        <div id="TheNextBook">
                            <a href="נאמנים.aspx">
                                <img src="../img/מפוצלים3.jpg" />
                            </a>
                        </div>
                        &nbsp; &nbsp;
                        <p>הספר הבא בסדרה: נאמנים </p>
                    </div>
                    <br />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
