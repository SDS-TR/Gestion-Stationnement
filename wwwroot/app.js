const API_BASE_URL = '/api';
let currentExitSessionId = null;

// Initialize the application
document.addEventListener('DOMContentLoaded', function() {
    initClock();
    initSidebar();
    initForms();
    loadStats();           // ← Chargement des statistiques du tableau de bord
    loadVehicles();
    loadActiveSessions();
    setDefaultDates();

    // Auto-refresh toutes les 10 secondes pour les données en temps réel
    setInterval(() => {
        loadStats();
        loadActiveSessions();
    }, 10000);
});

/* ===== HORLOGE EN TEMPS RÉEL ===== */
function initClock() {
    const clockEl = document.getElementById('liveClock');
    const dateEl = document.getElementById('liveDate');

    function tick() {
        const now = new Date();
        clockEl.textContent = now.toLocaleTimeString('fr-FR');
        dateEl.textContent = now.toLocaleDateString('fr-FR', {
            weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'
        });
    }
    tick();
    setInterval(tick, 1000);
}

/* ===== NAVIGATION SIDEBAR ===== */
function initSidebar() {
    const navItems = document.querySelectorAll('.nav-item');
    console.log(`[Nav] ${navItems.length} items trouvés`);

    navItems.forEach(item => {
        item.addEventListener('click', e => {
            e.preventDefault();
            e.stopPropagation();
            const tab = item.dataset.tab || item.closest('[data-tab]')?.dataset.tab;
            console.log(`[Nav] Clic sur: ${tab}`);
            if (tab) switchTab(tab);
        });
    });

    const toggleBtn = document.getElementById('sidebarToggle');
    if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
            document.getElementById('sidebar').classList.toggle('open');
        });
    }
}

function switchTab(tabName) {
    console.log(`[Tab] Switching to: ${tabName}`);

    document.querySelectorAll('.nav-item').forEach(i => i.classList.remove('active'));
    const navItem = document.querySelector(`.nav-item[data-tab="${tabName}"]`);
    if (navItem) navItem.classList.add('active');

    const sections = document.querySelectorAll('.page-section');
    console.log(`[Tab] ${sections.length} sections trouvées`);
    sections.forEach(t => t.classList.remove('active'));

    const tab = document.getElementById(`tab-${tabName}`);
    if (tab) {
        tab.classList.add('active');
        console.log(`[Tab] Affiché: tab-${tabName}`);
    } else {
        console.error(`[Tab] Section introuvable: tab-${tabName}`);
    }

    // Update topbar title
    const titles = {
        dashboard: 'Tableau de bord',
        vehicles: 'Gestion des véhicules',
        sessions: 'Sessions actives',
        history: 'Historique des sessions'
    };
    document.getElementById('pageTitle').textContent = titles[tabName] || '';

    // Close sidebar on mobile
    document.getElementById('sidebar').classList.remove('open');

    // Load data for tab
    if (tabName === 'sessions') loadActiveSessions();
    if (tabName === 'vehicles') loadVehicles();
}

/* ===== FORMULAIRES ===== */
function initForms() {
    document.getElementById('vehicleForm').addEventListener('submit', async e => {
        e.preventDefault();
        await addVehicle();
    });

    document.getElementById('entryForm').addEventListener('submit', async e => {
        e.preventDefault();
        await registerEntry();
    });

    document.getElementById('historyForm').addEventListener('submit', async e => {
        e.preventDefault();
        await searchHistory();
    });

    document.getElementById('confirmExit').addEventListener('click', () => confirmExit());
}

function setDefaultDates() {
    const today = new Date().toISOString().split('T')[0];
    document.getElementById('dateDebut').value = today;
    document.getElementById('dateFin').value = today;
}

/* ===== STATS TABLEAU DE BORD (TEMPS RÉEL) ===== */
async function loadStats() {
    try {
        const data = await apiFetch(`${API_BASE_URL}/sessions/stats`);

        // Véhicules enregistrés
        const vehicleEl = document.getElementById('stat-vehicles');
        if (vehicleEl) vehicleEl.textContent = data.totalVehicules ?? 0;

        // Sessions actives
        const activeEl = document.getElementById('stat-active');
        if (activeEl) activeEl.textContent = data.sessionsActives ?? 0;

        // Revenus aujourd'hui
        const revenueEl = document.getElementById('stat-revenue');
        if (revenueEl) revenueEl.textContent = (data.revenusAujourdhui ?? 0).toFixed(2) + ' $';

        // Mettre à jour les badges dans la sidebar
        const vehicleCount = document.getElementById('vehicleCount');
        if (vehicleCount) vehicleCount.textContent = data.totalVehicules ?? 0;

        const activeCount = document.getElementById('activeCount');
        if (activeCount) activeCount.textContent = data.sessionsActives ?? 0;

    } catch (e) {
        console.error('[Stats] Erreur lors du chargement:', e.message);
        // Afficher "N/A" en cas d'erreur pour indiquer un problème
        ['stat-vehicles', 'stat-active', 'stat-revenue'].forEach(id => {
            const el = document.getElementById(id);
            if (el && el.textContent === '—') el.textContent = 'N/A';
        });
    }
}

