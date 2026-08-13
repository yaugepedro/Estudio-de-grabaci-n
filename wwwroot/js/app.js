const token = localStorage.getItem('token');
const usuario = JSON.parse(localStorage.getItem('usuario') || 'null');

if (!token || !usuario) {
    window.location.href = 'login.html';
}

document.getElementById('userLabel').textContent = `${usuario.nombreUsuario} (${['Administrador','Recepcionista'][usuario.rol]})`;

function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('usuario');
    window.location.href = 'login.html';
}

function showToast(message, type = 'success') {
    const container = document.getElementById('toastContainer');
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    const icon = type === 'success' ? '✅' : type === 'error' ? '⚠️' : 'ℹ️';
    toast.innerHTML = `<span>${icon}</span><span>${message}</span>`;
    container.appendChild(toast);

    setTimeout(() => {
        toast.classList.add('hide');
        setTimeout(() => toast.remove(), 200);
    }, 3000);
}

async function apiFetch(url, options = {}) {
    options.headers = {
        ...(options.headers || {}),
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
    };
    const res = await fetch(url, options);
    if (res.status === 401) {
        logout();
        throw new Error('Sesión expirada');
    }
    return res;
}

const ENUMS = {
    TipoSala: ['Grabación Vocal', 'Grabación Banda', 'Mezcla/Masterización', 'Ensayo'],
    Especialidad: ['Mezcla', 'Masterización', 'Grabación en Vivo', 'Producción Musical'],
    EstadoSesion: ['Reservada', 'Confirmada', 'En Curso', 'Completada', 'Cancelada', 'Reprogramada']
};

const CONFIG = {
    clientes: {
        api: '/api/clientes',
        idField: 'clienteId',
        title: 'Cliente',
        columns: [
            { field: 'nombre', label: 'Nombre' },
            { field: 'nombreArtistico', label: 'Nombre Artístico' },
            { field: 'email', label: 'Email' },
            { field: 'telefono', label: 'Teléfono' },
            { field: 'generoMusical', label: 'Género' }
        ],
        fields: [
            { name: 'nombre', label: 'Nombre', type: 'text', required: true },
            { name: 'nombreArtistico', label: 'Nombre Artístico', type: 'text' },
            { name: 'email', label: 'Email', type: 'email', required: true },
            { name: 'telefono', label: 'Teléfono', type: 'text' },
            { name: 'generoMusical', label: 'Género Musical', type: 'text' }
        ]
    },
    salas: {
        api: '/api/salas',
        idField: 'salaId',
        title: 'Sala',
        columns: [
            { field: 'nombre', label: 'Nombre' },
            { field: 'tipo', label: 'Tipo', enum: 'TipoSala' },
            { field: 'capacidadPersonas', label: 'Capacidad' },
            { field: 'tarifaPorHora', label: 'Tarifa/Hora' },
            { field: 'activa', label: 'Activa', bool: true }
        ],
        fields: [
            { name: 'nombre', label: 'Nombre', type: 'text', required: true },
            { name: 'tipo', label: 'Tipo', type: 'select', enum: 'TipoSala', required: true },
            { name: 'capacidadPersonas', label: 'Capacidad (personas)', type: 'number', required: true, min: 1 },
            { name: 'equipamientoDestacado', label: 'Equipamiento Destacado', type: 'text' },
            { name: 'tarifaPorHora', label: 'Tarifa por Hora', type: 'number', step: '0.01', required: true, min: 0 },
            { name: 'activa', label: 'Activa', type: 'checkbox' }
        ]
    },
    ingenieros: {
        api: '/api/ingenieros',
        idField: 'ingenieroId',
        title: 'Ingeniero',
        columns: [
            { field: 'nombre', label: 'Nombre' },
            { field: 'email', label: 'Email' },
            { field: 'especialidad', label: 'Especialidad', enum: 'Especialidad' },
            { field: 'aniosExperiencia', label: 'Años Exp.' },
            { field: 'disponible', label: 'Disponible', bool: true }
        ],
        fields: [
            { name: 'nombre', label: 'Nombre', type: 'text', required: true },
            { name: 'email', label: 'Email', type: 'email', required: true },
            { name: 'especialidad', label: 'Especialidad', type: 'select', enum: 'Especialidad', required: true },
            { name: 'aniosExperiencia', label: 'Años de Experiencia', type: 'number', required: true, min: 0 },
            { name: 'disponible', label: 'Disponible', type: 'checkbox' }
        ]
    },
    sesiones: {
        api: '/api/sesiones',
        idField: 'sesionId',
        title: 'Sesión',
        columns: [
            { field: 'codigoReserva', label: 'Código' },
            { field: 'cliente', label: 'Cliente', nested: 'nombre' },
            { field: 'sala', label: 'Sala', nested: 'nombre' },
            { field: 'fechaHoraInicio', label: 'Inicio', date: true },
            { field: 'estado', label: 'Estado', enum: 'EstadoSesion' },
            { field: 'costoTotal', label: 'Costo' }
        ],
        fields: [
            { name: 'codigoReserva', label: 'Código de Reserva', type: 'text', required: true },
            { name: 'clienteId', label: 'Cliente', type: 'selectDynamic', source: 'clientes', display: 'nombre', valueField: 'clienteId', required: true },
            { name: 'salaId', label: 'Sala', type: 'selectDynamic', source: 'salas', display: 'nombre', valueField: 'salaId', required: true },
            { name: 'ingenieroId', label: 'Ingeniero (opcional)', type: 'selectDynamic', source: 'ingenieros', display: 'nombre', valueField: 'ingenieroId', optional: true },
            { name: 'fechaHoraInicio', label: 'Fecha/Hora Inicio', type: 'datetime-local', required: true },
            { name: 'fechaHoraFin', label: 'Fecha/Hora Fin', type: 'datetime-local', required: true },
            { name: 'estado', label: 'Estado', type: 'select', enum: 'EstadoSesion', required: true },
            { name: 'costoTotal', label: 'Costo Total', type: 'number', step: '0.01', required: true, min: 0 },
            { name: 'notas', label: 'Notas', type: 'textarea' }
        ]
    }
};

