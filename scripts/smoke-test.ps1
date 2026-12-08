param(
    [string]$BaseUrl = 'http://localhost:5242',
    [string]$AdminEmail = 'admin@inventario.com',
    [string]$AdminPassword = 'Admin123!'
)

# Pruebas de humo de la API. Requiere una API en ejecución y una base de datos
# accesible (preferiblemente vacía o de pruebas). Crea registros propios con un
# prefijo único para no chocar con datos existentes.

$ErrorActionPreference = 'Stop'
$script:Results = @()
$script:Prefix = "SMOKE-$([guid]::NewGuid().ToString('N').Substring(0, 8).ToUpper())"

function Add-Result {
    param([string]$Test, [bool]$Ok, [string]$Detail = '')
    $script:Results += [pscustomobject]@{ Test = $Test; OK = $Ok; Detalle = $Detail }
    $label = if ($Ok) { 'OK  ' } else { 'FAIL' }
    $color = if ($Ok) { 'Green' } else { 'Red' }
    Write-Host ("[{0}] {1} {2}" -f $label, $Test, $Detail) -ForegroundColor $color
}

function Call-Api {
    param(
        [string]$Method,
        [string]$Path,
        $Body = $null,
        [string]$Token = $null,
        [int]$Expect = 200
    )

    $params = @{
        Uri             = "$BaseUrl$Path"
        Method          = $Method
        UseBasicParsing = $true
        TimeoutSec      = 90
        ErrorAction     = 'Stop'
    }
    if ($Token) { $params.Headers = @{ Authorization = "Bearer $Token" } }
    if ($null -ne $Body) {
        $params.ContentType = 'application/json'
        $params.Body = ($Body | ConvertTo-Json -Depth 10)
    }

    try {
        $response = Invoke-WebRequest @params
        Add-Result "$Method $Path" ([int]$response.StatusCode -eq $Expect) "HTTP $([int]$response.StatusCode)"
        return $response
    }
    catch {
        $code = 0
        try { $code = [int]$_.Exception.Response.StatusCode } catch { }
        $message = $_.ErrorDetails.Message
        if (-not $message) { $message = $_.Exception.Message }
        if ($message.Length -gt 400) { $message = $message.Substring(0, 400) }
        Add-Result "$Method $Path" ($code -eq $Expect) "HTTP $code $message"
        return $null
    }
}

function Get-Data {
    param($Response)
    if (-not $Response) { return $null }
    return ($Response.Content | ConvertFrom-Json).data
}

function Test-Download {
    param([string]$Name, [string]$Path, [string]$Token)

    $file = Join-Path ([System.IO.Path]::GetTempPath()) ("smoke_" + [guid]::NewGuid().ToString('N') + ".bin")
    try {
        Invoke-WebRequest -Uri "$BaseUrl$Path" -Method Get `
            -Headers @{ Authorization = "Bearer $Token" } `
            -UseBasicParsing -OutFile $file -TimeoutSec 90 -ErrorAction Stop | Out-Null

        $length = if (Test-Path $file) { (Get-Item $file).Length } else { 0 }
        Add-Result "Descarga $Name" ($length -gt 0) "$length bytes"
    }
    catch {
        $code = 0
        try { $code = [int]$_.Exception.Response.StatusCode } catch { }
        Add-Result "Descarga $Name" $false "HTTP $code $($_.Exception.Message)"
    }
    finally {
        Remove-Item $file -Force -ErrorAction SilentlyContinue
    }
}

Write-Host "=== LOGIN ===" -ForegroundColor Cyan
$login = Call-Api -Method Post -Path '/api/auth/login' -Body @{ email = $AdminEmail; password = $AdminPassword }
$token = if ($login) { (($login.Content | ConvertFrom-Json).token) } else { $null }
Add-Result 'Token JWT admin' ([bool]$token) $(if ($token) { 'recibido' } else { 'vacio' })
Call-Api -Method Post -Path '/api/auth/login' -Body @{ email = $AdminEmail; password = 'incorrecta' } -Expect 401 | Out-Null
if (-not $token) {
    Write-Host 'No se pudo autenticar; se cancelan las pruebas.' -ForegroundColor Red
    $script:Results | Format-Table -AutoSize | Out-String | Write-Host
    exit 1
}

