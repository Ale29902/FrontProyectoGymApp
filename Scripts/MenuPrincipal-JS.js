// ================================
// VARIABLES GLOBALES
// ================================
let apiUrls = {};
let editDeleteUrls = {};
let searchUrls = {};
let logoutUrl = '';
let currentSection = 'rutinas';

// ================================
// CONFIGURACIÓN DE URLs
// ================================
function setActionUrls(rutinasUrl, ejerciciosUrl, clientesUrl) {
    apiUrls = {
        rutinas: rutinasUrl,
        ejercicios: ejerciciosUrl,
        clientes: clientesUrl
    };
    console.log('URLs de API configuradas:', apiUrls);
}
function formatearFecha(fecha) {
    if (!fecha) return '';

    try {
        let fechaObj;
        let fechaStr = String(fecha).trim();

        // ✅ NUEVO: Manejar formato Microsoft JSON /Date(timestamp)/
        if (fechaStr.startsWith('/Date(') && fechaStr.endsWith(')/')) {
            const timestamp = parseInt(fechaStr.match(/\d+/)[0]);
            fechaObj = new Date(timestamp);
        }
        // Si es string en formato ISO o similar
        else if (typeof fecha === 'string') {
            const fechaSoloDate = fechaStr.split('T')[0];
            const partes = fechaSoloDate.split('-');
            if (partes.length === 3) {
                const anio = parseInt(partes[0], 10);
                const mes = parseInt(partes[1], 10) - 1;
                const dia = parseInt(partes[2], 10);
                fechaObj = new Date(anio, mes, dia);
            } else {
                fechaObj = new Date(fecha);
            }
        } else {
            fechaObj = new Date(fecha);
        }

        if (!fechaObj || isNaN(fechaObj.getTime())) {
            return '';
        }

        const dia = String(fechaObj.getDate()).padStart(2, '0');
        const mes = String(fechaObj.getMonth() + 1).padStart(2, '0');
        const anio = fechaObj.getFullYear();

        return `${dia}/${mes}/${anio}`;
    } catch (e) {
        console.error('Error formateando fecha:', e);
        return '';
    }
}
function formatearFechaParaInput(fecha) {
    if (!fecha || fecha === '' || fecha === 'null' || fecha === 'undefined') return '';

    try {
        let fechaStr = String(fecha).trim();

        // ✅ NUEVO: Manejar formato Microsoft JSON /Date(timestamp)/
        if (fechaStr.startsWith('/Date(') && fechaStr.endsWith(')/')) {
            const timestamp = parseInt(fechaStr.match(/\d+/)[0]);
            const fechaObj = new Date(timestamp);
            const year = fechaObj.getFullYear();
            const month = String(fechaObj.getMonth() + 1).padStart(2, '0');
            const day = String(fechaObj.getDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }

        // Si ya viene en formato YYYY-MM-DD, retornar directamente
        if (/^\d{4}-\d{2}-\d{2}$/.test(fechaStr)) {
            return fechaStr;
        }

        // Si viene con tiempo (ISO completo)
        if (fechaStr.includes('T')) {
            const partes = fechaStr.split('T')[0];
            return partes;
        }

        // Si viene en formato DD/MM/YYYY, convertir
        if (fechaStr.includes('/')) {
            const partes = fechaStr.split('/');
            if (partes.length === 3) {
                const dia = partes[0].padStart(2, '0');
                const mes = partes[1].padStart(2, '0');
                const anio = partes[2];
                return `${anio}-${mes}-${dia}`;
            }
        }

        // Intentar parsear como fecha
        const fechaObj = new Date(fechaStr);
        if (!isNaN(fechaObj.getTime())) {
            const year = fechaObj.getUTCFullYear();
            const month = String(fechaObj.getUTCMonth() + 1).padStart(2, '0');
            const day = String(fechaObj.getUTCDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }

        console.warn('No se pudo formatear la fecha:', fecha);
        return '';
    } catch (e) {
        console.error('Error formateando fecha para input:', e, fecha);
        return '';
    }
}
function setEditDeleteUrls(urls) {
    editDeleteUrls = urls;
    console.log('URLs de edición/eliminación configuradas:', editDeleteUrls);
}

function setLogoutUrl(url) {
    logoutUrl = url;
    console.log('URL de logout configurada:', logoutUrl);
}

// ================================
// GESTIÓN DEL MENÚ LATERAL
// ================================
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    if (sidebar) {
        sidebar.classList.toggle('hidden');
        console.log('Sidebar toggled');
    }
}

function loadContent(section, element) {
    console.log('Cargando contenido para sección:', section);
    currentSection = section;

    // Actualizar elementos activos del menú
    document.querySelectorAll('.menu-item').forEach(item => {
        item.classList.remove('active');
    });

    if (element) {
        element.classList.add('active');
    }

    // Ocultar todos los contenidos
    document.querySelectorAll('[id$="-content"]').forEach(content => {
        content.style.display = 'none';
    });

    // Mostrar el contenido seleccionado
    const targetContent = document.getElementById(section + '-content');
    if (targetContent) {
        targetContent.style.display = 'block';
        console.log('Contenido mostrado para:', section);

        // Cargar datos frescos si es necesario
        switch (section) {
            case 'rutinas':
                if (apiUrls.rutinas) {
                    setTimeout(() => refreshRutinas(), 100);
                }
                break;
            case 'ejercicios':
                if (apiUrls.ejercicios) {
                    setTimeout(() => refreshEjercicios(), 100);
                }
                break;
            case 'clientes':
                if (apiUrls.clientes) {
                    setTimeout(() => refreshClientes(), 100);
                }
                break;
        }
    } else {
        console.error('No se encontró el contenido para la sección:', section);
    }
}

// ================================
// GESTIÓN DE FORMULARIOS
// ================================
function toggleFormularioRutina() {
    const formulario = document.getElementById('formulario-rutina');
    const toggleText = document.getElementById('toggle-text');
    const createBtn = document.getElementById('toggle-rutina-btn');

    if (!formulario) {
        console.error('Formulario de rutina no encontrado');
        return;
    }

    const isVisible = formulario.style.display === 'block';

    if (!isVisible) {
        // Mostrar formulario
        formulario.style.display = 'block';
        setTimeout(() => formulario.classList.add('show'), 10);
        if (toggleText) toggleText.textContent = '❌ Cancelar';
        if (createBtn) createBtn.disabled = false;
        console.log('Formulario de rutina mostrado');
    } else {
        // Ocultar formulario
        formulario.classList.remove('show');
        formulario.style.display = 'none';
        if (toggleText) toggleText.textContent = '➕ Nueva Rutina';
        if (createBtn) createBtn.disabled = false;
        limpiarFormularioRutina();
        console.log('Formulario de rutina ocultado');
    }
}

function toggleFormularioEjercicio() {
    const formulario = document.getElementById('formulario-ejercicio');
    const toggleText = document.getElementById('toggle-text-ejercicio');

    if (!formulario) {
        console.error('Formulario de ejercicio no encontrado');
        return;
    }

    const isVisible = formulario.style.display === 'block';

    if (!isVisible) {
        formulario.style.display = 'block';
        setTimeout(() => formulario.classList.add('show'), 10);
        if (toggleText) toggleText.textContent = '❌ Cancelar';
        console.log('Formulario de ejercicio mostrado');
    } else {
        formulario.classList.remove('show');
        formulario.style.display = 'none';
        if (toggleText) toggleText.textContent = '➕ Nuevo Ejercicio';
        limpiarFormularioEjercicio();
        console.log('Formulario de ejercicio ocultado');
    }
}

function toggleFormularioCliente() {
    const formulario = document.getElementById('formulario-cliente');
    const toggleText = document.getElementById('toggle-text-cliente');

    if (!formulario) {
        console.error('Formulario de cliente no encontrado');
        return;
    }

    const isVisible = formulario.style.display === 'block';

    if (!isVisible) {
        formulario.style.display = 'block';
        setTimeout(() => formulario.classList.add('show'), 10);
        if (toggleText) toggleText.textContent = '❌ Cancelar';
        console.log('Formulario de cliente mostrado');
    } else {
        formulario.classList.remove('show');
        formulario.style.display = 'none';
        if (toggleText) toggleText.textContent = '➕ Nuevo Cliente';
        limpiarFormularioCliente();
        console.log('Formulario de cliente ocultado');
    }
}

// ================================
// FUNCIONES DE LIMPIEZA DE FORMULARIOS
// ================================
function limpiarFormularioRutina() {
    const form = document.querySelector('#formulario-rutina form');
    if (form) {
        form.reset();
        form.querySelectorAll('.text-danger').forEach(el => el.textContent = '');

        // Restaurar action original
        const originalAction = form.action.replace('/EditarRutina', '/CrearRutina');
        form.action = originalAction;

        const titulo = form.querySelector('h3');
        if (titulo) titulo.textContent = 'Crear Nueva Rutina';

        const submitBtn = form.querySelector('.submit-btn');
        if (submitBtn) submitBtn.textContent = 'Crear Rutina';

        // Remover campo oculto de nombre original
        const originalNameInput = form.querySelector('input[name="NombreOriginal"]');
        if (originalNameInput) originalNameInput.remove();

        console.log('Formulario de rutina limpiado');
    }
}

function limpiarFormularioEjercicio() {
    const form = document.querySelector('#formulario-ejercicio form');
    if (form) {
        form.reset();
        form.querySelectorAll('.text-danger').forEach(el => el.textContent = '');

        const originalAction = form.action.replace('/EditarEjercicio', '/CrearEjercicio');
        form.action = originalAction;

        const titulo = form.querySelector('h3');
        if (titulo) titulo.textContent = 'Crear Nuevo Ejercicio';

        const submitBtn = form.querySelector('.submit-btn');
        if (submitBtn) submitBtn.textContent = 'Crear Ejercicio';

        const originalNameInput = form.querySelector('input[name="NombreOriginal"]');
        if (originalNameInput) originalNameInput.remove();

        console.log('Formulario de ejercicio limpiado');
    }
}

function limpiarFormularioCliente() {
    const form = document.querySelector('#formulario-cliente form');
    if (form) {
        form.reset();
        form.querySelectorAll('.text-danger').forEach(el => el.textContent = '');

        const originalAction = form.action.replace('/EditarCliente', '/CrearCliente');
        form.action = originalAction;

        const titulo = form.querySelector('h3');
        if (titulo) titulo.textContent = 'Registrar Nuevo Cliente';

        const submitBtn = form.querySelector('.submit-btn');
        if (submitBtn) submitBtn.textContent = 'Registrar Cliente';

        const originalUserInput = form.querySelector('input[name="UsuarioOriginal"]');
        if (originalUserInput) originalUserInput.remove();

        console.log('Formulario de cliente limpiado');
    }
}

// ================================
// FUNCIONES DE ACTUALIZACIÓN (REFRESH)
// ================================
function refreshRutinas() {
    if (!apiUrls.rutinas) {
        console.warn('URL de rutinas no configurada');
        return;
    }

    console.log('Actualizando rutinas...');
    const refreshBtn = document.querySelector('#refresh-rutinas-btn');
    if (refreshBtn) {
        refreshBtn.disabled = true;
        refreshBtn.innerHTML = '🔄 <span class="loading-spinner">↻</span> Cargando...';
    }

    const token = getToken();
    console.log('Token obtenido:', token ? 'Sí' : 'No');

    fetch(apiUrls.rutinas, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ __RequestVerificationToken: token })
    })
        .then(response => {
            console.log('Respuesta de rutinas:', response.status);
            return response.json();
        })
        .then(data => {
            console.log('Datos de rutinas recibidos:', data);
            if (data.success) {
                updateRutinasDisplay(data.data);
                showAlert('Rutinas actualizadas correctamente', 'success');
            } else {
                showAlert('Error al cargar rutinas: ' + (data.error || 'Error desconocido'), 'error');
            }
        })
        .catch(error => {
            console.error('Error al cargar rutinas:', error);
            showAlert('Error de conexión al cargar rutinas', 'error');
        })
        .finally(() => {
            if (refreshBtn) {
                refreshBtn.disabled = false;
                refreshBtn.innerHTML = '🔄 Actualizar';
            }
        });
}

