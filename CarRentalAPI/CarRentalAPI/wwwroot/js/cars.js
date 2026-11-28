const form = document.getElementById("carForm");
const body = document.getElementById("carsBody");
const $ = (id) => document.getElementById(id);

async function loadCars() {
  try {
    const cars = await api("/cars");
    body.innerHTML = cars.length ? cars.map((c) => `
      <tr>
        <td><img class="thumb" src="${escapeHtml(c.imageUrl)}" alt="" onerror="this.src='/images/car-placeholder.svg'"></td>
        <td>${c.carId}</td>
        <td><strong>${escapeHtml(c.brand)}</strong> ${escapeHtml(c.model)}</td>
        <td>${c.year}</td>
        <td><span class="badge">${money(c.pricePerDay)}</span></td>
        <td class="actions">
          <button class="btn-edit" onclick='editCar(${JSON.stringify(c)})'>Edit</button>
          <button class="btn-delete" onclick="deleteCar(${c.carId})">Delete</button>
        </td>
      </tr>`).join("") : `<tr><td colspan="6" class="empty">No cars yet.</td></tr>`;
  } catch (e) {
    body.innerHTML = `<tr><td colspan="6" class="empty">${escapeHtml(e.message)}</td></tr>`;
  }
}

form.addEventListener("submit", async (e) => {
  e.preventDefault();
  if (!validateForm(form)) return;          // invalid data -> nothing is sent

  const id = $("carId").value;
  const car = {
    brand: $("brand").value,
    model: $("model").value,
    year: Number($("year").value),
    pricePerDay: Number($("price").value),
    imageUrl: $("image").value,
  };
  try {
    if (id) {
      await api(`/cars/${id}`, { method: "PUT", body: JSON.stringify(car) });
      toast(`Car ${id} updated.`);
    } else {
      const created = await api("/cars", { method: "POST", body: JSON.stringify(car) });
      toast(`Car added with ID ${created.carId}.`);
    }
    resetForm();
    loadCars();
  } catch (err) { toast(err.message, false); }
});

function editCar(c) {
  $("carId").value = c.carId;
  $("brand").value = c.brand;
  $("model").value = c.model;
  $("year").value = c.year;
  $("price").value = c.pricePerDay;
  $("image").value = c.imageUrl;
  $("formTitle").textContent = `Edit car #${c.carId}`;
  $("saveBtn").textContent = "Save changes";
  $("cancelBtn").hidden = false;
  window.scrollTo({ top: 0, behavior: "smooth" });
}

async function deleteCar(id) {
  if (!confirm(`Delete car ${id}? All rentals of this car will be deleted too.`)) return;
  try {
    const res = await api(`/cars/${id}`, { method: "DELETE" });
    toast(res.message);
    loadCars();
  } catch (err) { toast(err.message, false); }
}

function resetForm() {
  form.reset();
  $("carId").value = "";
  form.querySelectorAll(".field").forEach((f) => f.classList.remove("invalid"));
  $("formTitle").textContent = "Add a car";
  $("saveBtn").textContent = "Add car";
  $("cancelBtn").hidden = true;
}

$("cancelBtn").addEventListener("click", resetForm);
loadCars();
