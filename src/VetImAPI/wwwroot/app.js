//Вкладки
const sections = [
    {
        title: "Владельцы",
        url: "/api/owners",
        columns: [["id", "ID"], ["fullName", "ФИО / Организация"], ["phone", "Телефон"], ["address", "Адрес"]]
    },
    {
        title: "Животные",
        url: "/api/animals",
        columns: [["id", "ID"], ["name", "Кличка"], ["species", "Вид"], ["breed", "Порода"],
            ["birthDate", "Дата рождения"], ["sex", "Пол"], ["ownerName", "Владелец"]]
    },
    {
        title: "Вакцины",
        url: "/api/vaccines",
        columns: [["id", "ID"], ["name", "Название"], ["disease", "Болезнь"],
            ["targetSpecies", "Виды"], ["validityDays", "Срок действия, дней"]]
    },
    {
        title: "Прививки",
        url: "/api/vaccinations",
        columns: [["id", "ID"], ["animalName", "Животное"], ["vaccineName", "Вакцина"],
            ["vaccinationDate", "Дата прививки"], ["nextVaccinationDate", "Следующая"], ["note", "Примечание"]]
    },
    {
        title: "Просроченные",
        url: "/api/vaccinations/overdue",
        columns: [["id", "ID"], ["animalName", "Животное"], ["vaccineName", "Вакцина"],
            ["vaccinationDate", "Дата прививки"], ["nextVaccinationDate", "Должна была быть"]]
    }
];

const tabs = document.getElementById("tabs");
const table = document.getElementById("table");
const status = document.getElementById("status");

//Номер последнего запроса
let lastRequest = 0;

//Загрузка данных вкладки
async function showSection(section, button) {
    const requestId = ++lastRequest;

    for (const b of tabs.children) {
        b.classList.toggle("active", b === button);
    }

    status.className = "";
    status.textContent = "Загрузка...";
    table.replaceChildren();

    try {
        const response = await fetch(section.url);
        if (!response.ok) {
            throw new Error("Ошибка сервера: " + response.status);
        }
        const rows = await response.json();
        if (requestId !== lastRequest) {
            return;
        }
        renderTable(section, rows);
        status.textContent = "Записей: " + rows.length;
    } catch (error) {
        if (requestId !== lastRequest) {
            return;
        }
        status.className = "error";
        status.textContent = error.message;
    }
}

//Построение таблицы
function renderTable(section, rows) {
    const head = table.insertRow();
    for (const [, title] of section.columns) {
        const th = document.createElement("th");
        th.textContent = title;
        head.appendChild(th);
    }

    for (const row of rows) {
        const tr = table.insertRow();
        for (const [field] of section.columns) {
            const value = row[field];
            tr.insertCell().textContent = Array.isArray(value) ? value.join(", ") : (value ?? "");
        }
    }
}

//Создание вкладок
for (const section of sections) {
    const button = document.createElement("button");
    button.textContent = section.title;
    button.addEventListener("click", () => showSection(section, button));
    tabs.appendChild(button);
}

showSection(sections[0], tabs.children[0]);