function refreshEjercicios() {
    if (!apiUrls.ejercicios) {
        console.warn('URL de ejercicios no configurada');
        return;
    }

    console.log('Actualizando ejercicios...');
    const refreshBtn = document.querySelector('#refresh-ejercicios-btn');
    if (refreshBtn) {
        refreshBtn.disabled = true;
        refreshBtn.innerHTML = '🔄 <span class="loading-spinner">↻</span> Cargando...';
    }

    const token = getToken();

    fetch(apiUrls.ejercicios, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ __RequestVerificationToken: token })
    })
        .then(response => response.json())
        .then(data => {
            console.log('Datos de ejercicios recibidos:', data);
            if (data.success) {
                updateEjerciciosDisplay(data.data);
                showAlert('Ejercicios actualizados correctamente', 'success');
            } else {
                showAlert('Error al cargar ejercicios: ' + (data.error || 'Error desconocido'), 'error');
            }
        })
        .catch(error => {
            console.error('Error al cargar ejercicios:', error);
            showAlert('Error de conexión al cargar ejercicios', 'error');
        })
        .finally(() => {
            if (refreshBtn) {
                refreshBtn.disabled = false;
                refreshBtn.innerHTML = '🔄 Actualizar';
            }
        });
}

function refreshClientes() {
    if (!apiUrls.clientes) {
        console.warn('URL de clientes no configurada');
        return;
    }

    console.log('Actualizando clientes...');
    const refreshBtn = document.querySelector('#refresh-clientes-btn');
    if (refreshBtn) {
        refreshBtn.disabled = true;
        refreshBtn.innerHTML = '🔄 <span class="loading-spinner">↻</span> Cargando...';
    }

    const token = getToken();

    fetch(apiUrls.clientes, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ __RequestVerificationToken: token })
    })
        .then(response => response.json())
        .then(data => {
            console.log('Datos de clientes recibidos:', data);
            if (data.success) {
                updateClientesDisplay(data.data);
                showAlert('Clientes actualizados correctamente', 'success');
            } else {
                showAlert('Error al cargar clientes: ' + (data.error || 'Error desconocido'), 'error');
            }
        })
        .catch(error => {
            console.error('Error al cargar clientes:', error);
            showAlert('Error de conexión al cargar clientes', 'error');
        })
        .finally(() => {
            if (refreshBtn) {
                refreshBtn.disabled = false;
                refreshBtn.innerHTML = '🔄 Actualizar';
            }
        });
}