let currentEditId = null;
const dataCache = {};

const PAGE_TITLES = {
    dashboard: 'Dashboard',
    clientes: 'Clientes',
    salas: 'Salas',
    ingenieros: 'Ingenieros de Sonido',
    sesiones: 'Sesiones (Reservas)'
};

function switchTab(key) {
    document.querySelectorAll('.nav-btn').forEach(b => b.classList.remove('active'));
    document.querySelectorAll('.section').forEach(s => s.classList.remove('active'));
    document.querySelector(`.nav-btn[data-tab="${key}"]`).classList.add('active');
    document.getElementById(`section-${key}`).classList.add('active');
    document.getElementById('pageTitle').textContent = PAGE_TITLES[key];

    if (key === 'dashboard') {
        loadDashboardStats();
    } else {
        loadSection(key);
    }
}

async function loadDashboardStats() {
    const grid = document.getElementById('statsGrid');
    grid.innerHTML = '<p class="empty-msg">Cargando estadísticas...</p>';

    try {
        const [resClientes, resSalas, resIngenieros, resSesiones] = await Promise.all([
            apiFetch(CONFIG.clientes.api),
            apiFetch(CONFIG.salas.api),
            apiFetch(CONFIG.ingenieros.api),
            apiFetch(CONFIG.sesiones.api)
        ]);

        const clientes = await resClientes.json();
        const salas = await resSalas.json();
        const ingenieros = await resIngenieros.json();
        const sesiones = await resSesiones.json();

        const sesionesActivas = sesiones.filter(s => [0,1,2].includes(s.estado)).length;
        const ingresosCompletados = sesiones
            .filter(s => s.estado === 3)
            .reduce((sum, s) => sum + (s.costoTotal || 0), 0);

        grid.innerHTML = `
            <div class="stat-card blue">
                <div class="stat-icon">👤</div>
                <div class="stat-value">${clientes.length}</div>
                <div class="stat-label">Clientes registrados</div>
            </div>
            <div class="stat-card purple">
                <div class="stat-icon">🚪</div>
                <div class="stat-value">${salas.length}</div>
                <div class="stat-label">Salas disponibles</div>
            </div>
            <div class="stat-card orange">
                <div class="stat-icon">🎧</div>
                <div class="stat-value">${ingenieros.length}</div>
                <div class="stat-label">Ingenieros de sonido</div>
            </div>
            <div class="stat-card green">
                <div class="stat-icon">📅</div>
                <div class="stat-value">${sesionesActivas}</div>
                <div class="stat-label">Sesiones activas</div>
            </div>
            <div class="stat-card green">
                <div class="stat-icon">💰</div>
                <div class="stat-value">$${ingresosCompletados.toFixed(2)}</div>
                <div class="stat-label">Ingresos (sesiones completadas)</div>
            </div>
        `;
    } catch (err) {
        grid.innerHTML = '<p class="empty-msg">Error al cargar las estadísticas.</p>';
    }
}

