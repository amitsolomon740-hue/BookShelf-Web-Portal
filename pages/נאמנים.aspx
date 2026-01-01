<%@ Page Title="נאמנים" Language="C#" MasterPageFile="~/pages/Books.Master" AutoEventWireup="true" CodeBehind="נאמנים.aspx.cs" Inherits="MyProject.pages.נאמנים" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div id="divTable">
        <div id="flex">
            <iframe width="942" height="530" src="https://www.youtube.com/embed/AmMYYs5fdk0" title="טריילר לסרט נאמנים" frameborder="0" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
            <div id="pVideo" style="background-color: lightgoldenrodyellow;">
                <p>טריילר לסרט נאמנים המבוסס הספר</p>
            </div>
            <div id="logo">
                <img src="../img/logo.jpg" />
            </div>
            <p style="width:7%;">   </p>
            <h1 style="-webkit-text-fill-color: lightgoldenrodyellow">נאמנים</h1>
        </div>

        <br />
        <table>
            <tr>
                <td style="width:30%">
                    <img src="../img/מפוצלים3.jpg" />
                </td>
                <td style="width: 1%; border: 0px solid"></td>
                <td style=" width: 15%; background-color: salmon; font-size: 150%">
                    <h2>מידע כללי</h2>
                    <p>שם הסופר/ת: ורוניקה רות</p>
                    <p>תרגום: נילי לוי</p>
                    <p>הוצאה: הקיבוץ המאוחד</p>
                    <p>תאריך הוצאה: 2013</p>
                    <p>קטגוריה: מד"ב ופנטזיה</p>
                    <p>מספר עמודים מודפסים: 424</p>
                    <h2>הביקורת שלי</h2>
                    <p>
                        ספר מעניין כמו כל הספרים בסדרה בעל סוף מפתיע ומעט עצוב,
                        בניגוד לספרים הקודמים הספר כתוב גם מנקודת מבט של דמות נוספת שלדעתי הוסיף מאוד לסיפור,
                        ובכל זאת הספרים הקודמים היו טובים יותר לטעמי
                    </p>
                </td>
                <td style="width:6.5%; border: 0px solid ">  </td>
                <td style="width: 45.5%; background-color: coral; text-align: center; font-size: 180%">
                    <h2>:תקציר</h2>
                    <p><b>בחירה אחת</b></p>
                    <p>יכולה לשנות אותך</p>
                    <p><b>בחירה אחת</b></p>
                    <p>יכולה להרוס אותך</p>
                    <p><b>בחירה אחת</b></p>
                    <p><b>תגדיר אותך</b></p>
                    <p>"הספר השלישי בסדרת "מפוצלים</p>
                    <div id="flex">
                        <div id="TheNextBook" style="margin-left:16%;">
                            <a href="מפוצלים.aspx">
                                <img src="../img/מפוצלים1.jpg" />
                            </a>
                        </div>
                        &nbsp; &nbsp;
                        <p>הספר הראשון בסדרה: מפוצלים </p>
                    </div>
                    <br />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
