token = null;
userInfo = null;

function redirectToReglog() {
    const userChoice = confirm("Вы не авторизованы. Перейтин на страницу регистрации/входа?");
    if (userChoice) {
        window.location.href = "/reglog";
    }
}

function redirectToProfile() {
    const userChoice = confirm("Вы авторизованы. Перейтин на страницу профиля?");
    if (userChoice) {
        window.location.href = "/profile";
    }
}

//async function getUserInfo()
//{
//    token = localStorage.getItem('jwtToken');

//    const resp = await fetch("/api/auth/getprofileinfo",
//        {
//            method: "GET",
//            headers: { "Authorization": `Bearer ${token}` }
//        });

//    if (resp.ok) {
//        var respJson = await resp.json();
//        var id = respJson.id;
//        var login = respJson.login;
//        var role = respJson.role;

//        userInfo = { id: id, login: login, role: role };
//        return userInfo;
//    }
//    return null;
//}

async function getUserInfo() {
    try {
        const token = localStorage.getItem('jwtToken');

        if (!token) {
            console.log("Токен не найден. Пользователь не авторизован.");
            return null;
        }

        const resp = await fetch("/api/auth/getprofileinfo", {
            method: "GET",
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (!resp.ok) {
            console.log("Ошибка авторизации: ", resp.status);
            return null;
        }

        const respJson = await resp.json();
        const userInfo = {
            id: respJson.id,
            login: respJson.login,
            role: respJson.role,
            token: token
        };

        return userInfo;

    } catch (error) {
        console.error("Ошибка при получении данных пользователя:", error);
        return null;
    }
}