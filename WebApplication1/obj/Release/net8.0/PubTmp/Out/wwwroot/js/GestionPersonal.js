// Variables globales
let employees = [];
let editMode = false;
let editingEmployeeId = null;



document.addEventListener('DOMContentLoaded', function () {
    //esto debe ir dentro del fetch
    //local:'/Usuarios/ObtenerUsuariosEmpleados'
    //https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Usuarios/ObtenerUsuariosEmpleados
    fetch('https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Usuarios/ObtenerUsuariosEmpleados', {
        method: 'GET',
        credentials: 'include' 
    })
        .then(response => response.json())
        .then(data => {
            employees = data.map(usuario => ({
                id: usuario.documentoIdentificacion,
                name: usuario.nombre,
                lastName1: usuario.apellido1,
                lastName2: usuario.apellido2,
                position: usuario.puesto,
                phone: usuario.telefono ?? '',
                email: usuario.email,
                username: usuario.usuario1 ?? ''
            }));
            renderEmployees();
            updateStats();
        })
        .catch(error => {
           
            
        });

    setupEventListeners();
});

// Configurar event listeners
function setupEventListeners() {
    // Búsqueda en tiempo real
    document.getElementById('searchInput').addEventListener('input', searchEmployees);

    // Formulario de empleado
    document.getElementById('employeeForm').addEventListener('submit', handleFormSubmit);

    // Cerrar modal con Escape
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            closeModal();
        }
    });
}

// Renderizar tabla de empleados
function renderEmployees(employeesToRender = employees) {
    const tbody = document.getElementById('employeesTableBody');
    tbody.innerHTML = '';

    employeesToRender.forEach(employee => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>
                <input type="checkbox" class="checkbox employee-checkbox" 
                       value="${employee.id}" onchange="updateActionButtons()">
            </td>
            <td>
                <div class="employee-photo">
                    ${employee.name.charAt(0)}${employee.lastName1?.charAt(0) || ''}
                </div>
            </td>
            <td>${employee.id}</td>
            <td class="editable" data-field="name" data-id="${employee.id}">${employee.name}</td>
            <td class="editable" data-field="lastName1" data-id="${employee.id}">${employee.lastName1}</td>
            <td class="editable" data-field="lastName2" data-id="${employee.id}">${employee.lastName2 || ''}</td>
            <td class="editable" data-field="position" data-id="${employee.id}">${employee.position}</td>
            <td class="editable" data-field="phone" data-id="${employee.id}">${employee.phone}</td>
            <td class="editable" data-field="email" data-id="${employee.id}">${employee.email}</td>
            
        `;
        tbody.appendChild(row);
    });

    updateActionButtons();
}

// Actualizar estadísticas
function updateStats() {
    const total = employees.length;
    const active = employees.filter(emp => emp.status === 'Activo').length;
    const inactive = total - active;

    document.getElementById('totalEmployees').textContent = total;
    document.getElementById('activeEmployees').textContent = active;
    document.getElementById('inactiveEmployees').textContent = inactive;
}

// Buscar empleados
function searchEmployees() {
    const searchTerm = document.getElementById('searchInput').value.toLowerCase();
    const filteredEmployees = employees.filter(employee =>
        employee.name.toLowerCase().includes(searchTerm) ||
        employee.id.toString().toLowerCase().includes(searchTerm) ||
        employee.position.toLowerCase().includes(searchTerm) ||
        employee.email.toLowerCase().includes(searchTerm)
    );
    renderEmployees(filteredEmployees);
}

// Seleccionar/deseleccionar todos
function toggleSelectAll() {
    const selectAll = document.getElementById('selectAll');
    const checkboxes = document.querySelectorAll('.employee-checkbox');

    checkboxes.forEach(checkbox => {
        checkbox.checked = selectAll.checked;
    });

    updateActionButtons();
}

// Actualizar estado de botones de acción
function updateActionButtons() {
    const selectedCheckboxes = document.querySelectorAll('.employee-checkbox:checked');
    const editBtn = document.getElementById('editBtn');
    const deleteBtn = document.getElementById('deleteBtn');

    const hasSelection = selectedCheckboxes.length > 0;
    const singleSelection = selectedCheckboxes.length === 1;

    editBtn.disabled = !singleSelection;
    deleteBtn.disabled = !hasSelection;
}

// Abrir modal para crear empleado
function openCreateModal() {
    document.getElementById('modalTitle').textContent = 'Crear Nuevo Empleado';
    document.getElementById('employeeForm').reset();
    editingEmployeeId = null;
    document.getElementById('employeeModal').style.display = 'block';
}

// Cerrar modal
function CerrarModal() {
    document.getElementById('employeeModal').style.display = 'none';
    editingEmployeeId = null;
}
function CerrarModalEdit() {
    document.getElementById('editEmployeeModal').style.display = 'none';
    editingEmployeeId = null;
}

// Manejar envío del formulario
function handleFormSubmit(e) {
    


    if (editingEmployeeId) {
        
        const index = employees.findIndex(emp => emp.id === editingEmployeeId);
        employees[index] = formData;
        alert('Empleado actualizado correctamente');
    }

    renderEmployees();
    updateStats();
    closeModal();
}
function enableEdit() {
    const selectedCheckbox = document.querySelector('.employee-checkbox:checked');
    if (!selectedCheckbox) return;

    const employeeId = selectedCheckbox.value;
    const employee = employees.find(emp => emp.id.toString() === employeeId);

    if (!employee) return;

    document.getElementById('Edit_IdEmpleado').value = employee.id;
    document.getElementById('Edit_Nombre').value = employee.name;
    document.getElementById('Edit_Apellido1').value = employee.lastName1;
    document.getElementById('Edit_Apellido2').value = employee.lastName2 || '';
    document.getElementById('Edit_Telefono').value = employee.phone;
    document.getElementById('Edit_Email').value = employee.email;
    document.getElementById('Edit_Usuario').value = employee.username || '';
    

    
    const rolSelect = document.getElementById('Edit_IdRol');
    for (let option of rolSelect.options) {
        if (parseInt(option.value) === employee.rolId) {
            option.selected = true;
            break;
        }
    }

    document.getElementById('editEmployeeModal').style.display = 'block';
}


function enableDelete() {
    const selectedCheckbox = document.querySelector('.employee-checkbox:checked');
    if (!selectedCheckbox) {
        mostrarModal("Por favor, seleccione un empleado para eliminar.");
        return;
    }

    const employeeId = selectedCheckbox.value;
    document.getElementById('Delete_IdEmpleado').value = employeeId;

    

    fetch('/Usuarios/EliminarEmpleado', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
        },
        body: JSON.stringify({ DocumentoIdentificacion: employeeId })
    })
        .then(response => response.json())
        .then(data => {
            mostrarModal(data.message);
            if (data.success) {
                
                setTimeout(() => {
                    location.reload();
                }, 1000);
            } else {
                
            }
        })
        .catch(error => {
            mostrarModal("Error al comunicarse con el servidor.");
        });
}





// Formatear fecha
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('es-ES');
}

// Cerrar modal al hacer clic fuera
window.onclick = function (event) {
    const modal = document.getElementById('employeeModal');
    if (event.target === modal) {
        CerrarModal();
        CerrarModalEdit();
    }
}