// RutinaEjercicios.js - Archivo JavaScript corregido y completo

// Variables globales
let config = {};
let ejerciciosDisponibles = [];
let ejerciciosRutina = [];
let categorias = [];
let subcategorias = {};

// FUNCIÓN PRINCIPAL DE INICIALIZACIÓN
function inicializarRutinaEjercicios(appConfig) {
    console.log('Iniciando inicializarRutinaEjercicios...');
    config = appConfig;
    console.log('Configuración cargada:', config);

    // Inicializar eventos
    inicializarEventos();

    // Cargar datos iniciales
    cargarDatosIniciales();
}

// INICIALIZACIÓN DE EVENTOS
function inicializarEventos() {
    console.log('Inicializando eventos...');

    // Botón agregar ejercicio
    const btnAgregar = document.getElementById('add-ejercicio-btn');
    if (btnAgregar) {
        btnAgregar.addEventListener('click', mostrarFormularioAgregar);
        console.log('Evento agregado: add-ejercicio-btn');
    }

    // Botón cancelar ejercicio
    const btnCancelar = document.getElementById('cancel-ejercicio-btn');
    if (btnCancelar) {
        btnCancelar.addEventListener('click', ocultarFormularioAgregar);
    }

    // Formulario agregar ejercicio
    const formAgregar = document.getElementById('form-agregar-ejercicio');
    if (formAgregar) {
        formAgregar.addEventListener('submit', manejarAgregarEjercicio);
    }

    // Botón agregar categoría
    const btnCategoria = document.getElementById('add-categoria-btn');
    if (btnCategoria) {
        btnCategoria.addEventListener('click', mostrarFormularioCategoria);
        console.log('Evento agregado: add-categoria-btn');
    }

    // Botón cancelar categoría
    const btnCancelarCat = document.getElementById('cancel-categoria-btn');
    if (btnCancelarCat) {
        btnCancelarCat.addEventListener('click', ocultarFormularioCategoria);
    }

    // Formulario crear categoría
    const formCategoria = document.getElementById('form-crear-categoria');
    if (formCategoria) {
        formCategoria.addEventListener('submit', manejarCrearCategoria);
        console.log('Evento agregado: form-crear-categoria');
    }

    // Botón cancelar subcategoría
    const btnCancelarSubcat = document.getElementById('cancel-subcategoria-btn');
    if (btnCancelarSubcat) {
        btnCancelarSubcat.addEventListener('click', ocultarFormularioSubcategoria);
    }

    // Formulario crear subcategoría
    const formSubcategoria = document.getElementById('form-crear-subcategoria');
    if (formSubcategoria) {
        formSubcategoria.addEventListener('submit', manejarCrearSubcategoria);
    }

    // Formulario editar ejercicio
    const formEditar = document.getElementById('form-editar-ejercicio');
    if (formEditar) {
        formEditar.addEventListener('submit', manejarEditarEjercicio);
    }

    // Botón refrescar
    const btnRefresh = document.getElementById('refresh-ejercicios-btn');
    if (btnRefresh) {
        btnRefresh.addEventListener('click', cargarEjerciciosRutina);
    }

    // Botón asignar rutina
    const btnAsignar = document.getElementById('assign-rutina-btn');
    if (btnAsignar) {
        btnAsignar.addEventListener('click', mostrarModalAsignar);
    }

    // Formulario asignar rutina
    const formAsignar = document.getElementById('form-asignar-rutina');
    if (formAsignar) {
        formAsignar.addEventListener('submit', manejarAsignarRutina);
    }

    // Botón logout
    const btnLogout = document.getElementById('logout-btn');
    if (btnLogout) {
        btnLogout.addEventListener('click', function () {
            window.location.href = config.urls.logout;
        });
    }

    // Cerrar modales
    const closeButtons = document.querySelectorAll('.close-modal');
    closeButtons.forEach(btn => {
        btn.addEventListener('click', cerrarModales);
    });

    // Cerrar modales al hacer clic fuera
    window.addEventListener('click', function (event) {
        const modales = document.querySelectorAll('.modal');
        modales.forEach(modal => {
            if (event.target === modal) {
                modal.style.display = 'none';
            }
        });
    });
}

// CARGA DE DATOS INICIALES
async function cargarDatosIniciales() {
    try {
        console.log('Iniciando carga de datos iniciales...');
        await cargarEjerciciosDisponibles();
        await cargarEjerciciosRutina();
        console.log('Datos iniciales cargados correctamente');
    } catch (error) {
        console.error('Error cargando datos iniciales:', error);
        mostrarMensaje('Error al cargar los datos iniciales', 'error');
    }
}

// CARGAR EJERCICIOS DISPONIBLES
async function cargarEjerciciosDisponibles() {
    try {
        console.log('Cargando ejercicios disponibles...');

        const response = await fetch(config.urls.obtenerEjerciciosDisponibles, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            }
        });

        const data = await response.json();
        console.log('Respuesta de ejercicios disponibles:', data);

        if (data.success) {
            ejerciciosDisponibles = data.data || [];
            console.log('Ejercicios disponibles cargados:', ejerciciosDisponibles.length);
            poblarSelectEjercicios();
        } else {
            console.error('Error al obtener ejercicios disponibles:', data.error);
            mostrarMensaje(data.error || 'Error al cargar ejercicios disponibles', 'error');
        }
    } catch (error) {
        console.error('Error en la petición de ejercicios disponibles:', error);
        mostrarMensaje('Error de conexión al cargar ejercicios disponibles', 'error');
    }
}

// POBLAR SELECT DE EJERCICIOS
function poblarSelectEjercicios() {
    console.log('Poblando select de ejercicios...');
    const select = document.getElementById('ejercicio-select');
    if (!select) {
        console.warn('No se encontró el elemento ejercicio-select');
        return;
    }

    select.innerHTML = '<option value="">Seleccione un ejercicio...</option>';

    if (ejerciciosDisponibles && ejerciciosDisponibles.length > 0) {
        ejerciciosDisponibles.forEach(ejercicio => {
            const option = document.createElement('option');
            option.value = ejercicio.Nombre || ejercicio.Nombre_Ejercicio || 'Sin nombre';
            const categoria = ejercicio.Categoria || 'Sin categoría';
            option.textContent = `${option.value} (${categoria})`;
            select.appendChild(option);
        });
        console.log(`Se agregaron ${ejerciciosDisponibles.length} ejercicios al select`);
    }
}