async function loadSection(key) {
    const container = document.getElementById(`table-${key}`);
    container.innerHTML = '<p class="empty-msg">Cargando...</p>';

    try {
        const res = await apiFetch(CONFIG[key].api);
        const data = await res.json();
        dataCache[key] = data;

        const searchInput = document.querySelector(`#section-${key} .search-input`);
        if (searchInput) searchInput.value = '';

        renderTable(key, data);
    } catch (err) {
        container.innerHTML = '<p class="empty-msg">Error al cargar los datos.</p>';
    }
}

function renderTable(key, data) {
    const config = CONFIG[key];
    const container = document.getElementById(`table-${key}`);

    if (!data.length) {
        container.innerHTML = '<p class="empty-msg">No hay registros que coincidan.</p>';
        return;
    }

    let html = '<table><thead><tr>';
    config.columns.forEach(c => html += `<th>${c.label}</th>`);
    html += '<th>Acciones</th></tr></thead><tbody>';

    const esAdmin = usuario.rol === 0;

    data.forEach(item => {
        html += '<tr>';
        config.columns.forEach(c => {
            let val = item[c.field];
            if (c.nested && val) val = val[c.nested];
            if (c.enum && val !== undefined && val !== null) val = ENUMS[c.enum][val];
            if (c.bool) val = val ? '✅' : '❌';
            if (c.date && val) val = new Date(val).toLocaleString();
            html += `<td>${val ?? '-'}</td>`;
        });
        const id = item[config.idField];
        html += `<td>
            <button class="btn-icon edit" onclick="openModal('${key}', ${id})">✏️</button>
            ${esAdmin ? `<button class="btn-icon delete" onclick="deleteItem('${key}', ${id})">🗑️</button>` : ''}
        </td></tr>`;
    });

    html += '</tbody></table>';
    container.innerHTML = html;
}

function filterTable(key, query) {
    const data = dataCache[key] || [];
    const q = query.trim().toLowerCase();

    if (!q) {
        renderTable(key, data);
        return;
    }

    const config = CONFIG[key];
    const filtered = data.filter(item => {
        return config.columns.some(c => {
            let val = item[c.field];
            if (c.nested && val) val = val[c.nested];
            if (c.enum && val !== undefined && val !== null) val = ENUMS[c.enum][val];
            if (val === null || val === undefined) return false;
            return String(val).toLowerCase().includes(q);
        });
    });

    renderTable(key, filtered);
}

function validateField(f, value) {
    if (f.type === 'checkbox') return null;

    if (f.required && (value === '' || value === null || value === undefined)) {
        return 'Este campo es obligatorio.';
    }

    if (f.type === 'email' && value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
        return 'Ingresa un email válido.';
    }

    if (f.type === 'number' && value !== '' && value !== null) {
        const num = parseFloat(value);
        if (isNaN(num)) return 'Debe ser un número.';
        if (f.min !== undefined && num < f.min) return `El valor mínimo es ${f.min}.`;
    }

    if (f.name === 'fechaHoraFin') {
        const inicio = document.querySelector('[name="fechaHoraInicio"]')?.value;
        if (inicio && value && value <= inicio) {
            return 'Debe ser posterior a la fecha de inicio.';
        }
    }

    return null;
}

async function openModal(key, id = null) {
    const config = CONFIG[key];
    currentEditId = id;
    document.getElementById('modalTitle').textContent = id ? `Editar ${config.title}` : `Nuevo ${config.title}`;

    let item = {};
    if (id) {
        const res = await apiFetch(`${config.api}/${id}`);
        item = await res.json();
    }

    const form = document.getElementById('modalForm');
    form.innerHTML = '';

    for (const f of config.fields) {
        const wrapper = document.createElement('div');
        wrapper.className = 'form-group';
        wrapper.dataset.field = f.name;

        const label = document.createElement('label');
        label.textContent = f.label;
        wrapper.appendChild(label);

        let input;

        if (f.type === 'select') {
            input = document.createElement('select');
            input.name = f.name;
            ENUMS[f.enum].forEach((opt, i) => {
                const o = document.createElement('option');
                o.value = i;
                o.textContent = opt;
                input.appendChild(o);
            });
            if (item[f.name] !== undefined) input.value = item[f.name];

        } else if (f.type === 'selectDynamic') {
            input = document.createElement('select');
            input.name = f.name;
            if (f.optional) {
                const empty = document.createElement('option');
                empty.value = '';
                empty.textContent = '-- Ninguno --';
                input.appendChild(empty);
            }
            const listRes = await apiFetch(CONFIG[f.source].api);
            const list = await listRes.json();
            list.forEach(opt => {
                const o = document.createElement('option');
                o.value = opt[f.valueField];
                o.textContent = opt[f.display];
                input.appendChild(o);
            });
            if (item[f.name] !== undefined && item[f.name] !== null) input.value = item[f.name];

        } else if (f.type === 'checkbox') {
            input = document.createElement('input');
            input.type = 'checkbox';
            input.name = f.name;
            input.checked = item[f.name] ?? true;

        } else if (f.type === 'textarea') {
            input = document.createElement('textarea');
            input.name = f.name;
            input.rows = 3;
            input.value = item[f.name] ?? '';

        } else {
            input = document.createElement('input');
            input.type = f.type;
            input.name = f.name;
            if (f.step) input.step = f.step;
            if (f.min !== undefined) input.min = f.min;
            if (f.type === 'datetime-local' && item[f.name]) {
                input.value = item[f.name].substring(0, 16);
            } else {
                input.value = item[f.name] ?? '';
            }
        }

        wrapper.appendChild(input);

        const errorSpan = document.createElement('span');
        errorSpan.className = 'field-error';
        wrapper.appendChild(errorSpan);

        form.appendChild(wrapper);
    }

    const actions = document.createElement('div');
    actions.className = 'modal-actions';
    actions.innerHTML = `
        <button type="button" class="btn-secondary" onclick="closeModal()">Cancelar</button>
        <button type="submit" class="btn-primary">Guardar</button>
    `;
    form.appendChild(actions);

    form.onsubmit = (e) => submitForm(e, key);

    document.getElementById('modalOverlay').classList.add('active');
}