// ================================
// FUNCIONES DE ACTUALIZACIÓN DE DISPLAY
// ================================
function updateRutinasDisplay(rutinas) {
    const container = document.getElementById('rutinas-data');
    if (!container) {
        console.error('Container de rutinas no encontrado');
        return;
    }
    if (!rutinas || rutinas.length === 0) {
        container.innerHTML = '<div class="empty-state"><p>No hay rutinas disponibles. Haga clic en "Nueva Rutina" para crear una.</p></div>';
        return;
    }

    console.log('=== PROCESANDO RUTINAS ===');

    let html = '<div class="data-grid">';
    rutinas.forEach((rutina, index) => {
        // DEBUG COMPLETO
        console.log(`Rutina ${index}:`, rutina);
        console.log(`  FechaInicio:`, rutina.FechaInicio);
        console.log(`  fechaInicio:`, rutina.fechaInicio);
        console.log(`  fechainicio:`, rutina.fechainicio);

        const fechaInicio = rutina.FechaInicio || rutina.fechaInicio || rutina.fechainicio;
        const fechaCambio = rutina.FechaCambioRutina || rutina.fechaCambioRutina || rutina.fechacambiorutina;

        console.log(`  fechaInicio (final):`, fechaInicio);
        console.log(`  fechaCambio (final):`, fechaCambio);

        const fechaInicioFormatted = fechaInicio ? formatearFechaParaInput(fechaInicio) : '';
        const fechaCambioFormatted = fechaCambio ? formatearFechaParaInput(fechaCambio) : '';

        console.log(`  fechaInicioFormatted:`, fechaInicioFormatted);
        console.log(`  fechaCambioFormatted:`, fechaCambioFormatted);

        html += `
            <div class="data-item">
                <div class="detail-clickable"
                     data-type="rutina"
                     data-nombre="${escapeHtml(rutina.Nombre)}"
                     data-descripcion="${escapeHtml(rutina.Descripcion)}"
                     data-objetivo="${escapeHtml(rutina.Objetivo)}">
                    <h4>${escapeHtml(rutina.Nombre)}</h4>
                    <p><strong>Descripción:</strong> ${escapeHtml(rutina.Descripcion)}</p>
                    <p><strong>Objetivo:</strong> ${escapeHtml(rutina.Objetivo)}</p>
                    ${rutina.Nivel ? `<p><strong>Nivel:</strong> ${escapeHtml(rutina.Nivel)}</p>` : ''}
                    ${rutina.DuracionEntrenamiento ? `<p><strong>Duración:</strong> ${rutina.DuracionEntrenamiento} minutos</p>` : ''}
                    ${fechaInicio ? `<p><strong>Inicio:</strong> ${formatearFecha(fechaInicio)}</p>` : ''}
                    ${fechaCambio ? `<p><strong>Próxima Revisión:</strong> ${formatearFecha(fechaCambio)}</p>` : ''}
                    <div class="view-indicator" style="color: #007bff; font-size: 0.9em;">
                        👁️ Clic para ver detalles
                    </div>
                </div>
                <div class="item-actions" style="display: flex; gap: 10px; justify-content: flex-end; padding: 10px; border-top: 1px solid #eee;">
                    <button class="edit-btn"
                            data-type="rutina"
                            data-nombre="${escapeHtml(rutina.Nombre)}"
                            data-descripcion="${escapeHtml(rutina.Descripcion)}"
                            data-objetivo="${escapeHtml(rutina.Objetivo)}"
                            data-nivel="${escapeHtml(rutina.Nivel || '')}"
                            data-duracion="${rutina.DuracionEntrenamiento || ''}"
                            data-fechainicio="${fechaInicioFormatted}"
                            data-fechacambio="${fechaCambioFormatted}">
                        ✏️ Editar
                    </button>
                    <button class="delete-btn"
                            data-type="rutina"
                            data-nombre="${escapeHtml(rutina.Nombre)}">
                        🗑️ Eliminar
                    </button>
                </div>
            </div>
        `;
    });
    html += '</div>';
    container.innerHTML = html;
    activateEventListeners();
    console.log('Display de rutinas actualizado');
}
function updateEjerciciosDisplay(ejercicios) {
    const container = document.getElementById('ejercicios-data');
    if (!container) {
        console.error('Container de ejercicios no encontrado');
        return;
    }

    if (!ejercicios || ejercicios.length === 0) {
        container.innerHTML = '<div class="empty-state"><p>No hay ejercicios disponibles. Haga clic en "Nuevo Ejercicio" para crear uno.</p></div>';
        return;
    }

    let html = '<div class="data-grid">';
    ejercicios.forEach(ejercicio => {
        html += `
            <div class="data-item">
                <h4>${escapeHtml(ejercicio.Nombre)}</h4>
                <p><strong>Descripción:</strong> ${escapeHtml(ejercicio.Descripcion)}</p>
                <p><strong>Categoría:</strong> ${escapeHtml(ejercicio.Categoria)}</p>
                <p><strong>Músculo Objetivo:</strong> ${escapeHtml(ejercicio.MusculoObjetivo)}</p>
                ${generateVideoHtml(ejercicio.VideoURL)}
                <div class="item-actions" style="display: flex; gap: 10px; justify-content: flex-end; padding: 10px 0; margin-top: 15px; border-top: 1px solid #eee;">
                    <button class="edit-btn"
                            data-type="ejercicio"
                            data-nombre="${escapeHtml(ejercicio.Nombre)}"
                            data-descripcion="${escapeHtml(ejercicio.Descripcion)}"
                            data-categoria="${escapeHtml(ejercicio.Categoria)}"
                           data-musculoobjetivo="${escapeHtml(ejercicio.MusculoObjetivo)}"
                            data-video="${escapeHtml(ejercicio.VideoURL)}">
                        ✏️ Editar
                    </button>
                    <button class="delete-btn"
                            data-type="ejercicio"
                            data-nombre="${escapeHtml(ejercicio.Nombre)}">
                        🗑️ Eliminar
                    </button>
                </div>
            </div>
        `;
    });
    html += '</div>';
    container.innerHTML = html;

    activateEventListeners();
    console.log('Display de ejercicios actualizado');
}

function updateClientesDisplay(clientes) {
    const container = document.getElementById('clientes-data');
    if (!container) {
        console.error('Container de clientes no encontrado');
        return;
    }

    if (!clientes || clientes.length === 0) {
        container.innerHTML = '<div class="empty-state"><p>No hay clientes disponibles. Haga clic en "Nuevo Cliente" para crear uno.</p></div>';
        return;
    }

    console.log('=== PROCESANDO CLIENTES ===');

    let html = '<div class="data-grid">';
    clientes.forEach((cliente, index) => {
        console.log(`Cliente ${index}:`, cliente);

        // Obtener valores con fallback
        const fechaNacimiento = cliente.FechaNacimiento || cliente.fechaNacimiento || cliente.Fecha_nacimiento;
        const fechaNacimientoFormatted = fechaNacimiento ? formatearFechaParaInput(fechaNacimiento) : '';

        // Valores numéricos - convertir a string vacío si son null/undefined
        const peso = (cliente.Peso !== null && cliente.Peso !== undefined) ? String(cliente.Peso) : '';
        const estatura = (cliente.Estatura !== null && cliente.Estatura !== undefined) ? String(cliente.Estatura) : '';
        const porcentajeGrasa = (cliente.PorcentajeGrasa !== null && cliente.PorcentajeGrasa !== undefined) ? String(cliente.PorcentajeGrasa) : '';

        // Valores de texto
        const objetivo = cliente.Objetivo || '';
        const tipoEntrenamiento = cliente.TipoEntrenamiento || '';
        const historialMedico = cliente.HistorialMedico || '';

        console.log(`  Peso: ${peso}, Estatura: ${estatura}, %Grasa: ${porcentajeGrasa}`);
        console.log(`  Objetivo: ${objetivo}, TipoEntrenamiento: ${tipoEntrenamiento}`);

        html += `
            <div class="data-item">
                <h4>${escapeHtml(cliente.Nombre)} ${escapeHtml(cliente.Apellido1)} ${escapeHtml(cliente.Apellido2 || '')}</h4>
                <p><strong>Usuario:</strong> ${escapeHtml(cliente.Usuario)}</p>
                <p><strong>Email:</strong> ${escapeHtml(cliente.Email)}</p>
                ${peso ? `<p><strong>Peso:</strong> ${peso} kg</p>` : ''}
                ${estatura ? `<p><strong>Estatura:</strong> ${estatura} cm</p>` : ''}
                ${porcentajeGrasa ? `<p><strong>% Grasa:</strong> ${porcentajeGrasa}%</p>` : ''}
                ${fechaNacimiento ? `<p><strong>Fecha Nac.:</strong> ${formatearFecha(fechaNacimiento)}</p>` : ''}
                ${objetivo ? `<p><strong>Objetivo:</strong> ${escapeHtml(objetivo)}</p>` : ''}
                ${tipoEntrenamiento ? `<p><strong>Entrenamiento:</strong> ${escapeHtml(tipoEntrenamiento)}</p>` : ''}
                ${historialMedico ? `<p><strong>Historial:</strong> ${escapeHtml(historialMedico)}</p>` : ''}
                <div class="item-actions" style="display: flex; gap: 10px; justify-content: flex-end; padding: 10px 0; margin-top: 15px; border-top: 1px solid #eee;">
                    <button class="edit-btn"
                            data-type="cliente"
                            data-username="${escapeHtml(cliente.Usuario)}"
                            data-nombre="${escapeHtml(cliente.Nombre)}"
                            data-apellido1="${escapeHtml(cliente.Apellido1)}"
                            data-apellido2="${escapeHtml(cliente.Apellido2 || '')}"
                            data-email="${escapeHtml(cliente.Email)}"
                            data-peso="${peso}"
                            data-estatura="${estatura}"
                            data-porcentajegrasa="${porcentajeGrasa}"
                            data-fechanacimiento="${fechaNacimientoFormatted}"
                            data-objetivo="${escapeHtml(objetivo)}"
                            data-tipoentrenamiento="${escapeHtml(tipoEntrenamiento)}"
                            data-historialmedico="${escapeHtml(historialMedico)}">
                        ✏️ Editar
                    </button>
                    <button class="delete-btn"
                            data-type="cliente"
                            data-username="${escapeHtml(cliente.Usuario)}">
                        🗑️ Eliminar
                    </button>
                </div>
            </div>
        `;
    });
    html += '</div>';
    container.innerHTML = html;
    activateEventListeners();
    console.log('=== DISPLAY DE CLIENTES ACTUALIZADO ===');
}
// ================================
// FUNCIONES DE EDICIÓN
// ================================
function editarRutina(nombre, descripcion, objetivo, nivel, duracion, fechaInicio, fechaCambio) {
    console.log('Editando rutina:', nombre);
    const form = document.querySelector('#formulario-rutina form');
    if (form) {
        const nombreInput = form.querySelector('input[name="Nombre"]');
        const descripcionTextarea = form.querySelector('textarea[name="Descripcion"]');
        const objetivoSelect = form.querySelector('select[name="Objetivo"]');
        const nivelSelect = form.querySelector('select[name="Nivel"]');
        const duracionInput = form.querySelector('input[name="DuracionEntrenamiento"]');
        const fechaInicioInput = form.querySelector('input[name="FechaInicio"]');
        const fechaCambioInput = form.querySelector('input[name="FechaCambioRutina"]');

        if (nombreInput) nombreInput.value = nombre || '';
        if (descripcionTextarea) descripcionTextarea.value = descripcion || '';
        if (objetivoSelect) objetivoSelect.value = objetivo || '';
        if (nivelSelect) nivelSelect.value = nivel || '';
        if (duracionInput) duracionInput.value = duracion || '';

        // Manejo de fechas
        if (fechaInicioInput && fechaInicio) {
            const fechaFormateada = formatearFechaParaInput(fechaInicio);
            fechaInicioInput.value = fechaFormateada;
            console.log('Fecha Inicio asignada:', fechaFormateada);
        }

        if (fechaCambioInput && fechaCambio) {
            const fechaFormateada = formatearFechaParaInput(fechaCambio);
            fechaCambioInput.value = fechaFormateada;
            console.log('Fecha Cambio asignada:', fechaFormateada);
        }

        let originalNameInput = form.querySelector('input[name="NombreOriginal"]');
        if (!originalNameInput) {
            originalNameInput = document.createElement('input');
            originalNameInput.type = 'hidden';
            originalNameInput.name = 'NombreOriginal';
            form.appendChild(originalNameInput);
        }
        originalNameInput.value = nombre;

        form.action = editDeleteUrls.editarRutina;

        const submitBtn = form.querySelector('.submit-btn');
        if (submitBtn) submitBtn.textContent = 'Guardar Cambios';

        const titulo = form.querySelector('h3');
        if (titulo) titulo.textContent = 'Editar Rutina';

        toggleFormularioRutina();
    }
}

