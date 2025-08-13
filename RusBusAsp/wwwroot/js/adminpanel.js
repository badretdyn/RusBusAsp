var userInfo = null;

async function onload() {
    userInfo = await getUserInfo();
    if (userInfo != null) {
        const resp = await fetch("api/admin/adminstatus",
            {
                method: "GET",
                headers: { "Authorization": `Bearer ${userInfo.token}` }
            });

        if (resp.ok) {
            console.log("user login: " + JSON.stringify(userInfo));
        }
        else { window.location.href = "/"; return; }
    }
    else {
        redirectToReglog();
    }
    printNavmenu();
}
onload();

// user
async function getUsers() {
    const resp = await fetch("/api/users",
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function getUser(id) {
    const resp = await fetch(`/api/users/${id}`,
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function editUser(id, login, password) {
    const resp = await fetch('/api/users/edit',
        {
            method: 'PUT',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                id: id,
                login: login,
                password: password
            })
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}
async function addUser(login, password) {
    const resp = await fetch(`/api/users/add`,
        {
            method: "POST",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                login: login,
                password: password
            })
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function deleteUser(id) {
    const resp = await fetch(`/api/users/delete/${id}`,
        {
            method: 'DELETE',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            }
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}

async function getUsersBtn() {
    var users = await getUsers();
    if (users != null) {
        var userList = document.getElementById("userList");
        var usersStr = "";
        for (var i = 0; i < users.length; i++) {
            usersStr += `<option value=${JSON.stringify(users[i])}>${users[i].id} ${users[i].login} ${users[i].role}</option>`;
        }
        userList.innerHTML = usersStr;
        return;
    }
    console.log("you oshibka");
}
document.getElementById("getUsersBtn").addEventListener("click", getUsersBtn);
async function changeUserBtn() {
    //var userSelect = document.getElementById("userList");
    //var selected = JSON.parse(userSelect[userSelect.selectedIndex].value);
    //var user = await getUser(selected.id)

    var userId = document.getElementById("userIdTBox").value;
    var userLog = document.getElementById("userLogTBox").value;
    var userPw = document.getElementById("userPwTBox").value;

    if (userId == "" || userLog == "" || userPw == "") { }
    else await editUser(userId, userLog, userPw);
}
document.getElementById("changeUserBtn").addEventListener("click", changeUserBtn);
async function getUserDataBtn() {
    var userSelect = document.getElementById("userList");
    var selected = JSON.parse(userSelect[userSelect.selectedIndex].value);
    var user = await getUser(selected.id)
    document.getElementById("userIdTBox").value = user.id;
    document.getElementById("userLogTBox").value = user.login;
}
document.getElementById("getUserDataBtn").addEventListener("click", getUserDataBtn);
async function addUserBtn() {
    var userLog = document.getElementById("userLogTBox").value;
    var userPw = document.getElementById("userPwTBox").value;

    if (userLog == "" || userPw == "") { }
    else await addUser(userLog, userPw);
}
document.getElementById("addUserBtn").addEventListener("click", addUserBtn);
async function deleteUserBtn() {
    var userId = document.getElementById("userIdTBox").value;

    if (userId == "") { }
    else await deleteUser(userId);
}
document.getElementById("deleteUserBtn").addEventListener("click", deleteUserBtn);

// bus
async function getBuses() {
    const resp = await fetch("/api/buses",
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function getBus(id) {
    const resp = await fetch(`/api/buses/${id}`,
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function editBus(id, number, seats) {
    const resp = await fetch('/api/buses/edit',
        {
            method: 'PUT',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                id: id,
                number: number,
                seats: seats
            })
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}
async function addBus(number, seats) {
    const resp = await fetch(`/api/buses/add`,
        {
            method: "POST",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                number: number,
                seats: seats
            })
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function deleteBus(id) {
    const resp = await fetch(`/api/buses/delete/${id}`,
        {
            method: 'DELETE',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            }
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}

async function getBusesBtn() {
    var buses = await getBuses();
    if (buses != null) {
        var busList = document.getElementById("busList");
        var busesStr = "";
        for (var i = 0; i < buses.length; i++) {
            busesStr += `<option value=${JSON.stringify(buses[i])}>${buses[i].id} ${buses[i].number} ${buses[i].seats}</option>`;
        }
        busList.innerHTML = busesStr;
        return;
    }
    console.log("you oshibka");
}
document.getElementById("getBusesBtn").addEventListener("click", getBusesBtn);
async function changeBusBtn() {
    var busId = document.getElementById("busIdTBox").value;
    var busNumber = document.getElementById("busNumberTBox").value;
    var busSeats = document.getElementById("busSeatsTBox").value;

    if (busId == "" || busNumber == "" || busSeats == "") { }
    else await editBus(busId, busNumber, busSeats);
}
document.getElementById("changeBusBtn").addEventListener("click", changeBusBtn);
async function getBusDataBtn() {
    var busSelect = document.getElementById("busList");
    var selected = JSON.parse(busSelect[busSelect.selectedIndex].value);
    var bus = await getBus(selected.id)
    document.getElementById("busIdTBox").value = bus.id;
    document.getElementById("busNumberTBox").value = bus.number;
    document.getElementById("busSeatsTBox").value = bus.seats;
}
document.getElementById("getBusDataBtn").addEventListener("click", getBusDataBtn);
async function addBusBtn() {
    var busNumber = document.getElementById("busNumberTBox").value;
    var busSeats = document.getElementById("busSeatsTBox").value;

    if (busNumber == "" || busSeats == "") { }
    else await addBus(busNumber, busSeats);
}
document.getElementById("addBusBtn").addEventListener("click", addBusBtn);
async function deleteBusBtn() {
    var busId = document.getElementById("busIdTBox").value;

    if (busId == "") { }
    else await deleteBus(busId);
}
document.getElementById("deleteBusBtn").addEventListener("click", deleteBusBtn);

// city
async function getCities() {
    const resp = await fetch("/api/cities",
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function getCity(id) {
    const resp = await fetch(`/api/cities/${id}`,
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function editCity(id, name) {
    const resp = await fetch('/api/cities/edit',
        {
            method: 'PUT',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                id: id,
                name: name,
            })
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}
async function addCity(name) {
    const resp = await fetch(`/api/cities/add`,
        {
            method: "POST",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                name: name,
            })
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function deleteCity(id) {
    const resp = await fetch(`/api/cities/delete/${id}`,
        {
            method: 'DELETE',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            }
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}

async function getCitiesBtn() {
    var cities = await getCities();
    if (cities != null) {
        var cityList = document.getElementById("cityList");
        var citiesStr = "";
        for (var i = 0; i < cities.length; i++) {
            citiesStr += `<option value=${JSON.stringify(cities[i])}>${cities[i].id} ${cities[i].name}</option>`;
        }
        cityList.innerHTML = citiesStr;
        return;
    }
    console.log("you oshibka");
}
document.getElementById("getCitiesBtn").addEventListener("click", getCitiesBtn);
async function changeCityBtn() {
    var cityId = document.getElementById("cityIdTBox").value;
    var cityName = document.getElementById("cityNameTBox").value;

    if (cityId == "" || cityName == "") { }
    else await editCity(cityId, cityName);
}
document.getElementById("changeCityBtn").addEventListener("click", changeCityBtn);
async function getCityDataBtn() {
    var citySelect = document.getElementById("cityList");
    var selected = JSON.parse(citySelect[citySelect.selectedIndex].value);
    var city = await getCity(selected.id)
    document.getElementById("cityIdTBox").value = city.id;
    document.getElementById("cityNameTBox").value = city.name;
}
document.getElementById("getCityDataBtn").addEventListener("click", getCityDataBtn);
async function addCityBtn() {
    var cityName = document.getElementById("cityNameTBox").value;

    if (cityName == "") { }
    else await addCity(cityName);
}
document.getElementById("addCityBtn").addEventListener("click", addCityBtn);
async function deleteCityBtn() {
    var cityId = document.getElementById("cityIdTBox").value;

    if (cityId == "") { }
    else await deleteCity(cityId);
}
document.getElementById("deleteCityBtn").addEventListener("click", deleteCityBtn);

// trip
async function getTrips() {
    const resp = await fetch("/api/trips",
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function getTrip(id) {
    const resp = await fetch(`/api/trips/${id}`,
        {
            method: "GET",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
            }
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function editTrip(id, busId, startId, endId, date) {
    const resp = await fetch('/api/trips/edit',
        {
            method: 'PUT',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                id: id,
                busId: busId,
                startId: startId,
                endId: endId,
                date: date
            })
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}
async function addTrip(busId, startId, endId, date) {
    const resp = await fetch(`/api/trips/add`,
        {
            method: "POST",
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                busId: busId,
                startId: startId,
                endId: endId,
                date: date
            })
        });

    if (resp.ok) {
        const respJson = await resp.json();
        return respJson;
    }

    return null;
}
async function deleteTrip(id) {
    const resp = await fetch(`/api/trips/delete/${id}`,
        {
            method: 'DELETE',
            headers:
            {
                "Authorization": `Bearer ${userInfo.token}`,
                "Content-Type": "application/json",
            }
        });

    if (resp.ok) {
        const result = await response.json();
        console.log("Success:", result);
    }
}

async function getTripsBtn() {
    var trips = await getTrips();
    var buses = await getBuses();
    var cities = await getCities();

    if (trips == null || buses == null || cities == null) { console.log("you oshibka"); return; }

    var tripList = document.getElementById("tripList");
    var tripsStr = "";
    for (var i = 0; i < trips.length; i++) {
        var bus = await getBus(trips[i].busId);
        var start = await getCity(trips[i].startId);
        var end = await getCity(trips[i].endId);
        tripsStr += `<option value=${JSON.stringify(trips[i])}>${trips[i].id} ${bus.number} ${start.name} ${end.name} ${trips[i].date}</option>`;
    }
    tripList.innerHTML = tripsStr;

    var busList = document.getElementById("tripBusList");
    var busesStr = "";
    for (var i = 0; i < buses.length; i++) {
        busesStr += `<option value=${JSON.stringify(buses[i])}>${buses[i].id} ${buses[i].number} ${buses[i].seats}</option>`;
    }
    busList.innerHTML = busesStr;

    var startList = document.getElementById("tripStartList");
    var endList = document.getElementById("tripEndList");
    var citiesStr = "";
    for (var i = 0; i < cities.length; i++) {
        citiesStr += `<option value=${JSON.stringify(cities[i])}>${cities[i].id} ${cities[i].name}</option>`;
    }
    startList.innerHTML = citiesStr;
    endList.innerHTML = citiesStr;
}
document.getElementById("getTripsBtn").addEventListener("click", getTripsBtn);
async function addTripBtn() {
    var tripBusSelect = document.getElementById("tripBusList");
    var selectedBus = JSON.parse(tripBusSelect[tripBusSelect.selectedIndex].value);
    var busId = selectedBus.id;

    var tripStartSelect = document.getElementById("tripStartList");
    var selectedStart = JSON.parse(tripStartSelect[tripStartSelect.selectedIndex].value);
    var startId = selectedStart.id;

    var tripEndSelect = document.getElementById("tripEndList");
    var selectedEnd = JSON.parse(tripEndSelect[tripEndSelect.selectedIndex].value);
    var endId = selectedEnd.id;

    var tripDate = document.getElementById("tripDate").value;

    if (busId == null || startId == null || endId == null || tripDate == null) { }
    else {
        alert(`busId: ${busId}\nstartId: ${startId}\nendId: ${endId}\ndate: ${tripDate}`);
        await addTrip(busId, startId, endId, tripDate);
    }
}
document.getElementById("addTripBtn").addEventListener("click", addTripBtn);
async function getTripDataBtn() {
    var tripSelect = document.getElementById("tripList");
    var selected = JSON.parse(tripSelect[tripSelect.selectedIndex].value);
    var trip = await getTrip(selected.id);
    document.getElementById("tripIdTBox").value = trip.id;
}
document.getElementById("getTripDataBtn").addEventListener("click", getTripDataBtn);
async function deleteTripBtn() {
    var tripId = document.getElementById("tripIdTBox").value;

    if (tripId == "") { }
    else await deleteTrip(tripId);
}
document.getElementById("deleteTripBtn").addEventListener("click", deleteTripBtn);
async function changeTripBtn() {
    var tripId = document.getElementById("tripIdTBox").value;

    var tripBusSelect = document.getElementById("tripBusList");
    var selectedBus = JSON.parse(tripBusSelect[tripBusSelect.selectedIndex].value);
    var busId = selectedBus.id;

    var tripStartSelect = document.getElementById("tripStartList");
    var selectedStart = JSON.parse(tripStartSelect[tripStartSelect.selectedIndex].value);
    var startId = selectedStart.id;

    var tripEndSelect = document.getElementById("tripEndList");
    var selectedEnd = JSON.parse(tripEndSelect[tripEndSelect.selectedIndex].value);
    var endId = selectedEnd.id;

    var tripDate = document.getElementById("tripDate").value;

    if (tripId == null || busId == null || startId == null || endId == null || tripDate == null) { }
    else {
        alert(`busId: ${busId}\nstartId: ${startId}\nendId: ${endId}\ndate: ${tripDate}`);
        await editTrip(tripId, busId, startId, endId, tripDate);
    }
}
document.getElementById("changeTripBtn").addEventListener("click", changeTripBtn);