Write-Host "=== LECTURAS ===" -ForegroundColor Cyan
$gets = @(
    '/api/dashboard',
    '/api/productos',
    '/api/productos?buscar=a',
    '/api/productos/1',
    '/api/productos/1/historial-precios',
    '/api/categorias',
    '/api/categorias/1',
    '/api/categorias/1/productos',
    '/api/unidades-medida',
    '/api/unidades-medida/1',
    '/api/almacenes',
    '/api/almacenes/1',
    '/api/almacenes/1/inventario',
    '/api/movimientos',
    '/api/movimientos?tipo=ENTRADA',
    '/api/movimientos/productos-por-almacen?almacenId=1',
    '/api/movimientos/precio-producto?productoId=1&tipo=ENTRADA',
    '/api/consignaciones',
    '/api/consignaciones/productos-por-almacen?almacenId=1',
    '/api/consignaciones/precio-producto?productoId=1',
    '/api/proveedores',
    '/api/proveedores/1',
    '/api/graficos/resumen-inventario',
    '/api/graficos/productos-por-categoria',
    '/api/graficos/stock-por-almacen',
    '/api/graficos/movimientos-por-mes',
    '/api/graficos/top-productos',
    '/api/historial-precios',
    '/api/conversiones',
    '/api/conversiones/por-unidad/1',
    '/api/conversiones/convertir?unidadOrigenId=1&unidadDestinoId=2&cantidad=1',
    '/api/usuarios',
    '/api/usuarios/roles',
    '/api/reportes/vencimientos'
)
foreach ($path in $gets) { Call-Api -Method Get -Path $path -Token $token | Out-Null }

Call-Api -Method Get -Path '/api/productos/999999' -Token $token -Expect 404 | Out-Null

$users = Call-Api -Method Get -Path '/api/usuarios' -Token $token
if ($users) {
    $list = Get-Data $users
    if ($list -and $list.Count -gt 0) {
        Call-Api -Method Get -Path "/api/usuarios/$($list[0].id)" -Token $token | Out-Null
    }
}

Write-Host "=== CRUD CATEGORIA ===" -ForegroundColor Cyan
$category = Call-Api -Method Post -Path '/api/categorias' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Categoria"; descripcion = 'prueba de humo'
}
$categoryId = if ($category) { (Get-Data $category).id } else { $null }
if ($categoryId) {
    Call-Api -Method Put -Path "/api/categorias/$categoryId" -Token $token -Body @{
        id = $categoryId; nombre = "$script:Prefix Categoria Editada"; descripcion = 'editada'
    } | Out-Null
    Call-Api -Method Delete -Path "/api/categorias/$categoryId" -Token $token | Out-Null
    $remainingCategories = @(Get-Data (Call-Api -Method Get -Path '/api/categorias' -Token $token))
    Add-Result 'Categoria eliminada no aparece en el listado' (-not ($remainingCategories | Where-Object { $_.id -eq $categoryId })) "id=$categoryId"
}

Write-Host "=== CRUD PROVEEDOR ===" -ForegroundColor Cyan
$provider = Call-Api -Method Post -Path '/api/proveedores' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Proveedor"; ruc = "$script:Prefix-RUC"; email = 'smoke@test.com'
}
$providerId = if ($provider) { (Get-Data $provider).id } else { $null }
if ($providerId) {
    Call-Api -Method Put -Path "/api/proveedores/$providerId" -Token $token -Body @{
        id = $providerId; nombre = "$script:Prefix Proveedor Editado"; ruc = "$script:Prefix-RUC"; email = 'smoke@test.com'
    } | Out-Null
    Call-Api -Method Delete -Path "/api/proveedores/$providerId" -Token $token | Out-Null
    $remainingProviders = @(Get-Data (Call-Api -Method Get -Path '/api/proveedores' -Token $token))
    Add-Result 'Proveedor eliminado no aparece en el listado' (-not ($remainingProviders | Where-Object { $_.id -eq $providerId })) "id=$providerId"
}

Write-Host "=== CRUD UNIDAD DE MEDIDA ===" -ForegroundColor Cyan
$unit = Call-Api -Method Post -Path '/api/unidades-medida' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Unidad"; abreviatura = 'SMK'; descripcion = 'prueba de humo'
}
$unitId = if ($unit) { (Get-Data $unit).id } else { $null }
if ($unitId) {
    Call-Api -Method Put -Path "/api/unidades-medida/$unitId" -Token $token -Body @{
        id = $unitId; nombre = "$script:Prefix Unidad Editada"; abreviatura = 'SMKE'; descripcion = 'editada'
    } | Out-Null
}