function editarEjercicio(nombre, descripcion, categoria, musculoObjetivo, videoUrl) {
    console.log('Editando ejercicio:', nombre);
    const form = document.querySelector('#formulario-ejercicio form');
    if (form) {
        const nombreInput = form.querySelector('input[name="Nombre"]');
        const descripcionTextarea = form.querySelector('textarea[name="Descripcion"]');
        const categoriaSelect = form.querySelector('select[name="Categoria"]');
        const musculoSelect = form.querySelector('select[name="MusculoObjetivo"]');
        const videoInput = form.querySelector('input[name="VideoURL"]');

        if (nombreInput) nombreInput.value = nombre;
        if (descripcionTextarea) descripcionTextarea.value = descripcion;
        if (categoriaSelect) categoriaSelect.value = categoria;
        if (musculoSelect) musculoSelect.value = musculoObjetivo;
        if (videoInput) videoInput.value = videoUrl === 'Sin Video' ? '' : videoUrl;

        let originalNameInput = form.querySelector('input[name="NombreOriginal"]');
        if (!originalNameInput) {
            originalNameInput = document.createElement('input');
            originalNameInput.type = 'hidden';
            originalNameInput.name = 'NombreOriginal';
            form.appendChild(originalNameInput);
        }
        originalNameInput.value = nombre;

        form.action = editDeleteUrls.editarEjercicio;

        const submitBtn = form.querySelector('.submit-btn');
        if (submitBtn) submitBtn.textContent = 'Guardar Cambios';

        const titulo = form.querySelector('h3');
        if (titulo) titulo.textContent = 'Editar Ejercicio';

        toggleFormularioEjercicio();
    }
}

function editarCliente(username, nombre, apellido1, apellido2, email, peso, estatura, porcentajeGrasa, fechaNacimiento, objetivo, tipoEntrenamiento, historialMedico) {
    console.log('=== EDITANDO CLIENTE ===');
    console.log('Username:', username);
    console.log('Datos recibidos:', {
        peso, estatura, porcentajeGrasa, fechaNacimiento,
        objetivo, tipoEntrenamiento, historialMedico
    });

    const form = document.querySelector('#formulario-cliente form');
    if (!form) {
        console.error('Formulario de cliente no encontrado');
        return;
    }

    // Obtener todos los inputs
    const nombreInput = form.querySelector('input[name="Nombre"]');
    const apellido1Input = form.querySelector('input[name="Apellido1"]');
    const apellido2Input = form.querySelector('input[name="Apellido2"]');
    const usuarioInput = form.querySelector('input[name="Usuario"]');
    const emailInput = form.querySelector('input[name="Email"]');
    const pesoInput = form.querySelector('input[name="Peso"]');
    const estaturaInput = form.querySelector('input[name="Estatura"]');
    const porcentajeGrasaInput = form.querySelector('input[name="PorcentajeGrasa"]');
    const fechaInput = form.querySelector('input[name="FechaNacimiento"]');
    const objetivoInput = form.querySelector('input[name="Objetivo"]');
    const tipoEntrenamientoInput = form.querySelector('input[name="TipoEntrenamiento"]');
    const historialMedicoInput = form.querySelector('textarea[name="HistorialMedico"]');

    // Asignar valores - CAMPOS OBLIGATORIOS
    if (nombreInput) nombreInput.value = nombre || '';
    if (apellido1Input) apellido1Input.value = apellido1 || '';
    if (apellido2Input) apellido2Input.value = apellido2 || '';
    if (usuarioInput) usuarioInput.value = username || '';
    if (emailInput) emailInput.value = email || '';

    // Asignar valores - CAMPOS OPCIONALES (sin validación estricta)
    if (pesoInput) {
        pesoInput.value = (peso && peso !== '' && peso !== 'null' && peso !== 'undefined') ? peso : '';
        console.log('Peso asignado:', pesoInput.value);
    }

    if (estaturaInput) {
        estaturaInput.value = (estatura && estatura !== '' && estatura !== 'null' && estatura !== 'undefined') ? estatura : '';
        console.log('Estatura asignada:', estaturaInput.value);
    }

    if (porcentajeGrasaInput) {
        porcentajeGrasaInput.value = (porcentajeGrasa && porcentajeGrasa !== '' && porcentajeGrasa !== 'null' && porcentajeGrasa !== 'undefined') ? porcentajeGrasa : '';
        console.log('% Grasa asignado:', porcentajeGrasaInput.value);
    }

    if (objetivoInput) {
        objetivoInput.value = (objetivo && objetivo !== '' && objetivo !== 'null' && objetivo !== 'undefined') ? objetivo : '';
        console.log('Objetivo asignado:', objetivoInput.value);
    }

    if (tipoEntrenamientoInput) {
        tipoEntrenamientoInput.value = (tipoEntrenamiento && tipoEntrenamiento !== '' && tipoEntrenamiento !== 'null' && tipoEntrenamiento !== 'undefined') ? tipoEntrenamiento : '';
        console.log('Tipo Entrenamiento asignado:', tipoEntrenamientoInput.value);
    }

    if (historialMedicoInput) {
        historialMedicoInput.value = (historialMedico && historialMedico !== '' && historialMedico !== 'null' && historialMedico !== 'undefined') ? historialMedico : '';
        console.log('Historial Médico asignado:', historialMedicoInput.value);
    }

    // Manejo de fecha
    if (fechaInput && fechaNacimiento && fechaNacimiento !== '' && fechaNacimiento !== 'null' && fechaNacimiento !== 'undefined') {
        const fechaFormateada = formatearFechaParaInput(fechaNacimiento);
        fechaInput.value = fechaFormateada;
        console.log('Fecha Nacimiento asignada:', fechaFormateada);
    } else if (fechaInput) {
        fechaInput.value = '';
    }

    // Campo oculto con username original
    let originalUserInput = form.querySelector('input[name="UsuarioOriginal"]');
    if (!originalUserInput) {
        originalUserInput = document.createElement('input');
        originalUserInput.type = 'hidden';
        originalUserInput.name = 'UsuarioOriginal';
        form.appendChild(originalUserInput);
    }
    originalUserInput.value = username;

    // Cambiar acción del formulario
    form.action = editDeleteUrls.editarCliente;

    // Actualizar textos
    const submitBtn = form.querySelector('.submit-btn');
    if (submitBtn) submitBtn.textContent = 'Guardar Cambios';

    const titulo = form.querySelector('h3');
    if (titulo) titulo.textContent = 'Editar Cliente';

    // Mostrar formulario
    toggleFormularioCliente();

    console.log('=== CLIENTE CARGADO EN FORMULARIO ===');
}