// CARGAR EJERCICIOS DE RUTINA
async function cargarEjerciciosRutina() {
    try {
        mostrarCargando();

        const response = await fetch(config.urls.obtenerEjerciciosRutina, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            }
        });

        const data = await response.json();
        console.log('Respuesta ejercicios rutina:', data);

        if (data.success) {
            ejerciciosRutina = data.data || [];
            mostrarEjerciciosRutina();
            actualizarSelectCategorias();
        } else {
            console.error('Error al obtener ejercicios de rutina:', data.error);
            mostrarMensaje(data.error, 'error');
        }
    } catch (error) {
        console.error('Error en la petición de ejercicios de rutina:', error);
        mostrarMensaje('Error al cargar ejercicios de la rutina', 'error');
    }
}
function toggleCategoria(catId) {
    const header = event.currentTarget;
    const content = document.getElementById(catId);

    if (content.classList.contains('show')) {
        content.classList.remove('show');
        header.classList.remove('expanded');
        header.classList.add('collapsed');
    } else {
        content.classList.add('show');
        header.classList.add('expanded');
        header.classList.remove('collapsed');
    }
}

// TOGGLE SUBCATEGORÍA
function toggleSubcategoria(subcatId) {
    const header = event.currentTarget;
    const content = document.getElementById(subcatId);

    if (content.classList.contains('show')) {
        content.classList.remove('show');
        header.classList.remove('expanded');
        header.classList.add('collapsed');
    } else {
        content.classList.add('show');
        header.classList.add('expanded');
        header.classList.remove('collapsed');
    }
}

// MOSTRAR EJERCICIOS DE RUTINA
// MOSTRAR EJERCICIOS DE RUTINA - CORREGIDO
function mostrarEjerciciosRutina() {
    const container = document.getElementById('ejercicios-data');
    if (!container) return;

    console.log('Ejercicios recibidos:', ejerciciosRutina);

    if (ejerciciosRutina.length === 0) {
        container.innerHTML = `
            <div class="no-data">
                <p>No hay ejercicios en esta rutina</p>
                <p>Utiliza los botones para crear categorías o agregar ejercicios</p>
            </div>
        `;
        return;
    }


    // Separar ejercicios sin categoría
    const sinCategoria = ejerciciosRutina.filter(e =>
        (!e.Categoria || e.Categoria.trim() === '') &&
        e.Nombre_Ejercicio &&
        e.Nombre_Ejercicio.trim() !== '' &&
        !esRegistroDeCategoria(e)
    );

    const porCategoria = {};

    // Procesar todos los registros
    ejerciciosRutina.forEach(ejercicio => {
        if (ejercicio.Categoria && ejercicio.Categoria.trim() !== '') {
            if (!porCategoria[ejercicio.Categoria]) {
                porCategoria[ejercicio.Categoria] = {
                    descripcion: '',
                    subcategorias: {},
                    ejercicios: []
                };
            }

            if (esRegistroDeCategoria(ejercicio)) {
                if (ejercicio.Subcategoria && ejercicio.Subcategoria.trim() !== '') {
                    if (!porCategoria[ejercicio.Categoria].subcategorias[ejercicio.Subcategoria]) {
                        porCategoria[ejercicio.Categoria].subcategorias[ejercicio.Subcategoria] = [];
                    }
                } else {
                    if (ejercicio.DescripcionCategoria) {
                        porCategoria[ejercicio.Categoria].descripcion = ejercicio.DescripcionCategoria;
                    }
                }
            }
            else if (ejercicio.Subcategoria && ejercicio.Subcategoria.trim() !== '') {
                if (!porCategoria[ejercicio.Categoria].subcategorias[ejercicio.Subcategoria]) {
                    porCategoria[ejercicio.Categoria].subcategorias[ejercicio.Subcategoria] = [];
                }
                porCategoria[ejercicio.Categoria].subcategorias[ejercicio.Subcategoria].push(ejercicio);
            }
            else {
                porCategoria[ejercicio.Categoria].ejercicios.push(ejercicio);
            }
        }
    });

    let html = '';
    let categoriaIndex = 0;

    // Renderizar categorías con colapsables
    Object.keys(porCategoria).sort().forEach(categoria => {
        const catId = `cat-${categoriaIndex++}`;

        html += `
            <div class="categoria-section">
                <div class="categoria-header expanded" onclick="toggleCategoria('${catId}')">
                    <div class="categoria-title">
                        <h3>📁 ${categoria}</h3>
                        ${porCategoria[categoria].descripcion ?
                `<p class="categoria-descripcion">${porCategoria[categoria].descripcion}</p>` : ''}
                    </div>
                    <div class="categoria-actions" onclick="event.stopPropagation()">
                        <button class="delete-categoria-btn" onclick="window.eliminarEjercicio('[CATEGORÍA: ${escaparComillas(categoria)}]', 0, '${escaparComillas(categoria)}', '')" title="Eliminar categoría">
                            🗑️
                        </button>
                        <button class="add-subcategoria-btn" onclick="window.mostrarFormularioSubcategoriaInline('${escaparComillas(categoria)}', '${catId}')">
                            ➕ Subcategoría
                        </button>
                        <button class="add-ejercicio-cat-btn" onclick="window.mostrarFormularioAgregarInline('${escaparComillas(categoria)}', '', '${catId}')">
                            ➕ Ejercicio
                        </button>
                    </div>
                </div>
                <div class="categoria-content show" id="${catId}">
                    <!-- Formulario inline para subcategoría -->
                    <div class="form-container-inline" id="form-subcat-${catId}"></div>
                    
                    <!-- Formulario inline para ejercicio -->
                    <div class="form-container-inline" id="form-ejercicio-${catId}"></div>
        `;

        // Ejercicios directos de la categoría
        if (porCategoria[categoria].ejercicios.length > 0) {
            html += '<div class="ejercicios-categoria"><div class="ejercicios-grid">';
            porCategoria[categoria].ejercicios
                .sort((a, b) => (a.OrdenEnGrupo || 0) - (b.OrdenEnGrupo || 0))
                .forEach(ejercicio => {
                    html += generarHTMLEjercicio(ejercicio);
                });
            html += '</div></div>';
        }

        // Subcategorías con colapsables
        let subcatIndex = 0;
        Object.keys(porCategoria[categoria].subcategorias).sort().forEach(subcategoria => {
            const subcatId = `subcat-${catId}-${subcatIndex++}`;

            html += `
                <div class="subcategoria-section">
                    <div class="subcategoria-header expanded" onclick="toggleSubcategoria('${subcatId}')">
                        <h4>📂 ${subcategoria}</h4>
                        <div class="categoria-actions" onclick="event.stopPropagation()">
                            <button class="delete-categoria-btn" onclick="window.eliminarEjercicio('[CATEGORÍA: ${escaparComillas(categoria)} - ${escaparComillas(subcategoria)}]', 0, '${escaparComillas(categoria)}', '${escaparComillas(subcategoria)}')" title="Eliminar subcategoría">
                                🗑️
                            </button>
                            <button class="add-ejercicio-cat-btn" onclick="window.mostrarFormularioAgregarInline('${escaparComillas(categoria)}', '${escaparComillas(subcategoria)}', '${subcatId}')">
                                ➕ Ejercicio
                            </button>
                        </div>
                    </div>
                    <div class="subcategoria-content show" id="${subcatId}">
                        <!-- Formulario inline para ejercicio en subcategoría -->
                        <div class="form-container-inline" id="form-ejercicio-${subcatId}"></div>
                        
                        <div class="ejercicios-subcategoria"><div class="ejercicios-grid">
            `;

            porCategoria[categoria].subcategorias[subcategoria]
                .sort((a, b) => (a.OrdenEnGrupo || 0) - (b.OrdenEnGrupo || 0))
                .forEach(ejercicio => {
                    html += generarHTMLEjercicio(ejercicio);
                });

            html += '</div></div></div></div>';
        });

        html += '</div></div>';
    });

    // Ejercicios sin categoría
    if (sinCategoria.length > 0) {
        html += `
            <div class="sin-categoria-section">
                <div class="sin-categoria-header">
                    <h3>Ejercicios sin categoría</h3>
                </div>
                <div class="ejercicios-grid">
        `;
        sinCategoria
            .sort((a, b) => (a.Orden || 0) - (b.Orden || 0))
            .forEach(ejercicio => {
                html += generarHTMLEjercicio(ejercicio);
            });
        html += '</div></div>';
    }

    container.innerHTML = html;
    document.querySelectorAll('.categoria-header').forEach(header => {
        header.classList.add('collapsed'); // Cerradas por defecto
    });
    document.querySelector('.rutina-info-header')?.addEventListener('click', function () {
        this.classList.toggle('collapsed');
    });
}
// NUEVA FUNCIÓN: Detectar si un registro es de categoría/subcategoría