Write-Host "=== CRUD ALMACEN ===" -ForegroundColor Cyan
$tempWarehouse = Call-Api -Method Post -Path '/api/almacenes' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Almacen Temporal"; tipo = 'ALMACEN'; codigo = "$script:Prefix-DEL"
}
$tempWarehouseId = if ($tempWarehouse) { (Get-Data $tempWarehouse).id } else { $null }
if ($tempWarehouseId) {
    Call-Api -Method Put -Path "/api/almacenes/$tempWarehouseId" -Token $token -Body @{
        id = $tempWarehouseId; nombre = "$script:Prefix Almacen Temporal Editado"; tipo = 'ALMACEN'; codigo = "$script:Prefix-DEL"
    } | Out-Null
    Call-Api -Method Delete -Path "/api/almacenes/$tempWarehouseId" -Token $token | Out-Null
    $remainingWarehouses = @(Get-Data (Call-Api -Method Get -Path '/api/almacenes' -Token $token))
    Add-Result 'Almacen eliminado no aparece en el listado' (-not ($remainingWarehouses | Where-Object { $_.id -eq $tempWarehouseId })) "id=$tempWarehouseId"
}

$warehouse1 = Call-Api -Method Post -Path '/api/almacenes' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Almacen 1"; tipo = 'ALMACEN'; codigo = "$script:Prefix-A1"
}
$warehouse1Id = if ($warehouse1) { (Get-Data $warehouse1).id } else { $null }
$warehouse2 = Call-Api -Method Post -Path '/api/almacenes' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Almacen 2"; tipo = 'ALMACEN'; codigo = "$script:Prefix-A2"
}
$warehouse2Id = if ($warehouse2) { (Get-Data $warehouse2).id } else { $null }

Write-Host "=== CRUD PRODUCTO Y PRECIOS ===" -ForegroundColor Cyan
$product = Call-Api -Method Post -Path '/api/productos' -Token $token -Expect 201 -Body @{
    codigo = "$script:Prefix-P1"
    nombre = "$script:Prefix Producto"
    descripcion = 'prueba de humo'
    precioCosto = 5
    precioVentaMinorista = 10
    precioVentaMayorista = 9
    fechaCaducidad = (Get-Date).AddDays(30).ToString('yyyy-MM-dd')
    categoriaId = 1
    unidadMedidaId = 1
}
$productId = if ($product) { (Get-Data $product).id } else { $null }
if ($productId) {
    Call-Api -Method Put -Path "/api/productos/$productId" -Token $token -Body @{
        id = $productId; codigo = "$script:Prefix-P1"; nombre = "$script:Prefix Producto Editado"
        descripcion = 'editado'; precioCosto = 5; precioVentaMinorista = 10
        precioVentaMayorista = 9; categoriaId = 1; unidadMedidaId = 1
    } | Out-Null
    Call-Api -Method Post -Path '/api/productos/cambiar-precio' -Token $token -Body @{
        productoId = $productId; precioCostoNuevo = 6; precioVentaMinoristaNuevo = 12
        precioVentaMayoristaNuevo = 10; motivo = 'prueba de humo'
    } | Out-Null
    Call-Api -Method Get -Path "/api/productos/$productId/historial-precios" -Token $token | Out-Null
}

$deleteProduct = Call-Api -Method Post -Path '/api/productos' -Token $token -Expect 201 -Body @{
    codigo = "$script:Prefix-DEL"; nombre = "$script:Prefix Producto Borrar"
    precioVentaMinorista = 1; categoriaId = 1; unidadMedidaId = 1
}
$deleteProductId = if ($deleteProduct) { (Get-Data $deleteProduct).id } else { $null }
if ($deleteProductId) {
    Call-Api -Method Delete -Path "/api/productos/$deleteProductId" -Token $token | Out-Null
    $remainingProducts = @(Get-Data (Call-Api -Method Get -Path "/api/productos?buscar=$script:Prefix-DEL" -Token $token))
    Add-Result 'Producto eliminado no aparece en el listado' (-not ($remainingProducts | Where-Object { $_.id -eq $deleteProductId })) "id=$deleteProductId"
}

