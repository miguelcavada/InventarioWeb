// Gráficos del módulo de estadísticas usando Chart.js.
window.inventarioCharts = (function () {
    const instances = {};

    const palette = [
        '#0d6efd', '#198754', '#ffc107', '#dc3545', '#6f42c1',
        '#fd7e14', '#20c997', '#0dcaf0', '#d63384', '#6c757d',
        '#84cc16', '#14b8a6', '#8b5cf6', '#f97316', '#e11d48'
    ];

    const money = new Intl.NumberFormat('es-US', { style: 'currency', currency: 'USD' });
    const number = new Intl.NumberFormat('es-US');

    function destroy(id) {
        if (instances[id]) {
            instances[id].destroy();
            delete instances[id];
        }
    }

    function destroyAll() {
        Object.keys(instances).forEach(destroy);
    }

    function getCanvas(id) {
        const el = document.getElementById(id);
        return el && el.getContext ? el : null;
    }

    function create(id, config) {
        const canvas = getCanvas(id);
        if (!canvas) return;
        destroy(id);
        instances[id] = new Chart(canvas, config);
    }

    function renderCategorias(categorias) {
        const data = Array.isArray(categorias) ? categorias : [];
        create('graficoCategorias', {
            type: 'doughnut',
            data: {
                labels: data.map(d => d.categoria),
                datasets: [{
                    data: data.map(d => d.cantidad),
                    backgroundColor: data.map((_, i) => palette[i % palette.length]),
                    borderColor: '#fff',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '55%',
                plugins: {
                    legend: { position: 'right' },
                    tooltip: {
                        callbacks: {
                            label: ctx => {
                                const item = data[ctx.dataIndex] || {};
                                return `${ctx.label}: ${number.format(ctx.parsed)} (${money.format(item.valor || 0)})`;
                            }
                        }
                    }
                }
            }
        });
    }

    function renderAlmacenes(almacenes) {
        const data = Array.isArray(almacenes) ? almacenes : [];
        create('graficoAlmacenes', {
            type: 'bar',
            data: {
                labels: data.map(d => d.almacen),
                datasets: [{
                    label: 'Stock total',
                    data: data.map(d => d.stockTotal),
                    backgroundColor: data.map(d => d.tipo === 'ALMACEN' ? '#0d6efd' : '#20c997'),
                    borderRadius: 6
                }]
            },
            options: {
                indexAxis: 'y',
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: {
                            label: ctx => {
                                const item = data[ctx.dataIndex] || {};
                                return `Unidades: ${number.format(ctx.parsed.x)} · Bajo stock: ${item.stockBajo || 0} · Valor: ${money.format(item.valor || 0)}`;
                            }
                        }
                    }
                },
                scales: {
                    x: { beginAtZero: true, title: { display: true, text: 'Unidades' } }
                }
            }
        });
    }

    function renderMovimientos(movimientos) {
        const data = movimientos || {};
        create('graficoMovimientos', {
            type: 'line',
            data: {
                labels: data.labels || [],
                datasets: [
                    {
                        label: 'Entradas',
                        data: data.entradas || [],
                        borderColor: '#198754',
                        backgroundColor: 'rgba(25, 135, 84, 0.12)',
                        fill: true,
                        tension: 0.3,
                        pointRadius: 3
                    },
                    {
                        label: 'Salidas',
                        data: data.salidas || [],
                        borderColor: '#dc3545',
                        backgroundColor: 'rgba(220, 53, 69, 0.12)',
                        fill: true,
                        tension: 0.3,
                        pointRadius: 3
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: { position: 'top' },
                    tooltip: {
                        callbacks: {
                            label: ctx => `${ctx.dataset.label}: ${money.format(ctx.parsed.y)}`
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: { display: true, text: 'Valor ($)' },
                        ticks: { callback: value => money.format(value) }
                    }
                }
            }
        });
    }

    function renderEstado(resumen) {
        const data = resumen || {};
        create('graficoEstadoInventario', {
            type: 'doughnut',
            data: {
                labels: ['Stock normal', 'Stock bajo', 'Sin stock', 'Inactivos'],
                datasets: [{
                    data: [data.stockNormal || 0, data.stockBajo || 0, data.sinStock || 0, data.inactivos || 0],
                    backgroundColor: ['#20c997', '#ffc107', '#dc3545', '#adb5bd'],
                    borderColor: '#fff',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '55%',
                plugins: { legend: { position: 'bottom' } }
            }
        });
    }

    function renderTopProductos(productos) {
        const data = Array.isArray(productos) ? productos : [];
        create('graficoTopProductos', {
            type: 'bar',
            data: {
                labels: data.map(d => d.codigo),
                datasets: [{
                    label: 'Cantidad total movida',
                    data: data.map(d => d.cantidadTotal),
                    backgroundColor: '#0d6efd',
                    borderRadius: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: {
                            title: items => {
                                const item = data[items[0].dataIndex] || {};
                                return `${item.codigo} - ${item.producto}`;
                            },
                            label: ctx => {
                                const item = data[ctx.dataIndex] || {};
                                return `Movido: ${number.format(ctx.parsed.y)} (${item.vecesMovido || 0} movimiento(s))`;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: { display: true, text: 'Unidades' }
                    }
                }
            }
        });
    }

    function render(payload) {
        if (typeof Chart === 'undefined' || !payload) return;

        if (Chart.defaults) {
            Chart.defaults.color = '#495057';
            Chart.defaults.font.family = 'system-ui, -apple-system, "Segoe UI", Roboto, sans-serif';
        }

        destroyAll();
        renderCategorias(payload.categorias);
        renderAlmacenes(payload.almacenes);
        renderMovimientos(payload.movimientos);
        renderEstado(payload.resumen);
        renderTopProductos(payload.topProductos);
    }

    return { render, destroyAll };
})();