// NUEVA FUNCIÓN: Detectar si un registro es de categoría/subcategoría
function esRegistroDeCategoria(ejercicio) {
    // Un registro es de categoría si:
    // 1. El nombre empieza con [CATEGORÍA:
    // 2. No tiene Series ni Repeticiones (es solo una cabecera)
    // 3. Tiene OrdenEnGrupo = 0 o null (algunas versiones)

    if (!ejercicio) return false;

    const nombreEsCabecera = ejercicio.Nombre_Ejercicio &&
        ejercicio.Nombre_Ejercicio.startsWith('[CATEGORÍA:');

    const noTieneDatos = (!ejercicio.Series || ejercicio.Series === 0) &&
        (!ejercicio.Repeticiones || ejercicio.Repeticiones === 0);

    return nombreEsCabecera || (ejercicio.Categoria && noTieneDatos && ejercicio.DescripcionCategoria);
}
// NUEVA FUNCIÓN: Escapar comillas para onclick
function escaparComillas(texto) {
    if (!texto) return '';
    return texto.replace(/'/g, "\\'").replace(/"/g, '&quot;');
}
// GENERAR HTML DE EJERCICIO
function generarHTMLEjercicio(ejercicio) {
    const videoURL = procesarVideoURL(ejercicio.VideoURL);

    // CRÍTICO: Para ejercicios sin categoría, usar Orden en lugar de OrdenEnGrupo
    const ordenParaEditar = (ejercicio.Categoria && ejercicio.Categoria.trim() !== '')
        ? ejercicio.OrdenEnGrupo
        : ejercicio.Orden;

    console.log(`Card: ${ejercicio.Nombre_Ejercicio}, Cat: ${ejercicio.Categoria}, Orden: ${ejercicio.Orden}, OrdenEnGrupo: ${ejercicio.OrdenEnGrupo}`);

    return `
        <div class="ejercicio-card" data-orden="${ordenParaEditar}">
            <div class="ejercicio-header">
                <h4>${ejercicio.Nombre_Ejercicio}</h4>
                <div class="ejercicio-actions">
                    <button class="edit-btn" onclick="window.editarEjercicio('${escaparComillas(ejercicio.Nombre_Ejercicio)}', ${ordenParaEditar}, '${escaparComillas(ejercicio.Categoria || '')}', '${escaparComillas(ejercicio.Subcategoria || '')}')" title="Editar ejercicio">✏️</button>
                    <button class="delete-btn" onclick="window.eliminarEjercicio('${escaparComillas(ejercicio.Nombre_Ejercicio)}', ${ordenParaEditar}, '${escaparComillas(ejercicio.Categoria || '')}', '${escaparComillas(ejercicio.Subcategoria || '')}')" title="Eliminar ejercicio">🗑️</button>
                </div>
            </div>
            ${generarDetallesEjercicio(ejercicio)}
        </div>
    `;
}
// GENERAR DETALLES DE EJERCICIO
function generarDetallesEjercicio(ejercicio) {
    const videoURL = procesarVideoURL(ejercicio.VideoURL);
    const tieneVideo = videoURL !== null;

    return `
        <div class="ejercicio-info">
            ${ejercicio.Descripcion ? `<p class="descripcion">${ejercicio.Descripcion}</p>` : ''}
            ${ejercicio.MusculoObjetivo ? `<p class="musculo-objetivo"><strong>Músculo:</strong> ${ejercicio.MusculoObjetivo}</p>` : ''}
        </div>
        
        <div class="ejercicio-detalles">
            <div class="detalle-item">
                <span class="detalle-label">Series:</span>
                <span class="detalle-valor">${ejercicio.Series || '-'}</span>
            </div>
            <div class="detalle-item">
                <span class="detalle-label">Reps:</span>
                <span class="detalle-valor">${ejercicio.Repeticiones || '-'}</span>
            </div>
            <div class="detalle-item">
                <span class="detalle-label">Descanso:</span>
                <span class="detalle-valor">${ejercicio.Descanso ? ejercicio.Descanso + 's' : '-'}</span>
            </div>
            <div class="detalle-item">
                <span class="detalle-label">Peso:</span>
                <span class="detalle-valor">${ejercicio.peso ? ejercicio.peso + ' kg' : '-'}</span>
            </div>
        </div>
        
        ${ejercicio.Notas ? `<div class="notas"><strong>Notas:</strong> ${ejercicio.Notas}</div>` : ''}
        
        ${tieneVideo ? `
            <div class="video-container">
                <iframe src="${videoURL}" 
                        frameborder="0" 
                        allowfullscreen>
                </iframe>
                <button class="expand-video-btn" onclick="window.expandirVideo('${videoURL}', '${ejercicio.Nombre_Ejercicio}')">
                    ⛶ Expandir
                </button>
            </div>
        ` : ''}
    `;
}