Write-Host "=== MOVIMIENTOS ===" -ForegroundColor Cyan
if ($productId -and $warehouse1Id -and $warehouse2Id) {
    $entry = Call-Api -Method Post -Path '/api/movimientos' -Token $token -Expect 201 -Body @{
        tipo = 'ENTRADA'; numeroDocumento = "$script:Prefix-ENT"; fechaMovimiento = (Get-Date).ToString('o')
        almacenOrigenId = $warehouse1Id
        detalles = @(@{ productoId = $productId; cantidad = 10; precioUnitario = 5 })
    }
    $entryId = if ($entry) { (Get-Data $entry).id } else { $null }
    if ($entryId) { Call-Api -Method Get -Path "/api/movimientos/$entryId" -Token $token | Out-Null }
    if ($entry) {
        $precioEntrada = [decimal](Get-Data $entry).detalles[0].precioUnitario
        Add-Result 'Entrada registra el precio de costo vigente' ($precioEntrada -eq [decimal]6) "precio=$precioEntrada"
    }

    # El cliente envia un precio obsoleto (5); la API debe guardar el minorista vigente (12)
    $exit = Call-Api -Method Post -Path '/api/movimientos' -Token $token -Expect 201 -Body @{
        tipo = 'SALIDA'; numeroDocumento = "$script:Prefix-SAL"; fechaMovimiento = (Get-Date).ToString('o')
        almacenOrigenId = $warehouse1Id; motivoSalida = 'VENTA'
        detalles = @(@{ productoId = $productId; cantidad = 2; precioUnitario = 5 })
    }
    if ($exit) {
        $precioSalida = [decimal](Get-Data $exit).detalles[0].precioUnitario
        Add-Result 'Salida de venta registra el minorista vigente' ($precioSalida -eq [decimal]12) "precio=$precioSalida"
    }

    # Salida con precio mayorista explicito
    $exitMayorista = Call-Api -Method Post -Path '/api/movimientos' -Token $token -Expect 201 -Body @{
        tipo = 'SALIDA'; numeroDocumento = "$script:Prefix-SAL-MAY"; fechaMovimiento = (Get-Date).ToString('o')
        almacenOrigenId = $warehouse1Id; motivoSalida = 'VENTA'; tipoPrecio = 'MAYORISTA'
        detalles = @(@{ productoId = $productId; cantidad = 1; precioUnitario = 5 })
    }
    if ($exitMayorista) {
        $precioMayorista = [decimal](Get-Data $exitMayorista).detalles[0].precioUnitario
        Add-Result 'Salida de venta mayorista usa el precio vigente' ($precioMayorista -eq [decimal]10) "precio=$precioMayorista"
    }

    # El traslado tambien debe ignorar el precio enviado y usar el costo vigente (6)
    $transfer = Call-Api -Method Post -Path '/api/movimientos' -Token $token -Expect 201 -Body @{
        tipo = 'TRASLADO'; numeroDocumento = "$script:Prefix-TRA"; fechaMovimiento = (Get-Date).ToString('o')
        almacenOrigenId = $warehouse1Id; almacenDestinoId = $warehouse2Id
        detalles = @(@{ productoId = $productId; cantidad = 2; precioUnitario = 5 })
    }
    if ($transfer) {
        $precioTraslado = [decimal](Get-Data $transfer).detalles[0].precioUnitario
        Add-Result 'Traslado registra el costo vigente' ($precioTraslado -eq [decimal]6) "precio=$precioTraslado"
    }

    # Una salida mayor al stock disponible debe rechazarse
    Call-Api -Method Post -Path '/api/movimientos' -Token $token -Expect 400 -Body @{
        tipo = 'SALIDA'; numeroDocumento = "$script:Prefix-SAL-FAIL"; fechaMovimiento = (Get-Date).ToString('o')
        almacenOrigenId = $warehouse1Id; motivoSalida = 'VENTA'
        detalles = @(@{ productoId = $productId; cantidad = 99999; precioUnitario = 12 })
    } | Out-Null
}

