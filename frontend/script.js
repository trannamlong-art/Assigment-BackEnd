const API_URL = "http://localhost:5147/api/game";

function loadPlayers() {
    fetch(API_URL + "/players")
        .then(res => res.json())
        .then(data => {
            document.getElementById("result").textContent =
                JSON.stringify(data, null, 2);
        });
}

function loadResources() {
    fetch(API_URL + "/resources")
        .then(res => res.json())
        .then(data => {
            document.getElementById("result").textContent =
                JSON.stringify(data, null, 2);
        });
}
