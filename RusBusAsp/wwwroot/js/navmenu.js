function printNavmenu()
{
    var navmenu = document.getElementById("navmenu");

    var navmenuStr =
        "<a href=\"index\">Главная</a> " +
        "<a href=\"reglog\">Регистрация / Вход</a> " +
        "<a href=\"profile\">Профиль</a>";

    var navmenuStrUnlogged =
        "<a href=\"index\">Главная</a> " +
        "<a href=\"reglog\">Регистрация / Профиль</a>";

    var navmenuStrLogged =
        "<a href=\"index\">Главная</a> " +
        "<a href=\"profile\">Профиль</a>";

    if (userInfo == null) {
        navmenu.innerHTML = navmenuStrUnlogged;
    } else {
        navmenu.innerHTML = navmenuStrLogged;
    }
}