const $ = (id) => document.getElementById(id);
const q = (text) => (text.trim() ? "?search=" + encodeURIComponent(text.trim()) : "");
const none = (cols) => `<tr><td colspan="${cols}" class="empty">No results.</td></tr>`;

async function searchCars() {
  try {
    const list = await api("/cars" + q($("carQuery").value));
    $("carResults").innerHTML = list.length ? list.map((c) => `
      <tr><td>${c.carId}</td><td>${escapeHtml(c.brand)}</td><td>${escapeHtml(c.model)}</td>
          <td>${c.year}</td><td>${money(c.pricePerDay)}</td></tr>`).join("") : none(5);
  } catch (e) { toast(e.message, false); }
}

async function searchCustomers() {
  try {
    const list = await api("/customers" + q($("customerQuery").value));
    $("customerResults").innerHTML = list.length ? list.map((c) => `
      <tr><td>${c.customerId}</td><td>${escapeHtml(c.fullName)}</td>
          <td>${escapeHtml(c.phone)}</td><td>${escapeHtml(c.email)}</td></tr>`).join("") : none(4);
  } catch (e) { toast(e.message, false); }
}

async function searchRentals() {
  try {
    const list = await api("/rentals" + q($("rentalQuery").value));
    $("rentalResults").innerHTML = list.length ? list.map((r) => `
      <tr><td>${r.rentalId}</td><td>${escapeHtml(r.customerName)}</td><td>${escapeHtml(r.phone)}</td>
          <td>${escapeHtml(r.carName)}</td><td>${day(r.startDate)}</td><td>${day(r.endDate)}</td>
          <td>${r.days}</td><td><span class="badge">${money(r.totalPrice)}</span></td></tr>`).join("") : none(8);
  } catch (e) { toast(e.message, false); }
}

const on = (formId, fn) => $(formId).addEventListener("submit", (e) => { e.preventDefault(); fn(); });
on("carSearch", searchCars);
on("customerSearch", searchCustomers);
on("rentalSearch", searchRentals);

searchCars(); searchCustomers(); searchRentals();
