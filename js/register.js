//הפונקציה הראשית לבדיקת הטופס
function validateLoginForm() {
    var res = true;
    res = question1Val() && res;
    res = question2Val() && res;
    res = userNameVal() && res;
    res = passwordVal() && res;
    res = verifyPasswordVal() && res;
    res = firstNameVal() && res;
    res = lastNameVal() && res;
    res = cityVal() && res;
    res = phoneNumberVal() && res;
    res = emailAddressVal() && res;
    res = GenderVal() && res;
    res = answer1Val() && res;
    res = answer2Val() && res;
    res = birthdayVal() && res;
    return res;
}

function userNameVal() {

    var userName = document.getElementById("userName").value;
    var msgBox = document.getElementById("userNameMsg");
    var regSpecial = /^[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]*$/;
    var reg = /[a-zA-Z0-9]/;
    var regSpace = /\s/;

    //לא הוכנס ערך, אורך המחרוזת 0
    if (userName.length == 0) {
        msgBox.innerHTML = "you must enter user name";
        return false;
    }
    //בדיקת רווחים
    if (regSpace.test(userName)) {
        msgBox.innerHTML = "user name can't contain space";
        return false;
    }
    //בדיקה שהשם כולל רק אותיות באנגלית ומספרים, עובר לאורך המחרוזת ובודק שאין סימנים מיוחדים והאותיות באנגלית
    for (var count = 0; count < userName.length; count++) {
        if (!(reg.test(userName[count])) && !(regSpecial.test(userName[count]))) {
            msgBox.innerHTML = "user name can only contain English letters and numbers";
            return false;
        }
    }
    // בדיקה אם התו הראשון הוא אות
    if (!isLetter(userName[0])) {
        msgBox.innerHTML = "User name must start with a letter";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}

function isLetter(ch) {
    //בדיקה אם תו מסוים הוא אות
    if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))
        return true;
    return false;
}