/* ===== API HELPER ===== */
async function apiFetch(url, options = {}) {
    const res = await fetch(url, {
        headers: { 'Content-Type': 'application/json' },
        ...options
    });
    if (!res.ok) {
        const err = await res.json().catch(() => ({}));
        throw new Error(err.title || err.message || `Erreur ${res.status}`);
    }
    return res.status === 204 ? null : res.json();
}

/* ===== VÉHICULES ===== */
async function loadVehicles() {
    setLoading('vehiclesList');
    try {
        const vehicles = await apiFetch(`${API_BASE_URL}/vehicules`);

        // Update vehicle select
        const select = document.getElementById('vehicleSelect');
        select.innerHTML = '<option value="">Sélectionner...</option>' +
            vehicles.map(v =>
                `<option value="${v.vehiculeId}">${v.marque} ${v.modele} — ${v.couleur}</option>`
            ).join('');

        // Update table
        if (vehicles.length === 0) {
            setEmpty('vehiclesList', 'fa-car', 'Aucun véhicule enregistré');
            return;
        }

        document.getElementById('vehiclesList').innerHTML = `
            <table class="modern-table">
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Marque</th>
                        <th>Modèle</th>
                        <th>Couleur</th>
                        <th>Description</th>
                    </tr>
                </thead>
                <tbody>
                    ${vehicles.map(v => `
                        <tr>
                            <td><span class="text-muted">${v.vehiculeId}</span></td>
                            <td><strong>${escHtml(v.marque)}</strong></td>
                            <td>${escHtml(v.modele)}</td>
                            <td>
                                <span class="vehicle-pill">
                                    <i class="fas fa-circle" style="font-size:0.5rem"></i>
                                    ${escHtml(v.couleur)}
                                </span>
                            </td>
                            <td class="text-muted" style="font-size:0.83rem">${v.description ? escHtml(v.description) : '—'}</td>
                        </tr>
                    `).join('')}
                </tbody>
            </table>`;
    } catch (e) {
        setError('vehiclesList', e.message);
    }
}

async function addVehicle() {
    const btn = document.querySelector('#vehicleForm button[type="submit"]');
    setButtonLoading(btn, true);

    try {
        await apiFetch(`${API_BASE_URL}/vehicules`, {
            method: 'POST',
            body: JSON.stringify({
                marque: document.getElementById('marque').value.trim(),
                modele: document.getElementById('modele').value.trim(),
                couleur: document.getElementById('couleur').value.trim(),
                description: document.getElementById('description').value.trim() || null
            })
        });
        document.getElementById('vehicleForm').reset();
        await loadVehicles();
        await loadStats();   // Mettre à jour le compteur de véhicules
        toast('Véhicule ajouté avec succès!', 'success');
    } catch (e) {
        toast('Erreur: ' + e.message, 'error');
    } finally {
        setButtonLoading(btn, false);
    }
}

/* ===== SESSIONS ===== */
async function loadActiveSessions() {
    setLoading('activeSessions');
    setLoading('dashboardSessions');

    try {
        const sessions = await apiFetch(`${API_BASE_URL}/sessions/actives`);

        const tableHtml = buildSessionTable(sessions, true);
        document.getElementById('activeSessions').innerHTML = tableHtml;
        document.getElementById('dashboardSessions').innerHTML = tableHtml;
    } catch (e) {
        setError('activeSessions', e.message);
        setError('dashboardSessions', e.message);
    }
}