window.formatearFecha = formatearFecha;
// ================================
// ================================
// FUNCIONES DE ELIMINACIÓN - VERSIÓN CORREGIDA
// ================================
function eliminarRutina(nombre) {
    if (!confirm(`¿Está seguro que desea eliminar la rutina "${nombre}"?`)) {
        return;
    }

    console.log('═══ ELIMINANDO RUTINA ═══');
    console.log('Nombre:', nombre);

    const token = getToken();
    const form = document.createElement('form');
    form.method = 'POST';
    form.action = editDeleteUrls.eliminarRutina;
    form.style.display = 'none';

    const tokenInput = document.createElement('input');
    tokenInput.type = 'hidden';
    tokenInput.name = '__RequestVerificationToken';
    tokenInput.value = token;
    form.appendChild(tokenInput);

    const nombreInput = document.createElement('input');
    nombreInput.type = 'hidden';
    nombreInput.name = 'Nombre';
    nombreInput.value = nombre;
    form.appendChild(nombreInput);

    document.body.appendChild(form);
    form.submit();
}

function eliminarEjercicio(nombre) {
    if (!confirm(`¿Está seguro que desea eliminar el ejercicio "${nombre}"?`)) {
        return;
    }

    console.log('═══ ELIMINANDO EJERCICIO ═══');
    console.log('Nombre:', nombre);

    const token = getToken();
    const form = document.createElement('form');
    form.method = 'POST';
    form.action = editDeleteUrls.eliminarEjercicio;
    form.style.display = 'none';

    const tokenInput = document.createElement('input');
    tokenInput.type = 'hidden';
    tokenInput.name = '__RequestVerificationToken';
    tokenInput.value = token;
    form.appendChild(tokenInput);

    const nombreInput = document.createElement('input');
    nombreInput.type = 'hidden';
    nombreInput.name = 'Nombre';
    nombreInput.value = nombre;
    form.appendChild(nombreInput);

    document.body.appendChild(form);
    form.submit();
}

function eliminarCliente(username) {
    if (!confirm(`¿Está seguro que desea eliminar el cliente "${username}"?`)) {
        return;
    }

    console.log('═══ ELIMINANDO CLIENTE ═══');
    console.log('Username:', username);

    const token = getToken();
    const form = document.createElement('form');
    form.method = 'POST';
    form.action = editDeleteUrls.eliminarCliente;
    form.style.display = 'none';

    const tokenInput = document.createElement('input');
    tokenInput.type = 'hidden';
    tokenInput.name = '__RequestVerificationToken';
    tokenInput.value = token;
    form.appendChild(tokenInput);

    const usernameInput = document.createElement('input');
    usernameInput.type = 'hidden';
    usernameInput.name = 'username';
    usernameInput.value = username;
    form.appendChild(usernameInput);

    document.body.appendChild(form);
    form.submit();
}
// ================================
// FUNCIONES DE UTILIDAD
// ================================
function getToken() {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    return tokenInput ? tokenInput.value : '';
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function generateVideoHtml(videoURL) {
    if (!videoURL || videoURL === 'Sin Video') {
        return '';
    }

    let videoHtml = '<div class="video-container" style="margin-top: 10px;"><strong>Video:</strong>';

    if (videoURL.includes('youtube.com') || videoURL.includes('youtu.be')) {
        let videoId = '';
        if (videoURL.includes('watch?v=')) {
            videoId = videoURL.split('=')[1].split('&')[0];
        } else if (videoURL.includes('youtu.be/')) {
            videoId = videoURL.split('/').pop();
        }

        videoHtml += `
            <iframe width="100%" height="200"
                    src="https://www.youtube.com/embed/${videoId}?rel=0&showinfo=0&modestbranding=1"
                    frameborder="0"
                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                    allowfullscreen
                    style="border-radius: 8px; margin-top: 5px;">
            </iframe>
        `;
    } else if (videoURL.match(/\.(mp4|webm|avi|mov)$/i)) {
        videoHtml += `
            <video width="100%" height="200" controls
                   style="border-radius: 8px; margin-top: 5px;">
                <source src="${escapeHtml(videoURL)}" type="video/mp4">
                Tu navegador no soporta el elemento video.
            </video>
        `;
    } else {
        videoHtml += `
            <a href="${escapeHtml(videoURL)}" target="_blank" style="color: #007bff; text-decoration: none;">
                🎥 Ver Video
            </a>
        `;
    }

    videoHtml += '</div>';
    return videoHtml;
}

function showAlert(message, type) {
    // Remover alertas existentes
    const existingAlerts = document.querySelectorAll('.alert.temp-alert');
    existingAlerts.forEach(alert => alert.remove());

    const alertDiv = document.createElement('div');
    alertDiv.className = `alert ${type} temp-alert`;
    alertDiv.innerHTML = `<p>${message}</p>`;

    const contentArea = document.querySelector('.content-area');
    if (contentArea) {
        contentArea.insertBefore(alertDiv, contentArea.firstChild);
        setTimeout(() => {
            if (alertDiv.parentNode) {
                alertDiv.remove();
            }
        }, 5000);
    }
    console.log('Alert mostrado:', message, type);
}

function verDetalleRutina(nombre, descripcion, objetivo, nivel, duracion, fechaInicio, fechaCambio) {
    console.log('Mostrando detalle de rutina:', nombre);

    let detallesHTML = `
        <h3>${escapeHtml(nombre)}</h3>
        <p><strong>Descripción:</strong> ${escapeHtml(descripcion)}</p>
        <p><strong>Objetivo:</strong> ${escapeHtml(objetivo)}</p>
    `;

    if (nivel) {
        detallesHTML += `<p><strong>Nivel:</strong> ${escapeHtml(nivel)}</p>`;
    }

    if (duracion) {
        detallesHTML += `<p><strong>Duración:</strong> ${duracion} minutos</p>`;
    }

    if (fechaInicio) {
        detallesHTML += `<p><strong>Fecha de Inicio:</strong> ${formatearFecha(fechaInicio)}</p>`;
    }

    if (fechaCambio) {
        detallesHTML += `<p><strong>Próxima Revisión:</strong> ${formatearFecha(fechaCambio)}</p>`;
    }

    const modal = document.createElement('div');
    modal.className = 'exercise-modal';
    modal.innerHTML = `
        <div class="modal-content">
            ${detallesHTML}
            <button onclick="this.closest('.exercise-modal').remove()" 
                    style="background: #6c757d; color: white; border: none; padding: 0.5rem 1rem; border-radius: 4px; cursor: pointer; margin-top: 1rem;">
                Cerrar
            </button>
        </div>
    `;

    document.body.appendChild(modal);

    modal.addEventListener('click', function (e) {
        if (e.target === modal) {
            modal.remove();
        }
    });
}

function logout() {
    if (confirm('¿Está seguro que desea cerrar sesión?')) {
        console.log('Cerrando sesión...');
        const form = document.createElement('form');
        form.method = 'POST';
        form.action = logoutUrl;

        const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        if (tokenInput) {
            const newTokenInput = document.createElement('input');
            newTokenInput.type = 'hidden';
            newTokenInput.name = '__RequestVerificationToken';
            newTokenInput.value = tokenInput.value;
            form.appendChild(newTokenInput);
        }

        document.body.appendChild(form);
        form.submit();
    }
}

// ================================
// ACTIVAR EVENT LISTENERS
// ================================
function activateEventListeners() {
    console.log('Activando event listeners...');

    // Event listeners para botones de editar
    document.querySelectorAll('.edit-btn').forEach(btn => {
        btn.removeEventListener('click', handleEditClick); // Remover listener anterior
        btn.addEventListener('click', handleEditClick);
    });

    // Event listeners para botones de eliminar
    document.querySelectorAll('.delete-btn').forEach(btn => {
        btn.removeEventListener('click', handleDeleteClick);
        btn.addEventListener('click', handleDeleteClick);
    });

    // Event listeners para elementos clickeables de detalles
    document.querySelectorAll('.detail-clickable').forEach(element => {
        element.removeEventListener('click', handleDetailClick);
        element.addEventListener('click', handleDetailClick);
    });

    console.log('Event listeners activados');
}

function handleEditClick(e) {
    e.preventDefault();
    e.stopPropagation();

    const btn = e.currentTarget;
    const type = btn.dataset.type;

    console.log('Botón editar clickeado:', type, btn.dataset);

    if (type === 'rutina') {
        editarRutina(
            btn.dataset.nombre,
            btn.dataset.descripcion,
            btn.dataset.objetivo,
            btn.dataset.nivel,
            btn.dataset.duracion,
            btn.dataset.fechainicio,
            btn.dataset.fechacambio
        );
    } else if (type === 'ejercicio') {
        editarEjercicio(btn.dataset.nombre, btn.dataset.descripcion, btn.dataset.categoria, btn.dataset.musculoobjetivo, btn.dataset.video);
    } else if (type === 'cliente') {
        editarCliente(
            btn.dataset.username,
            btn.dataset.nombre,
            btn.dataset.apellido1,
            btn.dataset.apellido2,
            btn.dataset.email,
            btn.dataset.peso,
            btn.dataset.estatura,
            btn.dataset.porcentajegrasa,
            btn.dataset.fechanacimiento,
            btn.dataset.objetivo,
            btn.dataset.tipoentrenamiento,
            btn.dataset.historialmedico
        );
    }
}
function handleDeleteClick(e) {
    e.preventDefault();
    e.stopPropagation();

    const btn = e.currentTarget;
    const type = btn.dataset.type;

    console.log('Botón eliminar clickeado:', type, btn.dataset);

    if (type === 'rutina') {
        eliminarRutina(btn.dataset.nombre);
    } else if (type === 'ejercicio') {
        eliminarEjercicio(btn.dataset.nombre);
    } else if (type === 'cliente') {
        eliminarCliente(btn.dataset.username);
    }
}

function handleDetailClick(e) {
    e.preventDefault();

    const element = e.currentTarget;
    const type = element.dataset.type;

    console.log('Detalle clickeado:', type, element.dataset);

    if (type === 'rutina') {
        verDetalleRutina(element.dataset.nombre, element.dataset.descripcion, element.dataset.objetivo);
    }
}

// ================================
// CONFIGURACIÓN DE EVENTOS INICIALES
// ================================
function setupInitialEvents() {
    console.log('Configurando eventos iniciales...');

    // Menú toggle
    const menuToggle = document.getElementById('menu-toggle');
    if (menuToggle) {
        menuToggle.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Menu toggle clickeado');
            toggleSidebar();
        });
    } else {
        console.warn('Menu toggle no encontrado');
    }

    // Items del menú lateral
    document.querySelectorAll('.menu-item').forEach(item => {
        item.addEventListener('click', function (e) {
            e.preventDefault();
            const section = this.dataset.section;
            console.log('Menu item clickeado:', section);
            if (section) {
                loadContent(section, this);
            }
        });
    });

    // Botones para mostrar/ocultar formularios
    const toggleRutinaBtn = document.getElementById('toggle-rutina-btn');
    if (toggleRutinaBtn) {
        toggleRutinaBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Toggle rutina clickeado');
            toggleFormularioRutina();
        });
    }

    const toggleEjercicioBtn = document.getElementById('toggle-ejercicio-btn');
    if (toggleEjercicioBtn) {
        toggleEjercicioBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Toggle ejercicio clickeado');
            toggleFormularioEjercicio();
        });
    }

    const toggleClienteBtn = document.getElementById('toggle-cliente-btn');
    if (toggleClienteBtn) {
        toggleClienteBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Toggle cliente clickeado');
            toggleFormularioCliente();
        });
    }

    // Botones de cancelar
    const cancelRutinaBtn = document.getElementById('cancel-rutina-btn');
    if (cancelRutinaBtn) {
        cancelRutinaBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Cancel rutina clickeado');
            toggleFormularioRutina();
        });
    }

    const cancelEjercicioBtn = document.getElementById('cancel-ejercicio-btn');
    if (cancelEjercicioBtn) {
        cancelEjercicioBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Cancel ejercicio clickeado');
            toggleFormularioEjercicio();
        });
    }

    const cancelClienteBtn = document.getElementById('cancel-cliente-btn');
    if (cancelClienteBtn) {
        cancelClienteBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Cancel cliente clickeado');
            toggleFormularioCliente();
        });
    }

    // Botones de refresh
    const refreshRutinasBtn = document.getElementById('refresh-rutinas-btn');
    if (refreshRutinasBtn) {
        refreshRutinasBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Refresh rutinas clickeado');
            refreshRutinas();
        });
    }

    const refreshEjerciciosBtn = document.getElementById('refresh-ejercicios-btn');
    if (refreshEjerciciosBtn) {
        refreshEjerciciosBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Refresh ejercicios clickeado');
            refreshEjercicios();
        });
    }

    const refreshClientesBtn = document.getElementById('refresh-clientes-btn');
    if (refreshClientesBtn) {
        refreshClientesBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Refresh clientes clickeado');
            refreshClientes();
        });
    }

    // Botón de logout
    const logoutBtn = document.getElementById('logout-btn');
    if (logoutBtn) {
        logoutBtn.addEventListener('click', function (e) {
            e.preventDefault();
            console.log('Logout clickeado');
            logout();
        });
    }

    // Configurar eventos de formularios
   
    setupFormEvents();
    setupSearchEvents();
    setupFormInterceptors();
    console.log('Eventos iniciales configurados correctamente');
}