// FORMULARIOS - MOSTRAR/OCULTAR
function mostrarFormularioAgregar() {
    const formulario = document.getElementById('formulario-ejercicio');
    if (formulario) {
        formulario.style.display = 'block';
        const proximoOrden = ejerciciosRutina.length > 0 ?
            Math.max(...ejerciciosRutina.map(e => e.Orden || 0)) + 1 : 1;
        document.getElementById('orden-input').value = proximoOrden;
    }
}

function ocultarFormularioAgregar() {
    const formulario = document.getElementById('formulario-ejercicio');
    if (formulario) {
        formulario.style.display = 'none';
        document.getElementById('form-agregar-ejercicio').reset();
    }
}

function mostrarFormularioCategoria() {
    console.log('Mostrando formulario de categoría...');
    const formulario = document.getElementById('formulario-categoria');
    if (formulario) {
        formulario.style.display = 'block';
    } else {
        console.error('No se encontró el formulario de categoría');
    }
}

function ocultarFormularioCategoria() {
    const formulario = document.getElementById('formulario-categoria');
    if (formulario) {
        formulario.style.display = 'none';
        document.getElementById('form-crear-categoria').reset();
    }
}

function mostrarFormularioSubcategoria(categoria) {
    const formulario = document.getElementById('formulario-subcategoria');
    if (formulario) {
        document.getElementById('subcategoria-categoria-padre').value = categoria;
        document.getElementById('subcategoria-categoria-nombre').value = categoria;
        formulario.style.display = 'block';
    }
}

function ocultarFormularioSubcategoria() {
    const formulario = document.getElementById('formulario-subcategoria');
    if (formulario) {
        formulario.style.display = 'none';
        document.getElementById('form-crear-subcategoria').reset();
    }
}

// **NUEVA FUNCIÓN** - Mostrar formulario con categoría pre-seleccionada
function mostrarFormularioAgregarConCategoria(categoria = null, subcategoria = null) {
    mostrarFormularioAgregar();

    if (categoria) {
        document.getElementById('ejercicio-categoria').value = categoria;
        document.getElementById('ejercicio-categoria').dispatchEvent(new Event('change'));

        if (subcategoria) {
            setTimeout(() => {
                document.getElementById('ejercicio-subcategoria').value = subcategoria;
            }, 100);
        }
    }
}




// MANEJO DE FORMULARIOS - CREAR SUBCATEGORÍA
async function manejarCrearCategoria(event) {
    event.preventDefault();
    console.log('Creando categoría...');

    const data = {
        Categoria: document.getElementById('categoria-nombre').value.trim(),
        DescripcionCategoria: document.getElementById('categoria-descripcion').value.trim() || ''
    };

    if (!data.Categoria) {
        mostrarMensaje('El nombre de la categoría es requerido', 'error');
        return;
    }

    console.log('Datos a enviar:', data);

    try {
        const response = await fetch(config.urls.crearCategoria, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(data)
        });

        const result = await response.json();
        console.log('Respuesta:', result);

        if (result.success) {
            mostrarMensaje('Categoría creada exitosamente', 'success');
            ocultarFormularioCategoria();
            await cargarEjerciciosRutina();
            actualizarSelectCategorias();
        } else {
            mostrarMensaje(result.error || 'Error al crear categoría', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        mostrarMensaje('Error al crear categoría', 'error');
    }
}

async function manejarCrearSubcategoria(event) {
    event.preventDefault();

    const data = {
        Categoria: document.getElementById('subcategoria-categoria-padre').value,
        SubCategoria: document.getElementById('subcategoria-nombre').value,
        DescripcionCategoria: ''
    };

    try {
        const response = await fetch(config.urls.crearSubcategoria, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });

        const result = await response.json();

        if (result.success) {
            mostrarMensaje('Subcategoría creada exitosamente', 'success');
            ocultarFormularioSubcategoria();
            await cargarEjerciciosRutina();
            actualizarSelectCategorias();
        } else {
            if (result.requiereConfirmacion) {
                // Mostrar confirmación para mover ejercicios
                if (confirm(result.error + '\n\n¿Desea continuar y mover los ejercicios existentes?')) {
                    // Llamar al método para mover ejercicios
                    const responseMover = await fetch(config.urls.moverASubcategoria || 'Menu/Ejercicios/MoverASubcategoria', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify(data)
                    });

                    const resultMover = await responseMover.json();
                    if (resultMover.success) {
                        mostrarMensaje(resultMover.message, 'success');
                        ocultarFormularioSubcategoria();
                        await cargarEjerciciosRutina();
                        actualizarSelectCategorias();
                    } else {
                        mostrarMensaje(resultMover.error || 'Error al mover ejercicios', 'error');
                    }
                }
            } else {
                mostrarMensaje(result.error, 'error');
            }
        }
    } catch (error) {
        console.error('Error creando subcategoría:', error);
        mostrarMensaje('Error al crear subcategoría', 'error');
    }
}
// MANEJO DE FORMULARIOS - AGREGAR EJERCICIO
async function manejarAgregarEjercicio(event) {
    event.preventDefault();

    const data = {
        NombreEjercicio: document.getElementById('ejercicio-select').value,
        Categoria: document.getElementById('ejercicio-categoria')?.value || null,
        Subcategoria: document.getElementById('ejercicio-subcategoria')?.value || null,
        OrdenEnGrupo: parseInt(document.getElementById('orden-input').value) || 1,
        Series: parseInt(document.getElementById('series-input').value) || 0,
        Repeticiones: parseInt(document.getElementById('repeticiones-input').value) || 0,
        Duracion: 1,
        Descanso: parseInt(document.getElementById('descanso-input').value) || 0,
        peso: parseFloat(document.getElementById('peso-input').value) || 0,
        Notas: document.getElementById('notas-input').value || ''
    };

    try {
        const response = await fetch(config.urls.agregarEjercicio, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(data)
        });

        const result = await response.json();

        if (result.success) {
            mostrarMensaje(result.message, 'success');
            ocultarFormularioAgregar();
            await cargarEjerciciosRutina();
        } else {
            mostrarMensaje(result.error, 'error');
        }
    } catch (error) {
        console.error('Error agregando ejercicio:', error);
        mostrarMensaje('Error al agregar ejercicio', 'error');
    }
}

