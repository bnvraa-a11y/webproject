const form = document.getElementById("rentalForm");
const body = document.getElementById("rentalsBody");
const $ = (id) => document.getElementById(id);
let cars = [];

async function loadOptions() {
  const [carList, customers] = await Promise.all([api("/cars"), api("/customers")]);
  cars = carList;
  $("carSelect").innerHTML = `<option value="">— choose a car —</option>` + cars.map((c) =>
    `<option value="${c.carId}">${escapeHtml(c.brand)} ${escapeHtml(c.model)} (${money(c.pricePerDay)}/day)</option>`).join("");
  $("customerSelect").innerHTML = `<option value="">— choose a customer —</option>` + customers.map((c) =>
    `<option value="${c.customerId}">${escapeHtml(c.fullName)}</option>`).join("");
}

async function loadRentals() {
  try {
    const list = await api("/rentals");
    body.innerHTML = list.length ? list.map((r) => `
      <tr>
        <td>${r.rentalId}</td>
        <td><strong>${escapeHtml(r.customerName)}</strong></td>
        <td>${escapeHtml(r.carName)}</td>
        <td>${day(r.startDate)}</td>
        <td>${day(r.endDate)}</td>
        <td>${r.days}</td>
        <td><span class="badge">${money(r.totalPrice)}</span></td>
        <td class="actions">
          <button class="btn-edit" onclick='editRental(${JSON.stringify(r)})'>Edit</button>
          <button class="btn-delete" onclick="deleteRental(${r.rentalId})">Delete</button>
        </td>
      </tr>`).join("") : `<tr><td colspan="8" class="empty">No rentals yet.</td></tr>`;
  } catch (e) {
    body.innerHTML = `<tr><td colspan="8" class="empty">${escapeHtml(e.message)}</td></tr>`;
  }
}

// Live total = days x price per day
function updatePreview() {
  const car = cars.find((c) => c.carId == $("carSelect").value);
  const start = new Date($("startDate").value), end = new Date($("endDate").value);
  const days = Math.round((end - start) / 86400000);
  $("preview").textContent = car && days > 0
    ? `Total: ${days} day(s) × ${money(car.pricePerDay)} = ${money(days * car.pricePerDay)}`
    : "Total: —";
}

// End date must be after start date
function checkDates() {
  const end = $("endDate");
  end.min = $("startDate").value
    ? new Date(new Date($("startDate").value).getTime() + 86400000).toISOString().slice(0, 10)
    : "";
}

["carSelect", "startDate", "endDate"].forEach((id) =>
  $(id).addEventListener("change", () => { checkDates(); updatePreview(); }));

form.addEventListener("submit", async (e) => {
  e.preventDefault();
  checkDates();
  if (!validateForm(form)) return;

  const id = $("rentalId").value;
  const rental = {
    carId: Number($("carSelect").value),
    customerId: Number($("customerSelect").value),
    startDate: $("startDate").value,
    endDate: $("endDate").value,
  };
  try {
    if (id) {
      const res = await api(`/rentals/${id}`, { method: "PUT", body: JSON.stringify(rental) });
      toast(`Rental ${id} updated. Total ${money(res.totalPrice)}.`);
    } else {
      const res = await api("/rentals", { method: "POST", body: JSON.stringify(rental) });
      toast(`Rental ${res.rentalId} created. Total ${money(res.totalPrice)}.`);
    }
    resetForm();
    loadRentals();
  } catch (err) { toast(err.message, false); }
});

function editRental(r) {
  $("rentalId").value = r.rentalId;
  $("customerSelect").value = r.customerId;
  $("carSelect").value = r.carId;
  $("startDate").value = day(r.startDate);
  $("endDate").value = day(r.endDate);
  checkDates(); updatePreview();
  $("formTitle").textContent = `Edit rental #${r.rentalId}`;
  $("saveBtn").textContent = "Save changes";
  $("cancelBtn").hidden = false;
  window.scrollTo({ top: 0, behavior: "smooth" });
}

async function deleteRental(id) {
  if (!confirm(`Delete rental ${id}?`)) return;
  try {
    const res = await api(`/rentals/${id}`, { method: "DELETE" });
    toast(res.message);
    loadRentals();
  } catch (err) { toast(err.message, false); }
}

function resetForm() {
  form.reset();
  $("rentalId").value = "";
  form.querySelectorAll(".field").forEach((f) => f.classList.remove("invalid"));
  $("formTitle").textContent = "New rental";
  $("saveBtn").textContent = "Create rental";
  $("cancelBtn").hidden = true;
  updatePreview();
}

$("cancelBtn").addEventListener("click", resetForm);
loadOptions().catch((e) => toast(e.message, false));
loadRentals();