function setupFormEvents() {
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function (e) {
            console.log('Formulario enviado:', form.id || form.className);
            const submitBtn = form.querySelector('.submit-btn');
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '⏳ Procesando...';

                // Restaurar botón después de un tiempo
                setTimeout(() => {
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        const isEditing = submitBtn.textContent.includes('Guardar');
                        submitBtn.innerHTML = isEditing ? 'Guardar Cambios' : 'Crear';
                    }
                }, 5000);
            }
        });
    });
}

// ================================
// FUNCIONES DE NAVEGACIÓN CON TECLADO
// ================================
function setupKeyboardNavigation() {
    document.addEventListener('keydown', function (e) {
        // Escape para cerrar modales y formularios
        if (e.key === 'Escape') {
            const modal = document.querySelector('.exercise-modal');
            if (modal) {
                modal.remove();
                return;
            }

            // Cerrar formularios abiertos
            const formulariosAbiertos = [
                document.getElementById('formulario-rutina'),
                document.getElementById('formulario-ejercicio'),
                document.getElementById('formulario-cliente')
            ].filter(f => f && f.style.display === 'block');

            if (formulariosAbiertos.length > 0) {
                formulariosAbiertos.forEach(formulario => {
                    const toggleBtn = formulario.id.replace('formulario-', 'toggle-') + '-btn';
                    const btn = document.getElementById(toggleBtn);
                    if (btn) btn.click();
                });
            }
        }

        // Navegación con Alt + número
        if (e.altKey && !e.shiftKey && !e.ctrlKey) {
            const secciones = ['rutinas', 'ejercicios', 'clientes', 'settings'];
            const numero = parseInt(e.key);

            if (numero >= 1 && numero <= secciones.length) {
                const seccion = secciones[numero - 1];
                const menuItem = document.querySelector(`.menu-item[data-section="${seccion}"]`);
                if (menuItem) {
                    loadContent(seccion, menuItem);
                    e.preventDefault();
                }
            }
        }
    });
}

// ================================
// FUNCIONES DE UTILIDAD ADICIONALES
// ================================
function debugInfo() {
    console.log('=== INFORMACIÓN DE DEBUG ===');
    console.log('Current Section:', currentSection);
    console.log('API URLs:', apiUrls);
    console.log('Edit/Delete URLs:', editDeleteUrls);
    console.log('Logout URL:', logoutUrl);

    const elementos = [
        'menu-toggle', 'sidebar', 'rutinas-content', 'ejercicios-content',
        'clientes-content', 'settings-content', 'toggle-rutina-btn',
        'toggle-ejercicio-btn', 'toggle-cliente-btn'
    ];

    elementos.forEach(id => {
        const elemento = document.getElementById(id);
        console.log(`${id}: ${elemento ? 'ENCONTRADO' : 'NO ENCONTRADO'}`);
    });

    const menuItems = document.querySelectorAll('.menu-item');
    console.log(`Menu items encontrados: ${menuItems.length}`);

    const editBtns = document.querySelectorAll('.edit-btn');
    const deleteBtns = document.querySelectorAll('.delete-btn');
    console.log(`Botones de editar: ${editBtns.length}`);
    console.log(`Botones de eliminar: ${deleteBtns.length}`);
}
function setSearchUrls(urls) {
    searchUrls = urls;
    console.log('URLs de búsqueda configuradas:', searchUrls);
}