// **NUEVA FUNCIÓN** - Manejar editar ejercicio
async function manejarEditarEjercicio(event) {
    event.preventDefault();

    const categoriaActual = document.getElementById('edit-categoria-actual').value;

    const data = {
        NombreEjercicio: document.getElementById('edit-nombre-ejercicio').value,
        Categoria: categoriaActual || null,
        Subcategoria: document.getElementById('edit-subcategoria-actual').value || null,
        OrdenEnGrupo: parseInt(document.getElementById('edit-orden').value),
        nuevaCategoria: document.getElementById('edit-nueva-categoria').value || null,
        nuevaSubcategoria: document.getElementById('edit-nueva-subcategoria').value || null,
        nuevoOrdenEnGrupo: parseInt(document.getElementById('edit-nuevo-orden').value),
        Series: parseInt(document.getElementById('edit-series').value) || 0,
        Repeticiones: parseInt(document.getElementById('edit-repeticiones').value) || 0,
        Descanso: parseInt(document.getElementById('edit-descanso').value) || 0,
        peso: parseFloat(document.getElementById('edit-peso').value) || 0,
        Notas: document.getElementById('edit-notas').value || ''
    };

    console.log('Editando ejercicio:', data);

    try {
        const response = await fetch(config.urls.editarEjercicio, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });

        const result = await response.json();

        if (result.success) {
            mostrarMensaje('Ejercicio editado exitosamente', 'success');
            cerrarModales();
            await cargarEjerciciosRutina();
        } else {
            mostrarMensaje(result.error || 'Error al editar', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        mostrarMensaje('Error al editar ejercicio', 'error');
    }
}
// ACTUALIZAR SELECT DE CATEGORÍAS
function actualizarSelectCategorias() {
    const selectCategoria = document.getElementById('ejercicio-categoria');
    const selectSubcategoria = document.getElementById('ejercicio-subcategoria');

    if (!selectCategoria) return;

    categorias = [...new Set(ejerciciosRutina
        .filter(e => e.Categoria)
        .map(e => e.Categoria))];

    selectCategoria.innerHTML = '<option value="">Sin categoría</option>';
    categorias.forEach(cat => {
        const option = document.createElement('option');
        option.value = cat;
        option.textContent = cat;
        selectCategoria.appendChild(option);
    });

    selectCategoria.onchange = function () {
        if (this.value) {
            selectSubcategoria.disabled = false;
            const subcats = [...new Set(ejerciciosRutina
                .filter(e => e.Categoria === this.value && e.Subcategoria)
                .map(e => e.Subcategoria))];

            selectSubcategoria.innerHTML = '<option value="">Sin subcategoría</option>';
            subcats.forEach(subcat => {
                const option = document.createElement('option');
                option.value = subcat;
                option.textContent = subcat;
                selectSubcategoria.appendChild(option);
            });
        } else {
            selectSubcategoria.disabled = true;
            selectSubcategoria.innerHTML = '<option value="">Sin subcategoría</option>';
        }
    };
}

// FUNCIONES DE EDICIÓN Y ELIMINACIÓN
window.editarEjercicio = function (nombreEjercicio, ordenEnGrupo, categoria, subcategoria) {
    console.log('Editando:', { nombreEjercicio, ordenEnGrupo, categoria, subcategoria });

    // Buscar ejercicio
    const ejercicio = ejerciciosRutina.find(e =>
        e.Nombre_Ejercicio === nombreEjercicio &&
        (e.Categoria || '') === (categoria || '') &&
        (e.Subcategoria || '') === (subcategoria || '') &&
        (categoria ? e.OrdenEnGrupo === ordenEnGrupo : e.Orden === ordenEnGrupo)
    );

    if (!ejercicio) {
        console.error('Ejercicio no encontrado');
        console.table(ejerciciosRutina);
        mostrarMensaje('Ejercicio no encontrado', 'error');
        return;
    }

    // Poblar formulario
    document.getElementById('edit-nombre-ejercicio').value = ejercicio.Nombre_Ejercicio;
    document.getElementById('edit-ejercicio-nombre').value = ejercicio.Nombre_Ejercicio;
    document.getElementById('edit-categoria-actual').value = categoria || '';
    document.getElementById('edit-subcategoria-actual').value = subcategoria || '';
    document.getElementById('edit-orden').value = ordenEnGrupo;
    document.getElementById('edit-nuevo-orden').value = ordenEnGrupo;
    document.getElementById('edit-series').value = ejercicio.Series || 0;
    document.getElementById('edit-repeticiones').value = ejercicio.Repeticiones || 0;
    document.getElementById('edit-descanso').value = ejercicio.Descanso || 0;
    document.getElementById('edit-peso').value = ejercicio.peso || 0;
    document.getElementById('edit-notas').value = ejercicio.Notas || '';

    actualizarSelectsCategoriaEnModal();
    document.getElementById('modal-editar').style.display = 'block';
};
window.eliminarEjercicio = async function (nombreEjercicio, ordenEnGrupo, categoria, subcategoria) {
    console.log('🔍 Eliminar llamado con:', { nombreEjercicio, ordenEnGrupo, categoria, subcategoria });

    const esCategoria = nombreEjercicio && nombreEjercicio.startsWith('[CATEGORÍA:');
    const esSubcategoria = subcategoria && subcategoria.trim() !== '' && esCategoria;

    let mensaje = '¿Está seguro que desea eliminar ';
    if (esCategoria && !esSubcategoria) {
        mensaje += `la categoría "${categoria}" y todos sus ejercicios?`;
    } else if (esSubcategoria) {
        mensaje += `la subcategoría "${subcategoria}" de la categoría "${categoria}" y todos sus ejercicios?`;
    } else {
        mensaje += `el ejercicio "${nombreEjercicio}"?`;
    }

    if (!confirm(mensaje)) return;

    // CORRECCIÓN CRÍTICA: Determinar si tiene categoría o no
    const tieneCategoria = categoria && categoria.trim() !== '';

    const data = {
        NombreEjercicio: nombreEjercicio,
        Categoria: tieneCategoria ? categoria : null,
        Subcategoria: (subcategoria && subcategoria.trim() !== '') ? subcategoria : null,
        OrdenEnGrupo: ordenEnGrupo
    };

    console.log('📤 Enviando datos de eliminación:', data);

    try {
        const response = await fetch(config.urls.eliminarEjercicio, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });

        const result = await response.json();
        console.log('📥 Respuesta eliminación:', result);

        if (result.success) {
            mostrarMensaje(result.message || 'Eliminado exitosamente', 'success');
            await cargarEjerciciosRutina();
        } else {
            mostrarMensaje(result.error || 'Error al eliminar', 'error');
        }
    } catch (error) {
        console.error('❌ Error en eliminación:', error);
        mostrarMensaje('Error al eliminar: ' + error.message, 'error');
    }
};
function actualizarSelectsCategoriaEnModal() {
    const selectCat = document.getElementById('edit-nueva-categoria');
    const selectSubcat = document.getElementById('edit-nueva-subcategoria');

    if (selectCat) {
        selectCat.innerHTML = '<option value="">Mantener actual</option>';
        categorias.forEach(cat => {
            const option = document.createElement('option');
            option.value = cat;
            option.textContent = cat;
            selectCat.appendChild(option);
        });

        selectCat.onchange = function () {
            if (this.value) {
                selectSubcat.disabled = false;
                const subcats = [...new Set(ejerciciosRutina
                    .filter(e => e.Categoria === this.value && e.Subcategoria)
                    .map(e => e.Subcategoria))];

                selectSubcat.innerHTML = '<option value="">Mantener actual</option>';
                subcats.forEach(subcat => {
                    const option = document.createElement('option');
                    option.value = subcat;
                    option.textContent = subcat;
                    selectSubcat.appendChild(option);
                });
            } else {
                selectSubcat.disabled = true;
                selectSubcat.innerHTML = '<option value="">Mantener actual</option>';
            }
        };
    }
}
window.expandirVideo = function (videoUrl, nombreEjercicio) {
    const modal = document.createElement('div');
    modal.style.cssText = `
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: rgba(0,0,0,0.9);
        z-index: 10000;
        display: flex;
        align-items: center;
        justify-content: center;
        cursor: pointer;
    `;

    modal.innerHTML = `
        <div style="
            position: relative;
            width: 90%;
            max-width: 1200px;
            height: 80%;
            background: black;
            border-radius: 10px;
            overflow: hidden;
        " onclick="event.stopPropagation()">
            <button onclick="this.parentElement.parentElement.remove()" style="
                position: absolute;
                top: 10px;
                right: 10px;
                background: rgba(255,255,255,0.8);
                border: none;
                border-radius: 50%;
                width: 40px;
                height: 40px;
                cursor: pointer;
                z-index: 10001;
                font-size: 20px;
                display: flex;
                align-items: center;
                justify-content: center;
            ">×</button>
            <iframe src="${videoUrl}" 
                    style="width: 100%; height: 100%; border: none;"
                    frameborder="0" 
                    allowfullscreen>
            </iframe>
        </div>
    `;

    modal.onclick = () => modal.remove();
    document.body.appendChild(modal);
};