Write-Host "=== CONSIGNACIONES ===" -ForegroundColor Cyan
if ($productId -and $warehouse1Id) {
    $consignment = Call-Api -Method Post -Path '/api/consignaciones' -Token $token -Expect 201 -Body @{
        numeroConsignacion = "$script:Prefix-CONS"
        fechaEntrega = (Get-Date).ToString('o')
        vendedorNombre = "$script:Prefix Vendedor"
        almacenOrigenId = $warehouse1Id
        detalles = @(@{ productoId = $productId; cantidadEntregada = 2; precioUnitario = 5 })
    }
    $consignmentData = if ($consignment) { Get-Data $consignment } else { $null }
    if ($consignmentData) {
        $consignmentId = $consignmentData.id
        $detailId = $consignmentData.detalles[0].id
        $precioConsignacion = [decimal]$consignmentData.detalles[0].precioUnitario
        Add-Result 'Consignacion registra el minorista vigente' ($precioConsignacion -eq [decimal]12) "precio=$precioConsignacion"
        Call-Api -Method Get -Path "/api/consignaciones/$consignmentId" -Token $token | Out-Null
        if ($detailId) {
            Call-Api -Method Post -Path '/api/consignaciones/registrar-venta' -Token $token -Body @{
                consignacionDetalleId = $detailId; cantidadVendida = 1
            } | Out-Null
            $afterSale = Call-Api -Method Get -Path "/api/consignaciones/$consignmentId" -Token $token
            if ($afterSale) {
                $totalVendido = [decimal](Get-Data $afterSale).totalVendidoValor
                Add-Result 'Venta de consignacion conserva el precio pactado' ($totalVendido -eq [decimal]12) "total=$totalVendido"
            }
            Call-Api -Method Post -Path '/api/consignaciones/registrar-devolucion' -Token $token -Body @{
                consignacionDetalleId = $detailId; cantidadDevuelta = 1
            } | Out-Null
        }
    }
}

Write-Host "=== BAJAS LOGICAS Y REGLAS DE NEGOCIO ===" -ForegroundColor Cyan
if ($productId) {
    # Un producto con historial y movimientos debe desactivarse sin romper por FK
    Call-Api -Method Delete -Path "/api/productos/$productId" -Token $token | Out-Null
    $afterDelete = Call-Api -Method Get -Path "/api/productos/$productId" -Token $token
    $productData = if ($afterDelete) { Get-Data $afterDelete } else { $null }
    Add-Result 'Producto con historial queda inactivo' ($productData -and ($productData.activo -eq $false)) $(if ($productData) { "activo=$($productData.activo)" } else { 'sin datos' })
}

if ($warehouse1Id) {
    Call-Api -Method Delete -Path "/api/almacenes/$warehouse1Id" -Token $token -Expect 400 | Out-Null
}

$categoryWithProduct = Call-Api -Method Post -Path '/api/categorias' -Token $token -Expect 201 -Body @{
    nombre = "$script:Prefix Categoria Con Producto"; descripcion = 'prueba de humo'
}
$categoryWithProductId = if ($categoryWithProduct) { (Get-Data $categoryWithProduct).id } else { $null }
if ($categoryWithProductId) {
    $productInCategory = Call-Api -Method Post -Path '/api/productos' -Token $token -Expect 201 -Body @{
        codigo = "$script:Prefix-CAT"; nombre = "$script:Prefix Producto De Categoria"
        precioVentaMinorista = 1; categoriaId = $categoryWithProductId; unidadMedidaId = 1
    }
    $productInCategoryId = if ($productInCategory) { (Get-Data $productInCategory).id } else { $null }
    Call-Api -Method Delete -Path "/api/categorias/$categoryWithProductId" -Token $token -Expect 400 | Out-Null
    if ($productInCategoryId) {
        Call-Api -Method Delete -Path "/api/productos/$productInCategoryId" -Token $token | Out-Null
    }
    Call-Api -Method Delete -Path "/api/categorias/$categoryWithProductId" -Token $token | Out-Null
}