// ================================
// FUNCIONES DE BÚSQUEDA
// ================================
function buscarRutinas() {
    const searchInput = document.getElementById('search-rutinas');
    const searchTerm = searchInput ? searchInput.value : '';

    console.log('Buscando rutinas con término:', searchTerm);

    if (!searchUrls.buscarRutinas) {
        console.warn('URL de búsqueda de rutinas no configurada');
        return;
    }

    const searchBtn = document.getElementById('search-rutinas-btn');
    if (searchBtn) {
        searchBtn.disabled = true;
        searchBtn.innerHTML = '🔍 Buscando...';
    }

    const formData = new FormData();
    formData.append('searchTerm', searchTerm);
    formData.append('__RequestVerificationToken', getToken());

    fetch(searchUrls.buscarRutinas, {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            console.log('Resultados de búsqueda de rutinas:', data);
            if (data.success) {
                updateRutinasDisplay(data.data);
                showAlert(data.message, 'success');
            } else {
                showAlert('Error al buscar rutinas: ' + (data.error || 'Error desconocido'), 'error');
            }
        })
        .catch(error => {
            console.error('Error en búsqueda de rutinas:', error);
            showAlert('Error de conexión al buscar rutinas', 'error');
        })
        .finally(() => {
            if (searchBtn) {
                searchBtn.disabled = false;
                searchBtn.innerHTML = '🔍 Buscar';
            }
        });
}

function buscarEjercicios() {
    const searchInput = document.getElementById('search-ejercicios');
    const searchTerm = searchInput ? searchInput.value : '';

    console.log('Buscando ejercicios con término:', searchTerm);

    if (!searchUrls.buscarEjercicios) {
        console.warn('URL de búsqueda de ejercicios no configurada');
        return;
    }

    const searchBtn = document.getElementById('search-ejercicios-btn');
    if (searchBtn) {
        searchBtn.disabled = true;
        searchBtn.innerHTML = '🔍 Buscando...';
    }

    const formData = new FormData();
    formData.append('searchTerm', searchTerm);
    formData.append('__RequestVerificationToken', getToken());

    fetch(searchUrls.buscarEjercicios, {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            console.log('Resultados de búsqueda de ejercicios:', data);
            if (data.success) {
                updateEjerciciosDisplay(data.data);
                showAlert(data.message, 'success');
            } else {
                showAlert('Error al buscar ejercicios: ' + (data.error || 'Error desconocido'), 'error');
            }
        })
        .catch(error => {
            console.error('Error en búsqueda de ejercicios:', error);
            showAlert('Error de conexión al buscar ejercicios', 'error');
        })
        .finally(() => {
            if (searchBtn) {
                searchBtn.disabled = false;
                searchBtn.innerHTML = '🔍 Buscar';
            }
        });
}

function buscarClientes() {
    const searchInput = document.getElementById('search-clientes');
    const searchTerm = searchInput ? searchInput.value : '';

    console.log('Buscando clientes con término:', searchTerm);

    if (!searchUrls.buscarClientes) {
        console.warn('URL de búsqueda de clientes no configurada');
        return;
    }

    const searchBtn = document.getElementById('search-clientes-btn');
    if (searchBtn) {
        searchBtn.disabled = true;
        searchBtn.innerHTML = '🔍 Buscando...';
    }

    const formData = new FormData();
    formData.append('searchTerm', searchTerm);
    formData.append('__RequestVerificationToken', getToken());

    fetch(searchUrls.buscarClientes, {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            console.log('Resultados de búsqueda de clientes:', data);
            if (data.success) {
                updateClientesDisplay(data.data);
                showAlert(data.message, 'success');
            } else {
                showAlert('Error al buscar clientes: ' + (data.error || 'Error desconocido'), 'error');
            }
        })
        .catch(error => {
            console.error('Error en búsqueda de clientes:', error);
            showAlert('Error de conexión al buscar clientes', 'error');
        })
        .finally(() => {
            if (searchBtn) {
                searchBtn.disabled = false;
                searchBtn.innerHTML = '🔍 Buscar';
            }
        });
}

// ================================
// FUNCIÓN DE NAVEGACIÓN A DETALLES
// ================================
function verDetalleRutina(nombre, descripcion, objetivo) {
    console.log('Navegando a detalles de rutina:', nombre);
    console.log('Descripción:', descripcion);
    console.log('Objetivo:', objetivo);

    if (!editDeleteUrls.verDetallesRutina) {
        console.warn('URL de detalles de rutina no configurada');
        showAlert('Error: URL de navegación no configurada', 'error');
        return;
    }

    // Crear formulario para enviar datos por GET
    const form = document.createElement('form');
    form.method = 'GET';
    form.action = editDeleteUrls.verDetallesRutina;

    // Agregar nombre de rutina como parámetro
    const nombreInput = document.createElement('input');
    nombreInput.type = 'hidden';
    nombreInput.name = 'nombre';
    nombreInput.value = nombre || '';
    form.appendChild(nombreInput);

    // Agregar descripción como parámetro
    const descripcionInput = document.createElement('input');
    descripcionInput.type = 'hidden';
    descripcionInput.name = 'DescripcionRutina';
    descripcionInput.value = descripcion || '';
    form.appendChild(descripcionInput);

    // Agregar objetivo como parámetro
    const objetivoInput = document.createElement('input');
    objetivoInput.type = 'hidden';
    objetivoInput.name = 'RutinaObjetivo';
    objetivoInput.value = objetivo || '';
    form.appendChild(objetivoInput);

    // Enviar formulario
    document.body.appendChild(form);
    form.submit();

    // Limpiar el formulario después de enviarlo
    document.body.removeChild(form);
}

// Event listener para elementos clickeables - ACTUALIZADO
document.addEventListener('click', function (e) {
    const clickableElement = e.target.closest('.detail-clickable');

    if (clickableElement) {
        e.preventDefault();
        e.stopPropagation();

        const tipo = clickableElement.getAttribute('data-type');

        if (tipo === 'rutina') {
            const nombre = clickableElement.getAttribute('data-nombre');
            const descripcion = clickableElement.getAttribute('data-descripcion');
            const objetivo = clickableElement.getAttribute('data-objetivo');

            console.log('Click en rutina detectado:', { nombre, descripcion, objetivo });
            verDetalleRutina(nombre, descripcion, objetivo);
        }
    }
});
// ================================
// FUNCIONES DE LIMPIEZA DE BÚSQUEDA
// ================================
function limpiarBusquedaRutinas() {
    const searchInput = document.getElementById('search-rutinas');
    if (searchInput) {
        searchInput.value = '';
        refreshRutinas(); // Mostrar todas las rutinas
    }
}

function limpiarBusquedaEjercicios() {
    const searchInput = document.getElementById('search-ejercicios');
    if (searchInput) {
        searchInput.value = '';
        refreshEjercicios(); // Mostrar todos los ejercicios
    }
}

function limpiarBusquedaClientes() {
    const searchInput = document.getElementById('search-clientes');
    if (searchInput) {
        searchInput.value = '';
        refreshClientes(); // Mostrar todos los clientes
    }
}

// ================================
// ACTUALIZAR FUNCIÓN handleDetailClick
// ================================
function handleDetailClick(e) {
    e.preventDefault();

    const element = e.currentTarget;
    const type = element.dataset.type;

    console.log('Detalle clickeado:', type, element.dataset);

    if (type === 'rutina') {
        // Navegar a la página de detalles en lugar de mostrar modal
        verDetalleRutina(element.dataset.nombre, element.dataset.descripcion, element.dataset.objetivo);
    }
}