function buildSessionTable(sessions, showExitBtn = false) {
    if (sessions.length === 0) {
        return `<div class="empty-state">
            <i class="fas fa-car-side"></i>
            <p>Aucune session active en ce moment</p>
        </div>`;
    }

    return `<table class="modern-table">
        <thead>
            <tr>
                <th>#</th>
                <th>Véhicule</th>
                <th>Heure d'entrée</th>
                <th>Durée</th>
                <th>Statut</th>
                ${showExitBtn ? '<th>Action</th>' : ''}
            </tr>
        </thead>
        <tbody>
            ${sessions.map(s => `
                <tr>
                    <td><span class="text-muted">${s.sessionId}</span></td>
                    <td>
                        <div style="font-weight:600">${escHtml(s.vehicule.marque)} ${escHtml(s.vehicule.modele)}</div>
                        <div class="text-muted" style="font-size:0.78rem">${escHtml(s.vehicule.couleur)}</div>
                    </td>
                    <td>
                        <div>${formatDate(s.heureEntree)}</div>
                        <div class="text-muted" style="font-size:0.78rem">${formatTime(s.heureEntree)}</div>
                    </td>
                    <td><span class="duration-badge">${calcDuration(s.heureEntree)}</span></td>
                    <td><span class="status-badge status-active">Actif</span></td>
                    ${showExitBtn ? `
                    <td>
                        <button class="btn-exit-sm" onclick="showExitModal(${s.sessionId}, '${escHtml(s.vehicule.marque)} ${escHtml(s.vehicule.modele)}', '${s.heureEntree}')">
                            <i class="fas fa-sign-out-alt"></i> Sortie
                        </button>
                    </td>` : ''}
                </tr>
            `).join('')}
        </tbody>
    </table>`;
}

async function registerEntry() {
    const vehiculeId = document.getElementById('vehicleSelect').value;
    if (!vehiculeId) { toast('Veuillez sélectionner un véhicule', 'error'); return; }

    const btn = document.querySelector('#entryForm button[type="submit"]');
    setButtonLoading(btn, true);

    try {
        await apiFetch(`${API_BASE_URL}/sessions/entree`, {
            method: 'POST',
            body: JSON.stringify({ vehiculeId: parseInt(vehiculeId) })
        });
        document.getElementById('entryForm').reset();
        await loadActiveSessions();
        await loadStats();   // Mettre à jour sessions actives
        toast('Entrée enregistrée avec succès!', 'success');
    } catch (e) {
        toast('Erreur: ' + e.message, 'error');
    } finally {
        setButtonLoading(btn, false);
    }
}

function showExitModal(sessionId, vehicleName, entryTime) {
    currentExitSessionId = sessionId;

    document.getElementById('exitSessionInfo').innerHTML = `
        <div class="info-row">
            <span class="info-label"><i class="fas fa-car me-1"></i>Véhicule</span>
            <span class="info-value">${escHtml(vehicleName)}</span>
        </div>
        <div class="info-row">
            <span class="info-label"><i class="fas fa-sign-in-alt me-1"></i>Entrée</span>
            <span class="info-value">${formatDateTime(entryTime)}</span>
        </div>
        <div class="info-row">
            <span class="info-label"><i class="fas fa-stopwatch me-1"></i>Durée</span>
            <span class="info-value">${calcDuration(entryTime)}</span>
        </div>`;

    document.getElementById('exitAmount').innerHTML =
        `<span class="amount-label">Montant estimé</span>Calcul en cours...`;

    new bootstrap.Modal(document.getElementById('exitModal')).show();
}

async function confirmExit() {
    if (!currentExitSessionId) return;

    const btn = document.getElementById('confirmExit');
    setButtonLoading(btn, true);

    try {
        const session = await apiFetch(`${API_BASE_URL}/sessions/${currentExitSessionId}/sortie`, { method: 'PUT' });

        document.getElementById('exitAmount').innerHTML =
            `<span class="amount-label">Montant total</span>${session.montantFacture?.toFixed(2) ?? '0.00'} $`;

        setTimeout(async () => {
            bootstrap.Modal.getInstance(document.getElementById('exitModal')).hide();
            await loadActiveSessions();
            await loadStats();   // Mettre à jour revenus + sessions actives
            toast(`Sortie enregistrée — ${session.montantFacture?.toFixed(2) ?? '0.00'} $ facturé`, 'success');
        }, 1500);
    } catch (e) {
        toast('Erreur: ' + e.message, 'error');
    } finally {
        setButtonLoading(btn, false);
    }
}

