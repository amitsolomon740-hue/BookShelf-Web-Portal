//הפונקציה הראשית לבדיקת הטופס
function validateLoginForm() {
    var res = true;
    res = userNameVal() && res;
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