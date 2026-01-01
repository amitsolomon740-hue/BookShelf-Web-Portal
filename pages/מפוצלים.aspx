<%@ Page Title="מפוצלים" Language="C#" MasterPageFile="~/pages/Books.Master" AutoEventWireup="true" CodeBehind="מפוצלים.aspx.cs" Inherits="MyProject.pages.מפוצלים" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div id="divTable">
        <div id="flex">
            <iframe src="https://www.youtube.com/embed/bSQUtAxyBPI" title="טריילר לסרט נאמנים" frameborder="0" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
            <div id="pVideo">
                <p>טריילר לסרט מפוצלים המבוסס הספר</p>
            </div>
            <div id="logo">
                <img src="../img/logo.jpg" />
            </div>
            <p style="width:7%;">   </p>
            <h1>מפוצלים</h1>
        </div>

        <br/>
        <table>
            <tr>
                <td style="width:30%">
                    <img src="../img/מפוצלים1.jpg" />
                </td>
                <td style="width: 1%; border: 0px solid"></td>
                <td style=" width: 15%; background-color: slategray;">
                    <h2>מידע כללי</h2>
                    <p>שם הסופר/ת: ורוניקה רות</p>
                    <p>תרגום: נילי לוי</p>
                    <p>הוצאה: הקיבוץ המאוחד</p>
                    <p>תאריך הוצאה: 2013</p>
                    <p>קטגוריה: מד"ב ופנטזיה</p>
                    <p>מספר עמודים מודפסים: 394</p>
                    <h2>הביקורת שלי</h2>
                    <p> ספר מעולה, מרתק, עלילה גאונית, כיפי לקריאה, מותח, לא צפוי ומאוד מעניין </p>
                    <p>.ביאטריס, הדמות הראשית היא דמות אמיצה ומעוררת השראה </p>
                    <p>ספר מומלץ מאוד וגם הסרט שפותח בעקבותיו </p>
                </td>
                <td style="width:6.5%; border: 0px solid ">  </td>
                <td style="width: 45.5%; background-color: cadetblue; text-align: center; font-size: 150%">
                    <h2>:תקציר</h2>
                    <p><b>בחירה אחת</b></p>
                    <p>קובעת מי הם חבריך</p>
                    <p><b>בחירה אחת</b></p>
                    <p>מגדירה את אמונותיך</p>
                    <p><b>בחירה אחת</b></p>
                    <p>קובעת את הנאמנויות שלך לתמיד</p>
                    <p><b>בחירה אחת</b></p>
                    <p><b>יכולה לשנות אותך</b></p>
                    <p>,ספר ראשון בסדרה שכבשה את ארצות-הברית בסערה </p>
                    <p>.ומכרה תוך שנה למעלה ממילון עותקים</p>
                    <div id="flex">
                        <div id="TheNextBook">
                            <a href="מורדים.aspx">
                                <img src="../img/מפוצלים2.jpg" />
                            </a>
                        </div>
                        &nbsp; &nbsp;
                        <p>הספר הבא בסדרה: מורדים </p>
                    </div>
                    <br/>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