// ================================
// CONFIGURAR EVENTOS DE BÚSQUEDA
// ================================
function setupSearchEvents() {
    console.log('Configurando eventos de búsqueda...');

    // Botones de búsqueda
    const searchRutinasBtn = document.getElementById('search-rutinas-btn');
    if (searchRutinasBtn) {
        searchRutinasBtn.addEventListener('click', function (e) {
            e.preventDefault();
            buscarRutinas();
        });
    }

    const searchEjerciciosBtn = document.getElementById('search-ejercicios-btn');
    if (searchEjerciciosBtn) {
        searchEjerciciosBtn.addEventListener('click', function (e) {
            e.preventDefault();
            buscarEjercicios();
        });
    }

    const searchClientesBtn = document.getElementById('search-clientes-btn');
    if (searchClientesBtn) {
        searchClientesBtn.addEventListener('click', function (e) {
            e.preventDefault();
            buscarClientes();
        });
    }

    // Botones de limpiar búsqueda
    const clearRutinasBtn = document.getElementById('clear-rutinas-btn');
    if (clearRutinasBtn) {
        clearRutinasBtn.addEventListener('click', function (e) {
            e.preventDefault();
            limpiarBusquedaRutinas();
        });
    }

    const clearEjerciciosBtn = document.getElementById('clear-ejercicios-btn');
    if (clearEjerciciosBtn) {
        clearEjerciciosBtn.addEventListener('click', function (e) {
            e.preventDefault();
            limpiarBusquedaEjercicios();
        });
    }

    const clearClientesBtn = document.getElementById('clear-clientes-btn');
    if (clearClientesBtn) {
        clearClientesBtn.addEventListener('click', function (e) {
            e.preventDefault();
            limpiarBusquedaClientes();
        });
    }

    // Búsqueda en tiempo real con Enter
    const searchInputs = [
        { id: 'search-rutinas', func: buscarRutinas },
        { id: 'search-ejercicios', func: buscarEjercicios },
        { id: 'search-clientes', func: buscarClientes }
    ];

    searchInputs.forEach(input => {
        const element = document.getElementById(input.id);
        if (element) {
            element.addEventListener('keypress', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    input.func();
                }
            });

            // Búsqueda automática después de 500ms de inactividad
            let searchTimeout;
            element.addEventListener('input', function () {
                clearTimeout(searchTimeout);
                searchTimeout = setTimeout(() => {
                    input.func();
                }, 500);
            });
        }
    });

    console.log('Eventos de búsqueda configurados');
}

// ================================
// INICIALIZACIÓN PRINCIPAL
// ================================
document.addEventListener('DOMContentLoaded', function () {
    console.log('=== INICIANDO APLICACIÓN PROYECTO FIT ===');

    // Configurar eventos iniciales
    setupInitialEvents();

    // Configurar navegación con teclado
    setupKeyboardNavigation();

    // Activar event listeners para elementos existentes
    activateEventListeners();

    // Configurar sección inicial si está disponible
    if (typeof appConfig !== 'undefined' && appConfig.activeSection) {
        currentSection = appConfig.activeSection;
        console.log('Sección inicial configurada:', currentSection);

        // Asegurar que la sección activa esté visible
        const activeMenuItem = document.querySelector(`.menu-item[data-section="${currentSection}"]`);
        if (activeMenuItem) {
            activeMenuItem.classList.add('active');
        }
    }

    // Mostrar información de debug en consola
    setTimeout(() => {
        debugInfo();
        console.log('=== APLICACIÓN INICIADA CORRECTAMENTE ===');
    }, 1000);
});
// ================================
// INTERCEPTOR DE FORMULARIOS
// ================================
function setupFormInterceptors() {
    console.log('Configurando interceptores de formularios...');

    // Interceptar formulario de clientes
    const formCliente = document.querySelector('#formulario-cliente form');
    if (formCliente) {
        formCliente.addEventListener('submit', function (e) {
            console.log('=== FORMULARIO CLIENTE ENVIÁNDOSE ===');

            // Capturar valores actuales de los inputs
            const pesoInput = this.querySelector('input[name="Peso"]');
            const estaturaInput = this.querySelector('input[name="Estatura"]');
            const porcentajeInput = this.querySelector('input[name="PorcentajeGrasa"]');
            const objetivoInput = this.querySelector('input[name="Objetivo"]');
            const tipoInput = this.querySelector('input[name="TipoEntrenamiento"]');
            const historialInput = this.querySelector('textarea[name="HistorialMedico"]');

            console.log('Valores capturados antes de enviar:');
            console.log('  Peso:', pesoInput?.value);
            console.log('  Estatura:', estaturaInput?.value);
            console.log('  % Grasa:', porcentajeInput?.value);
            console.log('  Objetivo:', objetivoInput?.value);
            console.log('  Tipo Entrenamiento:', tipoInput?.value);
            console.log('  Historial:', historialInput?.value);

            // NO prevenir el envío, solo loguear
        });
    }
}

// ================================
// EXPORTAR FUNCIONES GLOBALES
// ================================
window.ProyectoFit = {
    loadContent,
    toggleSidebar,
    toggleFormularioRutina,
    toggleFormularioEjercicio,
    toggleFormularioCliente,
    refreshRutinas,
    refreshEjercicios,
    refreshClientes,
    showAlert,
    debugInfo,
    activateEventListeners,
    setupInitialEvents,
    buscarRutinas,
    buscarEjercicios,
    buscarClientes,
    formatearFechaParaInput,
    formatearFecha,
    limpiarBusquedaRutinas,
    limpiarBusquedaEjercicios,
    limpiarBusquedaClientes,
    verDetalleRutina,
    setSearchUrls,
    setupSearchEvents
};
window.formatearFechaParaInput = formatearFechaParaInput;
console.log('MenuPrincipal JS corregido cargado completamente');
console.log('Funciones disponibles en window.ProyectoFit:', Object.keys(window.ProyectoFit));

document.addEventListener('DOMContentLoaded', function () {
    const alerts = document.querySelectorAll('.alert.success');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-20px)';
            setTimeout(() => alert.remove(), 300);
        }, 3000); // Se oculta después de 3 segundos
    });
});

// ===================================
// CUSTOM NUMBER INPUT CONTROLS
// ===================================
function initializeNumberInputs() {
    const numberInputs = document.querySelectorAll('input[type="number"]');

    numberInputs.forEach(input => {
        // Verificar si ya tiene wrapper
        if (input.parentElement.classList.contains('number-input-wrapper')) {
            return;
        }

        // Crear wrapper
        const wrapper = document.createElement('div');
        wrapper.className = 'number-input-wrapper';

        // Crear controles
        const controls = document.createElement('div');
        controls.className = 'number-controls';

        const btnUp = document.createElement('button');
        btnUp.className = 'number-btn';
        btnUp.type = 'button';
        btnUp.innerHTML = '▲';
        btnUp.setAttribute('tabindex', '-1');

        const btnDown = document.createElement('button');
        btnDown.className = 'number-btn';
        btnDown.type = 'button';
        btnDown.innerHTML = '▼';
        btnDown.setAttribute('tabindex', '-1');

        controls.appendChild(btnUp);
        controls.appendChild(btnDown);

        // Envolver input
        input.parentNode.insertBefore(wrapper, input);
        wrapper.appendChild(input);
        wrapper.appendChild(controls);

        // Obtener step y valores min/max
        const step = parseFloat(input.step) || 1;
        const min = input.min !== '' ? parseFloat(input.min) : null;
        const max = input.max !== '' ? parseFloat(input.max) : null;

        // Event listeners
        btnUp.addEventListener('click', function (e) {
            e.preventDefault();
            const currentValue = parseFloat(input.value) || 0;
            const newValue = currentValue + step;

            if (max === null || newValue <= max) {
                input.value = newValue;
                input.dispatchEvent(new Event('input', { bubbles: true }));
                input.dispatchEvent(new Event('change', { bubbles: true }));
            }
        });

        btnDown.addEventListener('click', function (e) {
            e.preventDefault();
            const currentValue = parseFloat(input.value) || 0;
            const newValue = currentValue - step;

            if (min === null || newValue >= min) {
                input.value = newValue;
                input.dispatchEvent(new Event('input', { bubbles: true }));
                input.dispatchEvent(new Event('change', { bubbles: true }));
            }
        });
    });
}

// Inicializar cuando el DOM esté listo
document.addEventListener('DOMContentLoaded', function () {
    initializeNumberInputs();
});

// Reinicializar cuando se muestren formularios
const formObserver = new MutationObserver(function (mutations) {
    mutations.forEach(function (mutation) {
        if (mutation.type === 'attributes' && mutation.attributeName === 'style') {
            const target = mutation.target;
            if (target.classList.contains('form-container') &&
                target.style.display !== 'none') {
                setTimeout(initializeNumberInputs, 100);
            }
        }
    });
});

// Observar cambios en formularios
document.addEventListener('DOMContentLoaded', function () {
    const formContainers = document.querySelectorAll('.form-container');
    formContainers.forEach(container => {
        formObserver.observe(container, { attributes: true });
    });
});