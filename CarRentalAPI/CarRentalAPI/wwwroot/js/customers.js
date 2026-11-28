const form = document.getElementById("customerForm");
const body = document.getElementById("customersBody");
const $ = (id) => document.getElementById(id);

async function loadCustomers() {
  try {
    const list = await api("/customers");
    body.innerHTML = list.length ? list.map((c) => `
      <tr>
        <td>${c.customerId}</td>
        <td><strong>${escapeHtml(c.fullName)}</strong></td>
        <td>${escapeHtml(c.phone)}</td>
        <td>${escapeHtml(c.email)}</td>
        <td class="actions">
          <button class="btn-edit" onclick='editCustomer(${JSON.stringify(c)})'>Edit</button>
          <button class="btn-delete" onclick="deleteCustomer(${c.customerId})">Delete</button>
        </td>
      </tr>`).join("") : `<tr><td colspan="5" class="empty">No customers yet.</td></tr>`;
  } catch (e) {
    body.innerHTML = `<tr><td colspan="5" class="empty">${escapeHtml(e.message)}</td></tr>`;
  }
}

form.addEventListener("submit", async (e) => {
  e.preventDefault();
  if (!validateForm(form)) return;          // e.g. name "12345" -> form is NOT submitted

  const id = $("customerId").value;
  const customer = { fullName: $("fullName").value, phone: $("phone").value, email: $("email").value };
  try {
    if (id) {
      await api(`/customers/${id}`, { method: "PUT", body: JSON.stringify(customer) });
      toast(`Customer ${id} updated.`);
    } else {
      const created = await api("/customers", { method: "POST", body: JSON.stringify(customer) });
      toast(`Customer added with ID ${created.customerId}.`);
    }
    resetForm();
    loadCustomers();
  } catch (err) { toast(err.message, false); }
});

function editCustomer(c) {
  $("customerId").value = c.customerId;
  $("fullName").value = c.fullName;
  $("phone").value = c.phone;
  $("email").value = c.email;
  $("formTitle").textContent = `Edit customer #${c.customerId}`;
  $("saveBtn").textContent = "Save changes";
  $("cancelBtn").hidden = false;
  window.scrollTo({ top: 0, behavior: "smooth" });
}

async function deleteCustomer(id) {
  if (!confirm(`Delete customer ${id}? All rentals of this customer will be deleted too.`)) return;
  try {
    const res = await api(`/customers/${id}`, { method: "DELETE" });
    toast(res.message);
    loadCustomers();
  } catch (err) { toast(err.message, false); }
}

function resetForm() {
  form.reset();
  $("customerId").value = "";
  form.querySelectorAll(".field").forEach((f) => f.classList.remove("invalid"));
  $("formTitle").textContent = "Add a customer";
  $("saveBtn").textContent = "Add customer";
  $("cancelBtn").hidden = true;
}

$("cancelBtn").addEventListener("click", resetForm);
loadCustomers();