/* ===== HISTORIQUE ===== */
async function searchHistory() {
    const dateDebut = document.getElementById('dateDebut').value;
    const dateFin = document.getElementById('dateFin').value;

    setLoading('historyResults');
    const countBadge = document.getElementById('historyCount');
    countBadge.textContent = '';

    try {
        const sessions = await apiFetch(`${API_BASE_URL}/sessions/periode?dateDebut=${dateDebut}&dateFin=${dateFin}`);

        countBadge.textContent = `${sessions.length} résultat(s)`;

        if (sessions.length === 0) {
            setEmpty('historyResults', 'fa-search', 'Aucune session pour cette période');
            return;
        }

        const totalRevenue = sessions.reduce((sum, s) => sum + (s.montantFacture || 0), 0);

        document.getElementById('historyResults').innerHTML = `
            <div style="padding:12px 16px;background:#f8fafc;border-bottom:1px solid var(--border);display:flex;justify-content:space-between;align-items:center;font-size:0.85rem;">
                <span class="text-muted"><i class="fas fa-receipt me-1"></i>${sessions.length} session(s)</span>
                <span style="font-weight:700;color:var(--green)"><i class="fas fa-dollar-sign me-1"></i>Total: ${totalRevenue.toFixed(2)} $</span>
            </div>
            <table class="modern-table">
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Véhicule</th>
                        <th>Entrée</th>
                        <th>Sortie</th>
                        <th>Durée</th>
                        <th>Montant</th>
                    </tr>
                </thead>
                <tbody>
                    ${sessions.map(s => `
                        <tr>
                            <td class="text-muted">${s.sessionId}</td>
                            <td>
                                <div style="font-weight:600">${escHtml(s.vehicule.marque)} ${escHtml(s.vehicule.modele)}</div>
                                <div class="text-muted" style="font-size:0.78rem">${escHtml(s.vehicule.couleur)}</div>
                            </td>
                            <td>
                                <div>${formatDate(s.heureEntree)}</div>
                                <div class="text-muted" style="font-size:0.78rem">${formatTime(s.heureEntree)}</div>
                            </td>
                            <td>
                                <div>${formatDate(s.heureSortie)}</div>
                                <div class="text-muted" style="font-size:0.78rem">${formatTime(s.heureSortie)}</div>
                            </td>
                            <td><span class="duration-badge">${calcDuration(s.heureEntree, s.heureSortie)}</span></td>
                            <td><span class="amount-cell">${(s.montantFacture || 0).toFixed(2)} $</span></td>
                        </tr>
                    `).join('')}
                </tbody>
            </table>`;
    } catch (e) {
        setError('historyResults', e.message);
    }
}

/* ===== HELPERS UI ===== */
function setLoading(id) {
    document.getElementById(id).innerHTML = `
        <div class="loading-spinner">
            <div class="spinner"></div>
            <div style="font-size:0.85rem">Chargement...</div>
        </div>`;
}

function setEmpty(id, icon, msg) {
    document.getElementById(id).innerHTML = `
        <div class="empty-state"><i class="fas ${icon}"></i><p>${msg}</p></div>`;
}

function setError(id, msg) {
    document.getElementById(id).innerHTML = `
        <div class="empty-state">
            <i class="fas fa-exclamation-triangle" style="color:var(--red)"></i>
            <p style="color:var(--red)">${escHtml(msg)}</p>
        </div>`;
}

function setButtonLoading(btn, loading) {
    if (!btn) return;
    btn.disabled = loading;
    if (loading) {
        btn._originalHtml = btn.innerHTML;
        btn.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span>Chargement...`;
    } else {
        btn.innerHTML = btn._originalHtml || btn.innerHTML;
    }
}

function toast(message, type = 'success') {
    const container = document.getElementById('toastContainer');
    const icon = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    const el = document.createElement('div');
    el.className = `toast-item ${type}`;
    el.innerHTML = `<i class="fas ${icon}"></i><span>${escHtml(message)}</span>`;
    container.appendChild(el);

    setTimeout(() => {
        el.style.animation = 'slideOut 0.3s ease forwards';
        setTimeout(() => el.remove(), 300);
    }, 4000);
}

/* ===== HELPERS DATE ===== */
function formatDateTime(str) {
    if (!str) return '—';
    return new Date(str).toLocaleString('fr-FR', {
        day: '2-digit', month: '2-digit', year: 'numeric',
        hour: '2-digit', minute: '2-digit'
    });
}

function formatDate(str) {
    if (!str) return '—';
    return new Date(str).toLocaleDateString('fr-FR', {
        day: '2-digit', month: '2-digit', year: 'numeric'
    });
}

function formatTime(str) {
    if (!str) return '—';
    return new Date(str).toLocaleTimeString('fr-FR', {
        hour: '2-digit', minute: '2-digit'
    });
}

function calcDuration(entry, exit = null) {
    const ms = (exit ? new Date(exit) : new Date()) - new Date(entry);
    if (ms < 0) return '0 min';
    const h = Math.floor(ms / 3600000);
    const m = Math.floor((ms % 3600000) / 60000);
    if (h > 0) return `${h}h ${m}min`;
    return `${m} min`;
}

function escHtml(str) {
    if (!str) return '';
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}