function closeModal() {
    document.getElementById('modalOverlay').classList.remove('active');
    currentEditId = null;
}

async function submitForm(e, key) {
    e.preventDefault();
    const config = CONFIG[key];
    const form = e.target;
    const payload = {};
    let hasErrors = false;

    for (const f of config.fields) {
        const el = form.elements[f.name];
        const wrapper = form.querySelector(`[data-field="${f.name}"]`);
        const errorSpan = wrapper.querySelector('.field-error');

        let rawValue = f.type === 'checkbox' ? el.checked : el.value;
        const errorText = validateField(f, rawValue);

        if (errorText) {
            wrapper.classList.add('has-error');
            errorSpan.textContent = errorText;
            hasErrors = true;
        } else {
            wrapper.classList.remove('has-error');
            errorSpan.textContent = '';
        }

        if (f.type === 'checkbox') {
            payload[f.name] = el.checked;
        } else if (f.type === 'select') {
            payload[f.name] = parseInt(el.value);
        } else if (f.type === 'selectDynamic') {
            payload[f.name] = el.value === '' ? null : parseInt(el.value);
        } else if (f.type === 'number') {
            payload[f.name] = parseFloat(el.value);
        } else {
            payload[f.name] = el.value;
        }
    }

    if (hasErrors) {
        showToast('Revisa los campos marcados en rojo.', 'error');
        return;
    }

    try {
        let res;
        if (currentEditId) {
            payload[config.idField] = currentEditId;
            res = await apiFetch(`${config.api}/${currentEditId}`, {
                method: 'PUT',
                body: JSON.stringify(payload)
            });
        } else {
            res = await apiFetch(config.api, {
                method: 'POST',
                body: JSON.stringify(payload)
            });
        }

        if (!res.ok) {
            const err = await res.json().catch(() => ({}));
            showToast(err.mensaje || 'Error al guardar el registro.', 'error');
            return;
        }

        const wasEdit = !!currentEditId;
        closeModal();
        loadSection(key);
        showToast(wasEdit ? 'Registro actualizado correctamente.' : 'Registro creado correctamente.', 'success');
    } catch (err) {
        showToast('Error de conexión al guardar.', 'error');
    }
}

let confirmResolve = null;

function askConfirm() {
    document.getElementById('confirmOverlay').classList.add('active');
    return new Promise(resolve => { confirmResolve = resolve; });
}

function closeConfirm(result) {
    document.getElementById('confirmOverlay').classList.remove('active');
    if (confirmResolve) confirmResolve(result);
    confirmResolve = null;
}

async function deleteItem(key, id) {
    const confirmed = await askConfirm();
    if (!confirmed) return;

    const config = CONFIG[key];
    try {
        const res = await apiFetch(`${config.api}/${id}`, { method: 'DELETE' });
        if (!res.ok) {
            const err = await res.json().catch(() => ({}));
            showToast(err.mensaje || 'No se pudo eliminar el registro.', 'error');
            return;
        }
        loadSection(key);
        showToast('Registro eliminado correctamente.', 'success');
    } catch (err) {
        showToast('Error de conexión al eliminar.', 'error');
    }
}

loadDashboardStats();