// **NUEVA FUNCIÓN** - Mostrar formulario con categoría
window.mostrarFormularioSubcategoria = mostrarFormularioSubcategoria;
window.mostrarFormularioAgregarConCategoria = mostrarFormularioAgregarConCategoria;

// CARGAR CLIENTES
async function cargarClientes() {
    try {
        const response = await fetch(config.urls.obtenerClientes, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            }
        });

        const data = await response.json();

        if (data.success) {
            const clientes = data.data || [];
            const select = document.getElementById('cliente-select');
            if (!select) return;

            select.innerHTML = '<option value="">Seleccione un cliente...</option>';

            clientes.forEach(cliente => {
                const option = document.createElement('option');
                option.value = cliente.Usuario || cliente.Username;

                const nombre = cliente.Nombre || '';
                const apellido1 = cliente.Apellido1 || '';
                const apellido2 = cliente.Apellido2 || '';
                const nombreCompleto = `${nombre} ${apellido1} ${apellido2}`.trim();
                const username = cliente.Usuario || cliente.Username || '';

                option.textContent = `${nombreCompleto} (${username})`;
                select.appendChild(option);
            });

            console.log('Clientes cargados en dropdown:', clientes);
        } else {
            console.error('Error al obtener clientes:', data.error);
        }
    } catch (error) {
        console.error('Error en la petición de clientes:', error);
    }
}

