const LOGIN_API = '/Login';

const els = {
  form: document.getElementById('loginForm'),
  username: document.getElementById('username'),
  password: document.getElementById('password'),
  loginBtn: document.getElementById('loginBtn'),
  message: document.getElementById('message'),
};

function showMessage(text, kind) {
  els.message.textContent = text;
  els.message.className = 'message show ' + (kind === 'ok' ? 'ok' : 'err');
  clearTimeout(showMessage._timer);
  showMessage._timer = setTimeout(() => {
    els.message.className = 'message';
  }, 4000);
}

els.form.addEventListener('submit', async e => {
  e.preventDefault();

  const username = els.username.value.trim();
  const password = els.password.value;

  els.loginBtn.disabled = true;
  try {
    const res = await fetch(LOGIN_API, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
      body: JSON.stringify({ UserId: 0, name: username, password }),
    });

    if (!res.ok) {
      showMessage('שם משתמש או סיסמה שגויים.', 'err');
      return;
    }

    const token = (await res.text()).trim().replace(/^"|"$/g, '');
    localStorage.setItem('token', token);
    window.location.href = '/index.html';
  } catch (err) {
    showMessage('ההתחברות נכשלה: ' + err.message, 'err');
  } finally {
    els.loginBtn.disabled = false;
  }
});
