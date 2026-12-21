const API = '/קוסמטיקה';

const els = {
  message: document.getElementById('message'),
  form: document.getElementById('productForm'),
  formTitle: document.getElementById('formTitle'),
  submitBtn: document.getElementById('submitBtn'),
  cancelBtn: document.getElementById('cancelBtn'),
  editId: document.getElementById('editId'),
  name: document.getElementById('name'),
  price: document.getElementById('price'),
  searchForm: document.getElementById('searchForm'),
  searchId: document.getElementById('searchId'),
  searchResult: document.getElementById('searchResult'),
  productsBody: document.getElementById('productsBody'),
  emptyState: document.getElementById('emptyState'),
  count: document.getElementById('count'),
  refreshBtn: document.getElementById('refreshBtn'),
};

const currency = new Intl.NumberFormat('he-IL', {
  style: 'currency',
  currency: 'ILS',
});

function showMessage(text, kind) {
  els.message.textContent = text;
  els.message.className = 'message show ' + (kind === 'ok' ? 'ok' : 'err');
  clearTimeout(showMessage._timer);
  showMessage._timer = setTimeout(() => {
    els.message.className = 'message';
  }, 4000);
}

function escapeHtml(value) {
  return String(value ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

// עטיפה לכל קריאת רשת – מטפלת בשגיאות, בפורמט התשובה ובתשובות ריקות (204)
async function api(path, options = {}) {
  const token = localStorage.getItem('token');
  const res = await fetch(API + path, {
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    ...options,
  });

  if (res.status === 401) {
    localStorage.removeItem('token');
    window.location.href = '/login.html';
    throw new Error('יש להתחבר מחדש.');
  }

  if (res.status === 204) return null;

  if (!res.ok) {
    let detail = `שגיאה ${res.status}`;
    try {
      const body = await res.json();
      if (body && body.message) detail = body.message;
    } catch { /* תשובה ללא JSON */ }
    throw new Error(detail);
  }

  return res.json();
}

async function loadProducts() {
  try {
    render(await api(''));
  } catch (err) {
    showMessage('טעינת המוצרים נכשלה: ' + err.message, 'err');
  }
}

function render(products) {
  els.productsBody.innerHTML = products
    .map(p => `
      <tr>
        <td data-label="מזהה"><span class="id-chip">${p['מזהה']}</span></td>
        <td data-label="שם מוצר">${escapeHtml(p['שם מוצר'])}</td>
        <td data-label="מחיר" class="price-cell">${currency.format(p['מחיר'])}</td>
        <td class="actions" data-label="פעולות">
          <button type="button" class="secondary small" data-action="edit" data-id="${p['מזהה']}">עריכה</button>
          <button type="button" class="danger small" data-action="delete" data-id="${p['מזהה']}">מחיקה</button>
        </td>
      </tr>`)
    .join('');

  els.count.textContent = `(${products.length})`;
  els.emptyState.classList.toggle('hidden', products.length > 0);
}

function resetForm() {
  els.form.reset();
  els.editId.value = '';
  els.formTitle.textContent = 'הוספת מוצר חדש';
  els.submitBtn.textContent = 'הוסף';
  els.cancelBtn.classList.add('hidden');
}

function startEdit(product) {
  els.editId.value = product['מזהה'];
  els.name.value = product['שם מוצר'];
  els.price.value = product['מחיר'];
  els.formTitle.textContent = `עריכת מוצר #${product['מזהה']}`;
  els.submitBtn.textContent = 'שמור שינויים';
  els.cancelBtn.classList.remove('hidden');
  els.name.focus();
}

els.form.addEventListener('submit', async e => {
  e.preventDefault();
  const body = {
    'שם מוצר': els.name.value.trim(),
    'מחיר': parseFloat(els.price.value),
  };
  const id = els.editId.value;

  try {
    if (id) {
      await api(`/מוצר/${id}`, { method: 'PUT', body: JSON.stringify(body) });
      showMessage('המוצר עודכן ונשמר בקובץ.', 'ok');
    } else {
      await api('', { method: 'POST', body: JSON.stringify(body) });
      showMessage('המוצר נוסף ונשמר בקובץ.', 'ok');
    }
    resetForm();
    await loadProducts();
  } catch (err) {
    showMessage(err.message, 'err');
  }
});

els.cancelBtn.addEventListener('click', resetForm);
els.refreshBtn.addEventListener('click', loadProducts);

els.productsBody.addEventListener('click', async e => {
  const btn = e.target.closest('[data-action]');
  if (!btn) return;
  const id = btn.dataset.id;

  if (btn.dataset.action === 'edit') {
    try {
      startEdit(await api(`/מוצר/${id}`));
    } catch (err) {
      showMessage('טעינת המוצר נכשלה: ' + err.message, 'err');
    }
    return;
  }

  if (!confirm(`למחוק את המוצר מספר ${id}?`)) return;
  try {
    await api(`/מוצר/${id}`, { method: 'DELETE' });
    showMessage('המוצר נמחק ונשמר בקובץ.', 'ok');
    resetForm();
    els.searchResult.classList.add('hidden');
    await loadProducts();
  } catch (err) {
    showMessage('המחיקה נכשלה: ' + err.message, 'err');
  }
});

els.searchForm.addEventListener('submit', async e => {
  e.preventDefault();
  const id = els.searchId.value;
  els.searchResult.classList.remove('hidden');
  try {
    const p = await api(`/מוצר/${id}`);
    els.searchResult.innerHTML =
      `נמצא: <strong>${escapeHtml(p['שם מוצר'])}</strong> — ${currency.format(p['מחיר'])}`;
  } catch (err) {
    els.searchResult.textContent = err.message === 'שגיאה 404'
      ? 'לא נמצא מוצר עם המזהה הזה.'
      : 'החיפוש נכשל: ' + err.message;
  }
});

const logoutBtn = document.getElementById('logoutBtn');
if (logoutBtn) {
  logoutBtn.addEventListener('click', () => {
    localStorage.removeItem('token');
    window.location.href = '/login.html';
  });
}

loadProducts();