// MOSTRAR MODAL ASIGNAR
async function mostrarModalAsignar() {
    const modal = document.getElementById('modal-asignar');
    if (!modal) return;

    await cargarClientes();
    modal.style.display = 'block';
}

// **NUEVA FUNCIÓN** - Manejar asignar rutina
async function manejarAsignarRutina(event) {
    event.preventDefault();

    const cliente = document.getElementById('cliente-select').value;
    const notas = document.getElementById('notas-asignacion') ? document.getElementById('notas-asignacion').value : '';

    if (!cliente) {
        mostrarMensaje('Debe seleccionar un cliente', 'error');
        return;
    }

    try {
        const requestData = {
            username: cliente,
            Notas: notas
        };

        console.log('Enviando datos:', requestData);

        const response = await fetch(config.urls.asignarRutina, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(requestData)
        });

        const result = await response.json();
        console.log('Respuesta del servidor:', result);

        if (result.success) {
            let mensaje = result.message;
            if (result.linkGenerado) {
                mensaje += ` Link generado: ${result.linkGenerado}`;
            }

            const tipoMensaje = result.warning ? 'warning' : 'success';
            mostrarMensaje(mensaje, tipoMensaje);
            cerrarModales();

            document.getElementById('form-asignar-rutina').reset();
        } else {
            mostrarMensaje(result.error || 'Error desconocido al asignar rutina', 'error');
        }
    } catch (error) {
        console.error('Error asignando rutina:', error);
        mostrarMensaje('Error de conexión al asignar rutina', 'error');
    }
}

// FUNCIONES AUXILIARES
function mostrarMensaje(mensaje, tipo = 'info') {
    const mensajesAnteriores = document.querySelectorAll('.alert.temp-message');
    mensajesAnteriores.forEach(msg => msg.remove());

    const alertDiv = document.createElement('div');
    alertDiv.className = `alert ${tipo} temp-message`;
    alertDiv.textContent = mensaje;
    alertDiv.style.cssText = `
        margin: 1rem 0;
        padding: 1rem;
        border-radius: 5px;
        background: ${tipo === 'success' ? '#d4edda' : tipo === 'error' ? '#f8d7da' : '#d1ecf1'};
        color: ${tipo === 'success' ? '#155724' : tipo === 'error' ? '#721c24' : '#0c5460'};
        border: 1px solid ${tipo === 'success' ? '#c3e6cb' : tipo === 'error' ? '#f5c6cb' : '#bee5eb'};
    `;

    const contentArea = document.querySelector('.content-area');
    if (contentArea) {
        contentArea.insertBefore(alertDiv, contentArea.firstChild);
    }

    setTimeout(() => {
        if (alertDiv.parentNode) {
            alertDiv.remove();
        }
    }, 5000);
}

function mostrarCargando() {
    const container = document.getElementById('ejercicios-data');
    if (container) {
        container.innerHTML = '<div class="loading">Cargando ejercicios...</div>';
    }
}

function cerrarModales() {
    const modales = document.querySelectorAll('.modal');
    modales.forEach(modal => {
        modal.style.display = 'none';
    });
}

function procesarVideoURL(videoURL) {
    if (!videoURL) return null;

    try {
        let url = new URL(videoURL);

        if (url.hostname.includes("youtu.be")) {
            return `https://www.youtube.com/embed/${url.pathname.slice(1)}`;
        }
        if (url.hostname.includes("youtube.com")) {
            return `https://www.youtube.com/embed/${url.searchParams.get("v")}`;
        }
        if (url.hostname.includes("vimeo.com")) {
            return `https://player.vimeo.com/video/${url.pathname.split("/")[1]}`;
        }
        return videoURL;
    } catch (e) {
        console.error("Error procesando URL de video:", e);
        return null;
    }
}
// **NUEVA FUNCIÓN** - Mostrar formulario con categoría pre-seleccionada
function mostrarFormularioAgregarConCategoria(categoria = null, subcategoria = null) {
    mostrarFormularioAgregar();

    if (categoria) {
        document.getElementById('ejercicio-categoria').value = categoria;
        document.getElementById('ejercicio-categoria').dispatchEvent(new Event('change'));

        if (subcategoria) {
            setTimeout(() => {
                document.getElementById('ejercicio-subcategoria').value = subcategoria;
            }, 100);
        }
    }
}

