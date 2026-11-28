// Shared helpers used by every page.
// The pages are served by the API itself, so relative URLs work ("/api/cars").
const API = "/api";

async function api(path, options = {}) {
  const res = await fetch(API + path, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });
  const text = await res.text();
  const data = text ? JSON.parse(text) : null;
  if (!res.ok) {
    // ASP.NET validation errors come as { errors: { Field: ["msg"] } }
    const msg = data?.message
      || (data?.errors ? Object.values(data.errors).flat().join(" ") : null)
      || `Request failed (${res.status})`;
    throw new Error(msg);
  }
  return data;
}

function toast(message, ok = true) {
  let el = document.getElementById("toast");
  if (!el) { el = document.createElement("div"); el.id = "toast"; document.body.appendChild(el); }
  el.textContent = message;
  el.className = "show " + (ok ? "ok" : "fail");
  clearTimeout(el._t);
  el._t = setTimeout(() => (el.className = ""), 3500);
}

/**
 * Validates every input/select in the form using the HTML rules
 * (required, pattern, min, max). If something is wrong the error
 * message is shown under the field and the form is NOT submitted.
 */
function validateForm(form) {
  let valid = true;
  form.querySelectorAll("input, select").forEach((input) => {
    const field = input.closest(".field");
    if (!field) return;
    input.value = input.type === "text" || input.type === "email" ? input.value.trim() : input.value;
    const ok = input.checkValidity();
    field.classList.toggle("invalid", !ok);
    const err = field.querySelector(".error");
    if (err) err.textContent = input.value === "" ? "This field is required." : (input.dataset.error || input.validationMessage);
    if (!ok) valid = false;
  });
  return valid;
}

// Remove the red error as soon as the user fixes the field
document.addEventListener("input", (e) => {
  const field = e.target.closest?.(".field");
  if (field && e.target.checkValidity()) field.classList.remove("invalid");
});

function escapeHtml(value) {
  return String(value).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

const money = (n) => "$" + Number(n).toFixed(2);
const day = (d) => String(d).slice(0, 10);