function passwordVal() {

    var pass = document.getElementById("password").value;
    var msgBox = document.getElementById("passMsg");
    var regSpecial = /^[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]*$/;
    var reg = /[a-zA-Z0-9]/;
    var regSpace = /\s/;

    //אורך הסיסמה בין 6 ל12
    if (pass.length < 6 || pass.length > 12) {

        msgBox.innerHTML = "password must contain between 6 to 12 characters";
        return false;
    }
    //ללא רווחים
    if (regSpace.test(pass)) {
        msgBox.innerHTML = "password can't contain space";
        return false;
    }
    //בדיקה שהסיסמה כוללת אותיות באנגלית ומספרים
    for (var count = 0; count < pass.length; count++) {
        if (!(reg.test(pass[count])) && !(regSpecial.test(pass[count]))) {
            msgBox.innerHTML = "password can only contain English letters and numbers";
            return false;
        }
    }
    //שיש תו מיוחד
    var specialChar = /[@!#$%^&*()-+)]/;
    if (!specialChar.test(pass)) {
        msgBox.innerHTML = "password must contain one special char";
        return false;
    }
    //אות גדולה 
    if (!(/[A-Z]/.test(pass))) {
        msgBox.innerHTML = "password must have at least one capital letter";
        return false;
    }
    //מספר
    if (!(/[0-9]/.test(pass))) {
        msgBox.innerHTML = "password must have at least one number";
        return false;
    }
    //בדיקה שהסיסמה לא כוללת 3 תווים ברצף
    for (var count = 0; count < pass.length - 2; count++) {
        if (pass[count] == pass[count + 1] && pass[count] == pass[count + 2]) {
            msgBox.innerHTML = "password cannot contain 3 similar characters in a row";
            return false;
        }
    }

    msgBox.innerHTML =
        "";

    return true;

}

function verifyPasswordVal() {

    var password = document.getElementById("password").value;
    var verifyPass = document.getElementById("verify password").value;
    var msgBox = document.getElementById("verifyPassMsg");

    //בדיקה שהוכנס ערך ושהוא תואם לסיסמה
    if (verifyPass != password || verifyPass.length == 0) {

        msgBox.innerHTML = "you must enter the same password";
        return false;
    }

    msgBox.innerHTML =
        "";

    return true;

}

function firstNameVal() {

    var firstName = document.getElementById("first name").value;
    var msgBox = document.getElementById("firstNameMsg");
    var regSpecial = /^[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]*$/;
    var reg = /[a-zA-Z0-9]/;
    var hebrew;
    var english;
    var regSpace = /\s/;
    //בדיקה שהוכנס ערך
    if (firstName.length == 0) {

        msgBox.innerHTML = "you must enter first name";
        return false;
    }
    //השם יותר מ-2 תווים
    if (firstName.length < 2 ) {

        msgBox.innerHTML = "first name must be at least 2 letters";
        return false;
    }
    for (var count = 0; count < firstName.length; count++) {
        //בדיקה אם האותיות בעברית
        if (!(reg.test(firstName[count])) && !(regSpecial.test(firstName[count])) && !(regSpace.test(firstName[count]))) {
            hebrew = true;
        }
        //בדיקה אם האותיות באנגלית
        if ((reg.test(firstName[count]))) {
            english = true;
        }

    }
    //בדיקה שאין ערבוב
    if (hebrew == true && english == true) {
        msgBox.innerHTML = "you can't mix English and Hebrew";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}

function lastNameVal() {

    var lastName = document.getElementById("last name").value;
    var msgBox = document.getElementById("lastNameMsg");
    var regSpecial = /^[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]*$/;
    var reg = /[a-zA-Z0-9]/;
    var hebrew;
    var english;
    var regSpace = /\s/;

    if (lastName.length == 0) {

        msgBox.innerHTML = "you must enter last name";
        return false;
    }
    if (lastName.length < 2) {

        msgBox.innerHTML = "last name must be at least 2 letters";
        return false;
    }
    for (var count = 0; count < lastName.length; count++) {
        if (!(reg.test(lastName[count])) && !(regSpecial.test(lastName[count])) && !(regSpace.test(lastName[count]))) {
            hebrew = true;
        }
        if ((reg.test(lastName[count]))) {
            english = true;
        }

    }

    if (hebrew == true && english == true) {
        msgBox.innerHTML = "you can't mix English and Hebrew";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}

function birthdayVal() {
    var birthday = document.getElementById("birthday");
    var msgBox = document.getElementById("birthdayMsg");
    //בדיקה שהוכנס ערך
    if (!birthday.value) {
        msgBox.innerHTML = "you must enter a date";
        return false;
    }
    msgBox.innerHTML = "";
    return true;

}

function cityVal() {

    var city = document.getElementById("city").value;
    var msgBox = document.getElementById("cityMsg");

    //בדיקה שהוכנס ערך, שהמחרוזת לא ריקה
    if (city.length == 0) {

        msgBox.innerHTML = "you must enter city";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}

function phoneNumberVal() {

    var phoneNumber = document.getElementById("phone number").value;
    var msgBox = document.getElementById("phoneNumberMsg");
    var reg = /^0{1}(2|3|4|6|8|9|5[2-8]|73)-[1-9]\d{6}$/;

    //בדיקה שהוכנס ערך
    if (phoneNumber.length == 0) {

        msgBox.innerHTML = "you must enter phone number";
        return false;
    }
    //בדיקה שמספר הטלפון חוקי
    if (!reg.test(phoneNumber)) {
        msgBox.innerHTML = "phone number is illegal";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}


function emailAddressVal() {

    var emailAddress = document.getElementById("email address").value;
    var msgBox = document.getElementById("emailAddressMsg");
    var  reg = /^\w+([\.-]?\w+)*@[A-Za-z]+([\.-]?\w+)*(\.\w{2,3})+$/;

    //הכנסת ערך
    if (emailAddress.length == 0) {

        msgBox.innerHTML = "you must enter email address";
        return false;
    }
    //בדיקה שהאימייל חוקי
    if (!reg.test(emailAddress)) {
        msgBox.innerHTML = "invalid email";
        return false;
    }
    //תו ראשון במחרוזת היא אות
    if (!isLetter(emailAddress[0])) {
        msgBox.innerHTML = "email must start with a letter";
        return false;
    }
    msgBox.innerHTML = "";
    return true;
}

function GenderVal() {
    var msgBox = document.getElementById("genderMsg");

    //הפונקציה עוברת על כל האפשרויות ובודקת אם הוכנס ערך
    if (document.getElementById('male').checked) {
        msgBox.innerHTML = "";

        return true;
    }
    else if (document.getElementById('female').checked) {
        msgBox.innerHTML = "";

        return true;
    }
    else if (document.getElementById('other').checked) {
        msgBox.innerHTML = "";

        return true;
    }
    else {
        msgBox.innerHTML = "you must enter your gender";

        return false;
    }
}

//function question1Val() {
//    var question1 = document.getElementById("question1").value;
//    var msgBox = document.getElementById("question1Msg");

//    if (!((document.getElementById("question1").value != "empty" && document.getElementById("answer1").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("answer2").value.length != 0))) {
//        msgBox.innerHTML = "you must enter an answer to at least one question";
//        return false;
//    }

//    msgBox.innerHTML = "";
//    return true;

//}

//function answer1Val() {

//    var answer1 = document.getElementById("answer1").value;
//    var msgBox = document.getElementById("answer1Msg");

//    if (!((document.getElementById("question1").value != "empty" && document.getElementById("answer1").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("answer2").value.length != 0))) {
//        msgBox.innerHTML = "you must enter an answer to at least one question";
//        return false;
//    }

//    msgBox.innerHTML = "";
//    return true;
//}

//function question2Val() {
//    var question2 = document.getElementById("question2").value;
//    var msgBox = document.getElementById("question2Msg");

//    if (!((document.getElementById("question1").value != "empty" && document.getElementById("answer1").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("answer2").value.length != 0))) {
//        msgBox.innerHTML = "you must enter an answer to at least one question";
//        return false;
//    }

//    msgBox.innerHTML = "";
//    return true;

//}


//בדיקה שמילאו לפחות שאלה ותשובה אחת, בודקים אם אחד הערכים ריקים/מלאים והודעה בהתאם
function question1Val() {
    var question = document.getElementById("question1");
    var msgBox = document.getElementById("question1Msg");
    var selectedValue = question.options[question.selectedIndex].value;
    if (!((document.getElementById("question1").value != "empty" && document.getElementById("answer1").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("answer2").value.length != 0))) {
        msgBox.innerHTML = "you must answer at least one question";
        return false;
    }
    msgBox.innerHTML = "";
    return true;

}

function question2Val() {
    var question = document.getElementById("question2");
    var msgBox = document.getElementById("question2Msg");
    var selectedValue = question.options[question.selectedIndex].value;
    if (!((document.getElementById("question1").value != "empty" && document.getElementById("answer1").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("answer2").value.length != 0))) {
        msgBox.innerHTML = "you must answer at least one question"
        return false;
    }
    msgBox.innerHTML = "";
    return true;

}
function answer1Val() {

    var restorepass1ans = document.getElementById("answer1").value;
    var msgBox = document.getElementById("answer1Msg");

    if (!((document.getElementById("question1").value != "empty" && document.getElementById("restorepass1ans").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("restorepass2ans").value.length != 0))) {
        msgBox.innerHTML = "you must answer at least one question";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}

function answer2Val() {

    var restorepass2ans = document.getElementById("answer2").value;
    var msgBox = document.getElementById("answer2Msg");

    if (!((document.getElementById("question1").value != "empty" && document.getElementById("restorepass1ans").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("restorepass2ans").value.length != 0))) {
        msgBox.innerHTML = "you must answer at least one question";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}


//function answer2Val() {

//    var answer2 = document.getElementById("answer2").value;
//    var msgBox = document.getElementById("answer2Msg");

//    if (!((document.getElementById("question1").value != "empty" && document.getElementById("answer1").value.length != 0) || (document.getElementById("question2").value != "empty" && document.getElementById("answer2").value.length != 0))) {
//        msgBox.innerHTML = "you must enter an answer to at least one question";
//        return false;
//    }

//    msgBox.innerHTML = "";
//    return true;
//}