Write-Host "=== USUARIOS Y PERMISOS ===" -ForegroundColor Cyan
$email = "smoke.$([guid]::NewGuid().ToString('N').Substring(0, 8))@test.com"
$user = Call-Api -Method Post -Path '/api/usuarios' -Token $token -Body @{
    nombreCompleto = "$script:Prefix Usuario"; email = $email; password = 'Test1234!'
    confirmPassword = 'Test1234!'; rol = 'Consulta'
}
$userData = if ($user) { Get-Data $user } else { $null }
if ($userData -and $userData.id) {
    $userId = $userData.id
    Call-Api -Method Put -Path "/api/usuarios/$userId" -Token $token -Body @{
        id = $userId; nombreCompleto = "$script:Prefix Usuario Editado"; email = $email; rol = 'Consulta'
    } | Out-Null
    Call-Api -Method Patch -Path "/api/usuarios/$userId/estado" -Token $token -Body @{ activo = $false } | Out-Null
    Call-Api -Method Patch -Path "/api/usuarios/$userId/estado" -Token $token -Body @{ activo = $true } | Out-Null
    Call-Api -Method Post -Path "/api/usuarios/$userId/password" -Token $token -Body @{
        newPassword = 'Test5678!'; confirmPassword = 'Test5678!'
    } | Out-Null

    $consultLogin = Call-Api -Method Post -Path '/api/auth/login' -Body @{ email = $email; password = 'Test5678!' }
    $consultToken = if ($consultLogin) { (($consultLogin.Content | ConvertFrom-Json).token) } else { $null }
    Add-Result 'Token JWT consulta' ([bool]$consultToken) $(if ($consultToken) { 'recibido' } else { 'vacio' })
    if ($consultToken) {
        Call-Api -Method Get -Path '/api/productos' -Token $consultToken | Out-Null
        Call-Api -Method Post -Path '/api/productos' -Token $consultToken -Expect 403 -Body @{
            codigo = "$script:Prefix-NOAUTH"; nombre = 'No autorizado'; precioVentaMinorista = 1
            categoriaId = 1; unidadMedidaId = 1
        } | Out-Null
        Call-Api -Method Get -Path '/api/usuarios' -Token $consultToken -Expect 403 | Out-Null
    }
}

Write-Host "=== REPORTES ===" -ForegroundColor Cyan
$downloads = @(
    @{ Name = 'Productos Excel'; Path = '/api/reportes/productos/excel' },
    @{ Name = 'Productos PDF'; Path = '/api/reportes/productos/pdf' },
    @{ Name = 'Stock bajo Excel'; Path = '/api/reportes/stock-bajo/excel' },
    @{ Name = 'Stock bajo PDF'; Path = '/api/reportes/stock-bajo/pdf' },
    @{ Name = 'Movimientos Excel'; Path = '/api/reportes/movimientos/excel' },
    @{ Name = 'Movimientos PDF'; Path = '/api/reportes/movimientos/pdf' },
    @{ Name = 'Inventario almacen 1'; Path = '/api/reportes/inventario-almacen/1' },
    @{ Name = 'Inventario almacen 1 Excel'; Path = '/api/reportes/inventario-almacen/1/excel' },
    @{ Name = 'Inventario almacen 1 PDF'; Path = '/api/reportes/inventario-almacen/1/pdf' },
    @{ Name = 'Inventario diario 1'; Path = '/api/reportes/inventario-diario/1' },
    @{ Name = 'Inventario diario 1 Excel'; Path = '/api/reportes/inventario-diario/1/excel' },
    @{ Name = 'Inventario diario 1 PDF'; Path = '/api/reportes/inventario-diario/1/pdf' },
    @{ Name = 'Vencimientos Excel'; Path = '/api/reportes/vencimientos/excel' },
    @{ Name = 'Vencimientos PDF'; Path = '/api/reportes/vencimientos/pdf' }
)
foreach ($download in $downloads) {
    Test-Download -Name $download.Name -Path $download.Path -Token $token
}

Write-Host ''
Write-Host '=== RESUMEN ===' -ForegroundColor Cyan
$total = $script:Results.Count
$ok = ($script:Results | Where-Object { $_.OK }).Count
$failed = $total - $ok
Write-Host ("Pruebas: {0}  OK: {1}  FAIL: {2}" -f $total, $ok, $failed) -ForegroundColor $(if ($failed -eq 0) { 'Green' } else { 'Red' })
if ($failed -gt 0) {
    Write-Host '--- Fallos ---' -ForegroundColor Red
    $script:Results | Where-Object { -not $_.OK } | Format-Table -AutoSize | Out-String | Write-Host
    exit 1
}