window.mostrarFormularioAgregarInline = function (categoria = '', subcategoria = '', containerId) {
    const container = document.getElementById(`form-ejercicio-${containerId}`);
    if (!container) return;

    // Cerrar otros formularios inline abiertos
    document.querySelectorAll('.form-container-inline.show').forEach(form => {
        form.classList.remove('show');
        form.innerHTML = '';
    });

    container.innerHTML = `
        <form id="form-agregar-inline-${containerId}" class="ejercicio-form">
            <h4>➕ Agregar Ejercicio${categoria ? ` a ${categoria}${subcategoria ? ' / ' + subcategoria : ''}` : ''}</h4>

            <div class="form-row">
                <div class="form-group">
                    <label>Ejercicio:</label>
                    <select id="ejercicio-select-inline" class="form-control" required>
                        <option value="">Seleccione...</option>
                        ${ejerciciosDisponibles.map(e => `
                            <option value="${e.Nombre || e.Nombre_Ejercicio}">${e.Nombre || e.Nombre_Ejercicio}</option>
                        `).join('')}
                    </select>
                </div>
                <div class="form-group">
                    <label>Orden:</label>
                    <input type="number" id="orden-inline" class="form-control" min="1" value="1" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label>Series:</label>
                    <input type="number" id="series-inline" class="form-control" min="1" value="3">
                </div>
                <div class="form-group">
                    <label>Repeticiones:</label>
                    <input type="number" id="repeticiones-inline" class="form-control" min="1" value="12">
                </div>
                <div class="form-group">
                    <label>Descanso (s):</label>
                    <input type="number" id="descanso-inline" class="form-control" min="0" value="90">
                </div>
                <div class="form-group">
                    <label>Peso (kg):</label>
                    <input type="number" id="peso-inline" class="form-control" step="0.5" min="0" value="0">
                </div>
            </div>

            <div class="form-group">
                <label>Notas:</label>
                <textarea id="notas-inline" class="form-control" rows="2"></textarea>
            </div>

            <div class="form-actions">
                <button type="button" class="cancel-btn" onclick="cerrarFormularioInline('form-ejercicio-${containerId}')">Cancelar</button>
                <button type="submit" class="submit-btn">Agregar</button>
            </div>
        </form>
    `;

    container.classList.add('show');

    // Manejar submit
    document.getElementById(`form-agregar-inline-${containerId}`).onsubmit = async function (e) {
        e.preventDefault();

        const data = {
            NombreEjercicio: document.getElementById('ejercicio-select-inline').value,
            Categoria: categoria || null,
            Subcategoria: subcategoria || null,
            OrdenEnGrupo: parseInt(document.getElementById('orden-inline').value) || 1,
            Series: parseInt(document.getElementById('series-inline').value) || 0,
            Repeticiones: parseInt(document.getElementById('repeticiones-inline').value) || 0,
            Duracion: 1,
            Descanso: parseInt(document.getElementById('descanso-inline').value) || 0,
            peso: parseFloat(document.getElementById('peso-inline').value) || 0,
            Notas: document.getElementById('notas-inline').value || ''
        };

        try {
            const response = await fetch(config.urls.agregarEjercicio, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(data)
            });

            const result = await response.json();

            if (result.success) {
                mostrarMensaje('Ejercicio agregado exitosamente', 'success');
                cerrarFormularioInline(`form-ejercicio-${containerId}`);
                await cargarEjerciciosRutina();
            } else {
                mostrarMensaje(result.error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            mostrarMensaje('Error al agregar ejercicio', 'error');
        }
    };
};

// MOSTRAR FORMULARIO SUBCATEGORÍA INLINE
window.mostrarFormularioSubcategoriaInline = function (categoria, containerId) {
    const container = document.getElementById(`form-subcat-${containerId}`);
    if (!container) return;

    // Cerrar otros formularios
    document.querySelectorAll('.form-container-inline.show').forEach(form => {
        form.classList.remove('show');
        form.innerHTML = '';
    });

    container.innerHTML = `
        <form id="form-subcat-inline-${containerId}" class="ejercicio-form">
            <h4>➕ Nueva Subcategoría en ${categoria}</h4>

            <div class="form-group">
                <label>Nombre de la Subcategoría:</label>
                <input type="text" id="subcat-nombre-inline" class="form-control" required placeholder="Ej: Cuádriceps, Isquiotibiales...">
            </div>

            <div class="form-actions">
                <button type="button" class="cancel-btn" onclick="cerrarFormularioInline('form-subcat-${containerId}')">Cancelar</button>
                <button type="submit" class="submit-btn">Crear</button>
            </div>
        </form>
    `;

    container.classList.add('show');

    document.getElementById(`form-subcat-inline-${containerId}`).onsubmit = async function (e) {
        e.preventDefault();

        const data = {
            Categoria: categoria,
            SubCategoria: document.getElementById('subcat-nombre-inline').value.trim(),
            DescripcionCategoria: ''
        };

        try {
            const response = await fetch(config.urls.crearSubcategoria, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(data)
            });

            const result = await response.json();

            if (result.success) {
                mostrarMensaje('Subcategoría creada exitosamente', 'success');
                cerrarFormularioInline(`form-subcat-${containerId}`);
                await cargarEjerciciosRutina();
            } else {
                mostrarMensaje(result.error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            mostrarMensaje('Error al crear subcategoría', 'error');
        }
    };
};

// CERRAR FORMULARIO INLINE
function cerrarFormularioInline(containerId) {
    const container = document.getElementById(containerId);
    if (container) {
        container.classList.remove('show');
        setTimeout(() => {
            container.innerHTML = '';
        }, 300);
    }
}

window.toggleCategoria = toggleCategoria;
window.toggleSubcategoria = toggleSubcategoria;
window.cerrarFormularioInline = cerrarFormularioInline;

// NUEVA FUNCIÓN: Escapar comillas para onclick
function escaparComillas(texto) {
    if (!texto) return '';
    return texto.replace(/'/g, "\\'").replace(/"/g, '&quot;');
}
// Agregar al final de tu archivo JS o en el HTML
const estilosAdicionales = `
<style>
.categoria-descripcion {
    font-size: 0.9em;
    color: #666;
    font-style: italic;
    margin: 0.5rem 0;
}

.categoria-header {
    margin-top: 2rem;
}

.subcategoria-header {
    margin: 1.5rem 0 1rem 2rem;
    padding-left: 1rem;
    border-left: 3px solid #ddd;
}
</style>
`;
async function manejarAsignarRutina(event) {
    event.preventDefault();

    const cliente = document.getElementById('cliente-select').value;
    const notas = document.getElementById('notas-asignacion')?.value || '';

    if (!cliente) {
        mostrarMensaje('Debe seleccionar un cliente', 'error');
        return;
    }

    try {
        const requestData = {
            username: cliente,
            Notas: notas
        };

        console.log('📤 Enviando:', requestData);

        const response = await fetch(config.urls.asignarRutina, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(requestData)
        });

        const result = await response.json();

        // ✅ AGREGAR ESTOS LOGS DETALLADOS
        console.log('✅ Respuesta completa:', result);
        console.log('   success:', result.success);
        console.log('   message:', result.message);
        console.log('   error:', result.error);
        console.log('   correoEnviado:', result.correoEnviado);

        if (result.success) {
            mostrarMensaje(result.message, 'success');
            cerrarModales();
            document.getElementById('form-asignar-rutina').reset();
        } else {
            mostrarMensaje(result.error || 'Error desconocido', 'error');
        }
    } catch (error) {
        console.error('❌ Error:', error);
        mostrarMensaje(`Error: ${error.message}`, 'error');
    }
}
// Hacer funciones disponibles globalmente para los eventos onclick
window.mostrarFormularioSubcategoria = mostrarFormularioSubcategoria;
window.mostrarFormularioAgregarConCategoria = mostrarFormularioAgregarConCategoria;
window.editarEjercicio = editarEjercicio;
window.eliminarEjercicio = eliminarEjercicio;