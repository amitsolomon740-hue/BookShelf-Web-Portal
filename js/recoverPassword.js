//הפונקציה הראשית לבדיקת הטופס
function validateLoginForm() {
    var res = true;
    res = userNameVal() && res;
    res = question1Val() && res;
    res = question2Val() && res;
    res = answer1Val() && res;
    res = answer2Val() && res;
    res = passwordVal() && res;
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
    if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))
        return true;
    return false;
}

//function question1Val() {
//    var question = document.getElementById("question1");
//    var msgBox = document.getElementById("question1Msg");
//    var selectedValue = question.options[question.selectedIndex].value;
//    if (selectedValue == "select here") {
//        msgBox.innerHTML = "you must pick an answer";
//        return false;
//    }
//    msgBox.innerHTML = "";
//    return true;

//}

//function answer1Val() {

//    var answer1 = document.getElementById("answer1").value;
//    var msgBox = document.getElementById("answer1Msg");

//    if (answer1.length == 0) {

//        msgBox.innerHTML = "you must enter answer";
//        return false;
//    }

//    msgBox.innerHTML = "";
//    return true;
//}

//function question2Val() {
//    var question = document.getElementById("question2");
//    var msgBox = document.getElementById("question2Msg");
//    var selectedValue = question.options[question.selectedIndex].value;
//    if (selectedValue == "select here") {
//        msgBox.innerHTML = "you must pick an answer";
//        return false;
//    }
//    msgBox.innerHTML = "";
//    return true;

//}

//function answer2Val() {

//    var answer2 = document.getElementById("answer2").value;
//    var msgBox = document.getElementById("answer2Msg");

//    if (answer2.length == 0) {

//        msgBox.innerHTML = "you must enter answer";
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

//סיסמה חדשה אותם תנאים כמו בסיסמה הראשונית
function passwordVal() {

    var pass = document.getElementById("newPsw").value;
    var msgBox = document.getElementById("passMsg");
    var regSpecial = /^[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]*$/;
    var reg = /[a-zA-Z0-9]/;
    var regSpace = /\s/;

    if (pass.length < 6 || pass.length > 12) {

        msgBox.innerHTML = "password must contain between 6 to 12 characters";
        return false;
    }
    if (regSpace.test(pass)) {
        msgBox.innerHTML = "password can't contain space";
        return false;
    }
    for (var count = 0; count < pass.length; count++) {
        if (!(reg.test(pass[count])) && !(regSpecial.test(pass[count]))) {
            msgBox.innerHTML = "password can only contain English letters and numbers";
            return false;
        }
    }
    var specialChar = /[@!#$%^&*()-+)]/;
    if (!specialChar.test(pass)) {
        msgBox.innerHTML = "password must contain one special char";
        return false;
    }
    if (!(/[A-Z]/.test(pass))) {
        msgBox.innerHTML = "password must have at least one capital letter";
        return false;
    }
    if (!(/[0-9]/.test(pass))) {
        msgBox.innerHTML = "password must have at least one number";
        return false;
    }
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

