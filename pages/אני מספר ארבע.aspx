<%@ Page Title="אני מספר ארבע" Language="C#" MasterPageFile="~/pages/Books.Master" AutoEventWireup="true" CodeBehind="אני מספר ארבע.aspx.cs" Inherits="MyProject.pages.אני_מספר_ארבע" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="divTable">
        <div id="flex">
            <iframe width="982" height="530" src="https://www.youtube.com/embed/gccVFBN-WWU" title="אני מספר ארבע - קדימון מתורגם" frameborder="0" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>            
            <div id="pVideo" style="background-color: gray; color: white;">
                <p style="font-size:24px;">טריילר לסרט "אני מספר ארבע" המבוסס הספר</p>
            </div>
            <div id="logo">
                <img src="../img/logo.jpg" />
            </div>
            <p style="width:5%;">   </p>
            <h1 style="-webkit-text-fill-color: gray; margin-right: 10%; font-size: 55px ">אני מספר ארבע</h1>
        </div>

        <br />
        <table>
            <tr>
                <td style="width:30%">
                    <img src="../img/אני מספר ארבע.jpg" />
                </td>
                <td style="width: 1%; border: 0px solid"></td>
                <td style=" width: 15%; background-color: lightslategrey; font-size: 130%">
                    <h2>מידע כללי</h2>
                    <p>שם הסופר/ת: פיטקוס לור</p>
                    <p>תרגום: ארז אשרוב</p>
                    <p>הוצאה: כנרת זמורה דביר</p>
                    <p>תאריך הוצאה: 2011</p>
                    <p>קטגוריה: מד"ב ופנטזיה</p>
                    <p>מספר עמודים מודפסים: 348</p>
                    <h2>הביקורת שלי</h2>
                    <p>
                        אני מספר ארבע הוא הספר הראשון בסדרת הספרים "בני לוריאן". 
                        הספר עצמו, לפי דעתי, עסק רוב הזמן בבניית הדמויות והעברת מידע על איך שאלמנט הפנטזיה מתבטא בו, 
                        ולמרות שהוא עדיין היה מעניין הסוף של הסיפור זה החלק הכי טוב בו, 
                        מכיוון ששם האקשן האמיתי מתחיל ואנחנו נחשפים לרעיון האמיתי ולבעיה האמיתית שתלווה אותנו עד סוף הספר השביעי. 
                        בניגוד להרבה ספרים אחרים, הספרים הבאים אחריו נהיים יותר טובים ומעניינים, והספר הראשון הוא יותר "הקדמה" למה שעומד לבוא
                    </p>

                </td>
                <td style="width:6.5%; border: 0px solid ">  </td>
                <td style="width: 45.5%; background-color: blanchedalmond; text-align: center; font-size: 165%">
                    <h2>:תקציר</h2>
                    <p>.הספר הראשון בסדרת בני לוריאן </p>
                    <p>.אנחנו נראים כמוכם, אנחנו מדברים כמוכם. אנחנו חיים ביניכם   </p>
                    <p>.אנחנו מסוגלים לעשות דברים שהייתם רוצים לעשות</p>
                    <p>.יש לנו כוחות שאתם חולמים שיהיו לכם. אנחנו חזקים ומהירים </p>
                    <p>.אנחנו אותם גיבורי-על שאתם סוגדים להם בסרטים ובחוברות קומיקס </p>
                    <p>.אבל אנחנו אמיתיים</p>
                    <p>.התוכנית שלנו הייתה להתאמן ולהתחזק כדי להתאחד ולהילחם בבני מוגדור </p>
                    <p> .אבל הם מצאו אותנו והתחילו לצוד אותנו אחד אחד</p>
                    <p>,עכשיו אנחנו מסתתרים, אנחנו בורחים, מעבירים את חיינו בין הצללים</p>
                    <p>.במקומות שבהם איש לא יחשוב לחפש אותנו</p>
                    <p>.תשעה מאיתנו הגיעו לכאן. שלושה כבר נתפסו </p>
                    <p>.אני מספר ארבע. אני הבא בתור </p>
                    <br />
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
